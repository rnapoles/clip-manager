using System;
using System.Threading;
using System.Windows.Forms;

namespace ClipManager
{
    
    /// <summary>
    /// Application context for tray-only application
    /// </summary>
    public class OldTrayApplicationContext : ApplicationContext
    {
        private MainForm mainForm;
        
        public OldTrayApplicationContext(MainForm form)
        {
            this.mainForm = form;
            
            // Subscribe to form closing to exit application
            this.mainForm.FormClosed += (s, e) => this.ExitThread();
        }
    }
}
