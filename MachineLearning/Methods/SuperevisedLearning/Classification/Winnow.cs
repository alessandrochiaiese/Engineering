using System;

namespace MachineLearning.SuperevisedLearning.Classification
{
    public class Winnow
    {
        private int numInput;
        private double[] weights;
        private double threshold; // to determine Y = 0 or 1
        private double alpha; // increase/decrase factor
        private static Random rnd;

        public Winnow(int numInput, int rndSeed)
        {
            this.numInput = numInput;
            this.weights = new double[numInput];
            for (int i = 0; i < weights.Length; ++i)
                weights[i] = numInput / 2.0;
            this.threshold = 1.0 * numInput;
            this.alpha = 2.0;
            rnd = new Random(rndSeed);
        }

        public int ComputeOutput(int[] xValues)
        {
            double sum = 0.0;
            for (int i = 0; i < numInput; ++i)
                sum += weights[i] * xValues[i];
            if (sum > this.threshold)
                return 1;
            else
                return 0;
        }

        public double[] Train(int[][] trainData)
        {
            int[] xValues = new int[numInput];
            int target;
            int computed;
            Matrix.Shuffle(trainData, rnd);
            for (int i = 0; i < trainData.Length; ++i)
            {
                Array.Copy(trainData[i], xValues, numInput); // get the inputs
                target = trainData[i][numInput]; // last value is target
                computed = ComputeOutput(xValues);

                if (computed == 1 && target == 0) // need to decrease weights
                {
                    for (int j = 0; j < numInput; ++j)
                    {
                        if (xValues[j] == 0) continue; // no change when xi = 0
                        weights[j] = weights[j] / alpha; // demotion
                    }
                }
                else if (computed == 0 && target == 1) // need to increase weights
                {
                    for (int j = 0; j < numInput; ++j)
                    {
                        if (xValues[j] == 0) continue; // no change when xi = 0
                        weights[j] = weights[j] * alpha; // promotion
                    }
                }
            } // each training item

            double[] result = new double[numInput]; // = number weights
            Array.Copy(this.weights, result, numInput);
            return result;
        } // Train

        public double Accuarcy(int[][] trainData)
        {
            int numCorrect = 0;
            int numWrong = 0;

            int[] xValues = new int[numInput];
            int target;
            int computed;

            for (int i = 0; i < trainData.Length; ++i)
            {
                Array.Copy(trainData[i], xValues, numInput); // get the inputs
                target = trainData[i][numInput]; // last value is target
                computed = ComputeOutput(xValues);

                if (computed == target)
                    ++numCorrect;
                else
                    ++numWrong;
            }
            return (numCorrect * 1.0) / (numCorrect + numWrong);
        }
    } // Winnow

}
