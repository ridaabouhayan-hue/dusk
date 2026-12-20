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

        // Zet aan. Geeft false als het niet lukt (LastError zegt waarom).
        public static bool Enable()
        {
            LastError = null;
            if (Active) return true;
            if (Program.SelfTest) { Active = true; return true; }
            try
            {
                if (!IsDisabledByPolicy())
                {
                    if (!SetPolicy(true)) return false;
                    Mark(true);
                }
            }
            catch (Exception e)
            {
                Log.Error("Vergrendeltoets aanzetten", e);
                LastError = "set.lockkey.fail";
                return false;
            }
            Listen();
            return true;
        }

        static void Listen()
        {
            // Liefst een gewone sneltoets (werkt ook boven programma's die als beheerder draaien);
            // lukt dat niet, dan luisteren we met een toetsenbord-haak
            viaHotkey = W.RegisterHotKey(window, HotkeyId, W.MOD_WIN | W.MOD_NOREPEAT, (int)'L');
            if (!viaHotkey) Log.Info("Sneltoets Windows + L niet vrij (" + Marshal.GetLastWin32Error() + "), nu met haak");
            if (!viaHotkey) InstallHook();
            Active = true;
            Log.Info("Vergrendeltoets opent Dusk aan (" + (viaHotkey ? "sneltoets" : "haak") + ")");
        }

        // Stoppen met luisteren (bij afsluiten van Dusk). De Windows-instelling blijft staan.
        public static void StopListening()
        {
            if (viaHotkey && window != IntPtr.Zero) W.UnregisterHotKey(window, HotkeyId);
            viaHotkey = false;
            RemoveHook();
            Active = false;
        }

        // Zet uit en geeft Windows + L terug aan Windows. False als je de toestemming weigerde.
        public static bool Disable()
        {
            LastError = null;
            if (Program.SelfTest) { StopListening(); return true; }
            if (Owned())
            {
                try { if (!SetPolicy(false)) return false; }
                catch (Exception e) { Log.Error("Vergrendeltoets terugzetten", e); LastError = "set.lockkey.fail"; return false; }
                Mark(false);
            }
            StopListening();
            Log.Info("Vergrendeltoets opent Dusk uit");
            return true;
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
                    // Wachten op het antwoord, maar Dusk blijft ondertussen tekenen
                    DateTime until = DateTime.UtcNow.AddMinutes(3);
                    while (!p.HasExited && DateTime.UtcNow < until) { Application.DoEvents(); System.Threading.Thread.Sleep(30); }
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
        static int seen;              // hoeveel speciale toetsen we al in het logboek zetten (maximaal 40 per keer starten)

        // Alleen speciale toetsen komen in het logboek: Windows-toetsen, L samen met Windows,
        // en toetsen zonder letter of cijfer (media, starten, F13 en hoger). Nooit wat je typt.
        public static bool Special(int vk)
        {
            return vk == 0x5B || vk == 0x5C || (vk >= 0x7C && vk <= 0x87) || (vk >= 0xA6 && vk <= 0xB7) || vk == 0x5F || vk >= 0xE0;
        }

        static IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
        {
            if (code >= 0)
            try
            {
                int msg = wParam.ToInt32();
                bool down = msg == W.WM_KEYDOWN || msg == W.WM_SYSKEYDOWN;
                int vk = Marshal.ReadInt32(lParam);
                int flags = Marshal.ReadInt32(lParam, 8);
                if (vk == 0x5B || vk == 0x5C) winDown = down;
                bool win = winDown || (W.GetAsyncKeyState(0x5B) & 0x8000) != 0 || (W.GetAsyncKeyState(0x5C) & 0x8000) != 0;
                if (seen < 40 && (Special(vk) || (vk == 'L' && win)))
                {
                    seen++;
                    W.PostMessage(window, W.WM_APP + 77, new IntPtr(vk | (down ? 0x10000 : 0) | ((flags & 0x10) != 0 ? 0x20000 : 0)), IntPtr.Zero);
                }
                if (down && vk == 'L' && win)
                    W.PostMessage(window, W.WM_HOTKEY, new IntPtr(HotkeyId), IntPtr.Zero);   // snel terug, afhandelen in het venster
            }
            catch { }   // een fout in de haak mag Dusk nooit laten stoppen
            return W.CallNextHookEx(hook, code, wParam, lParam);
        }

        // Komt binnen via het venster (niet in de haak zelf schrijven: dat moet snel blijven)
        public static void LogKey(long w)
        {
            int vk = (int)(w & 0xFFFF);
            Log.Info("Toets gezien: 0x" + vk.ToString("X2") + ((w & 0x10000) != 0 ? " omlaag" : " omhoog") + ((w & 0x20000) != 0 ? " (door een programma gestuurd)" : ""));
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

        static void Mark(bool on)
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
