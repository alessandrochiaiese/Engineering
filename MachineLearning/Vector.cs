using System;

namespace MachineLearning
{
    public class Vector
    { 
        public static void Shuffle(int[] sequence, Random rnd)
        {
            int n = sequence.Length;
            for (int i = 0; i < n; ++i)
            {
                int ri = rnd.Next(i, n);
                int tmp = sequence[ri];
                sequence[ri] = sequence[i];
                sequence[i] = tmp;
            }
        }
        public static  void ShowVector(double[] vector, int dec, string pre)
        {
            for (int i = 0; i < vector.Length; ++i)
                Console.Write(pre + vector[i].ToString("F" + dec) + " ");
            Console.WriteLine("\n");
        }
        public static void ShowVector(int[] vector)
        {
            for (int i = 0; i < vector.Length; ++i)
                Console.Write(vector[i] + " ");
            Console.WriteLine("\n");
        }

     

        public static void ShowVector(int[] visibles, bool v)
        {
            throw new NotImplementedException();
        }
        public static  void ShowVector(double[] vector, int decimals, int itemsPerRow) { }
        public static  void ShowVector(double[] vector, int decimals, int lineLen, bool newLine)
        {
            for (int i = 0; i < vector.Length; ++i)
            {
                if (i > 0 && i % lineLen == 0) Console.WriteLine("");
                if (vector[i] >= 0) Console.Write(" ");
                Console.Write(vector[i].ToString("F" + decimals).PadLeft(decimals + 4) + " ");
            }
            if (newLine == true)
                Console.WriteLine("");
        }
        public static  void ShowVector(double[] vector, int decimals, bool newLine)
        {
            for (int i = 0; i < vector.Length; ++i)
                Console.Write(vector[i].ToString("F" + decimals) + " ");
            Console.WriteLine("");
            if (newLine == true)
                Console.WriteLine("");
        }
        public static  void ShowVector(double[] vector)
        {
            for (int i = 0; i < vector.Length; ++i)
                Console.Write(vector[i].ToString("F4") + " ");
            Console.WriteLine("");
        }
         
        public static  void ShowVector(double[] v, int dec)
        {
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i].ToString("F" + dec) + "  ");
            Console.WriteLine("\n");
        }
        public static  void ShowVector(string pre, double[] v, int dec, string post)
        {
            Console.Write(pre);
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i].ToString("F" + dec) + " ");
            Console.WriteLine(post);
        }

        #region Optimization
        public static  int IndexMin(double[] distances)
        {
            int minIndex = 0;
            double minVal = distances[0];
            for (int i = 0; i < distances.Length; ++i)
            {
                if (distances[i] > minVal)
                {
                    minVal = distances[i];
                    minIndex = i;
                }
            }
            return minIndex;
        }
        public static  double ArgMin(double[] vector)
        {
            double result = vector[0];
            for (int i = 0; i < vector.Length; ++i)
                if (vector[i] < result)
                    result = vector[i];
            return result;
        }

        public static  int IndexMax(double[] vector)
        {
            int maxIndex = 0;
            double maxVal = vector[0];
            for (int i = 0; i < vector.Length; ++i)
            {
                if (vector[i] > maxVal)
                {
                    maxVal = vector[i];
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        public static  int IndexMax(int[] vector)
        {
            int maxIndex = 0;
            double maxVal = vector[0];
            for (int i = 0; i < vector.Length; ++i)
            {
                if (vector[i] > maxVal)
                {
                    maxVal = vector[i];
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        public static  double ArgMax(double[] vector)
        {
            double result = vector[0];
            for (int i = 0; i < vector.Length; ++i)
                if (vector[i] > result)
                    result = vector[i];
            return result;
        }
        #endregion




    }
}
