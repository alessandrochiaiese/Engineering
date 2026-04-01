using System;

namespace MachineLearning.SuperevisedLearning.Regression
{
    class LogisticGradient
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2015/march/test-run-gradient-descent-training-using-csharp
        LogisticGradient()
        {
            Console.WriteLine("Begin classification demo");
            Console.WriteLine("Demonstrating gradient descent");

            int numFeatures = 8;
            int numRows = 10000;
            int seed = 1; // Arbitrary
            double[][] allData = MakeAllData(numFeatures, numRows, seed);

            double[][] trainData;
            double[][] testData;
            MakeTrainTest(allData, 0, out trainData, out testData);
            Matrix.ShowMatrix(trainData, 3, 2, true);
            Matrix.ShowMatrix(testData, 3, 2, true);

            LogisticClassifier lc = new LogisticClassifier(numFeatures);
            int maxEpochs = 1000;
            double alpha = 0.01; // Learning rate
            double[] weights = lc.Train(trainData, maxEpochs, alpha);
            Vector.ShowVector(weights, 4, true);

            Console.WriteLine("End demo");
            Console.ReadLine();
        }
        static double[][] MakeAllData(int numFeatures, int numRows, int seed)
        {
            Random rnd = new Random(seed);
            double[] weights = new double[numFeatures + 1]; // inc. b0
            for (int i = 0; i < weights.Length; ++i)
                weights[i] = 20.0 * rnd.NextDouble() - 10.0; // [-10.0 to +10.0]

            double[][] result = new double[numRows][]; // allocate matrix
            for (int i = 0; i < numRows; ++i)
                result[i] = new double[numFeatures + 1]; // Y in last column

            for (int i = 0; i < numRows; ++i) // for each row
            {
                double z = weights[0]; // the b0 
                for (int j = 0; j < numFeatures; ++j) // each feature / column except last
                {
                    double x = 20.0 * rnd.NextDouble() - 10.0; // random X in [10.0, +10.0]
                    result[i][j] = x; // store x
                    double wx = x * weights[j + 1]; // weight * x 
                    z += wx; // accumulate to get Y
                }
                double y = 1.0 / (1.0 + Math.Exp(-z));
                if (y > 0.55)  // slight bias towards 0
                    result[i][numFeatures] = 1.0; // store y in last column
                else
                    result[i][numFeatures] = 0.0;
            }
            Console.WriteLine("Data generation weights:");
            Vector.ShowVector(weights, 4, true);

            return result;
        } // MakeAllData

        static void MakeTrainTest(double[][] allData, int seed,
          out double[][] trainData, out double[][] testData)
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
