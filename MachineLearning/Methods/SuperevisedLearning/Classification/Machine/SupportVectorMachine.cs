using System;
using System.Collections.Generic;

namespace MachineLearning.SuperevisedLearning.Classification.Machine
{
    class SupportVectorMachine
    {
        //https://docs.microsoft.com/en-us/archive/msdn-magazine/2019/march/csharp-support-vector-machines-using-csharp

        public double[][] train_X { get; private set; }
        public int[] train_Y { get; private set; }

        public double gamma { get; internal set; }
        public double coef { get; internal set; }
        public double degree { get; internal set; }
        public double complexity { get; internal set; }
        public double epsilon { get; internal set; }
        public double tolerance { get; internal set; }
        public List<double[]> supportVectors { get; internal set; }
        public double[] weights { get; internal set; }
        public double bias { get; internal set; }
        public string kernelType { get; internal set; }
        public double[] alpha { get; private set; }
        public double[] errors { get; private set; }

      

        public SupportVectorMachine(double[][] train_X, int[] train_Y)
        {
            // Set up training data
            SetTrainingData();

            // Create SVM object, set parameters
            var svm = new SupportVectorMachine("poly", 0);
            svm.gamma = 1.0;
            svm.coef = 0.0;
            svm.degree = 2;
            svm.complexity = 1.0;
            svm.epsilon = 0.001;
            svm.tolerance = 0.001;
            int maxIter = 1000;

            // Train the SVM
            int iter = svm.Train(train_X, train_Y, maxIter);

            // Display SVM properties
            foreach (double[] vec in svm.supportVectors)
            {
                for (int i = 0; i < vec.Length; ++i)
                    Console.Write(vec[i].ToString("F1") + "  ");
                Console.WriteLine("");
            }
            for (int i = 0; i < svm.weights.Length; ++i)
                Console.Write(svm.weights[i].ToString("F6") + " ");
            Console.WriteLine("");
            Console.WriteLine("Bias = " + svm.bias.ToString("F6") + "\n");

            // Use trained SVM to make a prediction
            double[] unknown = new double[] { 3, 5, 7 };
            double predDecVal = svm.ComputeDecision(unknown);
            Console.WriteLine("Predicted value for (3.0 5.0 7.0) = " +
              predDecVal.ToString("F3"));
            int predLabel = Math.Sign(predDecVal);
            Console.WriteLine("Predicted label for (3.0 5.0 7.0) = " +
              predLabel);
        }
        // All member fields are declared public
        public SupportVectorMachine(string kernelType, int seed)
        { }
        public void SetTrainingData()
        {
            double[][] train_X = new double[8][] {
                  new double[] { 4, 5, 7 },
                  new double[] { 8, 9, 10 },
                  new double[] { 11, 12, 13 },
                  new double[] { 14, 15, 16 },
                  new double[] { 17, 18, 19 },
                  new double[] { 20, 21, 22 },
                  new double[] { 23, 24, 25 },
                  new double[] { 26, 27, 28 }  };
            int[] train_y = new int[8] { -1, -1, -1, -1, 1, 1, 1, 1 };
        }

        //The polynomial kernel
        public double PolyKernel(double[] v1, double[] v2)
        {
            double sum = 0.0;
            for (int i = 0; i < v1.Length; ++i)
                sum += v1[i] * v2[i];
            double z = this.gamma * sum + this.coef;
            return Math.Pow(z, this.degree);
        }

        //Radial Basis Function (RBF) kernel
        public double RbfKernel(double[] v1, double[] v2)
        {
            double sum = 0.0;
            for (int i = 0; i < v1.Length; ++i)
                sum += (v1[i] - v2[i]) * (v1[i] - v2[i]);
            return Math.Exp(-this.gamma * sum);
        }
        public double ComputeDecision(double[] input) => throw new NotImplementedException();
        public int Train(double[][] X_matrix, int[] y_vector, int maxIter)
        {
            int N = X_matrix.Length;
            this.alpha = new double[N];
            this.errors = new double[N];
            int numChanged = 0;
            bool examineAll = true;
            int iter = 0;
            while (iter < maxIter && numChanged > 0 || examineAll == true)
            {
                ++iter;
                numChanged = 0;
                if (examineAll == true)
                {
                    for (int i = 0; i < N; ++i)
                        numChanged += ExamineExample(i, X_matrix, y_vector);
                }
                else
                {
                    for (int i = 0; i < N; ++i)
                        if (this.alpha[i] != 0 && this.alpha[i] !=
                          this.complexity)
                            numChanged += ExamineExample(i, X_matrix, y_vector);
                }
                if (examineAll == true)
                    examineAll = false;
                else if (numChanged == 0)
                    examineAll = true;
            } // While
            List<int> indices = new List<int>();  // support vectors
            for (int i = 0; i < N; ++i)
            {
                // Only store vectors with Lagrange multipliers > 0
                if (this.alpha[i] > 0) indices.Add(i);
            }
            int num_supp_vectors = indices.Count;
            this.weights = new double[num_supp_vectors];
            for (int i = 0; i < num_supp_vectors; ++i)
            {
                int j = indices[i];
                this.supportVectors.Add(X_matrix[j]);
                this.weights[i] = this.alpha[j] * y_vector[j];
            }
            this.bias = -1 * this.bias;
            return iter;
        }

        private void Add(double[] v)
        {
            throw new NotImplementedException();
        }

        public double Accuracy(double[][] X_matrix, int[] y_vector) { throw new NotImplementedException(); }
        private bool TakeStep(int i1, int i2, double[][] X_matrix, int[] y_vector) { throw new NotImplementedException(); }
        private int ExamineExample(int i2, double[][] X_matrix, int[] y_vector) { throw new NotImplementedException(); }
        private double ComputeAll(double[] vector, double[][] X_matrix, int[] y_vector) { throw new NotImplementedException(); }

        void SupportVectorMachineTest()
        {

            // Set up training data
            double[][] train_X = new double[8][] {
                    new double[] { 4,5,7 },
                    new double[] { 8,9,10 },
                    new double[] { 11,12,13 },
                    new double[] { 14,15,16 },
                    new double[] { 17,18,19 },
                    new double[] { 20,21,22 },
                    new double[] { 23,24,25 },
                    new double[] { 26,27,28 }  };
            int[] train_y = new int[8] { -1, -1, -1, -1, 1, 1, 1, 1 };

            // Create SVM object, set parameters
            var svm = new SupportVectorMachine("poly", 0);
            svm.gamma = 1.0;
            svm.coef = 0.0;
            svm.degree = 2;
            svm.complexity = 1.0;
            svm.epsilon = 0.001;
            svm.tolerance = 0.001;
            int maxIter = 1000;
            // Train the SVM
            int iter = svm.Train(train_X, train_y, maxIter);

            // Display SVM properties
            foreach (double[] vec in svm.supportVectors)
            {
                for (int i = 0; i < vec.Length; ++i)
                    Console.Write(vec[i].ToString("F1") + "  ");
                Console.WriteLine("");
            }
            for (int i = 0; i < svm.weights.Length; ++i)
                Console.Write(svm.weights[i].ToString("F6") + " ");
            Console.WriteLine("");
            Console.WriteLine("Bias = " + svm.bias.ToString("F6") + "\n");

            // Use trained SVM to make a prediction
            double[] unknown = new double[] { 3, 5, 7 };
            double predDecVal = svm.ComputeDecision(unknown);
            Console.WriteLine("Predicted value for (3.0 5.0 7.0) = " +
                predDecVal.ToString("F3"));
            int predLabel = Math.Sign(predDecVal);
            Console.WriteLine("Predicted label for (3.0 5.0 7.0) = " + predLabel);

        }
    }

}
