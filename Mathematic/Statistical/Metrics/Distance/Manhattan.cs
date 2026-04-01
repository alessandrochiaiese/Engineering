using Mathematic.Vectorial;
using System;
using System.Linq;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Manhattan
    {
        public double output = 0;
        public Manhattan(Vector x, Vector y)
        {
            output = (x - y).LpNorm(1);
        }
        public Manhattan(double[] attributesOne, double[] attributesTwo)
        {
            double distance = 0;
            for (var i = 0; i < attributesOne.Length && i < attributesTwo.Length; i++)            
                distance += Math.Abs(attributesOne[i] - attributesTwo[i]);
            
            output = distance;
        }
        public double DoLrNorm(double[] s, double[] t, int r)
        {
            // find distinct list of values from both lists.
            //double[] dvs = FrequencyDist<T>.GetDistinctValues(l1, l2);

            // create frequency distributions aligned to list of descrete values
            double[] fd1 = s.Distinct().ToArray();
            double[] fd2 = t.Distinct().ToArray();

            if (fd1.Count() != fd2.Count())
                throw new Exception("Lists of different length for LrNorm calculation");

            double sumsq = 0.0;
            for (int i = 0; i < fd1.Count(); i++)
            {
                if (fd1[i] != fd2[i])
                    throw new Exception("Mismatched values in frequency distribution for LrNorm calculation");

                if (r == 1)   // Manhattan optimization
                    sumsq += Math.Abs((fd1[i] - fd2[i]));
                else
                    sumsq += Math.Pow((double)Math.Abs((fd1[i] - fd2[i])), r);
            }
            if (r == 1)    // Manhattan optimization            
                return sumsq;
            else
                return Math.Pow(sumsq, 1.0 / r);

        }

       
    }
}
