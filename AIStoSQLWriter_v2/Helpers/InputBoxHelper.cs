namespace AIStoSQLWriter_v2.Helpers
{
    /// <summary>
    /// Helper class for input dialogs
    /// </summary>
    public static class InputBoxHelper
    {
        public static string ShowInputBox(string prompt, string title)
        {
            using var promptForm = new Form
            {
                Width = 500,
                Height = 150,
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var textLabel = new Label
            {
                Left = 50,
                Top = 20,
                Text = prompt,
                AutoSize = true
            };

            var inputBox = new TextBox
            {
                Left = 160,
                Top = 20,
                Width = 300
            };

            var confirmation = new Button
            {
                Text = "OK",
                Left = 350,
                Width = 100,
                Top = 70,
                DialogResult = DialogResult.OK
            };

            confirmation.Click += (sender, e) => { promptForm.Close(); };

            promptForm.Controls.Add(confirmation);
            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(inputBox);
            promptForm.AcceptButton = confirmation;

            var dialogResult = promptForm.ShowDialog();
            return dialogResult == DialogResult.OK ? inputBox.Text : string.Empty;
        }
    }
}
