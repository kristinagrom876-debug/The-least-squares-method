using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using ExcelDataReader;

namespace Lab3LS {
  public static class DataImporter {
    static DataImporter() {
      System.Text.Encoding.RegisterProvider(
          System.Text.CodePagesEncodingProvider.Instance);
    }

    public static List<DataPoint> FromExcel(string path) {
      if (string.IsNullOrWhiteSpace(path))
        throw new ArgumentException("Путь к файлу не задан.");
      if (!File.Exists(path))
        throw new FileNotFoundException("Файл не найден: " + path);

      var list = new List<DataPoint>();
      using (var stream = File.Open(path, FileMode.Open, FileAccess.Read))
      using (var reader = ExcelReaderFactory.CreateReader(stream)) {
        var ds = reader.AsDataSet();
        if (ds.Tables.Count == 0)
          throw new InvalidDataException("В файле нет листов.");

        var table = ds.Tables[0];
        for (int r = 0; r < table.Rows.Count; r++) {
          var row = table.Rows[r];
          if (row[0] == null || row[1] == null) continue;

          string xs = Convert.ToString(row[0], CultureInfo.InvariantCulture);
          string ys = Convert.ToString(row[1], CultureInfo.InvariantCulture);

          if (TryParseNumber(xs, out double x) && TryParseNumber(ys, out double y))
            list.Add(new DataPoint(x, y));
        }
      }

      if (list.Count == 0)
        throw new InvalidDataException(
            "Не удалось прочитать ни одной точки. Ожидается 2 колонки чисел (X, Y).");
      return list;
    }

    public static async Task<List<DataPoint>> FromGoogleSheetsAsync(string csvUrl) {
      if (string.IsNullOrWhiteSpace(csvUrl))
        throw new ArgumentException("Ссылка не задана.");
      if (!csvUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Ссылка должна начинаться с http(s)://");

      using (var client = new HttpClient()) {
        client.Timeout = TimeSpan.FromSeconds(20);
        string content = await client.GetStringAsync(csvUrl);
        return ParseCsv(content);
      }
    }

    private static List<DataPoint> ParseCsv(string content) {
      var list = new List<DataPoint>();
      var lines = content.Replace("\r", "").Split('\n');
      foreach (var line in lines) {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var parts = line.Split(',');
        if (parts.Length < 2) continue;

        if (TryParseNumber(parts[0], out double x) &&
            TryParseNumber(parts[1], out double y))
          list.Add(new DataPoint(x, y));
      }

      if (list.Count == 0)
        throw new InvalidDataException(
            "Не удалось прочитать точки из CSV. Ожидается 2 колонки (X, Y).");
      return list;
    }

    private static bool TryParseNumber(string s, out double value) {
      value = 0;
      if (string.IsNullOrWhiteSpace(s)) return false;
      s = s.Trim().Replace(',', '.');
      return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
  }
}