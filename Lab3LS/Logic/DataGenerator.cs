using System;
using System.Collections.Generic;

namespace Lab3LS {
  public static class DataGenerator {
    public static List<DataPoint> Generate(int count, double xMin, double xMax,
                                            double yMin, double yMax) {
      if (count <= 0)
        throw new ArgumentException("Количество точек должно быть положительным.");
      if (xMin >= xMax)
        throw new ArgumentException("X минимум должен быть меньше X максимум.");
      if (yMin >= yMax)
        throw new ArgumentException("Y минимум должен быть меньше Y максимум.");

      Random rnd = new Random();
      var list = new List<DataPoint>(count);
      for (int i = 0; i < count; i++) {
        list.Add(new DataPoint(
            xMin + rnd.NextDouble() * (xMax - xMin),
            yMin + rnd.NextDouble() * (yMax - yMin)));
      }
      return list;
    }
  }
}