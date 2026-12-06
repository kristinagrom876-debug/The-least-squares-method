using System;
using System.Globalization;
using System.Windows.Forms;

namespace Lab3LS {
  public partial class GenerateForm : Form {
    public int PointCount { get; private set; }
    public double XMin { get; private set; }
    public double XMax { get; private set; }
    public double YMin { get; private set; }
    public double YMax { get; private set; }

    public GenerateForm() {
      InitializeComponent();
      txtCount.Text = "20";
      txtXMin.Text = "-10";
      txtXMax.Text = "10";
      txtYMin.Text = "-10";
      txtYMax.Text = "10";
    }

    private void btnOk_Click(object sender, EventArgs e) {
      try {
        PointCount = int.Parse(txtCount.Text);

        XMin = double.Parse(txtXMin.Text.Replace(',', '.'),
            CultureInfo.InvariantCulture);
        XMax = double.Parse(txtXMax.Text.Replace(',', '.'),
            CultureInfo.InvariantCulture);
        YMin = double.Parse(txtYMin.Text.Replace(',', '.'),
            CultureInfo.InvariantCulture);
        YMax = double.Parse(txtYMax.Text.Replace(',', '.'),
            CultureInfo.InvariantCulture);

        if (PointCount <= 0)
          throw new ArgumentException("Количество точек должно быть > 0.");
        if (XMin >= XMax)
          throw new ArgumentException("X минимум должен быть меньше X максимум.");
        if (YMin >= YMax)
          throw new ArgumentException("Y минимум должен быть меньше Y максимум.");

        DialogResult = DialogResult.OK;
        Close();
      } catch (Exception ex) {
        MessageBox.Show("Проверьте ввод: " + ex.Message, "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }
  }
}