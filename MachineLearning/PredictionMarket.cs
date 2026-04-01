using System;

namespace MachineLearning
{
    class PredictionMarket
    {        
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2016/june/test-run-introduction-to-prediction-markets
        PredictionMarket()
        {
            Console.WriteLine("Begin prediction market demo ");
            Console.WriteLine("Goal is to predict winner of Xrays");
            Console.WriteLine("vs. Yanks using expert opinions");
            double liq = 100.0;
            Console.WriteLine("Setting liquidity parameter = " + liq.ToString("F1"));
            int[] outstanding = new int[] { 0, 0 };

            Console.WriteLine("Initial number of shares owned are:");
            Vector.ShowVector(outstanding);
            double[] probs = Probabilities(outstanding, liq);

            Console.WriteLine("Initial probabilities of winning:");
            Vector.ShowVector(probs, 4, " ");
            Console.WriteLine("=================================");

            double[] costPerShare = CostForOneShare(outstanding, liq);
            Console.WriteLine("Current costs for one share are: ");
            Vector.ShowVector(costPerShare, 4, " $");

            Console.WriteLine("Update: expert [01] buys 20 shares of team [0]");
            double costTrans = CostOfTrans(outstanding, 0, 20, liq);

            Console.WriteLine("Cost of transaction to expert was: $" + costTrans.ToString("F2"));
            outstanding = new int[] { 20, 0 };

            Console.WriteLine("New number of shares owned are: ");
            Vector.ShowVector(outstanding);
            probs = Probabilities(outstanding, liq);

            Console.WriteLine("New inferred probs of winning:");
            Vector.ShowVector(probs, 4, " ");

            Console.WriteLine("=================================");
            costPerShare = CostForOneShare(outstanding, liq);
            Console.WriteLine("Current costs for one share are:");
            Vector.ShowVector(costPerShare, 4, " $");

            Console.WriteLine("Update: expert [02] buys 20 shares of team [1]");
            costTrans = CostOfTrans(outstanding, 1, 20, liq);

            Console.WriteLine("Cost of transaction to expert was: $" + costTrans.ToString("F2"));
            outstanding = new int[] { 20, 20 };

            Console.WriteLine("New number of shares owned are:");
            Vector.ShowVector(outstanding);
            probs = Probabilities(outstanding, liq);

            Console.WriteLine("New inferred probs of winning:");
            Vector.ShowVector(probs, 4, " ");

            Console.WriteLine("=================================");
            costPerShare = CostForOneShare(outstanding, liq);

            Console.WriteLine("Current costs for one share are:");
            Vector.ShowVector(costPerShare, 4, " $");

            Console.WriteLine("Update: expert [03] buys 60 shares of team [0]");
            costTrans = CostOfTrans(outstanding, 0, 60, liq);

            Console.WriteLine("Cost of transaction to expert was: $" + costTrans.ToString("F2"));
            outstanding = new int[] { 80, 20 };

            Console.WriteLine("New number of shares owned are:");
            Vector.ShowVector(outstanding);
            probs = Probabilities(outstanding, liq);

            Console.WriteLine("New inferred probs of winning:");
            Vector.ShowVector(probs, 4, " ");
            Console.WriteLine("=================================");

            costPerShare = CostForOneShare(outstanding, liq);
            Console.WriteLine("Current costs for one share are: ");
            Vector.ShowVector(costPerShare, 4, " $");

            Console.WriteLine("Update: expert [01] sells 10 shares of team [0]");
            costTrans = CostOfTrans(outstanding, 0, -10, liq);

            Console.WriteLine("Cost of transaction to expert was: $" + costTrans.ToString("F2"));
            outstanding = new int[] { 70, 20 };

            Console.WriteLine("New number of shares owned are:");
            Vector.ShowVector(outstanding);
            probs = Probabilities(outstanding, liq);

            Console.WriteLine("New inferred probs of winning:");
            Vector.ShowVector(probs, 4, " ");

            Console.WriteLine("=================================");
            Console.WriteLine("Update: Market Closed");
            Console.WriteLine("\nEnd prediction market demo \n");
            Console.ReadLine();
        }
        static double Cost(int[] outstanding, double liq)
        {
            double sum = 0.0;
            for (int i = 0; i < 2; ++i)
                sum += Math.Exp(outstanding[i] / liq);
            return liq * Math.Log(sum);
        }
        static double CostOfTrans(int[] outstanding, int idx, int nShares, double liq)
        {
            int[] after = new int[2];
            Array.Copy(outstanding, after, 2);
            after[idx] += nShares;
            return Cost(after, liq) - Cost(outstanding, liq);
        }
        static double[] CostForOneShare(int[] outstanding, double liq)
        {
            double[] result = new double[2];
            result[0] = CostOfTrans(outstanding, 0, 1, liq);
            result[1] = CostOfTrans(outstanding, 1, 1, liq);
            return result;
        }

        static double[] Probabilities(int[] outstanding, double liq)
        {
            double[] result = new double[2];
            double denom = 0.0;
            for (int i = 0; i < 2; ++i)
                denom += Math.Exp(outstanding[i] / liq);
            for (int i = 0; i < 2; ++i)
                result[i] = Math.Exp(outstanding[i] / liq) / denom;
            return result;
        }
    }

}
