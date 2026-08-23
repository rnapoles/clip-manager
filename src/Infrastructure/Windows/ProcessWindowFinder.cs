using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ClipManager
{
  public static class ProcessWindowFinder
  {
      // Native Win32 API declarations
      [DllImport("user32.dll")]
      private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

      [DllImport("user32.dll")]
      private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

      [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
      private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

      [DllImport("user32.dll")]
      private static extern bool IsWindowVisible(IntPtr hWnd);

    // Define the special handle for message-only windows
    private static readonly IntPtr HWND_MESSAGE = new IntPtr(-3);

    // Import FindWindowEx from User32.dll
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindowEx(
        IntPtr hwndParent, 
        IntPtr hwndChildAfter, 
        string lpszClass, 
        string lpszWindow
    );
      
      // Delegate signature for the EnumWindows callback loop
      private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

      /// <summary>
      /// Gets a collection of native window handles and titles owned by the current process.
      /// </summary>
      public static List<WindowInfo> GetCurrentProcessWindows()
      {
          var windows = new List<WindowInfo>();
          uint currentPid = (uint)Process.GetCurrentProcess().Id;

          // Enumerate through all top-level windows currently on the desktop
          EnumWindows((hWnd, lParam) =>
          {
              uint windowPid = 0;
              // Resolve which Process ID owns this specific window handle
              GetWindowThreadProcessId(hWnd, out windowPid);
			  
              //Debug.WriteLine(String.Format("h {0}",hWnd));
			  
              // Filter down: only process windows belonging strictly to our PID
              if (windowPid == currentPid && IsWindowVisible(hWnd))
              {
                  var titleBuilder = new StringBuilder(256);
                  GetWindowText(hWnd, titleBuilder, titleBuilder.Capacity);
                  string title = titleBuilder.ToString();

                  // Skip invisible background helper handles (like hidden message pumps)
                  if (!string.IsNullOrEmpty(title))
                  {
                      windows.Add(new WindowInfo { Handle = hWnd, Title = title });
                  }
              }
              return true; // Return true to continue the desktop loop enumerator
          }, IntPtr.Zero);

          return windows;
      }


	    /// <summary>
	    /// Retrieves the native handle to the current process's WindowsFormsParkingWindow.
	    /// </summary>
	    public static IntPtr GetParkingWindowHandle()
	    {
	        // Search specifically among message-only windows for the target class name
	        return FindWindowEx(HWND_MESSAGE, IntPtr.Zero, "WindowsFormsParkingWindow", null);
	    }
    
      public class WindowInfo
      {
          public IntPtr Handle { get; set; }
          public string Title { get; set; }
      }
  }
}