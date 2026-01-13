using System;
using System.Windows.Forms;

namespace ClipManager
{
    public class MessengerUI : IMessenger
    {
        public void Info(object message)
        {
            string msg = message != null ? message.ToString() : "No message";
            MessageBox.Show(msg, "Information", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void Info(object message, Exception exception)
        {
            string fullMessage = FormatMessageWithException(message, exception);
            MessageBox.Show(fullMessage, "Information", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void Warn(object message)
        {
            string msg = message != null ? message.ToString() : "No message";
            MessageBox.Show(msg, "Warning", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void Warn(object message, Exception exception)
        {
            string fullMessage = FormatMessageWithException(message, exception);
            MessageBox.Show(fullMessage, "Warning", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void Error(object message)
        {
            string msg = message != null ? message.ToString() : "No message";
            MessageBox.Show(msg, "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void Error(object message, Exception exception)
        {
            string fullMessage = FormatMessageWithException(message, exception);
            MessageBox.Show(fullMessage, "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void Fatal(object message)
        {
            string msg = message != null ? message.ToString() : "No message";
            MessageBox.Show(msg, "Fatal Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void Fatal(object message, Exception exception)
        {
            string fullMessage = FormatMessageWithException(message, exception);
            MessageBox.Show(fullMessage, "Fatal Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private string FormatMessageWithException(object message, Exception exception)
        {
            string msg = message != null ? message.ToString() : "No message";
            if (exception != null)
            {
                msg += "\n\nException: " + exception.Message + "\n" + exception.StackTrace;
            }
            return msg;
        }
    }
}
