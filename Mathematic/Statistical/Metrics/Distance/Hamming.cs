using Mathematic.Vectorial;
using System;
using System.Linq;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Hamming
    {
        public double output = 0;
        public Hamming(Vector x, Vector y)
        {
            if (x.Length != y.Length)
                throw new InvalidOperationException("Cannot compute distance between two unequally sized Vectors!");
            double sum = 0;
            for (int i = 0; i < x.Length; i++)
                if (x[i] != y[i])
                    sum++;
            output = sum;
        }

        public Hamming(double[] x, double[] y)
        {
            throw new NotImplementedException();
        }
              
        public Hamming(string s, string t)
        {
            if (s.Length != t.Length)
            {
                throw new Exception("Strings must be equal length");
            }

            output = (double)s.ToCharArray()
                .Zip(t.ToCharArray(), (c1, c2) => new { c1, c2 })
                .Count(m => m.c1 != m.c2);
        }
    }
}
