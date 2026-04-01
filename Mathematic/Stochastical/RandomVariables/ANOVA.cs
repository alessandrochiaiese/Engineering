using System;

namespace Mathematic.Stochastical.RandomVariables
{
    class ANOVA
    {
        ANOVA() {

            Console.WriteLine("Begin ANOVA using C# demo");
            // Set up sample data
            double[][] data = new double[3][]; // 3 groups
            data[0] = new double[] { 3, 4, 6, 5 };
            data[1] = new double[] { 8, 12, 9, 11, 10, 8 };
            data[2] = new double[] { 13, 9, 11, 8, 12 };
            string[] colNames = new string[] { "Group1", "Group2", "Group3" };
            ShowData(data, colNames);

            // Use data to calculate F and df
            int[] df = null;
            double F = Fstat(data, out df);

            // Use F and df to calculate p-value
            double pValue = QF(df[0], df[1], F);
            Console.Write("p-value = " + pValue);
            Console.WriteLine("End ANOVA demo");
        }

        static double Fstat(double[][] data, out int[] df) {
            int K = data.Length; // Number groups
            int[] n = new int[K]; // Number items each group
            int N = 0; // total number data points
            for (int i = 0; i < K; ++i)
            {
                n[i] = data[i].Length;
                N += data[i].Length;
            }
            double[] means = new double[K];
            double gMean = 0.0;
            for (int i = 0; i < K; ++i)
            {
                for (int j = 0; j < data[i].Length; ++j)
                {
                    means[i] += data[i][j];
                    gMean += data[i][j];
                }
                means[i] /= n[i];
            }
            gMean /= N;

            double SSb = 0.0;
            for (int i = 0; i < K; ++i)
                SSb += n[i] * (means[i] - gMean) * (means[i] - gMean);
            double MSb = SSb / (K - 1);

            double SSw = 0.0;
            for (int i = 0; i < K; ++i)
                for (int j = 0; j < data[i].Length; ++j)
                    SSw += (data[i][j] - means[i]) * (data[i][j] - means[i]);
            double MSw = SSw / (N - K);

            df = new int[2];
            df[0] = K - 1;
            df[1] = N - K;
            double F = MSb / MSw;
            return F;
        }
        static double LogGamma(double z) { throw new NotImplementedException(); }
        static double BetaIncCf(double a, double b, double x) { throw new NotImplementedException(); }
        static double BetaInc(double a, double b, double x) { throw new NotImplementedException(); }  /*Beta Incompleta*/
        static double PF(double a, double b, double x)
        {
            double z = (a * x) / (a * x + b);
            return BetaInc(a / 2, b / 2, z);
        }
        static double QF(double a, double b, double x) { throw new NotImplementedException(); }
        static void ShowData(double[][] data, string[] colNames) {  }
    }
}
