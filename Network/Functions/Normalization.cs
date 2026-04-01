using System;

namespace Network.Functions
{
    public class Normalization
    {
        public static double[] Normalize(double[] array, double mean, double stddev)
        {
            var output = new double[array.Length];
            //Prevent errors
            if (stddev == 0)
                stddev = .000001;

            //Calc zscore
            for (int i = 0; i < array.Length; i++)
                output[i] = (array[i] - mean) / stddev;

            return output;
        }

        public static double[] Normalize(double[] input)
        {
            double mean = 0;
            double stddev = 0;
            //Calc mean of data
            foreach (double d in input) { mean += d; }
            mean /= input.Length;
            //Calc std dev of data
            foreach (double d in input) { stddev += (d - mean) * (d - mean); }
            stddev /= input.Length;
            stddev = Math.Sqrt(stddev);
            //Prevent divide by zero b/c of sigma = 0
            if (stddev == 0) { stddev = .000001; }
            double[] output = new double[input.Length];
            //Calc zscores
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = (input[i] - mean) / stddev;
            }

            return output;
        }
        public static double[,] Normalize(double[,] input)
        {
            double mean = 0;
            double stddev = 0;
            //Calc mean of data
            foreach (double d in input) { mean += d; }
            mean /= input.Length;
            //Calc std dev of data
            foreach (double d in input) { stddev += (d - mean) * (d - mean); }
            stddev /= input.Length;
            stddev = Math.Sqrt(stddev);
            //Prevent divide by zero b/c of sigma = 0
            if (stddev == 0) { stddev = .000001; }
            double[,] output = new double[input.GetLength(0), input.GetLength(1)];
            //Calc zscores
            for (int i = 0; i < output.GetLength(0); i++)
            {
                for (int ii = 0; ii < output.GetLength(1); ii++)
                {
                    output[i, ii] = (input[i, ii] - mean) / stddev;
                }
            }

            return output;
        }
    }
}
