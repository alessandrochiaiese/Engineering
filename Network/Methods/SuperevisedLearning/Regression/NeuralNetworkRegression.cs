using IntelligencBook.MachineLearning;
using System;
 
namespace IntelligencBook.NeuralNetwork.Methods.SupervisedLearning.Regression
{
    class NeuralNetworkRegression
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2016/march/test-run-neural-network-regression
        NeuralNetworkRegression()
        {
            Console.WriteLine("Begin NN regression demo");
            Console.WriteLine("Goal is to predict sin(x)");

            // Create training data
            int numItems = 80;

            double[][] trainData = new double[numItems][];

            Random rnd = new Random(1);
            for (int i = 0; i < numItems; ++i)
            {
                double x = 6.4 * rnd.NextDouble();
                double sx = Math.Sin(x);
                trainData[i] = new double[] { x, sx };
            }

            // Create neural network
            int numInput = 1;
            int numHidden = 12;
            int numOutput = 1;
            int rndSeed = 0;
            NeuralNetwork nn = new NeuralNetwork(numInput, numHidden, numOutput, rndSeed);

            // Train neural network
            int maxEpochs = 10000;
            double learnRate = 0.005;
            double momentum = 0.001;

            double[] weights = nn.Train(trainData, maxEpochs, learnRate, momentum);
            Vector.ShowVector(weights, 4, 8, true);

            // Evaluate neural network
            double[] y = nn.ComputeOutputs(new double[] { Math.PI });
            Console.WriteLine("Predicted =  " + y[0]);
            y = nn.ComputeOutputs(new double[] { Math.PI / 2 });
            Console.WriteLine("Predicted =  " + y[0]);
            y = nn.ComputeOutputs(new double[] { 3 * Math.PI / 2.0 });
            Console.WriteLine("Predicted = " + y[0]);
            y = nn.ComputeOutputs(new double[] { 6 * Math.PI });
            Console.WriteLine("Predicted =  " + y[0]);
            Console.WriteLine("End demo");
            Console.ReadLine();
        }

    }
   
}
