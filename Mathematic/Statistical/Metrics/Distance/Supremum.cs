using System;

namespace Mathematic.Statistical.Metrics.Distance
{
    public class Supremum
    {
        public double output =0;

        public Supremum(double[] x, double[] y)
        {
            output = Measure(x, y);
        }
        public static double Measure(double[] x, double[] y)
        {
            double output = 0;
            double distance = 0;
            for (var i = 0; i < x.Length && i < y.Length; i++)
            {
                var difference = Math.Abs(x[i] - y[i]);
                if (difference > distance)
                    distance = difference;
            }
            return output = distance;
        }
    }
}
