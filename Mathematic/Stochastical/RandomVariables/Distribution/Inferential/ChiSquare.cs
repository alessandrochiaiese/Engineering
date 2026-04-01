using System;
namespace Mathematic.Stochastical.RandomVariables.Inferential
{
    class ChiSquare
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/march/test-run-chi-squared-goodness-of-fit-using-csharp
        ChiSquare()
        {
            Console.WriteLine("Begin demo \n");


            Console.WriteLine("Is roulette wheel fair");
            Console.WriteLine("Wheel was spun 380 times");
            int[] observed = new int[] { 192, 163, 25 };  // 380
            Console.WriteLine("Observed counts red, black, green:");
            ShowVector(observed);

            double[] probs = new double[] {
                18.0 /38, 18.0/38, 2.0/38 };
            Console.WriteLine("Probabilities if fair:");
            ShowVector(probs, 4);
            double[] expected = ExpectedFromProbs(probs, 380);
            //double[] expected = new double[] { 180.0, 180.0, 20.0 };
            Console.WriteLine("Expected counts if fair:");
            ShowVector(expected, 1);


            // 1. Calculate chi-squared stat.
            double chi = ChiFromProbs(observed, probs);
            Console.WriteLine("Calculated chi-squared = " +
              chi.ToString("F2"));  // 3.66

            // 2. Use chi-squared to calculate p-value.int df = observed.Length - 1;
            int df = observed.Length - 1;
            double pval = ChiSquarePval(chi, 2);
            Console.WriteLine("The pval with df of " + df +
              " = " + pval.ToString("F4"));
            Console.WriteLine("Pval is probability, if wheel fair,");
            Console.WriteLine("you'd see a chi-squared as calculated");
            Console.WriteLine("End demo");
            Console.ReadLine();
            Console.ReadLine();
        }
        public static void ShowVector(int[] v)
        {
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i] + " ");
            Console.WriteLine(" ");
        }
        public static void ShowVector(double[] v, int dec)
        {
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i].ToString("F" + dec) + "  ");
            Console.WriteLine("\n");
        }
        public static double ChiFromFreqs(int[] observed, double[] expected)
        {
            double sum = 0.0;
            for (int i = 0; i < observed.Length; ++i)
            {
                sum += ((observed[i] - expected[i]) *
                  (observed[i] - expected[i])) / expected[i];
            }
            return sum;
        }
        public static double ChiFromProbs(int[] observed, double[] probs)
        {
            int n = observed.Length;
            int sumObs = 0;
            for (int i = 0; i < n; ++i)
                sumObs += observed[i];
            double[] expected = ExpectedFromProbs(probs, sumObs);
            return ChiFromFreqs(observed, expected);
        }
        public static double[] ExpectedFromProbs(double[] probs, int N)
        {
            double[] expected = new double[probs.Length];
            for (int i = 0; i < probs.Length; ++i)
                expected[i] = probs[i] * N;
            return expected;
        }
        public static double ChiSquarePval(double x, int df)
        {
            // x = a computed chi-square value.
            // df = degrees of freedom.
            // output = prob. x value occurred by chance.
            // ACM 299.
            if (x <= 0.0 || df < 1)
                throw new Exception("Bad arg in ChiSquarePval()");
            double a = 0.0; // 299 variable names
            double y = 0.0;
            double s = 0.0;
            double z = 0.0;
            double ee = 0.0; // change from e
            double c;
            bool even; // Is df even?
            a = 0.5 * x;
            if (df % 2 == 0) even = true; else even = false;
            if (df > 1) y = Exp(-a); // ACM update remark (4)
            if (even == true) s = y;
            else s = 2.0 * Gauss(-Math.Sqrt(x));
            if (df > 2)
            {
                x = 0.5 * (df - 1.0);
                if (even == true) z = 1.0; else z = 0.5;
                if (a > 40.0) // ACM remark (5)
                {
                    if (even == true) ee = 0.0;
                    else ee = 0.5723649429247000870717135;
                    c = Math.Log(a); // log base e
                    while (z <= x)
                    {
                        ee = Math.Log(z) + ee;
                        s = s + Exp(c * z - a - ee); // ACM update remark (6)
                        z = z + 1.0;
                    }
                    return s;
                } // a > 40.0
                else
                {
                    if (even == true) ee = 1.0;
                    else
                        ee = 0.5641895835477562869480795 / Math.Sqrt(a);
                    c = 0.0;
                    while (z <= x)
                    {
                        ee = ee * (a / z); // ACM update remark (7)
                        c = c + ee;
                        z = z + 1.0;
                    }
                    return c * y + s;
                }
            } // df > 2
            else
            {
                return s;
            }
        } // ChiSquarePval()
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
        public class Inferential
        {
            public static double ChiFromFreqs(int[] observed, double[] expected)
            {
                double sum = 0.0;
                for (int i = 0; i < observed.Length; ++i)
                {
                    sum += ((observed[i] - expected[i]) *
                      (observed[i] - expected[i])) / expected[i];
                }
                return sum;
            }
            public static double ChiFromProbs(int[] observed, double[] probs)
            {
                int n = observed.Length;
                int sumObs = 0;
                for (int i = 0; i < n; ++i)
                    sumObs += observed[i];
                double[] expected = ExpectedFromProbs(probs, sumObs);
                return ChiFromFreqs(observed, expected);
            }
            public static double[] ExpectedFromProbs(double[] probs, int N)
            {
                double[] expected = new double[probs.Length];
                for (int i = 0; i < probs.Length; ++i)
                    expected[i] = probs[i] * N;
                return expected;
            }
            public static double ChiSquarePval(double x, int df)
            {
                // x = a computed chi-square value.
                // df = degrees of freedom.
                // output = prob. x value occurred by chance.
                // ACM 299.
                if (x <= 0.0 || df < 1)
                    throw new Exception("Bad arg in ChiSquarePval()");
                double a = 0.0; // 299 variable names
                double y = 0.0;
                double s = 0.0;
                double z = 0.0;
                double ee = 0.0; // change from e
                double c;
                bool even; // Is df even?
                a = 0.5 * x;
                if (df % 2 == 0) even = true; else even = false;
                if (df > 1) y = Exp(-a); // ACM update remark (4)
                if (even == true) s = y;
                else s = 2.0 * Gauss(-Math.Sqrt(x));
                if (df > 2)
                {
                    x = 0.5 * (df - 1.0);
                    if (even == true) z = 1.0; else z = 0.5;
                    if (a > 40.0) // ACM remark (5)
                    {
                        if (even == true) ee = 0.0;
                        else ee = 0.5723649429247000870717135;
                        c = Math.Log(a); // log base e
                        while (z <= x)
                        {
                            ee = Math.Log(z) + ee;
                            s = s + Exp(c * z - a - ee); // ACM update remark (6)
                            z = z + 1.0;
                        }
                        return s;
                    } // a > 40.0
                    else
                    {
                        if (even == true) ee = 1.0;
                        else
                            ee = 0.5641895835477562869480795 / Math.Sqrt(a);
                        c = 0.0;
                        while (z <= x)
                        {
                            ee = ee * (a / z); // ACM update remark (7)
                            c = c + ee;
                            z = z + 1.0;
                        }
                        return c * y + s;
                    }
                } // df > 2
                else
                {
                    return s;
                }
            } // ChiSquarePval()
              //public double ChiSquare(double chi2, int nu, double epsilon) => 1.0 - pf.ChiSquare(chi2, nu, epsilon);
            public double ChiSquare(double chi2, int nu, double epsilon)
            {
                Functions f = new Functions(128);
                int minus = 1, n = 0;
                double nu2 = nu / 2.0, sum = 0, term = 0;
                double x = Math.Pow(chi2 / 2.0, nu2);
                double y = chi2 / 2.0, xn = 1;

                while (true)
                {
                    term = minus * xn / (f.Factorial(n) * (nu2 + n));

                    if (Math.Abs(term) < epsilon)
                        break;

                    sum += term;
                    minus = -minus;
                    xn *= y;
                    n++;
                }

                return x * sum / f.Gamma(nu2);
            }
            public double Studentst(double t, int nu)
            {
                Functions f = new Functions(128);
                return 1.0 - f.A(t, nu);
            }

            public static double Student(double t, double df)
            {
                // for large integer df or double df
                // adapted from ACM algorithm 395
                // returns 2-tail p-value
                double n = df; // to sync with ACM parameter name
                double a, b, y;
                t = t * t;
                y = t / n;
                b = y + 1.0;
                if (y > 1.0E-6) y = Math.Log(b);
                a = n - 0.5;
                b = 48.0 * a * a;
                y = a * y;
                y = (((((-0.4 * y - 3.3) * y - 24.0) * y - 85.5) /
                (0.8 * y * y + 100.0 + b) + y + 3.0) / b + 1.0) *
                Math.Sqrt(y);
                return 2.0 * Gauss(-y); // ACM algorithm 209
            }

        }

    }
}
