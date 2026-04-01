using IntelligencBook.Mathematic;
using Mathematic;
using System;
namespace Mathematic.Stochastical.RandomVariables.HypothesisTest
{
    class SignTest
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/february/test-run-the-sign-test-using-csharp
        SignTest()
        {
            Console.WriteLine("\nBegin Sign Test demo \n");

            double[] before = new double[] { 70, 80, 75, 85, 70, 75, 50, 60 };
            double[] after = new double[] { 65, 78, 72, 87, 68, 74, 48, 63 };
            Console.WriteLine("The weight data is: \n");
            ShowVector("Before:  ", before, 0, "");
            ShowVector("After :  ", after, 0, "\n");

            int[] counts = DoCounts(before, after);
            Console.WriteLine("Num success = " + counts[2]);
            Console.WriteLine("Num failure = " + counts[0]);

            int k = counts[2];
            int n = counts[0] + counts[2];
            Console.WriteLine("k = " + k + " n = " + n + " p = 0.5");

            double p_value = BinomRightTail(k, n, 0.5);
            Console.WriteLine("\nProbability of 'no effect' is " + p_value.ToString("F4"));
            Console.WriteLine("Probability of 'an effect' is " + (1 - p_value).ToString("F4"));

            Console.WriteLine("\n\nEnd Sign Test demo \n");
            Console.ReadLine();
        }

        static int[] DoCounts(double[] before, double[] after)
        {
            int[] result = new int[3];
            for (int i = 0; i < before.Length; ++i)
            {
                if (after[i] > before[i])
                    ++result[0];  // Fail
                else if (after[i] < before[i])
                    ++result[2]; // Success
                else
                    ++result[0]; // Neither
            }
            return result;
        }
        static void ShowVector(string pre, double[] v, int dec, string post)
        {
            Console.Write(pre);
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i].ToString("F" + dec) + " ");
            Console.WriteLine(post);
        }
        static double BinomProb(int k, int n, double p)
        {
            // Probability of k "successes" in n trials
            // if p is prob of success on a single trial
            BigInteger c = Choose(n, k);
            double left = Math.Pow(p, k);
            double right = Math.Pow(1.0 - p, n - k);
            double cc = 0.0;
            double.TryParse(c.ToString(), out cc);
            return cc * left * right;
        }
        static double BinomRightTail(int k, int n, double p)
        {
            // Probability of k or more successes in n trials
            double sum = 0.0;
            for (int i = k; i <= n; ++i)
                sum += BinomProb(i, n, p);
            return sum;
        }
        static BigInteger Choose(int n, int k)
        {
            if (n == k) return 1; // Required special case
            int delta, iMax;
            if (k < n - k)
            { // Ex: Choose(100,3)
                delta = n - k;
                iMax = k;
            }
            else
            { // Ex: Choose(100,97)
                delta = k;
                iMax = n - k;
            }
            BigInteger ans = delta + 1;
            for (int i = 2; i <= iMax; ++i)
                ans = (ans * (delta + i)) / i;
            return ans;
        }
    }
}
