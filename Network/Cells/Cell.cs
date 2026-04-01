using IntelligencBook.MachineLearning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Cells
{
    class Cell
    {
        public Cell(string method)
        {

            switch (method.ToUpper())
            {
                case "rnn":
                    break;
                case "birnn":
                    break;
                case "lstm":
                    break;
                case "bilstm":
                    break;
                case "treelstm":
                    break;
                case "gru":
                    break;
                default:
                    break;
            }

        }
        public class ReccurentNeuralNetwork
        {
            public ReccurentNeuralNetwork() { }
            public double[][] RNN(double[][] xt)
            {
                double[][] output = new double[][] { };
                for (int i = 0; i <= xt.Length; i++)
                {
                    double[] h_prev = new double[xt[i].Length];
                    h_prev = new double[] { 0, };
                    output[i] = RNN(xt[i], h_prev);
                }
                return output;
            }
            public double[] RNN(double[] xt, double[] h_prev) => Matrix.Tanh(h_prev.Concat(xt).ToArray());
            public static void FeedForward(double[] xt, double[] h_prev, double[] bias, out double[] yt, out double[] h_next, double[] W, double[] V, double[] U, double[] b)
            {
                h_next = Matrix.Tanh(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(U, xt),
                    Matrix.elementwise_multiplication(V, h_prev),
                    bias));
                yt = Matrix.Tanh(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(W, h_next),
                    bias));
            }
            public static void BackPropagation()
            {

            }

        }
        public class LongShortTermMemory
        {
            public static void LSTM(double[][] xt, double[][] weights)
            {
                double[] h_prev = new double[xt.Length];
                double[] c_prev = new double[xt.Length];
                h_prev = new double[] { 0, };
                c_prev = new double[] { 0, };
                for (int i = 0; i <= xt.Length; i++)
                {
                    double[] h_next = new double[xt[i].Length];
                    double[] c_next = new double[xt[i].Length];
                    FeedFarward(xt[i], h_prev, c_prev, out h_next, out c_next, weights[i]);
                    h_prev = h_next;
                    c_prev = c_next;
                }
            }
            public static void FeedFarward(double[] xt, double[] h_prev, double[] c_prev, out double[] c_next, out double[] h_next, double[] weights)
            {
                double[] concating = h_prev.Concat(xt).ToArray();
                double[] concating_sigmoid = Matrix.Sigmoid(concating);
                double[] concating_tanh = Matrix.Tanh(concating);

                double[] candidate = concating_tanh;
                double[] forget_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                double[] input_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                double[] output_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                c_next = Matrix.elementwise_addition(Matrix.elementwise_multiplication(forget_gate_out, c_prev),
                                    Matrix.elementwise_multiplication(input_gate_out, candidate));
                h_next = Matrix.elementwise_multiplication(output_gate_out, Matrix.Tanh(c_next));//h_next softmax?
            }
            public static void LSTM()
            {
                Console.WriteLine("\nBegin LSTM IO demo \n");

                Console.WriteLine("Creating an n=2 input, m=3 state LSTM cell");
                Console.WriteLine("Setting LSTM weights and biases to small arbitrary values \n");
                Console.WriteLine("Sending input = (1.0, 2.0) to LSTM \n");

                Matrix xt = new Matrix(Matrix.Create(new double[] { 1.0, 2.0 }, 2, 1));
                Matrix h_prev = new Matrix(Matrix.Create(new double[] { 0.0, 0.0, 0.0 }, 3, 1));
                Matrix c_prev = new Matrix(Matrix.Create(new double[] { 0.0, 0.0, 0.0 }, 3, 1));

                Matrix W = new Matrix(Matrix.Create(new double[] { 0.01, 0.02, 0.03, 0.04, 0.05, 0.06 }, 3, 2));

                Matrix U = new Matrix(Matrix.Create(new double[] { 0.07, 0.08, 0.09, 0.10, 0.11, 0.12, 0.13, 0.14, 0.15 }, 3, 3));

                Matrix b = new Matrix(Matrix.Create(new double[] { 0.16, 0.17, 0.18 }, 3, 1));

                Matrix ht, ct;
                double[][][] result;

                result = FeedFarward(xt, h_prev, c_prev, W, U, b);

                ht = new Matrix(result[0]);  // output
                ct = new Matrix(result[1]);  // new cell state

                Console.WriteLine("Output is:");
                Matrix.Show(ht.Value, 4, true);
                Console.WriteLine("New cell state is:");
                Matrix.Show(ct.Value, 4, true);

                Console.WriteLine("=====");
                Console.WriteLine("\nSending input = (3.0, 4.0) to LSTM \n");

                h_prev = new Matrix(Matrix.Create(ht));
                c_prev = new Matrix(Matrix.Create(ct));
                xt = new Matrix(Matrix.Create(new double[] { 3.0f, 4.0f }, 2, 1));

                result = FeedFarward(xt, h_prev, c_prev, W, U, b);

                ht = new Matrix(result[0]);
                ct = new Matrix(result[1]);

                Console.WriteLine("Output is:");
                Matrix.Show(ht.Value, 4, true);
                Console.WriteLine("New cell state is:");
                Matrix.Show(ct.Value, 4, true);

                Console.WriteLine("End LSTM demo ");

                Console.ReadLine();
            } // Main 
            public static double[][][] FeedFarward(Matrix xt, Matrix h_prev, Matrix c_prev, Matrix W, Matrix U, Matrix b)
            {

                Matrix Wf = new Matrix(W); Matrix Wi = new Matrix(W);
                Matrix Wo = new Matrix(W); Matrix Wc = new Matrix(W);

                Matrix Uf = new Matrix(U); Matrix Ui = new Matrix(U);
                Matrix Uo = new Matrix(U); Matrix Uc = new Matrix(U);

                Matrix bf = new Matrix(b); Matrix bi = new Matrix(b);
                Matrix bo = new Matrix(b); Matrix bc = new Matrix(b);

                Matrix ft = new Matrix(Matrix.Sigmoid(Wf * xt + Uf * h_prev + bf));
                Matrix it = new Matrix(Matrix.Sigmoid(Wi * xt + Ui * h_prev + bi));
                Matrix ot = new Matrix(Matrix.Sigmoid(Wo * xt + Uo * h_prev + bo));

                Matrix ct = new Matrix(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(ft, c_prev),
                    Matrix.elementwise_multiplication(it, new Matrix(Matrix.Tanh(Wc * xt + Uc * h_prev + bc)))));
                Matrix ht = new Matrix(Matrix.elementwise_multiplication(
                    ot, new Matrix(Matrix.Tanh(ct))));

                double[][][] result = new double[2][][];
                result[0] = Matrix.Create(ht);
                result[1] = Matrix.Create(ct);
                return result;
            }
            public static void BackPropagation()
            {

            }
        }
        public class GatedReccurrentNetwork
        {
            public GatedReccurrentNetwork() { }
            static void GRU(double[][] xt, double[][] weights, double[] bias)
            {
                double[] h_prev = new double[xt.Length];
                h_prev = new double[] { 0, };
                for (int i = 0; i <= xt.Length; i++)
                {
                    double[] h_next = new double[xt[i].Length];
                    FeedFarward(xt[i], h_prev, weights[i], bias, out h_next);
                    h_prev = h_next;
                }
            }
            public static void FeedFarward(double[] xt, double[] h_prev, double[] weights, double[] bias, out double[] h_next)
            {
                double[] concating = h_prev.Concat(xt).ToArray();

                double[] zt = Matrix.Sigmoid(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(weights, h_prev),
                    Matrix.elementwise_multiplication(weights, xt),
                    bias));
                double[] rt = Matrix.Sigmoid(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(weights, h_prev),
                    Matrix.elementwise_multiplication(weights, xt),
                    bias));
                double[] ht = Matrix.Tanh(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(weights, Matrix.elementwise_multiplication(rt, concating)),
                    bias));
                h_next = Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(
                        Matrix.elementwise_sottration(Matrix.Create((double)1, zt.Length), zt), h_prev),
                    Matrix.elementwise_multiplication(zt, ht));
            }
            public static void BackPropagation()
            {

            }
            //public static double[][][] FeedFarward(Matrix xt, Matrix h_prev, out Matrix h_next, Matrix W, Matrix b) { }
        }
        public class BiDirectionalLongShortTermMemory { }
        public class TreeLongShortTermMemory
        {
            public static void LSTM(double[][] xt, double[][] weights)
            {
                double[][] h_prev = new double[xt.Length][];
                double[] c_prev = new double[xt.Length];
                h_prev = new double[][] { };
                c_prev = new double[] { 0, };
                for (int i = 0; i <= xt.Length; i++)
                {
                    double[] h_next = new double[xt[i].Length];
                    double[] c_next = new double[xt[i].Length];
                    FeedFarward(xt[i], h_prev, c_prev, out c_next, out h_next, weights[i]);
                    h_prev = h_next;
                    c_prev = c_next;
                }
            }
            public static void FeedFarward(double[] xt, double[][] h_prev, double[] c_prev, out double[] c_next, out double[] h_next, double[] weights)
            {
                double[] concating = ActivationFunction.logistic_funciton(h_prev).Concat(xt).ToArray();
                double[] concating_sigmoid = Matrix.Sigmoid(concating);
                double[] concating_tanh = Matrix.Tanh(concating);

                double[] candidate = concating_tanh;
                double[] forget_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                double[] input_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                double[] output_gate_out = Matrix.elementwise_multiplication(weights, concating_sigmoid);
                c_next = Matrix.elementwise_addition(Matrix.elementwise_multiplication(forget_gate_out, c_prev),
                                    Matrix.elementwise_multiplication(input_gate_out, candidate));
                h_next = Matrix.elementwise_multiplication(output_gate_out, Matrix.Tanh(c_next));//h_next softmax?
            }
            public static void TREELSTM() { }
            public static double[][][] FeedFarward(Matrix xt, Matrix h_prev, Matrix c_prev, Matrix W, Matrix U, Matrix b)
            {

                Matrix Wf = new Matrix(W); Matrix Wi = new Matrix(W);
                Matrix Wo = new Matrix(W); Matrix Wc = new Matrix(W);

                Matrix Uf = new Matrix(U); Matrix Ui = new Matrix(U);
                Matrix Uo = new Matrix(U); Matrix Uc = new Matrix(U);

                Matrix bf = new Matrix(b); Matrix bi = new Matrix(b);
                Matrix bo = new Matrix(b); Matrix bc = new Matrix(b);

                Matrix ft = new Matrix(Matrix.Sigmoid(Wf * xt + Uf * h_prev + bf));
                Matrix it = new Matrix(Matrix.Sigmoid(Wi * xt + Ui * h_prev + bi));
                Matrix ot = new Matrix(Matrix.Sigmoid(Wo * xt + Uo * h_prev + bo));

                Matrix ct = new Matrix(Matrix.elementwise_addition(
                    Matrix.elementwise_multiplication(ft, c_prev),
                    Matrix.elementwise_multiplication(it, new Matrix(Matrix.Tanh(Wc * xt + Uc * h_prev + bc)))));
                Matrix ht = new Matrix(Matrix.elementwise_multiplication(
                    ot, new Matrix(Matrix.Tanh(ct))));

                double[][][] result = new double[2][][];
                result[0] = Matrix.Create(ht);
                result[1] = Matrix.Create(ct);
                return result;
            }
            public static void BackPropagation()
            {

            }
        }
    }
}
