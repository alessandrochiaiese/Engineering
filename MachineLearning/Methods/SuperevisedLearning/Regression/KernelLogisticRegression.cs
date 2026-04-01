using Language.InformationRetrival.Metrics.Prestation;
using System;
using System.Linq;

namespace MachineLearning.SuperevisedLearning.Regression
{
    public class KernelLogisticRegression
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/november/test-run-kernel-logistic-regression-using-csharp
        static Random rnd = new Random(0);

        public KernelLogisticRegression()
        {
            Console.WriteLine("Begin KLR demo");
            int numFeatures = 2;

            double[][] trainData = new double[21][];
            trainData[0] = new double[] { 2.0, 3.0, 0 };
            //...
            trainData[20] = new double[] { 5.0, 6.0, 1 };

            double[][] testData = new double[4][];
            testData[0] = new double[] { 1.5, 4.5, 0 };
            //...
            testData[3] = new double[] { 5.5, 5.5, 1 };

            int numTrain = trainData.Length;
            int numTest = testData.Length;

            double[] alphas = MemorizeDistorsion(numTrain);

            double[][] kernelMatrix = MemorizeKernelAnlogies(trainData);

            double eta = 0.001;
            int iter = 0;
            int maxIter = 1000;
            int[] indices = new int[numTrain];
            for (int i = 0; i < indices.Length; ++i)
                indices[i] = i;

            while (iter < maxIter)
            {
                Vector.Shuffle(indices, rnd);
                for (int idx = 0; idx < indices.Length; ++idx)
                {
                    int i = indices[idx];

                    double sum = 0.0;
                    for (int j = 0; j < alphas.Length - 1; ++j)
                        sum += alphas[j] * kernelMatrix[i][j];
                    sum += alphas[alphas.Length - 1];
                    double y = 1.0 / (1.0 + Math.Exp(-sum));
                    double t = trainData[i][numFeatures];

                    for (int j = 0; j < alphas.Length - 1; ++j)
                        alphas[j] = alphas[j] +
                          (eta * (t - y) * kernelMatrix[i][j]);
                    alphas[alphas.Length - 1] = alphas[alphas.Length - 1] +
                      (eta * (t - y)) * 1;
                }
                ++iter;
            }

            double accTrain = new Accuracy(trainData, trainData, alphas, sigma, false).value;
            Console.WriteLine("accuracy = " + accTrain.ToString("F4") + "\n");
            double accTest = new Accuracy(testData, trainData, alphas, sigma, true).value; // Verbose
        }

        double[][] MemorizeKernelAnlogies(double[][] trainData)
        {
            int numTrain = trainData.Count();
            double[][] kernelMatrix = new double[numTrain][];
            for (int i = 0; i < kernelMatrix.Length; ++i)
                kernelMatrix[i] = new double[numTrain];
            double sigma = 1.0;
            for (int i = 0; i < numTrain; ++i)
            {
                for (int j = 0; j < numTrain; ++j)
                {
                    double k = Kernel(trainData[i], trainData[j], sigma);
                    kernelMatrix[i][j] = kernelMatrix[j][i] = k;
                }
            }
            return kernelMatrix;
        }

        double[] MemorizeDistorsion(int numTrain)
        {
            double[] alphas = new double[numTrain + 1];
            for (int i = 0; i < alphas.Length; ++i)
                alphas[i] = 0.0;
            return alphas;
        }
        public double Kernel(double[] v1, double[] v2, double sigma)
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
