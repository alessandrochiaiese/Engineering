using System;
using System.Collections.Generic;
using System.Text;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class DamerauLevenshtein
    {
        public double output = 0;
        public DamerauLevenshtein(string x, string y)
        {
            output = Measure(x, y);
        }
        public static double Measure(string x, string y)
        {
            double output = 0;
            var bounds = new { Height = x.Length + 1, Width = y.Length + 1 };

            int[,] matrix = new int[bounds.Height, bounds.Width];

            for (int height = 0; height < bounds.Height; height++) { matrix[height, 0] = height; };
            for (int width = 0; width < bounds.Width; width++) { matrix[0, width] = width; };

            for (int height = 1; height < bounds.Height; height++)
            {
                for (int width = 1; width < bounds.Width; width++)
                {
                    int cost = (x[height - 1] == y[width - 1]) ? 0 : 1;
                    int insertion = matrix[height, width - 1] + 1;
                    int deletion = matrix[height - 1, width] + 1;
                    int substitution = matrix[height - 1, width - 1] + cost;

                    int distance = Math.Min(insertion, Math.Min(deletion, substitution));

                    if (height > 1 && width > 1 && x[height - 1] == y[width - 2] && x[height - 2] == y[width - 1])
                    {
                        distance = Math.Min(distance, matrix[height - 2, width - 2] + cost);
                    }

                    matrix[height, width] = distance;
                }
            }

            return output = matrix[bounds.Height - 1, bounds.Width - 1];
        }
    }
}
