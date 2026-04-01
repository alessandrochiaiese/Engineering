using System;

namespace MachineLearning.SuperevisedLearning
{
    class LinearDiscrimiantAnalysis
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2015/october/test-run-linear-discriminate-analysis-using-csharp
        LinearDiscrimiantAnalysis()
        {
            Console.WriteLine("Begin LDA demo");

            double[][] data = new double[8][];
            data[0] = new double[] { 1.0, 4.0, 0 };
            data[1] = new double[] { 2.0, 2.0, 0 };
            // Etc. for [2] through [6]
            data[7] = new double[] { 9.0, 8.0, 1 };
            Matrix.ShowMatrix(data, 2, true);

            double[][] w = Discriminate(data, true);
            Console.WriteLine("Discriminate is: ");
            Matrix.ShowMatrix(w, 6, true);

            double[] x = new double[] { 4.0, 5.0 };
            Console.WriteLine("Predicting class for Age Income =");
            Vector.ShowVector(x, 1);

            int c = Prediction(data, x, w);
            Console.Write("Predicted class: " + c);
            if (c == 0)
                Console.WriteLine(" (liberal)");
            else
                Console.WriteLine(" (conservative)");

            Console.WriteLine("End LDA demo");
            Console.ReadLine();
        }
        static int Prediction(double[][] data, double[] x, double[][] w)
        {
            double[][] xm = Matrix.MatrixFromVector(x);
            return Prediction(data, xm, w);
        }
        static int Prediction(double[][] data, double[][] x, double[][] w)
        {
            int dim = data[0].Length - 1; // at least 2
            double[][] wT = MatrixTranspose(w); // 1 x d
            double[][] m0 = Mean(data, 0); // d x 1
            double[][] m1 = Mean(data, 1); // d x 1
            double[][] m = MatrixAdd(m0, m1); // d x 1
            m = MatrixProduct(m, 0.5); // d x 1 
            double[][] tc = MatrixProduct(wT, m); // ((1xd)(dx1) = 1 x 1
            double[][] wTx = MatrixProduct(wT, x); // (1xd)(dx1) = 1 x 1
            if (wTx[0][0] > tc[0][0]) return 0; else return 1;
        }
        static double[][] Discriminate(double[][] data, bool unitize)
        {
            double[][] mean0 = Mean(data, 0);
            double[][] mean1 = Mean(data, 1);
            double[][] Sw = ScatterWithin(data);
            double[][] SwInv = MatrixInverse(Sw);
            double[][] diff = MatrixSubtract(mean0, mean1);
            double[][] w = MatrixProduct(SwInv, diff);
            if (unitize == true) return Unitize(w);
            else return w;
        }
        static double[][] ScatterWithin(double[][] data) { throw new NotImplementedException(); }
        static double[][] Scatter(double[][] data, int c) { throw new NotImplementedException(); }
        static double[][] Unitize(double[][] vector) { throw new NotImplementedException(); }
        // Matrix helper methods here
    }

}
