using System;
 
namespace Network.Functions
{
    public class Conversion
    {
        public static T[] Convert<T>(T[,] input)
        {
            T[] output = new T[input.Length];
            int iterator = 0;
            for (int i = 0; i < input.GetLength(0); i++)
            {
                for (int ii = 0; ii < input.GetLength(1); ii++)
                {
                    output[iterator] = input[i, ii]; iterator++;
                }
            }
            return output;
        }
        public static T[,] Convert<T>(T[] input)
        {
            double sqrt = Math.Sqrt(input.Length);
            //If the input cannot be turned into a square array, throw an error
            if (sqrt != (int)sqrt) { throw new Exception("Invalid input array size"); }
            T[,] output = new T[(int)sqrt, (int)sqrt];
            int iterator = 0;
            for (int i = 0; i < output.GetLength(0); i++)
            {
                for (int ii = 0; ii < output.GetLength(1); ii++)
                {
                    output[i, ii] = input[iterator]; iterator++;
                }
            }
            return output;
        }
    }
}
