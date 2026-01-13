using System;
using System.Windows.Forms;

namespace ClipManager
{
    public class MessengerSample
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IMessenger messenger = MessengerFactory.CreateMessenger();

            // Test Info
            messenger.Info("This is an information message");

            // Test Info with exception
            try
            {
                throw new InvalidOperationException("Sample exception");
            }
            catch (Exception ex)
            {
                messenger.Info("Info with exception", ex);
            }

            // Test Warn
            messenger.Warn("This is a warning message");

            // Test Error
            messenger.Error("This is an error message");

            // Test Fatal
            messenger.Fatal("This is a fatal error message");
        }
    }
}
