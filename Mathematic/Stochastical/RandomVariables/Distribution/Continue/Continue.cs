using System;
namespace Mathematic.Stochastical.RandomVariables

{
    public class Continue
    {
        Functions f = new Functions(128);
        //public double Normal(double x, double epsilon) => 1.0 - Normal(x, epsilon);
        public double Normal(double x, double epsilon)
        {
            double sum = 0.0, term = 0, twon = 1.0, x2 = x * x;
            int n = 0, minus = 1;

            while (true)
            {
                term = minus * x / (f.Factorial(n) * twon * (2 * n + 1));

                if (Math.Abs(term) < epsilon)
                    break;

                sum += term;
                minus = -minus;
                twon *= 2;
                x *= x2;
                n++;
            }

            return sum / Math.Sqrt(2.0 * Math.PI) + 0.5;
        }
        public double Poisson(double m, double nu)
        {
            double exp = Math.Exp(-m), mj = 1, sum = 0;
            int fnu = (int)Math.Floor(nu);

            for (int j = 0; j <= fnu; j++)
            {
                sum += mj / f.Factorial(j);
                mj *= m;
            }

            return exp * sum;
        }
        private static double Exp(double x)
        {
            if (x < -40.0) // ACM update remark (8)
                return 0.0;
            else
                return Math.Exp(x);
        }
        public static double Gauss(double z)
        {
            // input = z-value (-inf to +inf)
            // output = p under Normal curve from -inf to z
            // ACM Algorithm #209
            double y; // 209 scratch variable
            double p; // result. called ‘z’ in 209
            double w; // 209 scratch variable
            if (z == 0.0)
                p = 0.0;
            else
            {
                y = Math.Abs(z) / 2;
                if (y >= 3.0)
                {
                    p = 1.0;
                }
                else if (y < 1.0)
                {
                    w = y * y;
                    p = ((((((((0.000124818987 * w
                      - 0.001075204047) * w + 0.005198775019) * w
                      - 0.019198292004) * w + 0.059054035642) * w
                      - 0.151968751364) * w + 0.319152932694) * w
                      - 0.531923007300) * w + 0.797884560593) * y
                      * 2.0;
                }
                else
                {
                    y = y - 2.0;
                    p = (((((((((((((-0.000045255659 * y
                      + 0.000152529290) * y - 0.000019538132) * y
                      - 0.000676904986) * y + 0.001390604284) * y
                      - 0.000794620820) * y - 0.002034254874) * y
                     + 0.006549791214) * y - 0.010557625006) * y
                     + 0.011630447319) * y - 0.009279453341) * y
                     + 0.005353579108) * y - 0.002141268741) * y
                     + 0.000535310849) * y + 0.999936657524;
                }
            }
            if (z > 0.0)
                return (p + 1.0) / 2;
            else
                return (1.0 - p) / 2;
        } // Gauss()

    }
}
