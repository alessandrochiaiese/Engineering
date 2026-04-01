using System;

namespace Mathematic.Statistical.Metrics.Prestation
{
    //problem
    public class Accuracy
    {
        public double value;
        Accuracy()
        {
            value = 0;
        }
        //KernelPerceptron
        Accuracy(double[][] data, int[] a, double[][] trainData, double sigma, bool verbose)
        {
            int numFeatures = data[0].Length - 1;
            double[] x = new double[numFeatures];
            int numCorrect = 0;
            int numWrong = 0;
            for (int i = 0; i < trainData.Length; ++i)
            {
                // Get "desired" correct class into di
                int di = (int)trainData[i][numFeatures];
                double y = 0.0; // Weighted sum of kernel results
                if ((di == -1 && y >= 0.0) || (di == 1 && y <= 0.0))
                    ++numWrong;
                else
                    ++numCorrect;
                if (verbose == true)
                {
                    Console.Write("Input: ");
                    for (int j = 0; j < data[i].Length - 1; ++j)
                        Console.Write(data[i][j].ToString("F1") + " ");
                    // Etc.
                }
            }
            value = (1.0 * numCorrect) / (numCorrect + numWrong);
        }
        //Accuracy used by Perceptron
        Accuracy(double[][] xData, int[] yData, double[] wts, int computed)
        {
            int numCorrect = 0; int numWrong = 0;
            int N = xData.Length;
            for (int i = 0; i < N; ++i)  // each item
            {
                double[] x = xData[i];
                int target = yData[i];  // actual, -1 or +1
                //int computed = ComputeOutput(x, wts);  // -1 or +1
                if (target == 1 && computed == 1 ||
                  target == -1 && computed == -1)
                {
                    //Console.WriteLine("correct");
                    ++numCorrect;
                }
                else
                {
                    //Console.WriteLine("wrong");
                    ++numWrong;
                }
            }
            value = (1.0 * numCorrect) / (numCorrect + numWrong);
        }
        //NeuralNetwork
        Accuracy(double[][] testData, double[] yValues, int numInput, int numOutput) // computed Y
        {
            // percentage correct using winner-takes all
            int numCorrect = 0;
            int numWrong = 0;
            double[] xValues = new double[numInput]; // inputs
            double[] tValues = new double[numOutput]; // targets
           
            for (int i = 0; i < testData.Length; ++i)
            {
                Array.Copy(testData[i], xValues, numInput); // parse test data
                Array.Copy(testData[i], numInput, tValues, 0, numOutput);
                //yValues = this.ComputeOutputs(xValues);
                int maxIndex = MaxIndex(yValues); // which cell in yValues has largest value?
                if (tValues[maxIndex] == 1.0) // ugly
                    ++numCorrect;
                else
                    ++numWrong;
            }
            value = (numCorrect * 1.0) / (numCorrect + numWrong);
        }
        private static int MaxIndex(double[] vector) // helper for Accuracy()
        {
            // index of largest value
            int bigIndex = 0;
            double biggestVal = vector[0];
            for (int i = 0; i < vector.Length; ++i)
            {
                if (vector[i] > biggestVal)
                {
                    biggestVal = vector[i];
                    bigIndex = i;
                }
            }
            return bigIndex;
        }
    }

}
