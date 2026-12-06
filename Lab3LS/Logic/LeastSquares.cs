using System;
using System.Collections.Generic;

namespace Lab3LS {
  public static class LeastSquares {
    public static ApproximationResult Approximate(List<DataPoint> points, int degree) {
      if (points == null || points.Count <= degree)
        throw new ArgumentException("Недостаточно точек для данной степени.");

      int n = degree + 1;
      double[,] matrix = new double[n, n + 1];

      for (int i = 0; i < n; i++) {
        for (int j = 0; j < n; j++) {
          double sum = 0;
          foreach (var p in points) sum += Math.Pow(p.X, i + j);
          matrix[i, j] = sum;
        }
        double b = 0;
        foreach (var p in points) b += p.Y * Math.Pow(p.X, i);
        matrix[i, n] = b;
      }

      double[] coeffs = GaussSolve(matrix, n);

      double sse = 0;
      foreach (var p in points) {
        double yPred = 0;
        for (int k = 0; k < coeffs.Length; k++)
          yPred += coeffs[k] * Math.Pow(p.X, k);
        sse += Math.Pow(p.Y - yPred, 2);
      }

      return new ApproximationResult {
        Degree = degree,
        Coefficients = coeffs,
        SumSquaredError = sse,
        Formula = BuildFormula(coeffs)
      };
    }

    private static double[] GaussSolve(double[,] a, int n) {
      for (int i = 0; i < n; i++) {
        int maxRow = i;
        for (int k = i + 1; k < n; k++)
          if (Math.Abs(a[k, i]) > Math.Abs(a[maxRow, i])) maxRow = k;

        for (int k = i; k <= n; k++) {
          double tmp = a[i, k];
          a[i, k] = a[maxRow, k];
          a[maxRow, k] = tmp;
        }

        if (Math.Abs(a[i, i]) < 1e-12)
          throw new InvalidOperationException(
              "Матрица вырождена. Проверьте точки (возможно, все X одинаковые).");

        for (int k = i + 1; k < n; k++) {
          double factor = a[k, i] / a[i, i];
          for (int j = i; j <= n; j++) a[k, j] -= factor * a[i, j];
        }
      }

      double[] x = new double[n];
      for (int i = n - 1; i >= 0; i--) {
        double sum = a[i, n];
        for (int j = i + 1; j < n; j++) sum -= a[i, j] * x[j];
        x[i] = sum / a[i, i];
      }
      return x;
    }

    private static string BuildFormula(double[] c) {
      string s = "y = " + c[0].ToString("F4");
      for (int i = 1; i < c.Length; i++) {
        string sign = c[i] >= 0 ? " + " : " - ";
        s += sign + Math.Abs(c[i]).ToString("F4") + "*x";
        if (i > 1) s += "^" + i;
      }
      return s;
    }
  }
}