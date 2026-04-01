using IntelligencBook.MachineLearning;
using Network.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network
{
    public class DeepNet
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/august/test-run-deep-neural-network-io-using-csharp
        public static Random rnd;
        public int nInput;
        public int[] nHidden;
        public int nOutput;
        public int nLayers;

        public double[] iNodes;
        public double[][] hNodes;
        public double[] oNodes;

        public double[][] ihWeights;
        public double[][][] hhWeights;
        public double[][] hoWeights;

        public double[][] hBiases;
        public double[] oBiases;

        public DeepNet() { }

        public DeepNet(int numInput, int[] numHidden, int numOutput)
        {
            nInput = numInput;
            nHidden = numHidden;
            nOutput = numOutput;
        }

        public static int NumWeights(int numInput, int[] numHidden, int numOutput)
        {
            int ihWts = numInput * numHidden[0];
            int hhWts = 0;
            for (int j = 0; j < numHidden.Length - 1; ++j)
            {
                int rows = numHidden[j];
                int cols = numHidden[j + 1];
                hhWts += rows * cols;

                int hoWts = numHidden[numHidden.Length - 1] * numOutput;
            }
            return hhWts;
        }
        public void SetWeights(double[] wts)
        {
            int nw = NumWeights(this.nInput, this.nHidden, this.nOutput);
            if (wts.Length != nw)
                throw new Exception("Bad wts[] length in SetWeights()");
            int ptr = 0;
            for (int i = 0; i < nInput; ++i)
                for (int j = 0; j < hNodes[0].Count(); ++j)
                    ihWeights[i][j] = wts[ptr++];
            for (int h = 0; h < nLayers - 1; ++h)
                for (int j = 0; j < nHidden[h]; ++j)  // From 
                    for (int jj = 0; jj < nHidden[h + 1]; ++jj)  // To 
                        hhWeights[h][j][jj] = wts[ptr++];

            int hi = this.nLayers - 1;
            for (int j = 0; j < this.nHidden[hi]; ++j)
                for (int k = 0; k < this.nOutput; ++k)
                    hoWeights[j][k] = wts[ptr++];

            for (int h = 0; h < nLayers; ++h)
                for (int j = 0; j < this.nHidden[h]; ++j)
                    hBiases[h][j] = wts[ptr++];

            for (int k = 0; k < nOutput; ++k)
                oBiases[k] = wts[ptr++];
        }
        /*
        internal double[] Train(double[][] trainData, int maxEpochs, double learnRate, double momentum, int v)
        {
            for (int k = 0; k < nOutput; ++k)
            {
                double errorSignal = tValues[k] - oNodes[k];
                derivative = (1 - oNodes[k]) * oNodes[k];
                oSignals[k] = errorSignal * derivative;
            }

            for (int j = 0; j < nHidden[lastLayer]; ++j)
            {
                for (int k = 0; k < nOutput; ++k)
                {
                    hoGrads[j][k] = hNodes[lastLayer][j] * oSignals[k];
                }
            }

            for (int j = 0; j < nHidden[lastLayer]; ++j)
            {
                for (int k = 0; k < nOutput; ++k)
                {
                    double delta = hoGrads[j][k] * learnRate;
                    hoWeights[j][k] += delta;
                    hoWeights[j][k] += hoPrevWeightsDelta[j][k] * momentum;
                    hoPrevWeightsDelta[j][k] = delta;
                }
            }

            int lastLayer = nLayers - 1;
            for (int j = 0; j < nHidden[lastLayer]; ++j)
            {
                derivative = (1 + hNodes[lastLayer][j]) *
                    (1 - hNodes[lastLayer][j]); // For tanh
                double sum = 0.0;
                for (int k = 0; k < nOutput; ++k)
                {
                    sum += oSignals[k] * hoWeights[j][k];
                }
                hSignals[lastLayer][j] = derivative * sum;
            }
        }
        */

        public double[] ComputeOutputs(double[] xValues)
        {
            for (int i = 0; i < nInput; ++i)
                iNodes[i] = xValues[i];

            for (int h = 0; h < nLayers; ++h)
                for (int j = 0; j < nHidden[h]; ++j)
                    hNodes[h][j] = 0.0;

            for (int k = 0; k < nOutput; ++k)
                oNodes[k] = 0.0;
            for (int j = 0; j < nHidden[0]; ++j)
            {
                for (int i = 0; i < nInput; ++i)
                    hNodes[0][j] += ihWeights[i][j] * iNodes[i];
                hNodes[0][j] += hBiases[0][j];  // Add the bias
                hNodes[0][j] = Math.Tanh(hNodes[0][j]);  // Activation
            }
            for (int h = 1; h < nLayers; ++h)
            {
                for (int j = 0; j < nHidden[h]; ++j)
                {
                    for (int jj = 0; jj < nHidden[h - 1]; ++jj)
                        hNodes[h][j] += hhWeights[h - 1][jj][j] * hNodes[h - 1][jj];
                    hNodes[h][j] += hBiases[h][j];
                    hNodes[h][j] = Math.Tanh(hNodes[h][j]);
                }
            }
            for (int k = 0; k < nOutput; ++k)
            {
                for (int j = 0; j < nHidden[nLayers - 1]; ++j)
                    oNodes[k] += hoWeights[j][k] * hNodes[nLayers - 1][j];
                oNodes[k] += oBiases[k];  // Add bias 
            }
            double[] retResult = ActivationFunction.Softmax(oNodes, false);
            for (int k = 0; k < nOutput; ++k)
                oNodes[k] = retResult[k];
            return retResult;
        }

        internal void Dump(bool v)
        {
            throw new NotImplementedException();
        }

        void Test1()
        {
            Console.WriteLine("Begin deep net IO demo");
            Console.WriteLine("Creating a 2-(4-2-2)-3 deep network");
            int numInput = 2;
            int[] numHidden = new int[] { 4, 2, 2 };
            int numOutput = 3;
            DeepNet dn = new DeepNet(numInput, numHidden, numOutput);

            int nw = DeepNet.NumWeights(numInput, numHidden, numOutput);
            Console.WriteLine("Setting weights and biases to 0.01 to " + (nw / 100.0).ToString("F2"));
            double[] wts = new double[nw];
            for (int i = 0; i < wts.Length; ++i)
                wts[i] = (i + 1) * 0.01;
            dn.SetWeights(wts);

            Console.WriteLine("Computing output for [1.0, 2.0] ");
            double[] xValues = new double[] { 1.0, 2.0 };
            dn.ComputeOutputs(xValues);
            dn.Dump(false);
            Console.WriteLine("End demo");
            Console.ReadLine();
        }
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/september/test-run-deep-neural-network-training
        void Test2()
        {
            Console.WriteLine("Begin deep net demo");
            int numInput = 4;
            int[] numHidden = new int[] { 10, 10, 10 };
            int numOutput = 3;

            int numDataItems = 2000;
            Console.WriteLine("Generating " + numDataItems + " artificial training data items ");
            double[][] trainData = Matrix.MakeData(numDataItems, numInput, numHidden, numOutput, 5);
            Console.WriteLine("Done. Training data is: ");
            Matrix.ShowMatrix(trainData, 3, 2, true);

            Console.WriteLine("Creating a 4-(10,10,10)-3 DNN");
            DeepNet dn = new DeepNet(numInput, numHidden, numOutput);
            int maxEpochs = 2000;
            double learnRate = 0.001;
            double momentum = 0.01;

            double[] wts = dn.Train(trainData, maxEpochs, learnRate, momentum, 10);
            Console.WriteLine("Training complete");
            double trainError = dn.Error(trainData, false);
            double trainAcc = dn.Accuracy(trainData, false);
            Console.WriteLine("Final model MS error = " + trainError.ToString("F4"));
            Console.WriteLine("Final model accuracy = " + trainAcc.ToString("F4"));
            Console.WriteLine("End demo ");
        }

        private double Accuracy(double[][] trainData, bool v)
        {
            throw new NotImplementedException();
        }

        private double Error(double[][] trainData, bool v)
        {
            throw new NotImplementedException();
        }

        private double[] Train(double[][] trainData, int maxEpochs, double learnRate, double momentum, int v)
        {
            throw new NotImplementedException();
        }
    }
}
