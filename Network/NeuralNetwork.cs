using MachineLearning;
using Network.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace Network
{


    /// <summary>
    /// 
    /// Neural Network that can solve some problems:
    /// --> HandWrittenDigit
    /// --> Iris
    /// --> Sine
    /// --> XOR
    /// 
    /// Graphically:
    /// 
    /// INPUT   |   HIDDEN  |   HIDDEN  |   OUTPUT  
    /// (i1)    |           |           |   
    ///         |   (h11)   |   (h21)   |   (o1)
    /// (i2)    |           |           |   
    ///         |   (h12)   |   (h22)   |   (o2)
    /// (i3)    |           |           |     
    /// 
    /// </summary>
    partial class NeuralNetwork
    {
        private readonly double _learningRate;
        private Matrix _weightHiddenOutput;
        private Matrix _weightInputHidden;

        public NeuralNetwork(int numberOfInputNodes, int numberOfHiddenNodes, int numberOfOutputNodes, double learningRate)
        {
            _learningRate = learningRate;

            _weightInputHidden = new Matrix(Matrix.MakeMatrix(numberOfHiddenNodes, numberOfInputNodes));
            _weightHiddenOutput = new Matrix(Matrix.MakeMatrix(numberOfOutputNodes, numberOfHiddenNodes));

            RandomizeWeights();
        }

        private void RandomizeWeights()
        {
            var rnd = new Random();

            //distribute -0.5 to 0.5.
            _weightHiddenOutput.Initialize(() => rnd.NextDouble() - 0.5);
            _weightInputHidden.Initialize(() => rnd.NextDouble() - 0.5);
        }

        public void Train(double[] inputs, double[] targets)
        {
            var inputSignals = ConvertToMatrix(inputs);
            var targetSignals = ConvertToMatrix(targets);

            var hiddenOutputs = Sigmoid(_weightInputHidden * inputSignals);
            var finalOutputs = Sigmoid(_weightHiddenOutput * hiddenOutputs);

            var outputErrors = targetSignals - finalOutputs;

            var hiddenErrors = _weightHiddenOutput.Transpose() * outputErrors;

            _weightHiddenOutput += _learningRate * outputErrors * finalOutputs * (1.0 - finalOutputs) * hiddenOutputs.Transpose();
            _weightInputHidden += _learningRate * hiddenErrors * hiddenOutputs * (1.0 - hiddenOutputs) * inputSignals.Transpose();
        }

        public double[] Query(double[] inputs)
        {
            var inputSignals = ConvertToMatrix(inputs);

            var hiddenOutputs = Sigmoid(_weightInputHidden * inputSignals);
            var finalOutputs = Sigmoid(_weightHiddenOutput * hiddenOutputs);

            return finalOutputs.arrays.SelectMany(x => x.Select(y => y)).ToArray();
        }

        private static Matrix ConvertToMatrix(double[] inputList)
        {
            double[][] input = new double[inputList.Length][];

            for (int i = 0; i < input.Length; i++)
            {
                input[i] = new[] { inputList[i] };
            }

            return new Matrix(input);
        }

        private Matrix Sigmoid(Matrix matrix)
        {
            Matrix newMatrix = new Matrix(matrix.arrays);

            for (var x = 0; x < matrix.arrays.Length; x++)
            {
                for (var y = 0; y < matrix.arrays[x].Length; y++)
                {
                    newMatrix.arrays[x][y] = 1 / (1 + Math.Pow(Math.E, -matrix.arrays[x][y]));
                }
            }

            return newMatrix;
        }
    }

    /// <summary>
    /// Neural Network to improve other some method of machine learning, supervised and unsupervised
    /// 
    /// </summary>
    partial class NeuralNetwork
    {
        #region parameters
        private int numInput; // Number input nodes
        private int numHidden;
        private int numOutput;

        private double[] inputs; // Input nodes
        private double[][] ihWeights; // Input-hidden
        private double[][] hoWeights; // Hidden-output

        private double[] hBiases;
        private double[] oBiases;

        private double[] hOutputs;
        private double[] outputs;

        private Random rnd;
        #endregion

        #region constructor
        /*public NeuralNetwork(int numInput, int numHidden, int numOutput)
        {
            this.numInput = numInput;
            this.numHidden = numHidden;
            this.numOutput = numOutput;
        }*/
        public NeuralNetwork(int numInput, int numHidden, int numOutput, int seed) { }
        public NeuralNetwork(int numInput, int numHidden, int numOutput)
        {

            this.numInput = numInput;
            this.numHidden = numHidden;
            this.numOutput = numOutput;

            this.inputs = new double[numInput];

            this.ihWeights = Matrix.MakeMatrix(numInput, numHidden);
            this.hBiases = new double[numHidden];
            this.hOutputs = new double[numHidden];
            this.hoWeights = Matrix.MakeMatrix(numHidden, numOutput);
            this.oBiases = new double[numOutput];
            this.outputs = new double[numOutput];

            this.rnd = new Random(0);
        } // ctor
        public NeuralNetwork(int numInput, int numHidden, int numOutput, bool flag)
        {
            this.numInput = numInput;
            this.numHidden = numHidden;
            this.numOutput = numOutput;

            this.inputs = new double[numInput];

            this.ihWeights = Matrix.MakeMatrix(numInput, numHidden, 0.0);
            this.hBiases = new double[numHidden];
            this.hOutputs = new double[numHidden];

            this.hoWeights = Matrix.MakeMatrix(numHidden, numOutput, 0.0);
            this.oBiases = new double[numOutput];
            this.outputs = new double[numOutput];

            this.rnd = new Random(0);
            if (flag == true)
                this.InitializeWeights(); // all weights and biases
        } // ctor
        #endregion

        // Misc. private helper methods
        #region weights
        private void InitializeWeights() // helper for ctor
        {
            // initialize weights and biases to small random values
            int numWeights = (numInput * numHidden) +
              (numHidden * numOutput) + numHidden + numOutput;
            double[] initialWeights = new double[numWeights];
            for (int i = 0; i < initialWeights.Length; ++i)
                initialWeights[i] = (0.001 - 0.0001) * rnd.NextDouble() + 0.0001;
            this.SetWeights(initialWeights);
        }
        public void SetWeights(double[] weights)
        {

            // copy weights and biases in weights[] array to i-h weights,
            // i-h biases, h-o weights, h-o biases
            int numWeights = (numInput * numHidden) + (numHidden * numOutput) + numHidden + numOutput;
            if (weights.Length != numWeights)
                throw new Exception("Bad weights array length: ");

            int k = 0; // points into weights param

            for (int i = 0; i < numInput; ++i)
                for (int j = 0; j < numHidden; ++j)
                    ihWeights[i][j] = weights[k++];
            for (int i = 0; i < numHidden; ++i)
                hBiases[i] = weights[k++];
            for (int i = 0; i < numHidden; ++i)
                for (int j = 0; j < numOutput; ++j)
                    hoWeights[i][j] = weights[k++];
            for (int i = 0; i < numOutput; ++i)
                oBiases[i] = weights[k++];
        }
        public double[] GetWeights()
        {
            int numWeights = (numInput * numHidden) + (numHidden * numOutput) + numHidden + numOutput;
            double[] result = new double[numWeights];
            int k = 0;
            for (int i = 0; i < ihWeights.Length; ++i)
                for (int j = 0; j < ihWeights[0].Length; ++j)
                    result[k++] = ihWeights[i][j];
            for (int i = 0; i < hBiases.Length; ++i)
                result[k++] = hBiases[i];
            for (int i = 0; i < hoWeights.Length; ++i)
                for (int j = 0; j < hoWeights[0].Length; ++j)
                    result[k++] = hoWeights[i][j];
            for (int i = 0; i < oBiases.Length; ++i)
                result[k++] = oBiases[i];
            return result;
        }
        #endregion

        #region computation
        private static int ComputeOutput(double[] v, double[] wts) => throw new NotImplementedException();
        public double[] ComputeOutputs(double[] xValues, bool usingSoftmax)
        {
            double[] hSums = new double[numHidden]; // hidden nodes sums scratch array
            double[] oSums = new double[numOutput]; // output nodes sums

            for (int i = 0; i < xValues.Length; ++i) // copy x-values to inputs
                this.inputs[i] = xValues[i];
            // note: no need to copy x-values unless you implement a ToString.
            // more efficient is to simply use the xValues[] directly.

            for (int j = 0; j < numHidden; ++j)  // compute i-h sum of weights * inputs
                for (int i = 0; i < numInput; ++i)
                    hSums[j] += this.inputs[i] * this.ihWeights[i][j]; // note +=

            for (int i = 0; i < numHidden; ++i)  // add biases to hidden sums
                hSums[i] += this.hBiases[i];

            for (int i = 0; i < numHidden; ++i)   // apply activation
                this.hOutputs[i] = ActivationFunction.HyperTan(hSums[i]); // hard-coded

            for (int j = 0; j < numOutput; ++j)   // compute h-o sum of weights * hOutputs
                for (int i = 0; i < numHidden; ++i)
                    oSums[j] += hOutputs[i] * hoWeights[i][j];

            for (int i = 0; i < numOutput; ++i)  // add biases to output sums
                oSums[i] += oBiases[i];

            if (usingSoftmax == true)
            {
                double[] softOut = ActivationFunction.Softmax(oSums,false); // all outputs at once for efficiency
                Array.Copy(softOut, outputs, softOut.Length);
            }
            else
                Array.Copy(oSums, this.outputs, outputs.Length);

            double[] retResult = new double[numOutput]; // could define a GetOutputs 
            Array.Copy(this.outputs, retResult, retResult.Length);
            return retResult;
        }
        //public double[] ComputeOutputs(double[] xValues)=>ComputeOutputs(double[] xValues, true);
        public double[] ComputeOutputs(double[] xValues)
        {
            double[] hSums = new double[numHidden];
            double[] oSums = new double[numOutput];

            for (int i = 0; i < numInput; ++i)
                this.inputs[i] = xValues[i];

            for (int j = 0; j < numHidden; ++j)
                for (int i = 0; i < numInput; ++i)
                    hSums[j] += this.inputs[i] * this.ihWeights[i][j];

            for (int j = 0; j < numHidden; ++j)  // Add biases
                hSums[j] += this.hBiases[j];

            for (int j = 0; j < numHidden; ++j)   // Apply activation
                this.hOutputs[j] = ActivationFunction.HyperTan(hSums[j]); // Hardcoded

            for (int k = 0; k < numOutput; ++k)
                for (int j = 0; j < numHidden; ++j)
                    oSums[k] += hOutputs[j] * hoWeights[j][k];

            for (int k = 0; k < numOutput; ++k)  // Add biases
                oSums[k] += oBiases[k];

            Array.Copy(oSums, this.outputs, outputs.Length);
            double[] retResult = new double[numOutput]; // Could define a GetOutputs
            Array.Copy(this.outputs, retResult, retResult.Length);
            return retResult;
        }
        #endregion

        #region training
        internal double[] Train(double[][] trainData, int maxEpochs, double learnRate)
        {
            double[] oSignals = new double[numOutput];                  // local gradient output signals - gradients w/o associated input terms
            double[] hSignals = new double[numHidden];                  // local gradient hidden node signals

            double[] tValues = new double[numOutput]; // target values

            double derivative = 0.0;
            double errorSignal = 0.0;

            // Hidden node signals
            for (int j = 0; j < numHidden; ++j)
            {
                derivative = (1 + hOutputs[j]) * (1 - hOutputs[j]); // tanh
                double sum = 0.0;
                for (int k = 0; k < numOutput; ++k)
                    sum += oSignals[k] * hoWeights[j][k];
                hSignals[j] = derivative * sum;
            }

            for (int k = 0; k < numOutput; ++k)
            {
                errorSignal = tValues[k] - outputs[k];
                derivative = 1.0;  // For Identity activation
                oSignals[k] = errorSignal * derivative;
            }
            return oSignals;
        }
        public double[] Train(double[][] trainData, int numParticles, int maxEpochs)
        {

            int numWeights = (this.numInput * this.numHidden) + this.numHidden +

              (this.numHidden * this.numOutput) + this.numOutput;

            // use PSO to seek best weights
            int epoch = 0;

            double minX = -10.0; // for each weight. assumes data is normalized or 'nice'
            double maxX = 10.0;

            double w = 0.729; // inertia weight

            double c1 = 1.49445; // cognitive weight
            double c2 = 1.49445; // social weight

            double r1, r2; // cognitive and social randomizations

            Particle[] swarm = new Particle[numParticles];

            // best solution found by any particle in the swarm
            double[] bestGlobalPosition = new double[numWeights];
            double bestGlobalError = double.MaxValue; // smaller values better

            // initialize each Particle in the swarm with random positions and velocities
            double lo = 0.1 * minX;
            double hi = 0.1 * maxX;

            for (int i = 0; i < swarm.Length; ++i)
            {
                double[] randomPosition = new double[numWeights];

                for (int j = 0; j < randomPosition.Length; ++j)
                    randomPosition[j] = (maxX - minX) * rnd.NextDouble() + minX;

                double error = MeanSquaredError(trainData, randomPosition);

                double[] randomVelocity = new double[numWeights];

                for (int j = 0; j < randomVelocity.Length; ++j)
                    randomVelocity[j] = (hi - lo) * rnd.NextDouble() + lo;

                swarm[i] = new Particle(randomPosition, error, randomVelocity, randomPosition, error);

                // does current Particle have global best position/solution?

                if (swarm[i].error < bestGlobalError)
                {
                    bestGlobalError = swarm[i].error;

                    swarm[i].position.CopyTo(bestGlobalPosition, 0);
                }

            }

            // main PSO algorithm

            int[] sequence = new int[numParticles]; // process particles in random order

            for (int i = 0; i < sequence.Length; ++i)
                sequence[i] = i;

            while (epoch < maxEpochs)
            {

                double[] newVelocity = new double[numWeights]; // step 1

                double[] newPosition = new double[numWeights]; // step 2

                double newError; // step 3

                Vector.Shuffle(sequence, rnd); // move particles in random sequence

                for (int pi = 0; pi < swarm.Length; ++pi) // each Particle (index)
                {

                    int i = sequence[pi];

                    Particle currP = swarm[i]; // for coding convenience

                    // 1. compute new velocity

                    for (int j = 0; j < currP.velocity.Length; ++j) // each value of the velocity
                    {

                        r1 = rnd.NextDouble();

                        r2 = rnd.NextDouble();

                        // velocity depends on old velocity, best position of particle, and

                        // best position of any particle

                        newVelocity[j] = (w * currP.velocity[j]) +

                          (c1 * r1 * (currP.bestPosition[j] - currP.position[j])) +

                          (c2 * r2 * (bestGlobalPosition[j] - currP.position[j]));

                    }

                    newVelocity.CopyTo(currP.velocity, 0);

                    // 2. use new velocity to compute new position

                    for (int j = 0; j < currP.position.Length; ++j)
                    {

                        newPosition[j] = currP.position[j] + newVelocity[j];

                        if (newPosition[j] < minX) // keep in range

                            newPosition[j] = minX;

                        else if (newPosition[j] > maxX)

                            newPosition[j] = maxX;

                    }

                    newPosition.CopyTo(currP.position, 0);

                    // 3. compute error of new position

                    newError = MeanSquaredError(trainData, newPosition);

                    currP.error = newError;

                    if (newError < currP.bestError) // new particle best?
                    {

                        newPosition.CopyTo(currP.bestPosition, 0);

                        currP.bestError = newError;

                    }

                    if (newError < bestGlobalError) // new global best?
                    {

                        newPosition.CopyTo(bestGlobalPosition, 0);

                        bestGlobalError = newError;

                    }

                } // each Particle

                ++epoch;

            } // while

            SetWeights(bestGlobalPosition);  // best position is a set of weights

            double[] retResult = new double[numWeights];

            Array.Copy(bestGlobalPosition, retResult, retResult.Length);

            return retResult;

        } // Train
        public double[] Train(double[][] trainData, int maxEpochs, double learnRate, double momentum)
        {
            // train using back-prop
            // back-prop specific arrays
            double[][] hoGrads = Matrix.MakeMatrix(numHidden, numOutput, 0.0); // hidden-to-output weight gradients
            double[] obGrads = new double[numOutput];                   // output bias gradients

            double[][] ihGrads = Matrix.MakeMatrix(numInput, numHidden, 0.0);  // input-to-hidden weight gradients
            double[] hbGrads = new double[numHidden];                   // hidden bias gradients

            double[] oSignals = new double[numOutput];                  // local gradient output signals - gradients w/o associated input terms
            double[] hSignals = new double[numHidden];                  // local gradient hidden node signals

            // back-prop momentum specific arrays 
            double[][] ihPrevWeightsDelta = Matrix.MakeMatrix(numInput, numHidden, 0.0);
            double[] hPrevBiasesDelta = new double[numHidden];
            double[][] hoPrevWeightsDelta = Matrix.MakeMatrix(numHidden, numOutput, 0.0);
            double[] oPrevBiasesDelta = new double[numOutput];

            int epoch = 0;
            double[] xValues = new double[numInput]; // inputs
            double[] tValues = new double[numOutput]; // target values
            double derivative = 0.0;
            double errorSignal = 0.0;

            int[] sequence = new int[trainData.Length];
            for (int i = 0; i < sequence.Length; ++i)
                sequence[i] = i;

            int errInterval = maxEpochs / 10; // interval to check error
            while (epoch < maxEpochs)
            {
                ++epoch;

                if (epoch % errInterval == 0 && epoch < maxEpochs)
                {
                    double trainErr = Error(trainData);
                    Console.WriteLine("epoch = " + epoch + "  error = " + trainErr.ToString("F4"));
                    //Console.ReadLine();
                }

                Vector.Shuffle(sequence, rnd); // visit each training data in random order
                for (int ii = 0; ii < trainData.Length; ++ii)
                {
                    int idx = sequence[ii];
                    Array.Copy(trainData[idx], xValues, numInput);
                    Array.Copy(trainData[idx], numInput, tValues, 0, numOutput);
                    ComputeOutputs(xValues, true); // copy xValues in, compute outputs 

                    // indices: i = inputs, j = hiddens, k = outputs

                    // 1. compute output node signals (assumes softmax)
                    for (int k = 0; k < numOutput; ++k)
                    {
                        errorSignal = tValues[k] - outputs[k];  // Wikipedia uses (o-t)
                        derivative = (1 - outputs[k]) * outputs[k]; // for softmax
                        oSignals[k] = errorSignal * derivative;
                    }

                    // 2. compute hidden-to-output weight gradients using output signals
                    for (int j = 0; j < numHidden; ++j)
                        for (int k = 0; k < numOutput; ++k)
                            hoGrads[j][k] = oSignals[k] * hOutputs[j];

                    // 2b. compute output bias gradients using output signals
                    for (int k = 0; k < numOutput; ++k)
                        obGrads[k] = oSignals[k] * 1.0; // dummy assoc. input value

                    // 3. compute hidden node signals
                    for (int j = 0; j < numHidden; ++j)
                    {
                        derivative = (1 + hOutputs[j]) * (1 - hOutputs[j]); // for tanh
                        double sum = 0.0; // need sums of output signals times hidden-to-output weights
                        for (int k = 0; k < numOutput; ++k)
                        {
                            sum += oSignals[k] * hoWeights[j][k]; // represents error signal
                        }
                        hSignals[j] = derivative * sum;
                    }

                    // 4. compute input-hidden weight gradients
                    for (int i = 0; i < numInput; ++i)
                        for (int j = 0; j < numHidden; ++j)
                            ihGrads[i][j] = hSignals[j] * inputs[i];

                    // 4b. compute hidden node bias gradients
                    for (int j = 0; j < numHidden; ++j)
                        hbGrads[j] = hSignals[j] * 1.0; // dummy 1.0 input

                    // == update weights and biases

                    // update input-to-hidden weights
                    for (int i = 0; i < numInput; ++i)
                    {
                        for (int j = 0; j < numHidden; ++j)
                        {
                            double delta = ihGrads[i][j] * learnRate;
                            ihWeights[i][j] += delta; // would be -= if (o-t)
                            ihWeights[i][j] += ihPrevWeightsDelta[i][j] * momentum;
                            ihPrevWeightsDelta[i][j] = delta; // save for next time
                        }
                    }

                    // update hidden biases
                    for (int j = 0; j < numHidden; ++j)
                    {
                        double delta = hbGrads[j] * learnRate;
                        hBiases[j] += delta;
                        hBiases[j] += hPrevBiasesDelta[j] * momentum;
                        hPrevBiasesDelta[j] = delta;
                    }

                    // update hidden-to-output weights
                    for (int j = 0; j < numHidden; ++j)
                    {
                        for (int k = 0; k < numOutput; ++k)
                        {
                            double delta = hoGrads[j][k] * learnRate;
                            hoWeights[j][k] += delta;
                            hoWeights[j][k] += hoPrevWeightsDelta[j][k] * momentum;
                            hoPrevWeightsDelta[j][k] = delta;
                        }
                    }

                    // update output node biases
                    for (int k = 0; k < numOutput; ++k)
                    {
                        double delta = obGrads[k] * learnRate;
                        oBiases[k] += delta;
                        oBiases[k] += oPrevBiasesDelta[k] * momentum;
                        oPrevBiasesDelta[k] = delta;
                    }

                } // each training item

            } // while
            double[] bestWts = GetWeights();
            return bestWts;
        } // Train
        static double[] Train(double[][] xData, int[] yData, double lr, int maxIter, int seed)
        {
            int N = xData.Length; // num items
            int n = xData[0].Length; // num predictors
            double[] wts = new double[n + 1]; // for bias
            double[] accWts = new double[n + 1];
            double[] avgWts = new double[n + 1];

            int[] indices = new int[N];
            Random rnd = new Random(seed);
            int iter = 0;
            int numAccums = 0;

            while (iter < maxIter)
            {
                Vector.Shuffle(indices, rnd);
                foreach (int i in indices)
                {
                    int output = ComputeOutput(xData[i], wts);
                    int target = yData[i];  // -1 or +1

                    if (output != target)
                    {
                        double delta = target - output;
                        for (int j = 0; j < n; ++j)
                            wts[j] = wts[j] +
                              (lr * delta * xData[i][j]);
                        wts[n] = wts[n] + (lr * delta * 1);
                    }

                    for (int j = 0; j < wts.Length; ++j)
                        accWts[j] += wts[j];
                    ++numAccums;
                } // for each item

                ++iter;
            } // while epoch

            for (int j = 0; j < wts.Length; ++j)
                avgWts[j] = accWts[j] / numAccums;

            return avgWts;
        } // Train 
        #endregion

        private double Error(double[][] trainData)
        {
            // average squared error per training item
            double sumSquaredError = 0.0;
            double[] xValues = new double[numInput]; // first numInput values in trainData
            double[] tValues = new double[numOutput]; // last numOutput values

            // walk thru each training case. looks like (6.9 3.2 5.7 2.3) (0 0 1)
            for (int i = 0; i < trainData.Length; ++i)
            {
                Array.Copy(trainData[i], xValues, numInput);
                Array.Copy(trainData[i], numInput, tValues, 0, numOutput); // get target values
                double[] yValues = ComputeOutputs(xValues); // outputs using current weights
                for (int j = 0; j < numOutput; ++j)
                {
                    double err = tValues[j] - yValues[j];
                    sumSquaredError += err * err;
                }
            }
            return sumSquaredError / trainData.Length;
        } // MeanSquaredError

        private double MeanSquaredError(double[][] trainData, double[] weights)
        {

            this.SetWeights(weights); // copy the weights to evaluate in

            double[] xValues = new double[numInput]; // inputs

            double[] tValues = new double[numOutput]; // targets

            double sumSquaredError = 0.0;

            for (int i = 0; i < trainData.Length; ++i) // walk through each training item
            {

                // the following assumes data has all x-values first, followed by y-values!

                Array.Copy(trainData[i], xValues, numInput); // extract inputs
                Array.Copy(trainData[i], numInput, tValues, 0, numOutput); // extract targets
                double[] yValues = this.ComputeOutputs(xValues, true);
                for (int j = 0; j < yValues.Length; ++j)
                    sumSquaredError += ((yValues[j] - tValues[j]) * (yValues[j] - tValues[j]));

            }
            return sumSquaredError / trainData.Length;

        }
        public double Accuracy(double[][] testData)
        {
            // percentage correct using winner-takes all
            int numCorrect = 0;
            int numWrong = 0;
            double[] xValues = new double[numInput]; // inputs
            double[] tValues = new double[numOutput]; // targets
            double[] yValues; // computed Y
            for (int i = 0; i < testData.Length; ++i)
            {
                Array.Copy(testData[i], xValues, numInput); // parse test data
                Array.Copy(testData[i], numInput, tValues, 0, numOutput);
                yValues = this.ComputeOutputs(xValues);
                int maxIndex = Vector.IndexMax(yValues); // which cell in yValues has largest value?
                if (tValues[maxIndex] == 1.0) // ugly
                    ++numCorrect;
                else
                    ++numWrong;
            }
            return (numCorrect * 1.0) / (numCorrect + numWrong);
        }

        public static void ShowMatrix(double[][] matrix, int numRows, int decimals, bool indices)
        {
            int len = matrix.Length.ToString().Length;
            for (int i = 0; i < numRows; ++i)
            {
                if (indices == true)
                    Console.Write("[" + i.ToString().PadLeft(len) + "]  ");
                for (int j = 0; j < matrix[i].Length; ++j)
                {
                    double v = matrix[i][j];
                    if (v >= 0.0)
                        Console.Write(" "); // '+'
                    Console.Write(v.ToString("F" + decimals) + "  ");
                }
                Console.WriteLine("");
            }

            if (numRows < matrix.Length)
            {
                Console.WriteLine(". . .");
                int lastRow = matrix.Length - 1;
                if (indices == true)
                    Console.Write("[" + lastRow.ToString().PadLeft(len) + "]  ");
                for (int j = 0; j < matrix[lastRow].Length; ++j)
                {
                    double v = matrix[lastRow][j];
                    if (v >= 0.0)
                        Console.Write(" "); // '+'
                    Console.Write(v.ToString("F" + decimals) + "  ");
                }
            }
            Console.WriteLine("\n");
        }
        static void ShowData(double[][] data, int numRows, int decimals, bool indices)
        {

            for (int i = 0; i < numRows; ++i)
            {
                if (indices == true)

                    Console.Write("[" + i.ToString().PadLeft(2) + "]  ");

                for (int j = 0; j < data[i].Length; ++j)
                {

                    double v = data[i][j];

                    if (v >= 0.0)
                        Console.Write(" "); // '+'

                    Console.Write(v.ToString("F" + decimals) + "    ");
                }
                Console.WriteLine("");
            }

            Console.WriteLine(". . .");

            int lastRow = data.Length - 1;

            if (indices == true)
                Console.Write("[" + lastRow.ToString().PadLeft(2) + "]  ");

            for (int j = 0; j < data[lastRow].Length; ++j)
            {
                double v = data[lastRow][j];

                if (v >= 0.0)
                    Console.Write(" "); // '+'

                Console.Write(v.ToString("F" + decimals) + "    ");
            }
            Console.WriteLine("\n");
        }
        public static void ShowVector(double[] vector, int decimals, int lineLen, bool newLine)
        {
            for (int i = 0; i < vector.Length; ++i)
            {
                if (i > 0 && i % lineLen == 0) Console.WriteLine("");
                if (vector[i] >= 0) Console.Write(" ");
                Console.Write(vector[i].ToString("F" + decimals) + " ");
            }
            if (newLine == true)
                Console.WriteLine("");
        }
        static double[][] MakeAllData(int numInput, int numHidden, int numOutput, int numRows, int seed)
        {
            Random rnd = new Random(seed);
            int numWeights = (numInput * numHidden) + numHidden +
              (numHidden * numOutput) + numOutput;
            double[] weights = new double[numWeights]; // actually weights & biases
            for (int i = 0; i < numWeights; ++i)
                weights[i] = 20.0 * rnd.NextDouble() - 1.0; // [-10.0 to 10.0]

            Console.WriteLine("Generating weights and biases:");
            ShowVector(weights, 2, 1, true);

            double[][] result = new double[numRows][]; // allocate return-result
            for (int i = 0; i < numRows; ++i)
                result[i] = new double[numInput + numOutput]; // 1-of-N in last column

            NeuralNetwork gnn = new NeuralNetwork(numInput, numHidden, numOutput); // generating NN
            gnn.SetWeights(weights);

            for (int r = 0; r < numRows; ++r) // for each row
            {
                // generate random inputs
                double[] inputs = new double[numInput];
                for (int i = 0; i < numInput; ++i)
                    inputs[i] = 20.0 * rnd.NextDouble() - 10.0; // [-10.0 to -10.0]

                // compute outputs
                double[] outputs = gnn.ComputeOutputs(inputs);

                // translate outputs to 1-of-N
                double[] oneOfN = new double[numOutput]; // all 0.0

                int maxIndex = 0;
                double maxValue = outputs[0];
                for (int i = 0; i < numOutput; ++i)
                {
                    if (outputs[i] > maxValue)
                    {
                        maxIndex = i;
                        maxValue = outputs[i];
                    }
                }
                oneOfN[maxIndex] = 1.0;

                // place inputs and 1-of-N output values into curr row
                int c = 0; // column into result[][]
                for (int i = 0; i < numInput; ++i) // inputs
                    result[r][c++] = inputs[i];
                for (int i = 0; i < numOutput; ++i) // outputs
                    result[r][c++] = oneOfN[i];
            } // each row
            return result;
        } // MakeAllData

        static void SplitTrainTest(double[][] allData, double trainPct,
          int seed, out double[][] trainData, out double[][] testData)
        {
            Random rnd = new Random(seed);
            int totRows = allData.Length;
            int numTrainRows = (int)(totRows * trainPct); // usually 0.80
            int numTestRows = totRows - numTrainRows;
            trainData = new double[numTrainRows][];
            testData = new double[numTestRows][];

            double[][] copy = new double[allData.Length][]; // ref copy of data
            for (int i = 0; i < copy.Length; ++i)
                copy[i] = allData[i];

            for (int i = 0; i < copy.Length; ++i) // scramble order
            {
                int r = rnd.Next(i, copy.Length); // use Fisher-Yates
                double[] tmp = copy[r];
                copy[r] = copy[i];
                copy[i] = tmp;
            }
            for (int i = 0; i < numTrainRows; ++i)
                trainData[i] = copy[i];

            for (int i = 0; i < numTestRows; ++i)
                testData[i] = copy[i + numTrainRows];
        } // SplitTrainTest

    } // Program

    class DeepInOut
    {
        public DeepInOut()
        {
            Console.WriteLine("Begin deep net IO demo");
            Console.WriteLine("Creating a 2-(4-2-2)-3 deep network");
            int numInput = 2;
            int[] numHidden = new int[] { 4, 2, 2 };
            int numOutput = 3;
            DeepNet dn = new DeepNet(numInput, numHidden, numOutput);

            int nw = DeepNet.NumWeights(numInput, numHidden, numOutput);
            Console.WriteLine("Setting weights and biases to 0.01 to " +
              (nw / 100.0).ToString("F2"));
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
        } // Main


        public class DeepNet
        {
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

            internal void Dump(bool v)
            {
                throw new NotImplementedException();
            }
            private double[] Softmax(double[] oNodes)
            {
                throw new NotImplementedException();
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
                double[] retResult = Softmax(oNodes);
                for (int k = 0; k < nOutput; ++k)
                    oNodes[k] = retResult[k];
                return retResult;
            }

        }
    } // Class Program


    #region  ParticularMethod
    partial class NeuralNetwork
    {
        int[] layer;
        Layer[] layers;
        public NeuralNetwork(int[] layer)
        {
            this.layer = new int[layer.Length];
            for (int i = 0; i < layer.Length; i++)
                this.layer[i] = layer[i];

            layers = new Layer[layer.Length - 1];

            for (int i = 0; i < layers.Length - 1; i++)
            {
                layers[i] = new Layer(layer[i], layer[i + 1]);
            }
        }

        public float[] FeedForward(float[] inputs)
        {
            layers[0].FeedForward(inputs);
            for (int i = 1; i < layer.Length; i++)
            {
                layers[i].FeedForward(layers[i - 1].outputs);
            }

            return layers[layers.Length - 1].outputs;
        }
        public void BackProp(float[] execpted)
        {
            for (int i = layer.Length - 1; i >= 0; i--)
            {
                if (i == layers.Length - 1)
                {
                    layers[i].BackPropOutput(execpted);
                }
                else
                {
                    layers[i].BackPropHidden(layers[i + 1].gamma, layers[i + 1].weights);
                }
            }
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].UpdateWeights();
            }
        } 
    }
    /*
    partial class NeuralNetwork
    {
        public List<Layer> Layers { get; set; }
        public double LearningRate { get; set; }
        public int LayerCount
        {
            get
            {
                return Layers.Count;
            }
        }

        public NeuralNetwork(double learningRate, int[] layers)
        {
            if (layers.Length < 2) return;

            this.LearningRate = learningRate;
            this.Layers = new List<Layer>();

            for (int l = 0; l < layers.Length; l++)
            {
                Layer layer = new Layer(layers[l]);
                this.Layers.Add(layer);

                for (int n = 0; n < layers[l]; n++)
                    layer.Neurons.Add(new Neuron());

                layer.Neurons.ForEach((nn) =>
                {
                    if (l == 0)
                        nn.Bias = 0;
                    else
                        for (int d = 0; d < layers[l - 1]; d++)
                            nn.Dendrites.Add(new Dendrite());
                });
            }
        }

        private double Sigmoid(double x)
        {
            return 1 / (1 + Math.Exp(-x));
        }

        public double[] Run(List<double> input)
        {
            if (input.Count != this.Layers[0].NeuronCount) return null;

            for (int l = 0; l < Layers.Count; l++)
            {
                Layer layer = Layers[l];

                for (int n = 0; n < layer.Neurons.Count; n++)
                {
                    Neuron neuron = layer.Neurons[n];

                    if (l == 0)
                        neuron.Value = input[n];
                    else
                    {
                        neuron.Value = 0;
                        for (int np = 0; np < this.Layers[l - 1].Neurons.Count; np++)
                            neuron.Value = neuron.Value + this.Layers[l - 1].Neurons[np].Value * neuron.Dendrites[np].Weight;

                        neuron.Value = Sigmoid(neuron.Value + neuron.Bias);
                    }
                }
            }

            Layer last = this.Layers[this.Layers.Count - 1];
            int numOutput = last.Neurons.Count;
            double[] output = new double[numOutput];
            for (int i = 0; i < last.Neurons.Count; i++)
                output[i] = last.Neurons[i].Value;

            return output;
        }

        public bool Train(List<double> input, List<double> output)
        {
            if ((input.Count != this.Layers[0].Neurons.Count) || (output.Count != this.Layers[this.Layers.Count - 1].Neurons.Count)) return false;

            Run(input);

            for (int i = 0; i < this.Layers[this.Layers.Count - 1].Neurons.Count; i++)
            {
                Neuron neuron = this.Layers[this.Layers.Count - 1].Neurons[i];

                neuron.Delta = neuron.Value * (1 - neuron.Value) * (output[i] - neuron.Value);

                for (int j = this.Layers.Count - 2; j >= 1; j--)
                {
                    for (int k = 0; k < this.Layers[j].Neurons.Count; k++)
                    {
                        Neuron n = this.Layers[j].Neurons[k];

                        n.Delta = n.Value *
                                  (1 - n.Value) *
                                  this.Layers[j + 1].Neurons[i].Dendrites[k].Weight *
                                  this.Layers[j + 1].Neurons[i].Delta;
                    }
                }
            }

            for (int i = this.Layers.Count - 1; i >= 1; i--)
            {
                for (int j = 0; j < this.Layers[i].Neurons.Count; j++)
                {
                    Neuron n = this.Layers[i].Neurons[j];
                    n.Bias = n.Bias + (this.LearningRate * n.Delta);

                    for (int k = 0; k < n.Dendrites.Count; k++)
                        n.Dendrites[k].Weight = n.Dendrites[k].Weight + (this.LearningRate * this.Layers[i - 1].Neurons[k].Value * n.Delta);
                }
            }

            return true;
        }

    }*/
    public class Layer
    {
        int numberOfInputs; // # of neurons in the previus layer
        int numberOfOuputs; // # of neurons in the current layer

        public float[] outputs;
        public float[] inputs;
        public float[,] weights;
        public float[,] weightsDelta;
        public float[] gamma;
        public float[] error;
        public static Random random = new Random();

        public Layer(int numberOfInputs, int numberOfOuputs)
        {
            this.numberOfInputs = numberOfInputs;
            this.numberOfOuputs = numberOfOuputs;

            outputs = new float[numberOfOuputs];
            inputs = new float[numberOfInputs];
            weights = new float[numberOfOuputs, numberOfInputs];
            weightsDelta = new float[numberOfOuputs, numberOfInputs];
            gamma = new float[numberOfOuputs];
            error = new float[numberOfOuputs];

            InizializeWeights();
        }

        public void InizializeWeights()
        {
            for (int i = 0; i < numberOfOuputs; i++)
            {
                for (int j = 0; j < numberOfInputs; j++)
                {
                    weights[i, j] = (float)random.NextDouble() - 0.5f;
                }
            }
        }

        public void UpdateWeights()
        {
            for (int i = 0; i < numberOfOuputs; i++)
                for (int j = 0; j < numberOfInputs; j++)
                    weights[i, j] -= weightsDelta[i, j] * 0.00333f;


        }

        public float TanHDer(float value)
        {
            return 1 - (value * value);
        }

        public void BackPropOutput(float[] execpted)
        {
            for (int i = 0; i < numberOfOuputs; i++)
                error[i] = outputs[i] - execpted[i];

            for (int i = 0; i < numberOfOuputs; i++)
                gamma[i] = error[i] * TanHDer(outputs[i]);

            for (int i = 0; i < numberOfOuputs; i++)
                for (int j = 0; j < numberOfInputs; j++)
                    weightsDelta[i, j] = gamma[i] * inputs[j];
        }
        public void BackPropHidden(float[] gammaForward, float[,] weightsForward)
        {
            for (int i = 0; i < numberOfOuputs; i++)
            {
                gamma[i] = 0;
                for (int j = 0; j < gammaForward.Length; j++)
                    gamma[i] += gammaForward[j] * weightsForward[j, i];
                gamma[i] *= TanHDer(outputs[i]);

            }
        }


        public float[] FeedForward(float[] inputs)
        {
            this.inputs = inputs;
            for (int i = 0; i < numberOfOuputs; i++)
            {
                outputs[i] = 0;
                for (int j = 0; j < numberOfInputs; j++)
                {
                    outputs[i] += inputs[j] * weights[i, j];
                }
                outputs[i] = (float)Math.Tanh(outputs[i]);
            }

            return outputs;
        }
    }
    class Cell
    {
        #region Cell
        //BIC  BackfedInputCell 
        class BackfedInputCell { }
        //IC   InputCell 
        class InputCell { }
        //NIC  NoisyInputCell 
        class NoisyInputCell { }
        //HC   HiddenCell
        class HiddenCell { }
        //PHC  ProbablisticHiddenCell 
        class ProbablisticHiddenCell { }
        //SHC  SpikingHiddenCell 
        class SpikingHiddenCell { }
        //OC   OuputCell 
        class OuputCell { }
        //MIOC MatchInpuOutputCell 
        class MatchInpuOutputCell { }
        //RC   RecurrentCell 
        class RecurrentCell { }
        //MC   MemoryCell
        class MemoryCell { }
        //DMC  DifferentMemoryCell 
        class DifferentMemoryCell { }
        //K    Kernel
        class Kernel { }
        //C    ConvolutioncCell(pool)
        class ConvolutioncCell { }
        #endregion
    }
    #region Type
    //P     Perceptron
    //FF    FeedForward
    //RFBN  RadialBasisNetwork
    //DFF   DeepFeedForward
    //RNN   RecurrentNeuralNetwork
    //LSTM  Long/shortTermMemory
    //GRU   GatedRecurrentUnit
    //AE    AutoEncoder
    //VAE   Variational AE
    //DAE   Denoising AE
    //SAE   Sparse AE
    //MC    MarkovChain
    //HN    HopfieldNetword              - HNs try to reconstruct the trained sample, they can be used for denoising and restoring inputs. Given a half of learned picture or sequence, they will return full sample
    //BM    BoltzmannMachine
    //RBM   Restricted BM
    //DBN   DeepBeliefNetwork
    //DCN   DeepConvolutionalNetwork     - Typically used for image recognition, they operate on small subset of image (something about 20x20 pixels). The input window is sliding along the image, pixel by pixel. The data is passed to convolution layers, that form a funnel (compressing detected features). From the terms of image recognition, first layer detects gradients, second lines, third shapes, and so on to the scale of particular objects. DFFs are commonly attached to the final convolutional layer for further data processing
    //DeCN  DeConvolutionalNetwork       - DNs are DCNs reversed. DN takes cat image, and produces vector like { dog: 0, lizard: 0, horse: 0, cat: 1 }. DCN can take this vector and draw a cat image from that.
    //DCIGN DeepConvolutionalInverseGraphicsNetwork (DCN and DN) Mostly used for image processing, these networks can process images that they have not been trained with previously. These nets, due to their abstraction levels, can remove certain objects from image, re-paint it, or replace horses with zebras
    //GAN   GenerativeAdversarialNetwork - GAN represents a huge family of double networks, that are composed from generator and discriminator.can generate real-life images, in case you are able to maintain the training balance between these two networks.
    //LSM   LiquidStateMachine - is sparse (not fully connected) neural network where activation functions are replaced by threshold levels. Cell accumulates values from sequential samples, and emits output only when the threshold is reached, setting internal counter again to zero. Such idea is taken from human brain, and these networks are widely used in computer vision and speech recognition systems, but without major breakthroughs.
    //ELM   ExtremeLearningMachine
    //ESN   EchoStateNetwork
    //DSN   DeepResidualNetwork
    //KN    KohonenNetwork
    //SVM   SupportVectorMachine - used for binary classification tasks. No matter how many dimensions — or inputs — the net may process, the answer is always “yes” or “no”.
    //NTM   NeuralTuningMachine
    #endregion

        //last three class are present in Desktop/AI/NeuralNet
    public class Neuron
    {
        public List<Dendrite> Dendrites { get; set; }
        public double Bias { get; set; }
        public double Delta { get; set; }
        public double Value { get; set; }

        public int DendriteCount
        {
            get
            {
                return Dendrites.Count;
            }
        }

        public Neuron()
        {
            Random n = new Random(Environment.TickCount);
            this.Bias = n.NextDouble();

            this.Dendrites = new List<Dendrite>();
        }
    }
    public class Dendrite
    {
        public double Weight { get; set; }

        public Dendrite()
        {
            CryptoRandom n = new CryptoRandom();
            this.Weight = n.RandomValue;
        }
    }
    public class CryptoRandom
    {
        public double RandomValue { get; set; }

        public CryptoRandom()
        {
            using (RNGCryptoServiceProvider p = new RNGCryptoServiceProvider())
            {
                Random r = new Random(p.GetHashCode());
                this.RandomValue = r.NextDouble();
            }
        }

    }
#endregion
}
