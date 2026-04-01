using Network.Functions;
using System;

namespace Network.Layers.FeedForward
{
    class RadialBasisNetwork
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2013/december/test-run-radial-basis-function-network-training
        public int ni;  // num input nodes
        public int nh;  // num hidden nodes
        public int no;  // num output nodes

        public double[] iNodes;
        public double[] hNodes;
        public double[] oNodes;

        public double[][] centroids;
        public double[] widths;

        public double[][] weights;  // hidden-to-output weights
        public double[] biases;

        public RadialBasisNetwork(int numInput, int numHidden, int numOutput)
        {
            this.ni = numInput;
            this.nh = numHidden;
            this.no = numOutput;

            this.iNodes = new double[numInput];
            this.hNodes = new double[numHidden];
            this.oNodes = new double[numOutput];

            this.centroids = MakeMatrix(numHidden, numInput);
            this.widths = new double[numHidden];

            this.weights = MakeMatrix(numHidden, numOutput);
            this.biases = new double[numOutput];
        } // ctor

        private static double[][] MakeMatrix(int rows, int cols)
        {
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols];
            return result;
        }

        // ---------------------------------------------------------

        public void SetCentroids(double[][] centroids)
        {
            for (int j = 0; j < this.nh; ++j)
                for (int i = 0; i < this.ni; ++i)
                    this.centroids[j][i] = centroids[j][i];
        }

        public void SetWidths(double[] widths)
        {
            for (int j = 0; j < this.nh; ++j)
                this.widths[j] = widths[j];
        }

        public void SetWeights(double[][] weights)
        {
            for (int j = 0; j < this.nh; ++j)
                for (int k = 0; k < this.no; ++k)
                    this.weights[j][k] = weights[j][k];
        }

        public void SetBiases(double[] biases)
        {
            for (int k = 0; k < this.no; ++k)
                this.biases[k] = biases[k];
        }

        // ---------------------------------------------------------

        public double[] ComputeOutputs(double[] xValues)
        {
            for (int i = 0; i < this.ni; ++i)  // copy inputs into Net
                this.iNodes[i] = xValues[i];

            for (int j = 0; j < this.nh; ++j) // each hidden node
            {
                double sum = 0.0;
                for (int i = 0; i < this.ni; ++i)
                    sum += (iNodes[i] - centroids[j][i]) * (iNodes[i] - centroids[j][i]);

                double z = sum / (2.0 * widths[j] * widths[j]);
                this.hNodes[j] = Math.Exp(-z);
            }

            for (int k = 0; k < this.no; ++k)
                this.oNodes[k] = 0.0;

            for (int k = 0; k < this.no; ++k)
                for (int j = 0; j < this.nh; ++j)
                    this.oNodes[k] += this.hNodes[j] * this.weights[j][k];

            for (int k = 0; k < this.no; ++k)
                this.oNodes[k] += this.biases[k];

            Console.WriteLine("\nPre-softmax output:");
            ShowVector(this.oNodes, 4, 8);

            this.oNodes = ActivationFunction.Softmax(this.oNodes, false);

            double[] result = new double[this.no];
            for (int k = 0; k < this.no; ++k)
                result[k] = this.oNodes[k];
            return result;
        }
        public static void ShowVector(double[] v, int dec, int w)
        {
            for (int i = 0; i < v.Length; ++i)
                Console.Write(v[i].ToString("F" + dec).PadLeft(w));
            Console.WriteLine("");
        }

        //public static double RadialBasis(double[] x, double[] u, double s)
        //{
        //  int n = x.Length;
        //  double sum = 0.0;
        //  for (int i = 0; i < n; ++i)
        //    sum += (x[i] - u[i]) * (x[i] - u[i]);  // squared norm
        //  return Math.Exp(-sum / (2 * s * s));
        //}

        void Test()
        {
            Console.WriteLine("\nBegin Radial Net IO demo\n");

            //double[] x = new double[] { 3, 7, 2 };
            //double[] u = new double[] { 1, 4, 2 };
            //double s = 1.5;
            //double rbf = RadialBasis(x, u, s);
            //Console.WriteLine(rbf);
            //Console.ReadLine();

            Console.WriteLine("Creating a 3-4-2 radial net");
            RadialBasisNetwork rn = new RadialBasisNetwork(3, 4, 2);

            double[][] centroids = new double[4][];
            centroids[0] = new double[] { -3.0, -3.5, -3.8 };
            centroids[1] = new double[] { -1.0, -1.5, -1.8 };
            centroids[2] = new double[] { 2.0, 2.5, 2.8 };
            centroids[3] = new double[] { 4.0, 4.5, 4.8 };

            double[] widths = new double[4] { 2.22, 3.33, 4.44, 5.55 };

            double[][] weights = new double[4][];
            weights[0] = new double[2] { 5.0, -5.1 };
            weights[1] = new double[2] { -5.2, 5.3 };
            weights[2] = new double[2] { -5.4, 5.5 };
            weights[3] = new double[2] { 5.6, -5.7 };

            double[] biases = new double[2] { 7.0, 7.1 };

            Console.WriteLine("Setting centroids, widths," +
                   " weights, biases");
            Console.WriteLine("Setting input = (1.0," +
             " -2.0, 3.0)");


            rn.SetCentroids(centroids);
            rn.SetWidths(widths);
            rn.SetWeights(weights);
            rn.SetBiases(biases);

            double[] xValues = new double[3] { 1.0, -2.0, 3.0 };

            double[] yValues = rn.ComputeOutputs(xValues);
            Console.WriteLine("\nFinal computed output: ");
            RadialBasisNetwork.ShowVector(yValues, 4, 8);


            Console.WriteLine("\nEnd RBF net IO demo ");
            Console.ReadLine();
        }
    }

}
