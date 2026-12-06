using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab3LS {
  public partial class Form1 : Form {
    public Form1() {
      InitializeComponent();
      InitializeGrid();
    }

    private void InitializeGrid() {
      dataGridView1.Columns.Clear();
      dataGridView1.Columns.Add("colX", "X");
      dataGridView1.Columns.Add("colY", "Y");
      dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      dataGridView1.RowHeadersVisible = false;
      dataGridView1.AllowUserToAddRows = true;
    }

    private List<DataPoint> ReadPointsFromGrid() {
      var list = new List<DataPoint>();
      int errors = 0;

      foreach (DataGridViewRow row in dataGridView1.Rows) {
        if (row.IsNewRow) continue;

        string xs = row.Cells[0].Value?.ToString();
        string ys = row.Cells[1].Value?.ToString();

        if (string.IsNullOrWhiteSpace(xs) && string.IsNullOrWhiteSpace(ys)) continue;

        if (!TryParseNumber(xs, out double x) || !TryParseNumber(ys, out double y)) {
          errors++;
          continue;
        }
        list.Add(new DataPoint(x, y));
      }

      if (errors > 0)
        MessageBox.Show($"Пропущено некорректных строк: {errors}.",
            "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);

      return list;
    }

    private bool TryParseNumber(string s, out double value) {
      value = 0;
      if (string.IsNullOrWhiteSpace(s)) return false;
      s = s.Trim().Replace(',', '.');
      return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private void FillGrid(List<DataPoint> points) {
      dataGridView1.Rows.Clear();
      foreach (var p in points) {
        dataGridView1.Rows.Add(
            p.X.ToString("G", CultureInfo.InvariantCulture),
            p.Y.ToString("G", CultureInfo.InvariantCulture));
      }
    }

    private void calculateMenuItem_Click(object sender, EventArgs e) {
      try {
        var points = ReadPointsFromGrid();

        if (points.Count < 4) {
          MessageBox.Show(
              "Для кубической аппроксимации нужно минимум 4 точки.",
              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
          return;
        }

        var results = new List<ApproximationResult>
        {
                    LeastSquares.Approximate(points, 1),
                    LeastSquares.Approximate(points, 2),
                    LeastSquares.Approximate(points, 3)
                };

        ChartBuilder.Draw(chart1, points, results);

        var sb = new StringBuilder();
        string[] names = { "Линейная", "Квадратическая", "Кубическая" };

        for (int i = 0; i < results.Count; i++) {
          var r = results[i];
          sb.AppendLine($"{names[i]} аппроксимация (n = {r.Degree}):");
          sb.AppendLine($"  {r.Formula}");
          sb.AppendLine($"  Сумма квадратов ошибок: {r.SumSquaredError:F6}");
          sb.AppendLine();
        }
        textBoxResults.Text = sb.ToString();
      } catch (Exception ex) {
        MessageBox.Show("Ошибка расчёта: " + ex.Message,
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void clearMenuItem_Click(object sender, EventArgs e) {
      dataGridView1.Rows.Clear();
      chart1.Series.Clear();
      chart1.ChartAreas.Clear();
      chart1.Legends.Clear();
      textBoxResults.Clear();
    }

    private void generateMenuItem_Click(object sender, EventArgs e) {
      using (var dlg = new GenerateForm()) {
        if (dlg.ShowDialog(this) == DialogResult.OK) {
          try {
            var pts = DataGenerator.Generate(
                dlg.PointCount, dlg.XMin, dlg.XMax, dlg.YMin, dlg.YMax);
            FillGrid(pts);
          } catch (Exception ex) {
            MessageBox.Show(ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
        }
      }
    }

    private void loadExcelMenuItem_Click(object sender, EventArgs e) {
      using (var dlg = new OpenFileDialog {
        Filter = "Excel files (*.xls;*.xlsx)|*.xls;*.xlsx"
      }) {
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try {
          var pts = DataImporter.FromExcel(dlg.FileName);
          FillGrid(pts);
          MessageBox.Show($"Загружено точек: {pts.Count}.",
              "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } catch (Exception ex) {
          MessageBox.Show("Не удалось загрузить Excel: " + ex.Message,
              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }

    private async void loadGoogleMenuItem_Click(object sender, EventArgs e) {
      string url = Prompt.Show(
          "Вставьте ссылку CSV опубликованной Google Sheets:",
          "Google Sheets");
      if (string.IsNullOrWhiteSpace(url)) return;

      try {
        loadGoogleMenuItem.Enabled = false;
        var pts = await DataImporter.FromGoogleSheetsAsync(url);
        FillGrid(pts);
        MessageBox.Show($"Загружено точек: {pts.Count}.",
            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      } catch (Exception ex) {
        MessageBox.Show("Не удалось загрузить Google Sheets: " + ex.Message,
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      } finally {
        loadGoogleMenuItem.Enabled = true;
      }
    }

    private void aboutMenuItem_Click(object sender, EventArgs e) {
      MessageBox.Show(
          "Лабораторная работа №3\nМетод наименьших квадратов\n" +
          "Линейная, квадратическая и кубическая аппроксимация.",
          "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void exitMenuItem_Click(object sender, EventArgs e) {
      Application.Exit();
    }
  }
}