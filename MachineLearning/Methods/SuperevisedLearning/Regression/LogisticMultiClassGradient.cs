using System;

namespace MachineLearning.SuperevisedLearning.Regression
{
    class LogisticMultiClassGradient
    {
        LogisticMultiClassGradient()
        {
            Console.WriteLine("\nBegin multi-class logistic regression classification demo");

            int numFeatures = 4;
            int numClasses = 3;
            int numRows = 1000;
            Console.WriteLine("\nGenerating " + numRows +
              " artificial data items with " + numFeatures + " features");
            double[][] data = MakeDummyData(numFeatures, numClasses, numRows, 0);

            Console.WriteLine("Splitting data to train (80%) and test matrices");
            double[][] trainData;
            double[][] testData;
            SplitTrainTest(data, 0.80, 7, out trainData, out testData);
            Console.WriteLine("Done");

            Console.WriteLine("\nTraining data: \n");
            Matrix.ShowMatrix(trainData, 3, 2, true);

            Console.WriteLine("\nTest data: \n");
            Matrix.ShowMatrix(testData, 3, 2, true);

            Console.WriteLine("Creating multi-class LR classifier");
            LogisticMulti lc = new LogisticMulti(numFeatures, numClasses);

            int maxEpochs = 100; // 
            Console.WriteLine("Setting training maxEpochs = " + maxEpochs);
            double learnRate = 0.01;
            Console.WriteLine("Setting learning rate      = " + learnRate.ToString("F2"));
            double decay = 0.10;
            Console.WriteLine("Setting weight decay       = " + decay.ToString("F2"));

            Console.WriteLine("\nStarting training using (batch) gradient descent\n");
            lc.Train(trainData, maxEpochs, learnRate, decay);
            Console.WriteLine("\nDone\n");

            double[][] bestWts = lc.GetWeights();
            double[] bestBiases = lc.GetBiases();

            Console.WriteLine("Best weights found:");
            Matrix.ShowMatrix(bestWts, bestWts.Length, 3, true);

            Console.WriteLine("Best biases found:");
            Vector.ShowVector(bestBiases, 3, true);

            double trainAcc = lc.Accuracy(trainData);
            Console.WriteLine("Prediction accuracy on training data = " + trainAcc.ToString("F4"));

            double testAcc = lc.Accuracy(testData);
            Console.WriteLine("Prediction accuracy on test data     = " + testAcc.ToString("F4"));

            Console.WriteLine("\nEnd demo\n");
            Console.ReadLine();
        }

        static double[][] MakeDummyData(int numFeatures, int numClasses, int numRows, int seed)
        {
            Random rnd = new Random(seed); // make random wts and biases
            double[][] wts = new double[numFeatures][];
            for (int i = 0; i < numFeatures; ++i)
                wts[i] = new double[numClasses];
            double hi = 10.0;
            double lo = -10.0;
            for (int i = 0; i < numFeatures; ++i)
                for (int j = 0; j < numClasses; ++j)
                    wts[i][j] = (hi - lo) * rnd.NextDouble() + lo;
            double[] biases = new double[numClasses];
            for (int i = 0; i < numClasses; ++i)
                biases[i] = (hi - lo) * rnd.NextDouble() + lo;

            Console.WriteLine("Generating weights are: ");
            Matrix.ShowMatrix(wts, wts.Length, 2, true);
            Console.WriteLine("Generating biases are: ");
            Vector.ShowVector(biases, 2, true);

            double[][] result = new double[numRows][]; // allocate result
            for (int i = 0; i < numRows; ++i)
                result[i] = new double[numFeatures + numClasses];

            for (int i = 0; i < numRows; ++i) // create one row at a time
            {
                double[] x = new double[numFeatures]; // generate random x-values
                for (int j = 0; j < numFeatures; ++j)
                    x[j] = (hi - lo) * rnd.NextDouble() + lo;

                double[] y = new double[numClasses]; // computed outputs storage
                for (int j = 0; j < numClasses; ++j) // compute z-values
                {
                    for (int f = 0; f < numFeatures; ++f)
                        y[j] += x[f] * wts[f][j];
                    y[j] += biases[j];
                }

                // determine loc. of max (no need for 1 / 1 + e^-z)
                int maxIndex = 0;
                double maxVal = y[0];
                for (int c = 0; c < numClasses; ++c)
                {
                    if (y[c] > maxVal)
                    {
                        maxVal = y[c];
                        maxIndex = c;
                    }
                }

                for (int c = 0; c < numClasses; ++c) // convert y to 0s or 1s
                    if (c == maxIndex)
                        y[c] = 1.0;
                    else
                        y[c] = 0.0;

                int col = 0; // copy x and y into result
                for (int f = 0; f < numFeatures; ++f)
                    result[i][col++] = x[f];
                for (int c = 0; c < numClasses; ++c)
                    result[i][col++] = y[c];
            }
            return result;
        }

        static void SplitTrainTest(double[][] allData, double trainPct,
          int seed, out double[][] trainData, out double[][] testData)
        {
            Random rnd = new Random(seed);
            int totRows = allData.Length;
            int numTrainRows = (int)(totRows * trainPct); // typically 80% 
            int numTestRows = totRows - numTrainRows;
            trainData = new double[numTrainRows][];
            testData = new double[numTestRows][];

            double[][] copy = new double[allData.Length][]; // ref copy of all data
            for (int i = 0; i < copy.Length; ++i)
                copy[i] = allData[i];

            for (int i = 0; i < copy.Length; ++i) // scramble order
            {
                int r = rnd.Next(i, copy.Length); // use Fisher-Yates
                double[] tmp = copy[r];
                copy[r] = copy[i];
                copy[i] = tmp;
            }
            for (int i = 0; i < numTrainRows; ++i)
                trainData[i] = copy[i];

            for (int i = 0; i < numTestRows; ++i)
                testData[i] = copy[i + numTrainRows];
        } // MakeTrainTest
    }

}
