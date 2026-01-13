using System;
using System.Threading;
using System.Windows.Forms;

namespace ClipManager
{
    /// <summary>
    /// Main program entry point for ClipManager application
    /// </summary>
    public class ClipManager
    {
        /// <summary>
        /// Application entry point
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Create a named mutex to ensure single instance
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "ClipManager_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    // Another instance is already running
                    MessageBox.Show(
                        "ClipManager is already running. Check the system tray.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                // Keep the mutex alive until the application exits
                GC.KeepAlive(mutex);

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                // Use ApplicationContext instead of passing form to Application.Run
                // This prevents the form from being treated as the main application window
                MainForm mainForm = new MainForm();
                Application.Run(new TrayApplicationContext(mainForm));
            }
        }
    }
    
    /// <summary>
    /// Application context for tray-only application
    /// </summary>
    public class TrayApplicationContext : ApplicationContext
    {
        private MainForm mainForm;
        
        public TrayApplicationContext(MainForm form)
        {
            this.mainForm = form;
            
            // Subscribe to form closing to exit application
            this.mainForm.FormClosed += (s, e) => this.ExitThread();
        }
    }
}
