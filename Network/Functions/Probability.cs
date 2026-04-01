using System;

namespace Network.Functions
{
    public class Probability
    { 
        /// <summary>
      /// Calculates the mean of the array
      /// </summary>
      /// <param name="array">The set from which the mean is taken</param>
      /// <returns></returns>
        public static double CalcMean(double[] array)
        {
            double mean = 0;
            foreach (double d in array) { mean += d; }
            mean /= array.Length;
            return mean;
        }
        /// <summary>
        /// Calculates the standard deviation of the array
        /// </summary>
        /// <param name="array">The set from which the stddev is taken</param>
        /// <param name="mean">The mean of the set</param>
        /// <returns></returns>
        public static double CalcStdDev(double[] array, double mean)
        {
            double stddev = 0;
            //Calc std dev of data
            foreach (double d in array) { stddev += (d - mean) * (d - mean); }
            stddev /= array.Length;
            stddev = Math.Sqrt(stddev);
            return stddev;
        }
    }
}
