using System;

namespace Mathematic.Statistical.Metrics.Similarity
{
    class Cosine
    {

        public double output = 0;
        public Cosine(double[] x, double[] y)
        {
            double dotProduct = 0;
            double magnitudeOne = 0;
            double magnitudeTwo = 0;

            for (var i = 0; i < x.Length && i < y.Length; i++)
            {
                dotProduct += (x[i] * y[i]);
                magnitudeOne += (x[i] * x[i]);
                magnitudeTwo += (y[i] * y[i]);
            }
            output = Math.Max(0, 1 - (dotProduct / Math.Sqrt(magnitudeOne * magnitudeTwo)));
        }
    }
}
