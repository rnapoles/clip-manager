using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;

namespace ClipManager
{
    public class ContextMenuStripEx : System.Windows.Forms.ContextMenuStrip
    {
    	
	    // Import GetWindowText to retrieve the title string
	    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
	    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
	
	    // Import GetWindowTextLength to allocate the correct buffer size dynamically
	    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
	    private static extern int GetWindowTextLength(IntPtr hWnd);
	    
	    // Import IsWindow to check handle validity
	    [DllImport("user32.dll", EntryPoint = "IsWindow")]
	    private static extern bool IsWindowNative(IntPtr hWnd);
    
	    internal const uint WM_MOUSEACTIVATE = 0x21;
	    internal const uint MA_ACTIVATE = 1;
	    internal const uint MA_ACTIVATEANDEAT = 2;
	    //internal const uint MA_NOACTIVATE = 3;
	    //internal const uint MA_NOACTIVATEANDEAT = 4;

		private const int WM_PAINT = 0x000F;

	    // Windows message for Left Mouse Button Double Click
	    private const int WM_LBUTTONDBLCLK = 0x0203;
	    private const int WM_LBUTTONDOWN = 0x0201;
    
	    // Track if the very last mouse action was an activation click
    	private bool _isActivationClick = false;
    
	    // Define the Win32 Messages needed
	    private const uint WM_GETTEXT = 0x000D;
	    private const uint WM_GETTEXTLENGTH = 0x000E;
	
	    [DllImport("user32.dll", EntryPoint = "SendMessage", CharSet = CharSet.Auto)]
	    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, StringBuilder lParam);
	
	    [DllImport("user32.dll", EntryPoint = "SendMessage", CharSet = CharSet.Auto)]
	    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    	
        public bool ClickThrough { get; set; }

	    // Explicitly calling the parent (base) MenuStrip constructor
	    public ContextMenuStripEx() : base()
	    {
	        // Initializes the default value safely for C# 4
	        this.ClickThrough = true;
	        
            // 1. Instantiate the custom message filter
            WndFilter clickFilter = new WndFilter();

            // 2. Add the filter to the application message pump
            //Application.AddMessageFilter(clickFilter);
            Application.AddMessageFilter(clickFilter);
	    }
	        
        /*protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (ClickThrough && m.Msg == WM_MOUSEACTIVATE && m.Result == (IntPtr)MA_ACTIVATEANDEAT)
            {
                m.Result = (IntPtr)MA_ACTIVATE;
            }
            System.Diagnostics.Debug.WriteLine(m.Msg);
        }*/
        
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			
		}
		
	    protected override void WndProc(ref Message m)
	    {
	    	
	    	
		        if (m.Msg == WM_PAINT)
		        {
		        	
					//String s = String.Format("H:{0}, M:{1}", m.HWnd, m.Msg);
		        }

		        //String s = String.Format("- {0}", GetWindowTextSimple(m.HWnd));
				//System.Diagnostics.Debug.WriteLine(s);
				
			    // Instantly translate the message integer to a readable string name
			    //string messageName = Win32MessageDecoder.GetMessageName(m.Msg);
			    
			    // Output directly to your Visual Studio debug window
			    //System.Diagnostics.Debug.WriteLine(String.Format("WndProc received message: {0}", messageName));

		        
		        /*if (m.Msg == WM_LBUTTONDOWN)
		        {
		        	
					//String s = String.Format("H:{0}, M:{1}", m.HWnd, m.Msg);
					String s = GetWindowClassName(m.HWnd);
					System.Diagnostics.Debug.WriteLine(s);
		        }*/
	    	
	        if (m.Msg == WM_MOUSEACTIVATE)
	        {
	            base.WndProc(ref m);
	            if (ClickThrough && m.Result == (IntPtr)MA_ACTIVATEANDEAT)
	            {
	                // Instruct Windows to activate the form, but log that this was an activation click
	                m.Result = (IntPtr)MA_ACTIVATE;
	                _isActivationClick = true;
	            }
	            return;
	        }
	
	        base.WndProc(ref m);
	    }

		protected override void OnMouseDown(MouseEventArgs mea)
		{
			//String s = String.Format("X:{0}, Y:{1}", mea.X, mea.Y);
			//System.Diagnostics.Debug.WriteLine(s);
			base.OnMouseDown(mea);
		}
		
	    protected override void OnItemClicked(ToolStripItemClickedEventArgs e)
	    {
	        if (_isActivationClick)
	        {
	            // Reset the flag
	            _isActivationClick = false;
	
	            // If it's a dropdown/submenu item, let it open normally
	            if (e.ClickedItem is ToolStripMenuItem && ((ToolStripMenuItem)e.ClickedItem).HasDropDownItems)
	            {
	                base.OnItemClicked(e);
	            }
	            // If it's an actionable item, intercept and do NOT call base.OnItemClicked(e)
	            return; 
	        }
	
	        base.OnItemClicked(e);
	    }
	    
	    public string GetWindowTextSimple(IntPtr hwnd)
	    {
	        // 1. CRITICAL SAFETY GUARD: If the handle is null, invalid, 
	        // or belongs to THIS custom context menu, return immediately.
	        // This is what breaks the StackOverflow loop.
	        if (hwnd == IntPtr.Zero || hwnd == this.Handle || !IsWindowNative(hwnd))
	        {
	            return string.Empty;
	        }
	
	        // 2. Fetch the text length using WM_GETTEXTLENGTH
	        int length = (int)SendMessage(hwnd, WM_GETTEXTLENGTH, IntPtr.Zero, IntPtr.Zero);
	        if (length <= 0)
	        {
	            return string.Empty;
	        }
	
	        // 3. Allocate the buffer (+1 for the null-terminator)
	        StringBuilder titleBuffer = new StringBuilder(length + 1);
	
	        // 4. Send WM_GETTEXT to fetch the title string into the buffer
	        IntPtr result = SendMessage(hwnd, WM_GETTEXT, (IntPtr)titleBuffer.Capacity, titleBuffer);
	
	        return result.ToInt32() > 0 ? titleBuffer.ToString() : string.Empty;
	    }
	    

    }
}