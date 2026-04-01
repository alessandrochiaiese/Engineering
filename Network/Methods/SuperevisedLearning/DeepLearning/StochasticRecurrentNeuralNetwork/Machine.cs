using System;
using IntelligencBook.NeuralNetwork.Functions;

namespace IntelligencBook.NeuralNetwork.Methods.SupervisedLearning.DeepLearning.StochasticRecurrentNeuralNetwork
{
    public class Machine
    {
        public Random rnd;
        public int numVisible;
        public int numHidden;
        public int[] visValues;
        public double[] visProbs;
        public double[] visBiases;

        public int[] hidValues;
        public double[] hidProbs;
        public double[] hidBiases;
        public double[][] vhWeights;

        public Machine(int numVisible, int numHidden)
        {
            this.numVisible = numVisible;
            this.numHidden = numHidden;
        }

        public int[] HiddenFromVis(int[] visibles)
        {
            int[] result = new int[numHidden];
            for (int h = 0; h < numHidden; ++h)
            {
                double sum = 0.0;
                for (int v = 0; v < numVisible; ++v)
                    sum += visibles[v] * vhWeights[v][h];
                sum += hidBiases[h]; // Add the hidden bias
                double probActiv = ActivationFunction.LogSig(sum); // Compute prob
                double pr = rnd.NextDouble();  // Determine 0/1
                if (probActiv > pr) result[h] = 1;
                else result[h] = 0;
            }
            return result;
        }

        internal void Train(int[][] trainData, double learnRate, int maxEpochs)
        {
            throw new NotImplementedException();
        }
    }

}
