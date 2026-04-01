using PatternRecognition;
using System;
using System.Linq;

namespace Analytic
{
    public class MarkovChain
    {
        #region Matrix
        public double[,] GetCoOccurence(string input)
        {
            string[] bigrams = RegularExpressionsExtension.GetBiGrams(input);
            string[] onegrams = RegularExpressionsExtension.GetOneGram(input);

            double[,] cooccurence = new double[,] { };
            for (int i = 0; i <= onegrams.Count() - 1; i++)
            {
                for (int j = 0; j <= onegrams.Count() - 1; j++)
                {
                    foreach (string bi in bigrams)
                        if (bi.Contains(onegrams[i]) == true && bi.Contains(onegrams[j]) == true)
                            cooccurence[i, j] += 1;
                        else cooccurence[i, j] += 0;
                }
            }
            return cooccurence;
        }
        public double[,] normalize_matrix(double[,] input)
        {
            double[,] output = new double[,] { };
            double sum = sum_matrix(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = input[i, j] / sum;
            return output;
        }
        public double[,] PositivePointwiseMutalInformation(double[,] input)
        {
            double[,] output = PointwiseMutalInformation(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Max(output[i, j], 0);
            return output;
        }
        public double[,] PointwiseMutalInformation(double[,] input)
        {
            double[,] output = new double[,] { };

            double[] frwords = new double[] { };
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    frwords[i] *= input[i, j];

            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Log(input[i, j] / (frwords[i] * frwords[j]));

            return output;
        }



        public double GetProbability(double[,] input, int row, int col) =>
            row <= Math.Sqrt(input.Length) && col <= Math.Sqrt(input.Length) ? input[row, col] : 0;

        public static double multiply_vector(double[] vector)
        {
            double prod = 0;
            for (int i = 0; i <= vector.Count() - 1; i++)
                prod *= vector[i];
            return prod;
        }
        public static double sum_matrix(double[,] input)
        {
            double sum = 0;
            double[,] output = new double[,] { };
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    sum += input[i, j];

            return sum;
        }
        #endregion

    }

}
