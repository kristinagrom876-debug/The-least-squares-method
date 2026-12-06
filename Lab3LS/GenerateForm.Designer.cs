using System.Drawing;
using System.Windows.Forms;

namespace Lab3LS {
  partial class GenerateForm {
    private System.ComponentModel.IContainer components = null;
    private Label lblCount, lblXMin, lblXMax, lblYMin, lblYMax;
    private TextBox txtCount, txtXMin, txtXMax, txtYMin, txtYMax;
    private Button btnOk, btnCancel;

    protected override void Dispose(bool disposing) {
      if (disposing && components != null) components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() {
      this.lblCount = new Label();
      this.lblXMin = new Label();
      this.lblXMax = new Label();
      this.lblYMin = new Label();
      this.lblYMax = new Label();
      this.txtCount = new TextBox();
      this.txtXMin = new TextBox();
      this.txtXMax = new TextBox();
      this.txtYMin = new TextBox();
      this.txtYMax = new TextBox();
      this.btnOk = new Button();
      this.btnCancel = new Button();
      this.SuspendLayout();

      int labelX = 15, textX = 160, w = 180;

      this.lblCount.Text = "Количество точек:";
      this.lblCount.Location = new Point(labelX, 18);
      this.lblCount.AutoSize = true;
      this.txtCount.Location = new Point(textX, 15);
      this.txtCount.Width = w;

      this.lblXMin.Text = "X минимум:";
      this.lblXMin.Location = new Point(labelX, 48);
      this.lblXMin.AutoSize = true;
      this.txtXMin.Location = new Point(textX, 45);
      this.txtXMin.Width = w;

      this.lblXMax.Text = "X максимум:";
      this.lblXMax.Location = new Point(labelX, 78);
      this.lblXMax.AutoSize = true;
      this.txtXMax.Location = new Point(textX, 75);
      this.txtXMax.Width = w;

      this.lblYMin.Text = "Y минимум:";
      this.lblYMin.Location = new Point(labelX, 108);
      this.lblYMin.AutoSize = true;
      this.txtYMin.Location = new Point(textX, 105);
      this.txtYMin.Width = w;

      this.lblYMax.Text = "Y максимум:";
      this.lblYMax.Location = new Point(labelX, 138);
      this.lblYMax.AutoSize = true;
      this.txtYMax.Location = new Point(textX, 135);
      this.txtYMax.Width = w;

      this.btnOk.Text = "OK";
      this.btnOk.Location = new Point(180, 178);
      this.btnOk.Width = 75;
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);

      this.btnCancel.Text = "Отмена";
      this.btnCancel.Location = new Point(265, 178);
      this.btnCancel.Width = 75;
      this.btnCancel.DialogResult = DialogResult.Cancel;

      this.Controls.Add(this.lblCount); this.Controls.Add(this.txtCount);
      this.Controls.Add(this.lblXMin); this.Controls.Add(this.txtXMin);
      this.Controls.Add(this.lblXMax); this.Controls.Add(this.txtXMax);
      this.Controls.Add(this.lblYMin); this.Controls.Add(this.txtYMin);
      this.Controls.Add(this.lblYMax); this.Controls.Add(this.txtYMax);
      this.Controls.Add(this.btnOk); this.Controls.Add(this.btnCancel);

      this.Text = "Генерация случайных точек";
      this.ClientSize = new Size(370, 225);
      this.FormBorderStyle = FormBorderStyle.FixedDialog;
      this.StartPosition = FormStartPosition.CenterParent;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.AcceptButton = this.btnOk;
      this.CancelButton = this.btnCancel;
      this.ResumeLayout(false);
    }
  }
}