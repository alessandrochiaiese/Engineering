using System;

namespace MachineLearning.SuperevisedLearning.Classification
{
    class ProbitBinaryClassification
    {
        ProbitBinaryClassification()
        {
            Console.WriteLine("\nBegin Probit Binary Classification demo");
            Console.WriteLine("Goal is to predict death (0 = false, 1 = true)");

            double[][] data = new double[30][];
            data[0] = new double[] { 48, +1, 4.40, 0 };
            data[1] = new double[] { 60, -1, 7.89, 1 };
            data[2] = new double[] { 51, -1, 3.48, 0 };
            data[3] = new double[] { 66, -1, 8.41, 1 };
            data[4] = new double[] { 40, +1, 3.05, 0 };
            data[5] = new double[] { 44, +1, 4.56, 0 };
            data[6] = new double[] { 80, -1, 6.91, 1 };
            data[7] = new double[] { 52, -1, 5.69, 0 };
            data[8] = new double[] { 56, -1, 4.01, 0 };
            data[9] = new double[] { 55, -1, 4.48, 0 };
            data[10] = new double[] { 72, +1, 5.97, 0 };
            data[11] = new double[] { 57, -1, 6.71, 1 };
            data[12] = new double[] { 50, -1, 6.40, 0 };
            data[13] = new double[] { 80, -1, 6.67, 1 };
            data[14] = new double[] { 69, +1, 5.79, 0 };
            data[15] = new double[] { 39, -1, 5.42, 0 };
            data[16] = new double[] { 68, -1, 7.61, 1 };
            data[17] = new double[] { 47, +1, 3.24, 0 };
            data[18] = new double[] { 45, +1, 4.29, 0 };
            data[19] = new double[] { 79, +1, 7.44, 1 };
            data[20] = new double[] { 44, -1, 2.55, 0 };
            data[21] = new double[] { 52, +1, 3.71, 0 };
            data[22] = new double[] { 80, +1, 7.56, 1 };
            data[23] = new double[] { 76, -1, 7.80, 1 };
            data[24] = new double[] { 51, -1, 5.94, 0 };
            data[25] = new double[] { 46, +1, 5.52, 0 };
            data[26] = new double[] { 48, -1, 3.25, 0 };
            data[27] = new double[] { 58, +1, 4.71, 0 };
            data[28] = new double[] { 44, +1, 2.52, 0 };
            data[29] = new double[] { 68, -1, 8.38, 1 };

            Console.WriteLine("\nRaw data: \n");
            Console.WriteLine("       Age       Sex      Kidney   Died");
            Console.WriteLine("=======================================");
            Matrix.ShowMatrix(data, 5, 2, true);

            Console.WriteLine("Normalizing age and kidney data");
            int[] columns = new int[] { 0, 2 };
            double[][] means = Matrix.Normalize(data, columns); // normalize, save means & stdDevs
            Console.WriteLine("Done");

            Console.WriteLine("\nNormalized data: \n");
            Matrix.ShowMatrix(data, 5, 2, true);

            Console.WriteLine("Creating train (80%) and test (20%) matrices");
            double[][] trainData;
            double[][] testData;
            MakeTrainTest(data, 0, out trainData, out testData);
            Console.WriteLine("Done");

            Console.WriteLine("\nNormalized training data: \n");
            Matrix.ShowMatrix(trainData, 3, 2, true);

            //Console.WriteLine("\nFirst 3 rows and last row of normalized test data: \n");
            //ShowData(testData, 3, 2, true);

            int numFeatures = 3; // number of x values (age, sex, kidney)
            Console.WriteLine("Creating probit binary classifier");
            ProbitClassifier pc = new ProbitClassifier(numFeatures); //

            int maxEpochs = 100; // 100 gives a representative demo
            Console.WriteLine("Setting maxEpochs = " + maxEpochs);
            Console.WriteLine("Starting training");
            //double[] bestWeights = pc.Train(trainData, maxEpochs);
            double[] bestWeights = pc.Train(trainData, maxEpochs, 0);
            Console.WriteLine("Training complete");

            Console.WriteLine("\nBest weights found:");
            Vector.ShowVector(bestWeights, 4, true);

            double trainAccuracy = pc.Accuracy(trainData, bestWeights);
            Console.WriteLine("Prediction accuracy on training data = " + trainAccuracy.ToString("F4"));

            double testAccuracy = pc.Accuracy(testData, bestWeights);
            Console.WriteLine("Prediction accuracy on test data = " + testAccuracy.ToString("F4"));

            //double[] unknownNormalized = new double[] { 0.25, -1.0, 0.50 }; // slightly older, male, higher kidney
            //int died = pc.ComputeDependent(unknownNormalized, bestWeights);
            //if (died == 0)
            //  Console.WriteLine("Predict survive");
            //else if (died == 1)
            //  Console.WriteLine("Predict die");

            Console.WriteLine("\nEnd probit binary classification demo\n");
            Console.ReadLine();
        }

        static void MakeTrainTest(double[][] allData, int seed, out double[][] trainData, out double[][] testData)
        {
            Random rnd = new Random(seed);
            int totRows = allData.Length;
            int numTrainRows = (int)(totRows * 0.80); // 80% hard-coded
            int numTestRows = totRows - numTrainRows;
            trainData = new double[numTrainRows][];
            testData = new double[numTestRows][];

            double[][] copy = new double[allData.Length][]; // ref copy of all data
            for (int i = 0; i < copy.Length; ++i)
                copy[i] = allData[i];

            for (int i = 0; i < copy.Length; ++i) // scramble order
            {
                int r = rnd.Next(i, copy.Length);
                double[] tmp = copy[r];
                copy[r] = copy[i];
                copy[i] = tmp;
            }
            for (int i = 0; i < numTrainRows; ++i)
                trainData[i] = copy[i];

            for (int i = 0; i < numTestRows; ++i)
                testData[i] = copy[i + numTrainRows];
        } // MakeTrainTest

        static double CumDensity(double z)
        {
            // aka Phi(z)
            // Abramowitz and Stegun eq. 7.1.26
            double p = 0.3275911;
            double a1 = 0.254829592;
            double a2 = -0.284496736;
            double a3 = 1.421413741;
            double a4 = -1.453152027;
            double a5 = 1.061405429;

            int sign;
            if (z < 0.0)
                sign = -1;
            else
                sign = 1;

            double x = Math.Abs(z) / Math.Sqrt(2.0);
            double t = 1.0 / (1.0 + p * x);
            double erf = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-x * x);
            return 0.5 * (1.0 + (sign * erf));
        }
    }

}
