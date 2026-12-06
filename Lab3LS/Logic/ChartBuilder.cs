using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab3LS {
  public static class ChartBuilder {
    public static void Draw(Chart chart, List<DataPoint> points,
                            List<ApproximationResult> results) {
      chart.Series.Clear();
      chart.ChartAreas.Clear();
      chart.Legends.Clear();

      var area = new ChartArea("MainArea");
      area.AxisX.Title = "X";
      area.AxisY.Title = "Y";
      area.AxisX.MajorGrid.LineColor = Color.LightGray;
      area.AxisY.MajorGrid.LineColor = Color.LightGray;
      chart.ChartAreas.Add(area);

      var legend = new Legend("Legend") { Docking = Docking.Top };
      chart.Legends.Add(legend);

      var pointSeries = new Series("Исходные точки") {
        ChartType = SeriesChartType.Point,
        MarkerSize = 8,
        MarkerStyle = MarkerStyle.Circle,
        Color = Color.Black
      };
      foreach (var p in points) pointSeries.Points.AddXY(p.X, p.Y);
      chart.Series.Add(pointSeries);

      if (points.Count == 0 || results == null || results.Count == 0) return;

      double xMin = double.MaxValue, xMax = double.MinValue;
      foreach (var p in points) {
        if (p.X < xMin) xMin = p.X;
        if (p.X > xMax) xMax = p.X;
      }
      if (Math.Abs(xMax - xMin) < 1e-9) { xMin -= 1; xMax += 1; }

      Color[] colors = { Color.Red, Color.Green, Color.Blue };
      const int steps = 200;

      for (int idx = 0; idx < results.Count; idx++) {
        var res = results[idx];
        var s = new Series($"n = {res.Degree}") {
          ChartType = SeriesChartType.Line,
          BorderWidth = 2,
          Color = colors[idx % colors.Length]
        };

        for (int k = 0; k <= steps; k++) {
          double x = xMin + (xMax - xMin) * k / steps;
          double y = 0;
          for (int c = 0; c < res.Coefficients.Length; c++)
            y += res.Coefficients[c] * Math.Pow(x, c);
          s.Points.AddXY(x, y);
        }
        chart.Series.Add(s);
      }
    }
  }
}