using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Runtime.InteropServices;
using System.Linq;

namespace ClipManager
{
    // 1. Create a class that implements IMessageFilter
    public class WndFilter : IMessageFilter
    {
        // Windows Message code for Left Button Down
        private const int WM_LBUTTONDOWN = 0x0201;
        
	    // Import the GetClassName function from user32.dll
	    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
	    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        
        public bool PreFilterMessage(ref Message m)
        {
            // 2. Intercept the specific message
            if (m.Msg == WM_LBUTTONDOWN)
            {
            	
            	Debug.WriteLine(String.Format("Global Click Detected! Target Handle: {0}", m.HWnd));
				//String s = GetWindowClassName(m.HWnd);
	            Control clickedControl = Control.FromHandle(m.HWnd);
	            
	            /*if (clickedControl != null) {
	                Debug.WriteLine("Clicked: {0} ({1})",clickedControl.Name, clickedControl.GetType().Name);
	                if(clickedControl is ToolStripDropDownMenu){
	                	ToolStripDropDownMenu dropDownMenu = (ToolStripDropDownMenu) clickedControl;
	                	foreach(ToolStripItem item in dropDownMenu.Items){
	                		if(item is CustomToolStripMenuItem){
	                			CustomToolStripMenuItem entry = (CustomToolStripMenuItem) item;
	                			Debug.WriteLine(String.Format("{0} {1}", entry.Text , entry.IsClicked));
	                		}
	                		
	                	}

	                }
	            }*/
					
	            if(!(clickedControl is ToolStripDropDownMenu)) {
	            	return false;
	            }
	            
	            
	            
                int x = (int)(m.LParam.ToInt32() & 0xFFFF);
                int y = (int)((m.LParam.ToInt32() >> 16) & 0xFFFF);
                Point clickPoint = new Point(x, y);

				ToolStripDropDownMenu dropDownMenu = (ToolStripDropDownMenu) clickedControl;
				
                // 4. Match coordinates against individual menu items
                ToolStripItem clickedItem = dropDownMenu.Items
                    .Cast<ToolStripItem>()
                    .FirstOrDefault(item => item.Bounds.Contains(clickPoint));

                // 5. Target specific ToolStripMenuItems (ignoring separators, etc.)
                if (clickedItem is CustomToolStripMenuItem) {
                	CustomToolStripMenuItem entry = (CustomToolStripMenuItem) clickedItem;
                    //Console.WriteLine($"Intercepted Menu Item Click: {menuItem.Text}");
                    if(!entry.IsClicked){
                    	entry.PerformClick();
						Debug.WriteLine(String.Format("{0} {1}", entry.Text , entry.IsClicked));
                    	entry.IsClicked = false;
                    }
                    // Note: Return true if you want to swallow/block the click action entirely.
                }
	            
                // Return true to swallow/block the message
                // Return false to let the message pass through to the control
                return false; 
            }

            // Let all other messages pass through
            return false;
        }
        
	    public static string GetWindowClassName(IntPtr hwnd)
	    {
	        // 256 is the maximum length for a window class name
	        StringBuilder classNameBuffer = new StringBuilder(256);
	
	        // Call the native Win32 API
	        int result = GetClassName(hwnd, classNameBuffer, classNameBuffer.Capacity);
	
	        // Return the string on success, or null on failure
	        return result > 0 ? classNameBuffer.ToString() : null;
	    }
    }
}