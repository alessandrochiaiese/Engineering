using Mathematic.Vectorial;
using System;


namespace Mathematic.Statistical.Metrics.Coefficient
{
    public class PearsonCorrelation 
    {
        public double output=0;
        public PearsonCorrelation(Vector x, Vector y)
        {
            if (x.Length != y.Length)
                throw new InvalidOperationException("Cannot compute similarity between two unequally sized Vectors!");

            var xSum = x.Sum();
            var ySum = y.Sum();
            output = (x.Dot(y) - ((xSum * ySum) / x.Length)) / Math.Sqrt(((x ^ 2).Sum() - (Math.Pow(xSum, 2) / x.Length)) * ((y ^ 2).Sum() - (Math.Pow(ySum, 2) / y.Length)));
        }
        public PearsonCorrelation(double[] attributesOne, double[] attributesTwo)
        {
            double meanOne = 0;
            double meanTwo = 0;
            for (var i = 0; i < attributesOne.Length && i < attributesTwo.Length; i++)
            {
                meanOne += attributesOne[i];
                meanTwo += attributesTwo[i];
            }
            meanOne = meanOne / attributesOne.Length;
            meanTwo = meanTwo / attributesTwo.Length;
            double covariance = 0;
            double standardDeviationOne = 0;
            double standardDeviationTwo = 0;
            for (var i = 0; i < attributesOne.Length && i < attributesTwo.Length; i++)
            {
                covariance += ((attributesOne[i] - meanOne) * (attributesTwo[i] - meanTwo));
                standardDeviationOne += ((attributesOne[i] - meanOne) * (attributesOne[i] - meanOne));
                standardDeviationTwo += ((attributesTwo[i] - meanTwo) * (attributesTwo[i] - meanTwo));
            }
            output = Math.Max(0, 1 - (covariance / Math.Sqrt(standardDeviationOne * standardDeviationTwo)));
        }
    }
}
