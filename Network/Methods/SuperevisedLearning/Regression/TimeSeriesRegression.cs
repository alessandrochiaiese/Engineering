using IntelligencBook.MachineLearning;
using System;
namespace IntelligencBook.NeuralNetwork.Methods.SupervisedLearning.Regression
{
    class TimeSeriesRegression
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/october/test-run-time-series-regression-using-a-csharp-neural-network
        TimeSeriesRegression()
        {
            Console.WriteLine("Begin times series demo");
            Console.WriteLine("Predict airline passengers ");
            Console.WriteLine("January 1949 to December 1960 ");

            double[][] trainData = GetAirlineData();
            trainData = Matrix.Normalize(trainData);
            Console.WriteLine("Normalized training data:");
            Matrix.ShowMatrix(trainData, 5, 2, true);  // first 5 rows

            int numInput = 4; // Number predictors
            int numHidden = 12;
            int numOutput = 1; // Regression

            Console.WriteLine("Creating a {0}-{1}-{2} neural network",numInput, numHidden, numOutput);
            NeuralNetwork nn = new NeuralNetwork(numInput, numHidden, numOutput);

            int maxEpochs = 10000;
            double learnRate = 0.01;
            double[] weights = nn.Train(trainData, maxEpochs, learnRate);

            Console.WriteLine("Model weights and biases: ");
            Vector.ShowVector(weights, 2, 10, true);

            double trainAcc = nn.Accuracy(trainData, 0.30);
            Console.WriteLine("\nModel accuracy (+/- 30) on training " +
              "data = " + trainAcc.ToString("F4"));

            double[] future = new double[] { 5.08, 4.61, 3.90, 4.32 };
            double[] predicted = nn.ComputeOutputs(future);
            Console.WriteLine("January 1961 (t=145): ");
            Console.WriteLine((predicted[0] * 100).ToString("F0"));

            Console.WriteLine("End time series demo ");
            Console.ReadLine();
        }

        static double[][] GetAirlineData()
        {
            double[][] airData = new double[140][];
            airData[0] = new double[] { 112, 118, 132, 129, 121 };
            airData[1] = new double[] { 118, 132, 129, 121, 135 };
            //...
            airData[139] = new double[] { 606, 508, 461, 390, 432 };
            return airData;
        }

    }

}
