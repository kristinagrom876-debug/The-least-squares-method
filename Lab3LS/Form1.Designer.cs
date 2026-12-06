using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab3LS {
  partial class Form1 {
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem loadExcelMenuItem;
    private ToolStripMenuItem loadGoogleMenuItem;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem dataMenu;
    private ToolStripMenuItem generateMenuItem;
    private ToolStripMenuItem clearMenuItem;
    private ToolStripMenuItem calculateMenuItem;
    private ToolStripMenuItem helpMenu;
    private ToolStripMenuItem aboutMenuItem;
    private DataGridView dataGridView1;
    private Chart chart1;
    private TextBox textBoxResults;

    protected override void Dispose(bool disposing) {
      if (disposing && components != null) components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() {
      this.menuStrip = new MenuStrip();
      this.fileMenu = new ToolStripMenuItem();
      this.loadExcelMenuItem = new ToolStripMenuItem();
      this.loadGoogleMenuItem = new ToolStripMenuItem();
      this.exitMenuItem = new ToolStripMenuItem();
      this.dataMenu = new ToolStripMenuItem();
      this.generateMenuItem = new ToolStripMenuItem();
      this.clearMenuItem = new ToolStripMenuItem();
      this.calculateMenuItem = new ToolStripMenuItem();
      this.helpMenu = new ToolStripMenuItem();
      this.aboutMenuItem = new ToolStripMenuItem();
      this.dataGridView1 = new DataGridView();
      this.chart1 = new Chart();
      this.textBoxResults = new TextBox();

      ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
      this.SuspendLayout();

      this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.fileMenu, this.dataMenu, this.calculateMenuItem, this.helpMenu });
      this.menuStrip.Location = new Point(0, 0);
      this.menuStrip.Name = "menuStrip";
      this.menuStrip.Dock = DockStyle.Top;
      this.menuStrip.TabIndex = 0;

      this.fileMenu.Text = "Файл";
      this.fileMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.loadExcelMenuItem, this.loadGoogleMenuItem,
                new ToolStripSeparator(), this.exitMenuItem });
      this.loadExcelMenuItem.Text = "Загрузить из Excel...";
      this.loadExcelMenuItem.Click += new System.EventHandler(this.loadExcelMenuItem_Click);
      this.loadGoogleMenuItem.Text = "Загрузить из Google Sheets (CSV)...";
      this.loadGoogleMenuItem.Click += new System.EventHandler(this.loadGoogleMenuItem_Click);
      this.exitMenuItem.Text = "Выход";
      this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);

      this.dataMenu.Text = "Данные";
      this.dataMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.generateMenuItem, this.clearMenuItem });
      this.generateMenuItem.Text = "Сгенерировать случайные точки...";
      this.generateMenuItem.Click += new System.EventHandler(this.generateMenuItem_Click);
      this.clearMenuItem.Text = "Очистить";
      this.clearMenuItem.Click += new System.EventHandler(this.clearMenuItem_Click);

      this.calculateMenuItem.Text = "Рассчитать";
      this.calculateMenuItem.Click += new System.EventHandler(this.calculateMenuItem_Click);

      this.helpMenu.Text = "Справка";
      this.helpMenu.DropDownItems.Add(this.aboutMenuItem);
      this.aboutMenuItem.Text = "О программе";
      this.aboutMenuItem.Click += new System.EventHandler(this.aboutMenuItem_Click);

      this.dataGridView1.Dock = DockStyle.Left;
      this.dataGridView1.Name = "dataGridView1";
      this.dataGridView1.Width = 320;
      this.dataGridView1.AllowUserToAddRows = true;
      this.dataGridView1.ColumnHeadersHeightSizeMode =
          DataGridViewColumnHeadersHeightSizeMode.AutoSize;

      this.textBoxResults.Dock = DockStyle.Bottom;
      this.textBoxResults.Name = "textBoxResults";
      this.textBoxResults.Height = 160;
      this.textBoxResults.Multiline = true;
      this.textBoxResults.ReadOnly = true;
      this.textBoxResults.ScrollBars = ScrollBars.Vertical;
      this.textBoxResults.Font = new Font("Consolas", 9F);

      this.chart1.Dock = DockStyle.Fill;
      this.chart1.Name = "chart1";

      this.Controls.Add(this.chart1);
      this.Controls.Add(this.textBoxResults);
      this.Controls.Add(this.dataGridView1);
      this.Controls.Add(this.menuStrip);

      this.MainMenuStrip = this.menuStrip;
      this.ClientSize = new Size(950, 620);
      this.Text = "Лабораторная №3 — Метод наименьших квадратов";
      this.StartPosition = FormStartPosition.CenterScreen;
      this.MinimumSize = new Size(800, 500);
      this.Name = "Form1";

      ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}