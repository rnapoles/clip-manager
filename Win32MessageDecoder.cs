using System;
using System.Collections.Generic;

namespace ClipManager
{
  public static class Win32MessageDecoder
  {
      // A dictionary mapping the hex/decimal message ID to its string name
      private static readonly Dictionary<int, string> MessageMap = new Dictionary<int, string>
      {
          // Common Window / Lifecycle Messages
          { 0x0001, "WM_CREATE" },
          { 0x0002, "WM_DESTROY" },
          { 0x0003, "WM_MOVE" },
          { 0x0005, "WM_SIZE" },
          { 0x0006, "WM_ACTIVATE" },
          { 0x0007, "WM_SETFOCUS" },
          { 0x0008, "WM_KILLFOCUS" },
          { 0x000A, "WM_ENABLE" },
          { 0x000B, "WM_SETREDRAW" },
          { 0x000C, "WM_SETTEXT" },
          { 0x000D, "WM_GETTEXT" },
          { 0x000E, "WM_GETTEXTLENGTH" },
          { 0x000F, "WM_PAINT" },
          { 0x0010, "WM_CLOSE" },
          { 0x0012, "WM_QUIT" },
          { 0x0014, "WM_ERASEBKGND" },
          { 0x0018, "WM_SHOWWINDOW" },
          { 0x0020, "WM_SETCURSOR" },
          { 0x0021, "WM_MOUSEACTIVATE" }, // <-- Your requested example
          { 0x0022, "WM_CHILDACTIVATE" },
          { 0x0024, "WM_GETMINMAXINFO" },

          // Non-Client Messages (Menus, Borders, Scrollbars)
          { 0x0081, "WM_NCCREATE" },
          { 0x0082, "WM_NCDESTROY" },
          { 0x0083, "WM_NCCALCSIZE" },
          { 0x0084, "WM_NCHITTEST" },
          { 0x0085, "WM_NCPAINT" },
          { 0x0086, "WM_NCACTIVATE" },
          { 0x00A0, "WM_NCMOUSEMOVE" },
          { 0x00A1, "WM_NCLBUTTONDOWN" },
          { 0x00A2, "WM_NCLBUTTONUP" },

          // Keyboard Messages
          { 0x0100, "WM_KEYDOWN" },
          { 0x0101, "WM_KEYUP" },
          { 0x0102, "WM_CHAR" },
          { 0x0104, "WM_SYSKEYDOWN" },
          { 0x0105, "WM_SYSKEYUP" },

          // Menu & Context Menu Messages
          { 0x0116, "WM_INITMENU" },
          { 0x0117, "WM_INITMENUPOPUP" },
          { 0x011F, "WM_MENUSELECT" },
          { 0x0120, "WM_MENUCHAR" },
          { 0x0121, "WM_ENTERIDLE" },
          { 0x0122, "WM_MENURBUTTONUP" },
          { 0x0123, "WM_MENUDRAG" },
          { 0x0124, "WM_MENUGETOBJECT" },
          { 0x0125, "WM_UNINITMENUPOPUP" },
          { 0x0126, "WM_MENUCOMMAND" },

          // Mouse Messages
          { 0x0200, "WM_MOUSEMOVE" },
          { 0x0201, "WM_LBUTTONDOWN" },
          { 0x0202, "WM_LBUTTONUP" },
          { 0x0203, "WM_LBUTTONDBLCLK" },
          { 0x0204, "WM_RBUTTONDOWN" },
          { 0x0205, "WM_RBUTTONUP" },
          { 0x0206, "WM_RBUTTONDBLCLK" },
          { 0x0207, "WM_MBUTTONDOWN" },
          { 0x0208, "WM_MBUTTONUP" },
          { 0x020A, "WM_MOUSEWHEEL" },

          // Clipboard & Capture Messages
          { 0x0301, "WM_COPY" },
          { 0x0302, "WM_CUT" },
          { 0x0303, "WM_PASTE" },
          { 0x0304, "WM_CLEAR" },
          { 0x0308, "WM_DRAWCLIPBOARD" },
          { 0x030D, "WM_CHANGECBCHAIN" },
          
			// Layout positioning states
			{ 0x0046, "WM_WINDOWPOSCHANGING" },
			{ 0x0047, "WM_WINDOWPOSCHANGED" },
			
			// Application-level activation
			{ 0x001C, "WM_ACTIVATEAPP" },
			
			// Mouse peripheral boundaries
			{ 0x02A3, "WM_MOUSELEAVE" },
          
			// System Display and Icon Queries
			{ 0x007C, "WM_DISPLAYCHANGE" },
			{ 0x007D, "WM_SHOWOWNERPOPUP" },
			{ 0x007F, "WM_GETICON" },
			
          // Activation / Menu State loop triggers
          { 0x0211, "WM_ENTERMENULOOP" },
          { 0x0212, "WM_EXITMENULOOP" },
          { 0x0215, "WM_CAPTURECHANGED" }
          
          
      };

      /// <summary>
      /// Converts a Windows message ID (int) into its named string representation.
      /// </summary>
      public static string GetMessageName(int msg)
      {
      	  string name = "";
          if (MessageMap.TryGetValue(msg, out name))
          {
              return name;
          }

          // Fallback for undocumented or specialized custom messages
          return String.Format("WM_UNKNOWN (0x{0})", msg.ToString("X"));
      }

      /// <summary>
      /// Overload for handling IntPtr directly from a WndProc Message struct.
      /// </summary>
      public static string GetMessageName(IntPtr msgPtr)
      {
          return GetMessageName(msgPtr.ToInt32());
      }
  }
}
