namespace Network.Functions
{
    public class Scaling //scale e rescale
    {
        public static double[] Rescale(double[] array, double mean, double stddev)
        {
            //zscore
            var arraymean = Probability.CalcMean(array);
            var output = Normalization.Normalize(array, arraymean, Probability.CalcStdDev(array, arraymean));
            //Rescale the dataset (opposite of zscore)
            for (int i = 0; i < array.Length; i++)
            {
                // min + ((array[i] - setmin) * (max - min) / (setmax - setmin))
                output[i] = (output[i] * stddev) + mean;
            }
            return output;
        }

        public static double[] Scale(double scale, double[] array)
        {
            double[] output = new double[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                output[i] = array[i] * scale;
            }
            return output;
        }
        public static double[,] Scale(double scale, double[,] array)
        {
            double[,] output = new double[array.GetLength(0), array.GetLength(1)];
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int ii = 0; ii < array.GetLength(1); ii++)
                {
                    output[i, ii] = array[i, ii] * scale;
                }
            }
            return output;
        }

    }
}
