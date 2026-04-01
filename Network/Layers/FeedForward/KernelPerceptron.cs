using System;

namespace Network.Layers.FeedForward
{
    public class KernelPerceptron
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/april/test-run-kernel-perceptrons-using-csharp
        public KernelPerceptron()
        {
            Console.WriteLine("Begin demo ");
            Console.WriteLine("Goal is classification(-1/+1) ");
            Console.WriteLine("Setting up 21 training items ");

            int numFeatures = 2;
            int maxEpoch = 10;
            int epoch = 0;

            double[][] trainData = new double[21][];
            trainData[0] = new double[] { 2.0, 3.0, -1 };
            trainData[1] = new double[] { 2.0, 5.0, -1 };
            //. . .
            trainData[20] = new double[] { 5.0, 6.0, +1 };

            int numTrain = trainData.Length;
            int[] a = new int[trainData.Length];

            double[][] testData = new double[4][];
            testData[0] = new double[] { 2.0, 4.0, -1 };
            //. .
            testData[3] = new double[] { 5.5, 5.5, +1 };
            
            double sigma = 1.5;  // for the kernel function

            Console.WriteLine("Starting train, sigma = 1.5 ");

            double[][] kernelMatrix = new double[numTrain][];
            for (int i = 0; i < kernelMatrix.Length; ++i)
                kernelMatrix[i] = new double[numTrain];
            for (int i = 0; i < numTrain; ++i)
            {
                for (int j = 0; j < numTrain; ++j)
                {
                    double k = Kernel(trainData[i], trainData[j]);
                    kernelMatrix[i][j] = kernelMatrix[j][i] = k;
                }
            }
            while (epoch < maxEpoch)
            {
                for (int i = 0; i < numTrain; ++i)
                {
                    // Get "desired" correct class into di
                    int di = (int)trainData[i][numFeatures];
                    double y = 0.0; // Weighted sum of kernel results
                    for (int j = 0; j < numTrain; ++j)
                    {
                        // Get "other" desired class into dj
                        int dj = (int)trainData[j][numFeatures];

                        // Compute y = weighted sum of products
                        double kern = kernelMatrix[i][j];
                        y += a[j] * dj * kern;
                    }
                    if ((di == -1 && y >= 0.0) || (di == 1 && y <= 0.0))
                        ++a[i]; // increment wrong counter
                }
                ++epoch;
            }

            Console.WriteLine("Training complete ");
            double trainAcc = Accuracy(trainData, a, trainData, sigma, false);  // silent
            Console.WriteLine("Accuracy = " + trainAcc.ToString("F4"));
            Console.WriteLine("Analyzing test data: ");
            double testAcc = Accuracy(testData, a, trainData, sigma, true);  // verbose
            Console.WriteLine("End kernel perceptron demo ");
            Console.ReadLine();

            double Kernel(double[] v1, double[] v2)
            {
                double num = 0.0;
                for (int i = 0; i < v1.Length - 1; ++i)
                    num += (v1[i] - v2[i]) * (v1[i] - v2[i]);
                double denom = 2.0 * sigma * sigma;
                double z = num / denom;
                return Math.Exp(-z);
            }
           
        }

        double Accuracy(double[][] data, int[] a, double[][] trainData, double sigma, bool verbose)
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
            return (1.0 * numCorrect) / (numCorrect + numWrong);
        }
        double Kernel(double[] v1, double[] v2, double sigma)
        {
            double num = 0.0;
            for (int i = 0; i < v1.Length - 1; ++i)
                num += (v1[i] - v2[i]) * (v1[i] - v2[i]);
            double denom = 2.0 * sigma * sigma;
            double z = num / denom;
            return Math.Exp(-z);
        }


    }
}
