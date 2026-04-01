using IntelligencBook.MachineLearning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Algorithms.MachineLearning.Methods.RepresentationLearning.DeepLearning.DeepLearning.RecurrentNeuralNetwork
{
    class LongShortTermMemory
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2018/april/test-run-understanding-lstm-cells-using-csharp
        public LongShortTermMemory()
        {
            Console.WriteLine("\nBegin LSTM IO demo \n");

            Console.WriteLine("Creating an n=2 input, m=3 state LSTM cell");
            Console.WriteLine("Setting LSTM weights and biases to small arbitrary values \n");
            Console.WriteLine("Sending input = (1.0, 2.0) to LSTM \n");

            float[][] xt = Matrix.MatFromArray(new float[] { 1.0f, 2.0f }, 2, 1);
            float[][] h_prev = Matrix.MatFromArray(new float[] { 0.0f, 0.0f, 0.0f }, 3, 1);
            float[][] c_prev = Matrix.MatFromArray(new float[] { 0.0f, 0.0f, 0.0f }, 3, 1);

            float[][] W = Matrix.MatFromArray(new float[] { 0.01f, 0.02f, 0.03f, 0.04f, 0.05f, 0.06f }, 3, 2);

            float[][] U = Matrix.MatFromArray(new float[] { 0.07f, 0.08f, 0.09f, 0.10f, 0.11f, 0.12f, 0.13f, 0.14f, 0.15f }, 3, 3);

            float[][] b = Matrix.MatFromArray(new float[] { 0.16f, 0.17f, 0.18f }, 3, 1);

            float[][] Wf = Matrix.MatCopy(W); float[][] Wi = Matrix.MatCopy(W);
            float[][] Wo = Matrix.MatCopy(W); float[][] Wc = Matrix.MatCopy(W);

            float[][] Uf = Matrix.MatCopy(U); float[][] Ui = Matrix.MatCopy(U);
            float[][] Uo = Matrix.MatCopy(U); float[][] Uc = Matrix.MatCopy(U);

            float[][] bf = Matrix.MatCopy(b); float[][] bi = Matrix.MatCopy(b);
            float[][] bo = Matrix.MatCopy(b); float[][] bc = Matrix.MatCopy(b);

            float[][] ht, ct;
            float[][][] result;

            result = ComputeOutputs(xt, h_prev, c_prev,
              Wf, Wi, Wo, Wc, Uf, Ui, Uo, Uc, bf, bi, bo, bc);

            ht = result[0];  // output
            ct = result[1];  // new cell state

            Console.WriteLine("Output is:");
            Matrix.MatPrint(ht, 4, true);
            Console.WriteLine("New cell state is:");
            Matrix.MatPrint(ct, 4, true);

            Console.WriteLine("=====");
            Console.WriteLine("\nSending input = (3.0, 4.0) to LSTM \n");

            h_prev = Matrix.MatCopy(ht);
            c_prev = Matrix.MatCopy(ct);
            xt = Matrix.MatFromArray(new float[] { 3.0f, 4.0f }, 2, 1);

            result = ComputeOutputs(xt, h_prev, c_prev,
              Wf, Wi, Wo, Wc, Uf, Ui, Uo, Uc, bf, bi, bo, bc);

            ht = result[0];
            ct = result[1];

            Console.WriteLine("Output is:");
            Matrix.MatPrint(ht, 4, true);
            Console.WriteLine("New cell state is:");
            Matrix.MatPrint(ct, 4, true);

            Console.WriteLine("End LSTM demo ");

            Console.ReadLine();
        } // Main

        static float[][][] ComputeOutputs(float[][] xt, float[][] h_prev, float[][] c_prev,
          float[][] Wf, float[][] Wi, float[][] Wo, float[][] Wc,
          float[][] Uf, float[][] Ui, float[][] Uo, float[][] Uc,
          float[][] bf, float[][] bi, float[][] bo, float[][] bc)
        {
            float[][] ft = Matrix.MatSig(Matrix.MatSum(Matrix.MatProd(Wf, xt), Matrix.MatProd(Uf, h_prev), bf));
            float[][] it = Matrix.MatSig(Matrix.MatSum(Matrix.MatProd(Wi, xt), Matrix.MatProd(Ui, h_prev), bi));
            float[][] ot = Matrix.MatSig(Matrix.MatSum(Matrix.MatProd(Wo, xt), Matrix.MatProd(Uo, h_prev), bo));
            float[][] ct = Matrix.MatSum(Matrix.MatHada(ft, c_prev),
              Matrix.MatHada(it, Matrix.MatTanh(Matrix.MatSum(Matrix.MatProd(Wc, xt), Matrix.MatProd(Uc, h_prev), bc))));
            float[][] ht = Matrix.MatHada(ot, Matrix.MatTanh(ct));

            float[][][] result = new float[2][][];
            result[0] = Matrix.MatCopy(ht);
            result[1] = Matrix.MatCopy(ct);
            return result;
        }


    } // Program

}
