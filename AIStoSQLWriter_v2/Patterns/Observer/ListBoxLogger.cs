using System.Windows.Forms;

namespace AIStoSQLWriter_v2.Patterns.Observer
{
    /// <summary>
    /// ListBox-based logger implementation
    /// </summary>
    public class ListBoxLogger : ILogger
    {
        private readonly ListBox _listBox;
        private readonly Control? _control;

        public ListBoxLogger(ListBox listBox)
        {
            _listBox = listBox ?? throw new ArgumentNullException(nameof(listBox));
            _control = listBox;
        }

        public void Log(string message)
        {
            if (_control == null || _control.IsDisposed) return;

            if (_control.InvokeRequired)
            {
                _control.Invoke(new Action(() => AddLogEntry(message)));
            }
            else
            {
                AddLogEntry(message);
            }
        }

        public void LogError(string message, Exception? exception = null)
        {
            var errorMessage = $"[ERROR] {message}";
            if (exception != null)
            {
                errorMessage += $" - {exception.Message}";
            }
            Log(errorMessage);
        }

        public void LogInfo(string message)
        {
            Log($"[INFO] {message}");
        }

        public void LogWarning(string message)
        {
            Log($"[WARNING] {message}");
        }

        private void AddLogEntry(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _listBox.Items.Add($"[{timestamp}] {message}");
            _listBox.SelectedIndex = _listBox.Items.Count - 1;
        }
    }
}
