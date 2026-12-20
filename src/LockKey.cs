using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Dusk
{
    // "Vergrendeltoets opent Dusk": Dusk neemt Windows + L over.
    //
    // Windows laat geen programma Windows + L tegenhouden. Daarom zetten we de Windows-instelling
    // DisableLockWorkstation aan (alleen voor deze gebruiker); dan doet Windows + L zelf niets meer
    // en vangt Dusk de toets op. Vergrendelen via Dusk zet de instelling even uit, vergrendelt en
    // zet hem weer aan. Bij uitzetten, stoppen of verwijderen zet Dusk alles terug.
    //
    // Met een merkteken (HKCU\Software\Dusk, LockKeyOwned) onthouden we dat Dusk de instelling
    // heeft gezet. Zo kan Dusk na een vastloper bij de volgende start opruimen, en kan de installer
    // het bij verwijderen terugzetten. Had je de instelling zelf al aan, dan blijft die van jou.
    public static class LockKey
    {
        const string PolicyKey = @"Software\Microsoft\Windows\CurrentVersion\Policies\System";
        const string PolicyValue = "DisableLockWorkstation";
        const string MarkKey = @"Software\Dusk";
        const string MarkValue = "LockKeyOwned";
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
            if (Settings.Current.LockKey) Enable();
            else if (Owned()) Release();
        }

        // Zet aan. Geeft false als het op deze pc niet lukt (LastError zegt waarom).
        public static bool Enable()
        {
            LastError = null;
            if (Active) return true;
            if (Program.SelfTest) { Active = true; return true; }
            try
            {
                if (!Owned())
                {
                    object had = Read();
                    bool alreadyOn = had is int && (int)had == 1;
                    // Stond het al aan door jou of je beheerder: niet als van ons markeren
                    if (!alreadyOn) { Write(1); Mark(true); }
                }
                else Write(1);
                if (!(Read() is int) || (int)Read() != 1) { LastError = "set.lockkey.fail"; Release(); return false; }
            }
            catch (Exception e)
            {
                Log.Error("Vergrendeltoets aanzetten", e);
                LastError = "set.lockkey.fail";
                return false;
            }
            // Liefst een gewone sneltoets (werkt ook boven programma's die als beheerder draaien);
            // lukt dat niet, dan luisteren we met een toetsenbord-haak
            viaHotkey = W.RegisterHotKey(window, HotkeyId, W.MOD_WIN | W.MOD_NOREPEAT, (int)'L');
            if (!viaHotkey) InstallHook();
            Active = true;
            Log.Info("Vergrendeltoets opent Dusk aan (" + (viaHotkey ? "sneltoets" : "haak") + ")");
            return true;
        }

        // Zet uit en geeft Windows + L terug aan Windows
        public static void Disable()
        {
            if (!Active && !Owned()) return;
            if (viaHotkey) W.UnregisterHotKey(window, HotkeyId);
            viaHotkey = false;
            RemoveHook();
            Active = false;
            if (!Program.SelfTest) Release();
            Log.Info("Vergrendeltoets opent Dusk uit");
        }

        static void Release()
        {
            try
            {
                if (Owned())
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PolicyKey, true))
                        if (k != null) k.DeleteValue(PolicyValue, false);
                    Mark(false);
                }
            }
            catch (Exception e) { Log.Error("Vergrendeltoets terugzetten", e); }
        }

        // Vergrendelen terwijl Dusk Windows + L heeft: instelling even uit, vergrendelen, weer aan
        public static bool Lock()
        {
            if (!Active || Program.SelfTest) return W.LockWorkStation();
            try { Write(0); } catch (Exception e) { Log.Error("Vergrendelen voorbereiden", e); }
            bool ok = W.LockWorkStation();
            // Weer aanzetten zodra de pc op slot is (of uiterlijk na 4 seconden)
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

        // Windows meldt dat de pc op slot ging
        public static void Restore()
        {
            if (restoreTimer != null) restoreTimer.Stop();
            if (!Active) return;
            try { Write(1); } catch (Exception e) { Log.Error("Vergrendeltoets herstellen", e); }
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

        static IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
        {
            if (code >= 0 && (wParam.ToInt32() == W.WM_KEYDOWN || wParam.ToInt32() == W.WM_SYSKEYDOWN))
            {
                int vk = Marshal.ReadInt32(lParam);
                if (vk == 'L' && ((W.GetAsyncKeyState(0x5B) & 0x8000) != 0 || (W.GetAsyncKeyState(0x5C) & 0x8000) != 0))
                    W.PostMessage(window, W.WM_HOTKEY, new IntPtr(HotkeyId), IntPtr.Zero);   // snel terug, afhandelen in het venster
            }
            return W.CallNextHookEx(hook, code, wParam, lParam);
        }

        public static void Pressed()
        {
            Usage.Count("vergrendeltoets");
            if (pressed != null) pressed();
        }

        // ---------------------------------------------------------------- register
        static object Read()
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PolicyKey))
                return k != null ? k.GetValue(PolicyValue) : null;
        }

        static void Write(int v)
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(PolicyKey))
                k.SetValue(PolicyValue, v, RegistryValueKind.DWord);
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
                if (on) k.SetValue(MarkValue, 1, RegistryValueKind.DWord);
                else k.DeleteValue(MarkValue, false);
            }
        }
    }
}
