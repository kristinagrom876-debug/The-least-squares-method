using System.Windows.Forms;

namespace Lab3LS {
  public static class Prompt {
    public static string Show(string text, string caption) {
      using (var form = new Form()) {
        form.Text = caption;
        form.Width = 600;
        form.Height = 140;
        form.StartPosition = FormStartPosition.CenterParent;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;

        var label = new Label { Left = 10, Top = 10, Text = text, Width = 560 };
        var tb = new TextBox { Left = 10, Top = 35, Width = 560 };
        var ok = new Button { Text = "OK", Left = 430, Top = 70, Width = 65, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Отмена", Left = 505, Top = 70, Width = 65, DialogResult = DialogResult.Cancel };

        form.Controls.Add(label);
        form.Controls.Add(tb);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;

        return form.ShowDialog() == DialogResult.OK ? tb.Text.Trim() : null;
      }
    }
  }
}