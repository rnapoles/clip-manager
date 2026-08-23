using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages global hotkey registration and handling using Win32 API
    /// </summary>
    public class HotkeyManager : NativeWindow, IDisposable
    {
        // Win32 API constants
        private const int WM_HOTKEY = 0x0312;

        // Win32 API imports
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern IntPtr GetFocus();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public System.Drawing.Rectangle rcCaret;
        }

        // Hotkey tracking
        private Dictionary<int, Action> hotkeyCallbacks;
        private Dictionary<int, string> hotkeys;

        private int nextHotkeyId;
        private bool disposed;

        /// <summary>
        /// Gets the window handle that was active when the last hotkey was pressed
        /// </summary>
        public IntPtr TargetWindowHandle { get; private set; }

        /// <summary>
        /// Resets the target window handle after it has been used
        /// </summary>
        public void ResetTargetWindowHandle()
        {
            TargetWindowHandle = IntPtr.Zero;
        }

        public HotkeyManager()
        {
            hotkeyCallbacks = new Dictionary<int, Action>();
            hotkeys = new Dictionary<int, string>();

            nextHotkeyId = 1;
            disposed = false;

            // Create a message-only window to receive hotkey messages
            CreateHandle(new CreateParams());
        }

        /// <summary>
        /// Registers a global hotkey with the specified key, modifiers, and callback
        /// </summary>
        /// <param name="key">The key to register</param>
        /// <param name="modifiers">The modifier keys (Ctrl, Shift, Alt, Win)</param>
        /// <param name="callback">The action to invoke when the hotkey is pressed</param>
        /// <returns>True if registration succeeded, false otherwise</returns>
        public bool RegisterHotkey(Keys key, KeyModifiers modifiers, Action callback)
        {
            if (callback == null)
            {
                throw new ArgumentNullException("callback");
            }

            int hotkeyId = nextHotkeyId++;
            
            // Convert modifiers to Win32 format
            uint win32Modifiers = (uint)modifiers;
            uint virtualKey = (uint)key;

            // Attempt to register the hotkey
            bool success = RegisterHotKey(Handle, hotkeyId, win32Modifiers, virtualKey);

            if (success)
            {
                hotkeyCallbacks[hotkeyId] = callback;
                hotkeys[hotkeyId] = HotkeyConfig.FormatHotkeyDisplay(key, modifiers);
            }
            else
            {
                // Log the failure (in a real app, use proper logging)
                //int error = Marshal.GetLastWin32Error();
                //System.Diagnostics.Debug.WriteLine(string.Format("Failed to register hotkey {0} with modifiers {1}. Error code: {2}", key, modifiers, error));
            }

            return success;
        }

        /// <summary>
        /// Registers a hotkey using a HotkeyConfig object
        /// </summary>
        public bool RegisterHotkey(HotkeyConfig config, Action callback)
        {
            if (config == null)
            {
                throw new ArgumentNullException("config");
            }

            return RegisterHotkey(config.Key, config.Modifiers, callback);
        }

        /// <summary>
        /// Unregisters all registered hotkeys
        /// </summary>
        public void UnregisterAll()
        {
            if (Handle == IntPtr.Zero)
            {
                return;
            }

            foreach (int hotkeyId in hotkeyCallbacks.Keys)
            {
                UnregisterHotKey(Handle, hotkeyId);
            }

            hotkeyCallbacks.Clear();
        }

        /// <summary>
        /// Gets the focused control handle from the foreground window
        /// </summary>
        private IntPtr GetFocusedControlHandle()
        {
            IntPtr foregroundWindow = GetForegroundWindow();
            if (foregroundWindow == IntPtr.Zero)
            {
                return IntPtr.Zero;
            }

            // Get the thread ID of the foreground window
            uint foregroundThreadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
            uint currentThreadId = GetCurrentThreadId();

            // Try to get the focused control using GUI thread info
            GUITHREADINFO guiInfo = new GUITHREADINFO();
            guiInfo.cbSize = Marshal.SizeOf(guiInfo);
            
            if (GetGUIThreadInfo(foregroundThreadId, ref guiInfo) != IntPtr.Zero)
            {
                // Return the focused window if available, otherwise return the active window
                if (guiInfo.hwndFocus != IntPtr.Zero)
                {
                    return guiInfo.hwndFocus;
                }
                else if (guiInfo.hwndActive != IntPtr.Zero)
                {
                    return guiInfo.hwndActive;
                }
            }

            // Fallback to foreground window
            return foregroundWindow;
        }

        /// <summary>
        /// Processes Windows messages, specifically WM_HOTKEY
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int hotkeyId = m.WParam.ToInt32();
                
                if (hotkeyCallbacks.ContainsKey(hotkeyId))
                {
                    // Capture the focused control handle before invoking callback
                    TargetWindowHandle = GetFocusedControlHandle();
                    
                    // Invoke the callback on the UI thread
                    Action callback = hotkeyCallbacks[hotkeyId];
                    if (callback != null)
                    {
                        callback.Invoke();
                    }

                    //System.Diagnostics.Debug.WriteLine(hotkeys[hotkeyId]);
                }
            }

            base.WndProc(ref m);
        }

        /// <summary>
        /// Disposes the HotkeyManager and unregisters all hotkeys
        /// </summary>
        public void Dispose()
        {
            if (!disposed)
            {
                UnregisterAll();
                
                if (Handle != IntPtr.Zero)
                {
                    DestroyHandle();
                }

                disposed = true;
            }
        }
    }
}
