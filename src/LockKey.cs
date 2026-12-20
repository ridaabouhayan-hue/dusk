using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Dusk
{
    // "Vergrendeltoets opent Dusk": Dusk neemt Windows + L over.
    //
    // Windows laat geen programma Windows + L tegenhouden. Daarom zetten we de Windows-instelling
    // DisableLockWorkstation aan (alleen voor deze gebruiker); dan doet Windows + L zelf niets meer
    // en vangt Dusk de toets op.
    //
    // Op Windows 11 mag een gewoon programma die instelling niet schrijven. Dusk vraagt daarom
    // bij aanzetten en uitzetten een keer toestemming van Windows (een kleine hulp: Dusk.exe
    // --vergrendeltoets-zet <SID> 1 of 0, als beheerder). Vergrendelen via Dusk gaat daarna naar
    // het aanmeldscherm, net als Gebruiker wisselen: dat heeft geen toestemming nodig en je moet
    // daarna ook weer inloggen.
    //
    // Met een merkteken (HKCU\Software\Dusk, LockKeyOwned en LockKeySid) onthouden we dat Dusk
    // de instelling heeft gezet, zodat uitzetten en de installer bij verwijderen alles terugzetten.
    // Had je de instelling zelf al aan, dan blijft die van jou.
    public static class LockKey
    {
        const string PolicyKey = @"Software\Microsoft\Windows\CurrentVersion\Policies\System";
        const string PolicyValue = "DisableLockWorkstation";
        const string MarkKey = @"Software\Dusk";
        const string MarkValue = "LockKeyOwned";
        const string SidValue = "LockKeySid";
        public const string HelperArg = "--vergrendeltoets-zet";
        public const int HotkeyId = 0xD052;

        public static bool Active { get; private set; }
        public static string LastError;

        static IntPtr window;
        static Action pressed;
        static IntPtr hook = IntPtr.Zero;
        static W.LowLevelKeyboardProc hookProc;   // vasthouden, anders ruimt .NET hem op
        static bool viaHotkey;
        static System.Windows.Forms.Timer restoreTimer;

        // Bij het starten van Dusk: in orde maken wat er volgens de instelling hoort te zijn
        public static void Init(IntPtr msgWindow, Action onPressed)
        {
            window = msgWindow;
            pressed = onPressed;
            if (Settings.Current.LockKey)
            {
                // Bij het starten nooit om toestemming vragen: staat de Windows-instelling er niet meer, dan blijft het uit
                if (IsDisabledByPolicy()) Listen();
                else { Settings.Current.LockKey = false; Settings.Current.Save(); Log.Info("Vergrendeltoets: Windows-instelling weg, keuze uitgezet"); }
            }
        }

        // Aanzetten of uitzetten zonder dat Dusk vastzit terwijl Windows om toestemming vraagt.
        // Het wachten gebeurt apart; het resultaat komt terug in het venster (ui).
        public static bool Busy { get; private set; }

        public static void SetAsync(bool on, Control ui, Action<bool> done)
        {
            if (Busy) return;
            if (Program.SelfTest || (on && Active)) { if (on) Active = true; else StopListening(); done(true); return; }
            Busy = true;
            LastError = null;
            System.Threading.Thread t = new System.Threading.Thread(delegate ()
            {
                bool ok;
                try
                {
                    if (on) ok = IsDisabledByPolicy() || (SetPolicy(true) && Mark(true));
                    else ok = !Owned() || (SetPolicy(false) && Mark(false));
                }
                catch (Exception e) { Log.Error(on ? "Vergrendeltoets aanzetten" : "Vergrendeltoets terugzetten", e); LastError = "set.lockkey.fail"; ok = false; }
                bool result = ok;
                try
                {
                    ui.BeginInvoke((Action)delegate
                    {
                        Busy = false;
                        if (result) { if (on) Listen(); else { StopListening(); Log.Info("Vergrendeltoets opent Dusk uit"); } }
                        done(result);
                    });
                }
                catch { Busy = false; }
            });
            t.SetApartmentState(System.Threading.ApartmentState.STA);   // nodig om Windows om toestemming te laten vragen
            t.IsBackground = true;
            t.Start();
        }

        static void Listen()
        {
            // Liefst een gewone sneltoets (werkt ook boven programma's die als beheerder draaien);
            // lukt dat niet, dan luisteren we met een toetsenbord-haak
            viaHotkey = W.RegisterHotKey(window, HotkeyId, W.MOD_WIN | W.MOD_NOREPEAT, (int)'L');
            if (!viaHotkey) Log.Info("Sneltoets Windows + L niet vrij (" + Marshal.GetLastWin32Error() + "), nu met haak");
            if (!viaHotkey) InstallHook();
            Active = true;
            StartGuard();
            Log.Info("Vergrendeltoets opent Dusk aan (" + (viaHotkey ? "sneltoets" : "haak") + ")");
        }

        // ---------------------------------------------------------------- vanzelf op slot
        // Met Windows + L uit, vergrendelt Windows misschien ook niet meer vanzelf. Dusk doet het dan zelf:
        // bij slaapstand of sluimerstand, en na de tijd die je in Windows hebt ingesteld bij de schermbeveiliging
        // ("Bij hervatten aanmeldingsscherm weergeven") of die je beheerder heeft ingesteld. Al op slot is geen probleem.
        static System.Windows.Forms.Timer idleTimer;
        static bool lockedThisIdle;
        static bool powerHooked;

        static void StartGuard()
        {
            if (Program.SelfTest) return;
            if (!powerHooked)
            {
                SystemEvents.PowerModeChanged += OnPowerMode;
                powerHooked = true;
            }
            if (idleTimer == null)
            {
                idleTimer = new System.Windows.Forms.Timer();
                idleTimer.Interval = 5000;
                idleTimer.Tick += delegate { CheckIdle(); };
            }
            idleTimer.Start();
        }

        static void StopGuard()
        {
            if (idleTimer != null) idleTimer.Stop();
            if (powerHooked) { SystemEvents.PowerModeChanged -= OnPowerMode; powerHooked = false; }
        }

        static void OnPowerMode(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend && Active) LockNow("slaapstand");
        }

        static void CheckIdle()
        {
            if (!Active) return;
            int limit = IdleLockSeconds();
            if (limit <= 0) return;
            W.LASTINPUTINFO li = new W.LASTINPUTINFO();
            li.cbSize = Marshal.SizeOf(typeof(W.LASTINPUTINFO));
            if (!W.GetLastInputInfo(ref li)) return;
            long idle = ((long)(uint)Environment.TickCount - li.dwTime + 0x100000000L) % 0x100000000L / 1000;
            if (idle < limit) { lockedThisIdle = false; return; }
            if (lockedThisIdle) return;
            // Kijk je een film of presenteer je (een programma houdt het scherm aan)? Dan doet Windows het ook niet
            uint state;
            if (W.CallNtPowerInformation(16 /* SystemExecutionState */, IntPtr.Zero, 0, out state, 4) == 0 && (state & 0x2 /* ES_DISPLAY_REQUIRED */) != 0) return;
            lockedThisIdle = true;
            LockNow("niets gedaan sinds " + idle + " seconden");
        }

        // Na hoeveel seconden Windows vanzelf zou vergrendelen (0 = nooit)
        public static int IdleLockSeconds()
        {
            int best = 0;
            try
            {
                foreach (string path in new[] { @"Software\Policies\Microsoft\Windows\Control Panel\Desktop", @"Control Panel\Desktop" })
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(path))
                    {
                        if (k == null) continue;
                        string active = k.GetValue("ScreenSaveActive") as string, secure = k.GetValue("ScreenSaverIsSecure") as string, time = k.GetValue("ScreenSaveTimeOut") as string;
                        int t;
                        if (active == "1" && secure == "1" && int.TryParse(time, out t) && t > 0) { best = t; break; }
                    }
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(PolicyKey))
                {
                    object v = k != null ? k.GetValue("InactivityTimeoutSecs") : null;
                    if (v is int && (int)v > 0 && (best == 0 || (int)v < best)) best = (int)v;
                }
            }
            catch { }
            return best;
        }

        static void LockNow(string why)
        {
            Log.Info("Vergrendeltoets: zelf vergrendeld (" + why + ")");
            try { Lock(); } catch (Exception e) { Log.Error("Zelf vergrendelen", e); }
        }

        // Stoppen met luisteren (bij afsluiten van Dusk). De Windows-instelling blijft staan.
        public static void StopListening()
        {
            if (viaHotkey && window != IntPtr.Zero) W.UnregisterHotKey(window, HotkeyId);
            viaHotkey = false;
            RemoveHook();
            StopGuard();
            Active = false;
        }

        // Schrijft de Windows-instelling: eerst gewoon proberen, anders met toestemming van Windows
        static bool SetPolicy(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(PolicyKey))
                {
                    if (on) k.SetValue(PolicyValue, 1, RegistryValueKind.DWord);
                    else k.DeleteValue(PolicyValue, false);
                }
                return true;
            }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }
            string sid = System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(Application.ExecutablePath, HelperArg + " " + sid + " " + (on ? "1" : "0"));
                psi.Verb = "runas";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (Process p = Process.Start(psi))
                {
                    // Wachten op het antwoord (dit draait apart, Dusk blijft gewoon werken)
                    p.WaitForExit(180000);
                    if (!p.HasExited || p.ExitCode != 0) { LastError = "set.lockkey.fail"; Log.Info("Hulp gaf " + (p.HasExited ? p.ExitCode.ToString() : "geen antwoord")); return false; }
                }
            }
            catch (System.ComponentModel.Win32Exception e)
            {
                // 1223: je klikte Nee bij de vraag van Windows
                LastError = e.NativeErrorCode == 1223 ? "set.lockkey.cancel" : "set.lockkey.fail";
                if (e.NativeErrorCode != 1223) Log.Error("Toestemming vragen", e);
                return false;
            }
            if (IsDisabledByPolicy() != on) { LastError = "set.lockkey.fail"; return false; }
            return true;
        }

        // De hulp die als beheerder draait: alleen deze ene waarde zetten of weghalen, voor die ene gebruiker
        public static int RunHelper(string[] args)
        {
            try
            {
                int i = Array.IndexOf(args, HelperArg);
                if (i < 0 || i + 2 >= args.Length) return 2;
                string sid = args[i + 1], v = args[i + 2];
                if (!System.Text.RegularExpressions.Regex.IsMatch(sid, @"^S-1-5-21-[0-9-]+$")) return 3;
                using (RegistryKey k = Registry.Users.CreateSubKey(sid + "\\" + PolicyKey))
                {
                    if (v == "1") k.SetValue(PolicyValue, 1, RegistryValueKind.DWord);
                    else k.DeleteValue(PolicyValue, false);
                }
                return 0;
            }
            catch (Exception e) { Log.Error("Hulp vergrendeltoets", e); return 1; }
        }

        // Vergrendelen terwijl Dusk Windows + L heeft
        public static bool Lock()
        {
            if (!Active || Program.SelfTest || !IsDisabledByPolicy()) return W.LockWorkStation();
            // Kan Dusk de instelling zelf even uitzetten (andere pc's), dan echt vergrendelen
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PolicyKey, true))
                {
                    if (k != null)
                    {
                        k.SetValue(PolicyValue, 0, RegistryValueKind.DWord);
                        bool ok = W.LockWorkStation();
                        if (restoreTimer == null)
                        {
                            restoreTimer = new System.Windows.Forms.Timer();
                            restoreTimer.Interval = 4000;
                            restoreTimer.Tick += delegate { Restore(); };
                        }
                        restoreTimer.Stop();
                        restoreTimer.Start();
                        return ok;
                    }
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }
            catch (Exception e) { Log.Error("Vergrendelen voorbereiden", e); }
            // Anders: naar het aanmeldscherm, net als Gebruiker wisselen. Je programma's blijven open
            // en je moet weer inloggen, dus de pc is net zo goed op slot.
            return W.WTSDisconnectSession(IntPtr.Zero, -1, false);
        }

        // Windows meldt dat de pc op slot ging (alleen nodig als Dusk de instelling zelf even uitzette)
        public static void Restore()
        {
            if (restoreTimer != null) restoreTimer.Stop();
            if (!Active) return;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PolicyKey, true))
                    if (k != null && k.GetValue(PolicyValue) is int && (int)k.GetValue(PolicyValue) == 0)
                        k.SetValue(PolicyValue, 1, RegistryValueKind.DWord);
            }
            catch { }
        }

        // ---------------------------------------------------------------- toetsenbord-haak (reserve)
        static void InstallHook()
        {
            if (hook != IntPtr.Zero) return;
            hookProc = HookCallback;
            using (Process p = Process.GetCurrentProcess())
            using (ProcessModule m = p.MainModule)
                hook = W.SetWindowsHookEx(W.WH_KEYBOARD_LL, hookProc, W.GetModuleHandle(m.ModuleName), 0);
            if (hook == IntPtr.Zero) Log.Info("Toetsenbord-haak mislukt: " + Marshal.GetLastWin32Error());
        }

        static void RemoveHook()
        {
            if (hook == IntPtr.Zero) return;
            W.UnhookWindowsHookEx(hook);
            hook = IntPtr.Zero;
        }

        static bool winDown;          // zelf bijhouden of de Windows-toets is ingedrukt
        static bool eatingL;          // de L van Windows + L houden we weg, ook bij het loslaten
        const int MaskKey = 0xE8;     // een toets die niets doet: zo opent het startmenu niet als je Windows loslaat

        static IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
        {
            if (code >= 0)
            try
            {
                int msg = wParam.ToInt32();
                bool down = msg == W.WM_KEYDOWN || msg == W.WM_SYSKEYDOWN;
                int vk = Marshal.ReadInt32(lParam);
                if (vk == 0x5B || vk == 0x5C) winDown = down;
                if (vk == 'L')
                {
                    bool win = winDown || (W.GetAsyncKeyState(0x5B) & 0x8000) != 0 || (W.GetAsyncKeyState(0x5C) & 0x8000) != 0;
                    if (down && win)
                    {
                        if (!eatingL) W.PostMessage(window, W.WM_HOTKEY, new IntPtr(HotkeyId), IntPtr.Zero);   // afhandelen in het venster
                        eatingL = true;
                        // Windows ziet nu een andere toets samen met Windows, dus het startmenu blijft dicht
                        W.keybd_event((byte)MaskKey, 0, 0, UIntPtr.Zero);
                        W.keybd_event((byte)MaskKey, 0, 2, UIntPtr.Zero);
                        return new IntPtr(1);   // de L komt niet in je programma terecht
                    }
                    if (!down && eatingL) { eatingL = false; return new IntPtr(1); }
                }
            }
            catch { }   // een fout in de haak mag Dusk nooit laten stoppen
            return W.CallNextHookEx(hook, code, wParam, lParam);
        }

        public static void Pressed()
        {
            Log.Info("Vergrendeltoets: Dusk openen");
            try { if (pressed != null) pressed(); }
            catch (Exception e) { Log.Error("Vergrendeltoets openen", e); }
            Usage.Count("vergrendeltoets");
        }

        // ---------------------------------------------------------------- register
        public static bool IsDisabledByPolicy()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PolicyKey))
                {
                    object v = k != null ? k.GetValue(PolicyValue) : null;
                    return v is int && (int)v == 1;
                }
            }
            catch { return false; }
        }

        static bool Owned()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(MarkKey))
                {
                    object v = k != null ? k.GetValue(MarkValue) : null;
                    return v is int && (int)v == 1;
                }
            }
            catch { return false; }
        }

        static bool Mark(bool on)
        {
            MarkCore(on);
            return true;
        }

        static void MarkCore(bool on)
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(MarkKey))
            {
                if (on)
                {
                    k.SetValue(MarkValue, 1, RegistryValueKind.DWord);
                    k.SetValue(SidValue, System.Security.Principal.WindowsIdentity.GetCurrent().User.Value);
                }
                else { k.DeleteValue(MarkValue, false); k.DeleteValue(SidValue, false); }
            }
        }
    }
}
