using System;

namespace MachineLearning.SuperevisedLearning.Classification.Machine
{
    class BolzmannMachine
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/june/test-run-restricted-boltzmann-machines-using-csharp
        BolzmannMachine()
        {
            int[][] trainData = new int[12][];
            trainData[0] = new int[] { 1, 1, 0, 0, 0, 0 };
            trainData[1] = new int[] { 0, 0, 1, 1, 0, 0 };
            //...
            trainData[11] = new int[] { 0, 0, 1, 0, 1, 1 };

            int numVisible = 6;
            int numHidden = 3;
            Machine rbm = new Machine(numVisible, numHidden);
            double learnRate = 0.01;
            int maxEpochs = 1000;
            rbm.Train(trainData, learnRate, maxEpochs);

            int[] visibles = new int[] { 1, 1, 0, 0, 0, 0 };
            int[] computedHidden = rbm.HiddenFromVis(visibles);
            Console.Write("visible = ");
            ShowVector(visibles, false);
            Console.Write("  ->  ");
            ShowVector(computedHidden, true);
        }

        private void ShowVector(int[] visibles, bool v)
        {
            throw new NotImplementedException();
        }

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
                    double probActiv = LogSig(sum); // Compute prob
                    double pr = rnd.NextDouble();  // Determine 0/1
                    if (probActiv > pr) result[h] = 1;
                    else result[h] = 0;
                }
                return result;
            }

            private double LogSig(double sum)
            {
                throw new NotImplementedException();
            }

            internal void Train(int[][] trainData, double learnRate, int maxEpochs)
            {
                throw new NotImplementedException();
            }
        }
    }
}
