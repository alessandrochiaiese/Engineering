using System;

namespace MachineLearning.SuperevisedLearning.Classification
{
    public class ProbitClassifier
    {
        private int numFeatures; // number of indpendent variables
        private double[] weights; // b0 = constant
        private Random rnd;

        public ProbitClassifier(int numFeatures)
        {
            this.numFeatures = numFeatures;
            this.weights = new double[numFeatures + 1]; // [0] = b0 constant
                                                        //rnd = new Random(11); // gives representative demo with maxEpochs = 100
        }

        public double[] Train(double[][] trainData, int maxEpochs, int seed)
        {
            // sort 3 solutions (small error to large)
            // compute centroid 
            // if expanded better than worst, replace
            // else if reflected better than worst, replace
            // else if contracted better than worst, replace
            // else if random better than worst, replace
            // else shrink

            this.rnd = new Random(seed);

            Solution[] solutions = new Solution[3]; // best, worst, other

            // initialize to random values
            for (int i = 0; i < 3; ++i)
            {
                solutions[i] = new Solution(numFeatures);
                solutions[i].weights = RandomSolution();
                solutions[i].error = Error(trainData, solutions[i].weights);
            }

            int epoch = 0;
            while (epoch < maxEpochs)
            {
                ++epoch;
                Array.Sort(solutions); // [0] = best, [1] = other, [2] = worst
                double[] best = solutions[0].weights; // smallest error
                double[] other = solutions[1].weights;
                double[] worst = solutions[2].weights; // largest error
                                                       // consider exit if  best == worst

                double[] centroid = Centroid(other, best); // an average

                double[] expanded = Expanded(centroid, worst);
                double expandedError = Error(trainData, expanded);
                if (expandedError < solutions[2].error) // expanded better than worst?
                {
                    Array.Copy(expanded, solutions[2].weights, numFeatures + 1);
                    solutions[2].error = expandedError;
                    continue;
                }

                double[] reflected = Reflected(centroid, worst);
                double reflectedError = Error(trainData, reflected);
                if (reflectedError < solutions[2].error) // relected better than worst?
                {
                    Array.Copy(reflected, solutions[2].weights, numFeatures + 1);
                    solutions[2].error = reflectedError;
                    continue;
                }

                double[] contracted = Contracted(centroid, worst);
                double contractedError = Error(trainData, contracted);
                if (contractedError < solutions[2].error)
                {
                    Array.Copy(contracted, solutions[2].weights, numFeatures + 1);
                    solutions[2].error = contractedError;
                    continue;
                }

                // consder only every 10 epochs
                double[] randomSol = RandomSolution();
                double randomSolError = Error(trainData, randomSol);
                if (randomSolError < solutions[2].error)
                {
                    Array.Copy(randomSol, solutions[2].weights, numFeatures + 1);
                    solutions[2].error = randomSolError;
                    continue;
                }

                // couldn't find a replacement for worst so shrink
                // worst -> towards best
                for (int j = 0; j < numFeatures + 1; ++j)
                {
                    solutions[2].weights[j] = (solutions[2].weights[j] + solutions[0].weights[j]) / 2.0;
                }
                solutions[2].error = Error(trainData, solutions[2].weights);

                // other -> towards best
                for (int j = 0; j < numFeatures + 1; ++j)
                {
                    solutions[1].weights[j] = (solutions[1].weights[j] + solutions[0].weights[j]) / 2.0;
                }
                solutions[1].error = Error(trainData, solutions[1].weights);

            } // while

            // copy best weights found
            Array.Copy(solutions[0].weights, this.weights, this.numFeatures + 1);
            return this.weights;
        }

        private double[] Centroid(double[] other, double[] best) // centroid doesn't use worst
        {
            double[] result = new double[this.numFeatures + 1];
            for (int i = 0; i < result.Length; ++i)
                result[i] = (other[i] + best[i]) / 2.0;
            return result;
        }

        private double[] Reflected(double[] centroid, double[] worst)
        {
            double alpha = 1.0; // how far from centroid
            double[] result = new double[this.numFeatures + 1];
            for (int i = 0; i < result.Length; ++i)
                result[i] = centroid[i] + (alpha * (centroid[i] - worst[i]));
            //result[i] = ((1 + alpha) * centroid[i]) - (alpha * worst[i]);
            return result;
        }

        private double[] Expanded(double[] centroid, double[] worst)
        {
            double gamma = 2.0; // how far
            double[] result = new double[this.numFeatures + 1];
            for (int i = 0; i < result.Length; ++i)
                //result[i] = (gamma * reflected[i]) + ((1 - gamma) * centroid[i]);
                result[i] = centroid[i] + (gamma * (centroid[i] - worst[i]));
            return result;
        }

        private double[] Contracted(double[] centroid, double[] worst)
        {
            double rho = -0.5;
            double[] result = new double[this.numFeatures + 1];
            for (int i = 0; i < result.Length; ++i)
                //result[i] = (beta * worst[i]) + ((1 - beta) * centroid[i]);
                result[i] = centroid[i] + (rho * (centroid[i] - worst[i]));
            return result;
        }

        private double[] RandomSolution()
        {
            double[] result = new double[this.numFeatures + 1];
            double lo = -10.0;
            double hi = 10.0;
            for (int i = 0; i < result.Length; ++i)
                result[i] = (hi - lo) * rnd.NextDouble() + lo;
            return result;
        }

        private double Error(double[][] trainData, double[] weights)
        {
            // mean squared error using supplied weights
            int yIndex = trainData[0].Length - 1; // y-value (0/1) is last column
            double sumSquaredError = 0.0;
            for (int i = 0; i < trainData.Length; ++i) // each data
            {
                double[] xData = new double[numFeatures]; // no Y
                Array.Copy(trainData[i], xData, numFeatures);
                double computed = ComputeOutput(xData, weights); // ex: 0.383
                double desired = trainData[i][yIndex]; // ex: 0.0 or 1.0
                sumSquaredError += (computed - desired) * (computed - desired);
            }
            return sumSquaredError / trainData.Length;
        }

        public void SetWeights(double[] weights)
        {
            Array.Copy(weights, this.weights, weights.Length);
        }

        public double[] GetWeights()
        {
            double[] result = new double[weights.Length];
            Array.Copy(this.weights, result, weights.Length);
            return result;
        }

        public double ComputeOutput(double[] dataItem, double[] weights)
        {
            //if (xData.Length != weights.Length - 1) // tricky!
            //  throw new Exception("Bad xData in ComputeOutputs");

            double z = 0.0;

            z += weights[0]; // constant
            for (int i = 0; i < weights.Length - 1; ++i) // data might include Y
                z += (weights[i + 1] * dataItem[i]); // skip first weight
            return CumDensity(z);
        }

        private static double CumDensity(double z) // probit classification
        {
            // Abramowitz and Stegun eq. 7.1.26
            double p = 0.3275911;
            double a1 = 0.254829592;
            double a2 = -0.284496736;
            double a3 = 1.421413741;
            double a4 = -1.453152027;
            double a5 = 1.061405429;

            int sign;
            if (z < 0.0)
                sign = -1;
            else
                sign = 1;

            double x = Math.Abs(z) / Math.Sqrt(2.0);
            double t = 1.0 / (1.0 + p * x);
            double erf = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-x * x);
            return 0.5 * (1.0 + sign * erf);
        }



        public int ComputeDependent(double[] dataItem, double[] weights)
        {
            double sum = ComputeOutput(dataItem, weights);

            if (sum <= 0.5)
                return 0;
            else
                return 1;
        }

        public double Accuracy(double[][] trainData, double[] weights)
        {
            int numCorrect = 0;
            int numWrong = 0;
            int yIndex = trainData[0].Length - 1;
            for (int i = 0; i < trainData.Length; ++i)
            {
                double[] xData = new double[numFeatures]; // don't want Y
                Array.Copy(trainData[i], xData, numFeatures);
                double computed = ComputeDependent(xData, this.weights); // 0.0 or 1.0
                double desired = trainData[i][yIndex]; // 0.0 or 1.0

                //Console.WriteLine(i + " " + "Computed = " + computed + " desired = " + desired);
                if (computed == desired)
                    ++numCorrect;
                else
                    ++numWrong;
            }
            return (numCorrect * 1.0) / (numWrong + numCorrect);
        }


        private class Solution : IComparable<Solution>
        {
            public double[] weights; // a potential solution (to minimize LR bi error
            public double error;    // value of function to minimize at vector[]

            public Solution(int numFeatures)
            {
                this.weights = new double[numFeatures + 1]; // problem dim + constant b0
                this.error = 0.0;
            }

            public int CompareTo(Solution other) // low-to-high error
            {
                if (this.error < other.error)
                    return -1;
                else if (this.error > other.error)
                    return 1;
                else
                    return 0;
            }
        } // Solution   

    } // ProbitClassifier

}
