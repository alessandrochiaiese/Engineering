using System;

namespace IntelligencBook.NeuralNetwork.Methods.SupervisedLearning.DeepLearning.StochasticRecurrentNeuralNetwork
{
    class BolzmannMachine
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/june/test-run-restricted-boltzmann-machines-using-csharp
        BolzmannMachine(int[][] trainData)
        {
            /*int[][] trainData = new int[12][];
            trainData[0] = new int[] { 1, 1, 0, 0, 0, 0 };
            trainData[1] = new int[] { 0, 0, 1, 1, 0, 0 };
            //...
            trainData[11] = new int[] { 0, 0, 1, 0, 1, 1 };
            */
            int numVisible = 6;
            int numHidden = 3;
            Machine rbm = new Machine(numVisible, numHidden);
            double learnRate = 0.01;
            int maxEpochs = 1000;
            rbm.Train(trainData, learnRate, maxEpochs);

            int[] visibles = new int[] { 1, 1, 0, 0, 0, 0 };
            int[] computedHidden = rbm.HiddenFromVis(visibles);
            Console.Write("visible = ");
            Vector.ShowVector(visibles, false);
            Console.Write("  ->  ");
            Vector.ShowVector(computedHidden, true);
        }        
    }
}
