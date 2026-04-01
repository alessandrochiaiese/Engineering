using IntelligencBook.MachineLearning;
using System;
using System.Linq;

namespace Network.Functions
{    
    /// <summary>
    /// Type of ActivationFunction to fast setting with relative case
    /// </summary>
    public enum TypeActivationFunction
    {
        unitstep,
        logistic,
        relu,
        tg,
        tglogistic,
        softplus
    }

    public class ActivationFunction
    {
        public static double UnitStep(double u) => u >= 0 ? 1 : 0;
        public static double Logistic(double u) => 1 / (1 + Math.Pow(Math.E, -u));
        public static double ReLu(double u) => u >= 0 ? u : 0;

        #region Soft
        public static double[] Softmax(double[] vec, bool usingmax)
        {
            // using max trick
            // see https://jamesmccaffrey.wordpress.com/2018/05/18/avoiding-an-exception-when-calculating-softmax/

            // naive. consider max trick
            // naive technique -- could easily over/under flow
            // avoid overflow using max trick technique

            int n = vec.Length;
            double[] result = new double[n];
            double sum = 0.0;
            for (int i = 0; i < n; ++i)
            {
                if (usingmax == true)
                {
                    double m = Vector.IndexMax(vec);
                    result[i] = Math.Exp(vec[i] - m); // 0 or negative
                }
                else
                    result[i] = Math.Exp(vec[i]);
                sum += result[i];
            }
            for (int i = 0; i < n; ++i)
                result[i] /= sum;
            return result;
        }
        public double[] SoftmaxClassif(double[] oSums)
        {

            // does all output nodes at once so scale
            // doesn't have to be re-computed each time

            // determine max output-sum

            double max = oSums[0];

            for (int i = 0; i < oSums.Length; ++i)
                if (oSums[i] > max) max = oSums[i];

            // determine scaling factor -- sum of exp(each val - max)

            double scale = 0.0;

            for (int i = 0; i < oSums.Length; ++i)
                scale += Math.Exp(oSums[i] - max);

            double[] result = new double[oSums.Length];

            for (int i = 0; i < oSums.Length; ++i)
                result[i] = Math.Exp(oSums[i] - max) / scale;

            return result; // now scaled so that xi sum to 1.0

        }

        public static double softplus_function(double u) => Math.Log(1 + Math.Pow(Math.E, u));

        public static double[] softmax_function(double[] u)
        {
            double[] output = new double[] { };
            double sum = 0;
            for (int i = 0; i <= u.Length - 1; i++)
                sum += Math.Pow(Math.E, u[i]);

            for (int i = 0; i <= u.Length - 1; i++)
                output[i] = Math.Pow(Math.E, u[i]) / sum;
            return output;
        }
        #endregion
        
        #region Sigmoid
        public static double LogSig(double x)
        {
            if (x < -20.0)
                return 0.0;
            else if (x > 20.0)
                return 1.0;
            else
                return 1.0 / (1.0 + Math.Exp(-x));
            //return Math.Exp(x) / (1.0 + Math.Exp(x));
        }
        // element-wise functions
        public static double[][] Sigmoid(double[][] m)
        {
            // element-wise sigmoid
            int rows = m.Length; int cols = m[0].Length;

            double[][] result = Matrix.TypeConvert(Matrix.MatCreate(rows, cols));
            for (int i = 0; i < rows; ++i) // each row
                for (int j = 0; j < cols; ++j) // each col
                    result[i][j] = Sigmoid(m[i][j]);
            return result;
        }
        public static double[] Sigmoid(double[] m)
        {
            // element-wise sigmoid
            double[] result = new double[m.Length];
            for (int i = 0; i < m.Length; ++i)
                result[i] = Sigmoid(m[i]);
            return result;
        }
        public static double Sigmoid(double x)
        {
            if (x < -10.0) return 0.0f;
            else if (x > 10.0) return 1.0f;
            return (double)(1.0 / (1.0 + Math.Exp(-x)));
        }
        #endregion

        #region Tanh
        public static double[] Tanh(double[] input)
        {
            var output = new double[input.Length];
            for (int i = 0; i < input.Length; i++)            
                output[i] = Tanh(input[i]);
            
            return output;
        }
        public static double[,] Tanh(double[,] input)
        {
            var output = new double[input.GetLength(0), input.GetLength(1)];
            for (int i = 0; i < input.GetLength(0); i++)            
                for (int ii = 0; ii < input.GetLength(1); ii++)                
                    output[i, ii] = Tanh(input[i, ii]);
              
            return output;
        }
        //public static double Tanh(double number) =>(Math.Pow(Math.E, 2 * number) - 1) / (Math.Pow(Math.E, 2 * number) + 1);
            
        public static double HyperTan(double x)
        {
            if (x < -20.0)
                return -1.0; // Correct to 30 decimals
            else if (x > 20.0)
                return 1.0;
            else
                return Math.Tanh(x);
        }
        public static double Tanh(double x)
        {
            if (x < -10.0) return -1.0f;
            else if (x > 10.0) return 1.0f;
            return (double)(Math.Tanh(x));

        }
        public static double[][] Tanh(double[][] m)
        {
            // element-wise tanh
            int rows = m.Length; int cols = m[0].Length;

            double[][] result = Matrix.TypeConvert(Matrix.MatCreate(rows, cols));
            for (int i = 0; i < rows; ++i) // each row
                for (int j = 0; j < cols; ++j) // each col
                    result[i][j] = Tanh(m[i][j]);
            return result;
        }

        /*public static double Tanh(double x)
        {
            double x = (Math.Pow(Math.E, 2 * x) - 1) / (Math.Pow(Math.E, 2 * x) + 1);
            if (x == 0)            
                return x;
            else            
               return x;            
        }*/

        public static double[] TanhDerriv(double[] input)
        {
            var output = new double[input.Length];
            for (int i = 0; i < input.Length; i++)            
                output[i] = TanhDerriv(input[i]);
            
            return output;
        }
        public static double TanhDerriv(double number) => (1 - number) * (1 + number);

        public static double Tan(double u) => Math.Tan(u);
        public static double TanLogistic(double u) => 2 / (1 + Math.Pow(Math.E, -2 * u));
        #endregion
    }
}
