using System;

namespace Mathematic.Statistical.Sampling
{
    class ThompsonSampling
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2018/february/test-run-thompson-sampling-using-csharp
        ThompsonSampling()
        {
            Console.WriteLine("Begin Thompson sampling demo");
            int N = 3;
            double[] means = new double[] { 0.3, 0.5, 0.7 };
            double[] probs = new double[N];
            int[] S = new int[N];
            int[] F = new int[N];
            Random rnd = new Random(4);
            BetaSampler bs = new BetaSampler(2);
            for (int trial = 0; trial < 10; ++trial)
            {
                Console.WriteLine("Trial " + trial);
                for (int i = 0; i < N; ++i)
                    probs[i] = bs.Sample(S[i] + 1.0, F[i] + 1.0);
                Console.Write("sampling probs = ");
                for (int i = 0; i < N; ++i)
                    Console.Write(probs[i].ToString("F4") + " ");
                Console.WriteLine("");
                int machine = 0;
                double highProb = 0.0;
                for (int i = 0; i < N; ++i)
                {
                    if (probs[i] > highProb)
                    {
                        highProb = probs[i];
                        machine = i;
                    }
                }
                Console.Write("Playing machine " + machine);
                double p = rnd.NextDouble();
                if (p < means[machine])
                {
                    Console.WriteLine(" -- win");
                    ++S[machine];
                }
                else
                {
                    Console.WriteLine(" -- lose");
                    ++F[machine];
                }
            }
            Console.WriteLine("Final estimates of means: ");
            for (int i = 0; i < N; ++i)
            {
                double u = (S[i] * 1.0) / (S[i] + F[i]);
                Console.WriteLine(u.ToString("F4") + "  ");
            }
            Console.WriteLine("Number times machine played:");
            for (int i = 0; i < N; ++i)
            {
                int ct = S[i] + F[i];
                Console.WriteLine(ct + "  ");
            }
            Console.WriteLine("End demo ");
            Console.ReadLine();
        }
    }

}
