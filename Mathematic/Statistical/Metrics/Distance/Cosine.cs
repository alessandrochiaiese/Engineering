using Mathematic.Vectorial;
using System;
using System.Linq;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Cosine
    {
        public double output = 0;
        public Cosine(Vector x, Vector y)
        {
            output = x.Dot(y) / (x.Norm() * y.Norm());
        }
       
        public static double Measure(double[] x, double[] y)
        {
            if (x.Count() == 0 || y.Count() == 0)
            {
                throw new Exception("Cosine Distance: lists cannot be zero length");
            }

            // find distinct list of items from two lists, used to align frequency distributions from two lists
            //List<T> dvs = FrequencyDist<T>.GetDistinctValues(l1, l2);
            // calculate frequency distributions for each list.
            double[] fd1 = x.Distinct().ToArray();
            double[] fd2 = y.Distinct().ToArray();

            if (fd1.Count() != fd2.Count())
            {
                throw new Exception("Cosine Distance: Frequency count vectors must be same length");
            }
            double dotProduct = 0.0;
            double l2norm1 = 0.0;
            double l2norm2 = 0.0;
            for (int i = 0; i < fd1.Count(); i++)
            {
                if (fd1[i] != fd2[i])
                    throw new Exception("Mismatched values in frequency distribution for Cosine distance calculation");

                dotProduct += fd1[i] * fd2[i];
                l2norm1 += fd1[i] * fd1[i];
                l2norm2 += fd2[i] * fd2[i];
            }
            double cos = dotProduct / (Math.Sqrt(l2norm1) * Math.Sqrt(l2norm2));
            // convert cosine value to radians then to degrees
            return Math.Acos(cos) * 180.0 / Math.PI;
        }

    }

}
