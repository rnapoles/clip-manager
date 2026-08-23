/*
 * Created by SharpDevelop.
 * User: rnapoles
 * Date: 8/22/2026
 * Time: 12:47 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace ClipManager
{
	/// <summary>
	/// Description of WinHelper.
	/// </summary>
	public class WinHelper
	{

		// 1. Define Win32 Constants
		public const int SW_RESTORE = 9;
		public const int GWL_EXSTYLE = -20;
		public const int WS_EX_TOOLWINDOW = 0x00000080;
		public const int WS_EX_APPWINDOW = 0x00040000;
		public const int WS_EX_NOACTIVATE = 0x08000000;
	
		public const uint WM_SETTEXT = 0x000C;
		public const uint WM_PASTE = 0x0302;
      
		public const int SW_HIDE = 0;
		public const int SW_SHOW = 5;

		public const uint WM_LBUTTONDOWN = 0x0201;
		public const uint WM_LBUTTONUP = 0x0202;
		public const uint MK_LBUTTON = 0x0001;
    
		private const uint WM_SETFOCUS = 0x0007;
		
		// 2. Import Win32 API Functions

		// Win32 API imports for forcing focus
		[DllImport("user32.dll")]
		public static extern bool SetForegroundWindow(IntPtr hWnd);
        
		[DllImport("user32.dll")]
		public static extern IntPtr GetForegroundWindow();
        
		[DllImport("user32.dll")]
		public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);
        
		[DllImport("user32.dll")]
		public static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);
        
		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgti);

		[DllImport("kernel32.dll")]
		public static extern uint GetCurrentThreadId();

		[DllImport("user32.dll")]
		public static extern IntPtr SetActiveWindow(IntPtr hWnd);

		[DllImport("User32.DLL")]
		public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll", SetLastError = true)]
		public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

		[DllImport("user32.dll")]
		public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		// 32-bit systems only export GetWindowLongW
		[DllImport("user32.dll", EntryPoint = "GetWindowLongW", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetWindowLong32(IntPtr hWnd, int nIndex);
	    
		// 64-bit systems export GetWindowLongPtrW
		[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
		
		[DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)]
		public static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

		// Import the GetClassName function from user32.dll
		[DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
	    
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

		[DllImport("user32.dll", SetLastError = true)]
		public static extern IntPtr SetFocus(IntPtr hWnd);
	    
		// 1. Structural requirements for GetGUIThreadInfo
		[StructLayout(LayoutKind.Sequential)]
		public struct RECT
		{
			public int Left;
			public int Top;
			public int Right;
			public int Bottom;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct GUITHREADINFO
		{
			public int cbSize;
			public uint flags;
			public IntPtr hwndActive;
			public IntPtr hwndFocus;
			public IntPtr hwndCapture;
			public IntPtr hwndMenuOwner;
			public IntPtr hwndMoveSize;
			public IntPtr hwndCaret;
			public RECT rcCaret;
		}
		
		// 2. API Import Declarations

		[DllImport("user32.dll")]
		private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
		
		//[DllImport("user32.dll", SetLastError = true)]
		//private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
		
		//[DllImport("user32.dll", SetLastError = true)]
		//private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
		
		//[DllImport("user32.dll")]
		//private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
		
		// Constant parameters for window manipulation
		//private const int GWL_EXSTYLE = -20;
		//private const long WS_EX_APPWINDOW = 0x00040000L;
		//private const long WS_EX_TOOLWINDOW = 0x00000080L;
		//private const int SW_HIDE = 0;
		//private const int SW_SHOW = 5;
		
		// Unified wrapper that works seamlessly on both 32-bit and 64-bit Windows
		public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
		{
			if (IntPtr.Size == 8) { // 64-bit pointer
				return GetWindowLongPtr64(hWnd, nIndex);
			} else { // 32-bit pointer
				return GetWindowLong32(hWnd, nIndex);
			}
		}
		
		// 64-bit systems export SetWindowLongPtrW
		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
		
		// 32-bit systems only export SetWindowLongW
		[DllImport("user32.dll", EntryPoint = "SetWindowLongW", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr SetWindowLong32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
		
		// Unified wrapper that prevents EntryPointNotFoundException
		public static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
		{
			if (IntPtr.Size == 8) { // 64-bit OS
				return SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
			} else { // 32-bit OS
				return SetWindowLong32(hWnd, nIndex, dwNewLong);
			}
		}
		
		public static void HideFromTaskBar()
		{
			// Step A: Get the foreground window handle
			IntPtr foregroundHwnd = GetForegroundWindow();
			if (foregroundHwnd == IntPtr.Zero)
				return;// Step B: Get the thread ID associated with that window
			uint processId;
			uint threadId = GetWindowThreadProcessId(foregroundHwnd, out processId);
			if (threadId == 0)
				return;

			// Step C: Utilize GetGUIThreadInfo to find the precise active GUI window handle
			GUITHREADINFO guiInfo = new GUITHREADINFO();
			guiInfo.cbSize = Marshal.SizeOf(guiInfo);

			IntPtr targetHwnd = foregroundHwnd; // Fallback default
			if (GetGUIThreadInfo(threadId, ref guiInfo)) {
				if (guiInfo.hwndActive != IntPtr.Zero) {
					targetHwnd = guiInfo.hwndActive;
				}
			}

			// Step D: Modify window style attributes to completely hide it from the taskbar
			long style = GetWindowLongPtr(targetHwnd, GWL_EXSTYLE).ToInt64();

			// Remove AppWindow flag, add ToolWindow flag
			style &= ~WS_EX_APPWINDOW;
			style |= WS_EX_TOOLWINDOW;

			// Step E: Apply style changes. Windows requires hiding and showing the window to refresh the taskbar state.
			ShowWindow(targetHwnd, SW_HIDE);
			SetWindowLongPtr(targetHwnd, GWL_EXSTYLE, new IntPtr(style));
			ShowWindow(targetHwnd, SW_SHOW);
		}
		
		/// <summary>
		/// Forces focus to a control using Win32 API
		/// </summary>
		/// <param name="control">The control to focus</param>
		public static void ForceControlFocus(Control control)
		{
			try {
				// Get the handle of the control's top-level parent (the menu)
				IntPtr menuHandle = control.TopLevelControl != null ? 
                    control.TopLevelControl.Handle : control.Handle;
                
				// Get current foreground window
				IntPtr foregroundWindow = GetForegroundWindow();
                
				if (foregroundWindow != menuHandle) {
					// Get thread IDs
					uint foregroundThreadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
					uint currentThreadId = GetCurrentThreadId();
                    
					// Attach input threads
					if (foregroundThreadId != currentThreadId) {
						AttachThreadInput(currentThreadId, foregroundThreadId, true);
						SetForegroundWindow(menuHandle);
						AttachThreadInput(currentThreadId, foregroundThreadId, false);
					} else {
						SetForegroundWindow(menuHandle);
					}
				}
                
				if (control is Form) {
					ShowWindow(control.Handle, SW_RESTORE);
				}
                
				// Now focus the control
				control.Focus();
			} catch {
				// If Win32 calls fail, just try regular focus
				control.Focus();
			}
		}

		public static bool InsertText(IntPtr targetHwnd, string textToInsert)
		{
			if (targetHwnd == IntPtr.Zero)
				return false;
	
			// Bring target window to foreground / set focus

			// 1. Bring the parent app to the foreground
			SetForegroundWindow(targetHwnd);
	
			// 2. Explicitly force keyboard focus onto the specific text element
			SetFocus(targetHwnd);
			//SendMessage(targetHwnd, WM_SETFOCUS, IntPtr.Zero, IntPtr.Zero);
	
			// Send text directly to the control handle
			//IntPtr result = SendMessage(targetHwnd, WM_SETTEXT, IntPtr.Zero, textToInsert);
	        
			// Send WM_PASTE message to the target window
			IntPtr result = WinHelper.SendMessage(targetHwnd, WinHelper.WM_PASTE, IntPtr.Zero, IntPtr.Zero);
			
			// Force focus
			//WinHelper.SetForegroundWindow(targetHwnd);
			//WinHelper.ShowWindow(targetHwnd, WinHelper.SW_RESTORE);
	
			//SimulateClick(targetHwnd);
				
			return result != IntPtr.Zero;
		}
	    
	    
		public static bool InsertTextAndForceFocus(IntPtr targetControlHwnd, string textToInsert)
		{
			if (targetControlHwnd == IntPtr.Zero)
				return false;

			// 1. Get thread IDs for both your app and the target window
			uint currentThreadId = GetCurrentThreadId();
			uint skip = 0;
			uint targetThreadId = GetWindowThreadProcessId(targetControlHwnd, out skip);

			bool threadsAttached = false;

			try {
				// 2. Attach queues if the control belongs to an external application process
				if (currentThreadId != targetThreadId) {
					threadsAttached = AttachThreadInput(currentThreadId, targetThreadId, true);
				}

				// 3. Bring the parent application window to the foreground
				SetForegroundWindow(targetControlHwnd);

				// 4. Force keyboard focus directly to the text input control
				SetFocus(targetControlHwnd);

				SendMessage(targetControlHwnd, WM_SETFOCUS, targetControlHwnd, IntPtr.Zero);

				// 5. Send text to the control
				//IntPtr result = SendMessage(targetControlHwnd, WM_SETTEXT, IntPtr.Zero, textToInsert);
				IntPtr result = WinHelper.SendMessage(targetControlHwnd, WinHelper.WM_PASTE, IntPtr.Zero, IntPtr.Zero);
								
				//ForceThreadFocus(targetControlHwnd);
				
				return result != IntPtr.Zero;
			} finally {
				// 6. Always detach the threads in a finally block to prevent app freezes
				if (threadsAttached) {
					AttachThreadInput(currentThreadId, targetThreadId, false);
				}
			}
		}
		
	    public static bool InsertTextAndMsgFocus(IntPtr targetControlHwnd, string textToInsert)
	    {
	        if (targetControlHwnd == IntPtr.Zero) return false;
	
	        // 1. Get the window that currently has focus to pass as the losing-focus handle
	        IntPtr hWndLosingFocus = GetForegroundWindow();
	
	        // 2. Bring target window container to foreground
	        SetForegroundWindow(targetControlHwnd);
	
	        // 3. Directly force focus on the target control using WM_SETFOCUS
	        // wParam should contain the handle of the window losing focus
	        SendMessage(targetControlHwnd, WM_SETFOCUS, hWndLosingFocus, IntPtr.Zero);
	
	        // 4. Send the text payload
	        IntPtr result = SendMessage(targetControlHwnd, WM_SETTEXT, IntPtr.Zero, textToInsert);
	
	        return result != IntPtr.Zero;
	    }

	    public static void ForceThreadFocus(IntPtr targetHwnd)
	    {
	        IntPtr currentForegroundWindow = GetForegroundWindow();
	        uint skip = 0;
	        uint currentForegroundThread = GetWindowThreadProcessId(currentForegroundWindow, out skip);
	        uint myThreadId = GetCurrentThreadId();
	        uint targetThreadId = GetWindowThreadProcessId(targetHwnd, out skip);
	
	        // Attach your code loop to BOTH the active window and target window threads
	        AttachThreadInput(myThreadId, currentForegroundThread, true);
	        AttachThreadInput(myThreadId, targetThreadId, true);
	
	        // Execute focus command
	        SetFocus(targetHwnd);
	
	        // Instantly clean up connections
	        AttachThreadInput(myThreadId, currentForegroundThread, false);
	        AttachThreadInput(myThreadId, targetThreadId, false);
	    }
	
		/// <summary>
		/// Simulates a left mouse click at specific coordinates relative to the target window.
		/// </summary>
		/// <param name="targetHwnd">The handle of the window or control to click.</param>
		/// <param name="x">X coordinate relative to the top-left of the control (0 for center/default).</param>
		/// <param name="y">Y coordinate relative to the top-left of the control (0 for center/default).</param>
		public static void SimulateClick(IntPtr targetHwnd, int x = 5, int y = 5)
		{
			if (targetHwnd == IntPtr.Zero)
				return;
		
			// Pack X and Y coordinates into a single 32-bit pointer (LOWORD = X, HIWORD = Y)
			IntPtr lParam = (IntPtr)((y << 16) | (x & 0xFFFF));
		
			// 1. Send Mouse Down message
			SendMessage(targetHwnd, WM_LBUTTONDOWN, (IntPtr)MK_LBUTTON, lParam);
			
			// 2. Send Mouse Up message to complete the click action
			SendMessage(targetHwnd, WM_LBUTTONUP, IntPtr.Zero, lParam);
		}
	}
}
