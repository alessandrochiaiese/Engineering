using Mathematic.Vectorial;
using System;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Measure
    {
        /// Computes the euclidean distance between two points, d = sqrt((x1-y1)^2 + (x2-y2)^2 + ... + (xn-yn)^2).

        public double output = 0;
        public Measure(Vector x, Vector y)
        {
            output = (x - y).Norm();
        }

        public Measure(double[] x, double[] y)
        {
            output = Run(x,y);
        }
        public static double Run(double[] x, double[] y)
        {
            double output = 0;
            double distance = 0;
            for (int i = 0; i < x.Length && i < y.Length; i++)
                //distance += ((s[i]-t[i])*(s[i]-t[i]));          
                distance += Math.Pow(x[i] - y[i], 2);

            return output = Math.Sqrt(distance);
        }   
    }
}
