using System;
namespace Mathematic.Stochastical.RandomVariables

{
    class Discrete
    {
        Functions f = new Functions(128);
        public double Binomial(double p, int a, int n)
        {
            double p1 = 1.0 - p, sum = 0;

            for (int s = a; s <= n; s++)
                sum += f.BinomialCoefficient(n, s) * Math.Pow(p, s) * Math.Pow(p1, n - s);

            return sum;
        }
        public double Hypergeometric(double x, int nu1, int nu2) => 0.0;
        public double NegativeBinomial(double p, double q, int a, int n)
        {
            double pn = Math.Pow(p, n), sum = 0;

            for (int s = a; s <= n; s++)
                sum += f.BinomialCoefficient(n + s - 1, s) * Math.Pow(q, s);

            return pn * sum;
        }
    }
}
