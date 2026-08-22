using System;
using System.Collections.Generic;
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
        
        public bool PreFilterMessage(ref Message m)
        {
        	
            // 2. Intercept the specific message
            if (m.Msg == WinHelper.WM_LBUTTONDOWN)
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
						Debug.WriteLine(String.Format("{0} {1} {2}", entry.Name ,entry.Text , entry.IsClicked));
                    	entry.PerformClick();
                    	entry.IsClicked = false;
                    }
                    // Note: Return true if you want to swallow/block the click action entirely.
                }
	            
                // Return true to swallow/block the message
                // Return false to let the message pass through to the control
                //return false; 
            }

            this.FindWindows();
            
            // Let all other messages pass through
            return false;
        }
        
	    public static string GetWindowClassName(IntPtr hwnd)
	    {
	        // 256 is the maximum length for a window class name
	        StringBuilder classNameBuffer = new StringBuilder(256);
	
	        // Call the native Win32 API
	        int result =  WinHelper.GetClassName(hwnd, classNameBuffer, classNameBuffer.Capacity);
	
	        // Return the string on success, or null on failure
	        return result > 0 ? classNameBuffer.ToString() : null;
	    }
	    
		private void FindWindows()
		{
		    List<ProcessWindowFinder.WindowInfo> appWindows = ProcessWindowFinder.GetCurrentProcessWindows();
		
		    if (appWindows.Count == 0)
		    {
		        //MessageBox.Show("No active user interface windows are running.", "Process Check");
		        //Debug.WriteLine("No active user interface windows are running.");
		        return;
		    }
		
		    var sb = new System.Text.StringBuilder("Active Application Windows:\n");
		    foreach (var win in appWindows)
		    {
		    	sb.AppendLine(String.Format("- {0} (HWND: {1})", win.Title, win.Handle));
		    }

		    //MessageBox.Show(sb.ToString(), "Process Tracker");
		    Debug.WriteLine(String.Format("{0}",sb.ToString()));
		}
    }
}