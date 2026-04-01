using Language.Recognition;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MachineLearning
{
    /// <summary>
    /// Matrix used by neural network (only first)
    /// </summary>

    partial class Matrix
    {
        public static double[][] TypeConvert(float[][] fmat)
        {
            int rows = fmat.Length;
            int cols = fmat[0].Length;

            double[][] dmat = new double[rows][];
            for (int i = 0; i <= rows; i++)
                for (int j = 0; j <= cols; j++)
                    dmat[i] = new double[cols];

            for (int i = 0; i <= rows; i++)
                for (int j = 0; j <= cols; j++)
                    dmat[i][j] = (double)fmat[i][j];
            return dmat;
        }
        #region Show
        //used for neural network
        public static void ShowMatrix(double[][] Matrix, int numRows, int decimals, bool indices)
        {
            int len = Matrix.Length.ToString().Length;
            for (int i = 0; i < numRows; ++i)
            {
                if (indices == true)
                    Console.Write("[" + i.ToString().PadLeft(len) + "]  ");
                for (int j = 0; j < Matrix[i].Length; ++j)
                {
                    double v = Matrix[i][j];
                    if (v >= 0.0)
                        Console.Write(" "); // '+'
                    Console.Write(v.ToString("F" + decimals) + "  ");
                }
                Console.WriteLine("");
            }
            Console.WriteLine(". . .");
            int lastRow = Matrix.Length - 1;
            if (indices == true)
                Console.Write("[" + lastRow.ToString().PadLeft(len) + "]  ");
            for (int j = 0; j < Matrix[lastRow].Length; ++j)
            {
                double v = Matrix[lastRow][j];
                if (v >= 0.0)
                    Console.Write(" "); // '+'
                Console.Write(v.ToString("F" + decimals) + "  ");
            }
            Console.WriteLine("\n");
        }

        //used for neural network
        public static void ShowMatrix(string[][] Matrix, int numRows, bool indices)
        {
            for (int i = 0; i < numRows; ++i)
            {
                if (indices == true)
                    Console.Write("[" + i.ToString().PadLeft(3) + "]  ");
                for (int j = 0; j < Matrix[i].Length; ++j)
                {
                    string s = Matrix[i][j];
                    Console.Write(s.PadLeft(2) + " ");
                }
                Console.WriteLine("");
            }
            Console.WriteLine(". . .");
            int lastRow = Matrix.Length - 1;
            if (indices == true)
                Console.Write("[" + lastRow.ToString().PadLeft(3) + "]  ");
            for (int j = 0; j < Matrix[lastRow].Length; ++j)
            {
                string s = Matrix[lastRow][j];
                Console.Write(s.PadLeft(2) + " ");
            }
            Console.WriteLine("\n");
        }

        //used for neural network
        public static void ShowMatrix(int[][] Matrix, int numRows, bool indices)
        {
            for (int i = 0; i < numRows; ++i)
            {
                if (indices == true)
                    Console.Write("[" + i.ToString().PadLeft(2) + "]   ");
                for (int j = 0; j < Matrix[i].Length; ++j)
                {
                    Console.Write(Matrix[i][j] + " ");
                }
                Console.WriteLine("");
            }
            int lastIndex = Matrix.Length - 1;
            if (indices == true)
                Console.Write("[" + lastIndex.ToString().PadLeft(2) + "]   ");
            for (int j = 0; j < Matrix[lastIndex].Length; ++j)
                Console.Write(Matrix[lastIndex][j] + " ");
            Console.WriteLine("\n");
        }


        //used for neural network
        public static void ShowMatrix(double[][] Matrix, string[] colNames) => throw new NotImplementedException();

        //used for neural network
        public static void ShowMatrix(double[][] Matrix, int dec) => throw new NotImplementedException();

        //used for neural network
        public static void ShowMatrix(double[][] Matrix)
        {
            Console.WriteLine("        Class 0   Class 1   Class 2");
            for (int i = 0; i < Matrix.Length; ++i)
            {
                if (i == Matrix.Length - 1)
                    Console.Write("b   ");
                else
                    Console.Write("w[" + i + "]");
                for (int j = 0; j < Matrix[0].Length; ++j)
                {
                    Console.Write(Matrix[i][j].ToString("F4").PadLeft(10));
                }
                Console.WriteLine("");
            }
        }
#endregion

        //used for neural network
        public static void Shuffle(int[][] trainData, Random rnd) // Fisher-Yates shuffle algorithm
        {
            for (int i = 0; i < trainData.Length; ++i)
            {
                int r = rnd.Next(i, trainData.Length);
                int[] tmp = trainData[r];
                trainData[r] = trainData[i];
                trainData[i] = tmp;
            }
        }

        //used for neural network
        public static double[][] MakeData(int numDataItems, int numInput, int[] numHidden, int numOutput, int v)
        {
            throw new NotImplementedException();
        }


        //used for neural network
        public static double[][] MatrixTranspose(double[][] Matrix) => throw new NotImplementedException();
     
         /*
        //used for neural network
         double[][] MatrixProduct(double[][] matrixA, double[][] matrixB)
        {
            int aRows = matrixA.Length;
            int aCols = matrixA[0].Length;
            int bRows = matrixB.Length;
            int bCols = matrixB[0].Length;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices");
            double[][] result = MatrixCreate(aRows, bCols);
            for (int i = 0; i < aRows; ++i)
                for (int j = 0; j < bCols; ++j)
                    for (int k = 0; k < aCols; ++k)
                        result[i][j] += matrixA[i][k] *
                        matrixB[k][j];
            return result;
        }

        //used for neural network
        public static double[][] MatrixInverse(double[][] matrix)
        {
            int n = matrix.Length;
            double[][] result = MatrixCreate(n, n);
            for (int i = 0; i < n; ++i)
                for (int j = 0; j < n; ++j)
                    result[i][j] = matrix[i][j];
            double d = MatrixDeterminant(result);
            if (d == 0.0)
                Console.WriteLine("No inverse");
            else
            {
                double[][] mi = MatrixInverse(result);
                double[][] lum; // Combined lower & upper
                int[] perm;
                int toggle;
                toggle = MatrixDecompose(matrix, out lum, out perm);
                double[] b = new double[n];
                for (int i = 0; i < n; ++i)
                {
                    for (int j = 0; j < n; ++j)
                        if (i == perm[j]) b[j] = 1.0;
                        else b[j] = 0.0;
                    double[] x = Helper(lum, b); //
                    for (int j = 0; j < n; ++j)
                        result[j][i] = x[j];
                }
            }
            return result;
        }
       
        //used for neural network
        public static double MatrixDeterminant(double[][] matrix)
        {
            double[][] lum;
            int[] perm;
            int toggle = MatrixDecompose(matrix, out lum, out perm);
            double result = toggle;
            for (int i = 0; i < lum.Length; ++i)
                result *= lum[i][i];
            return result;
        }*/
        
        //used for neural network
        public static string[][] MatrixString(int rows, int cols)
        {
            string[][] result = new string[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new string[cols];
            return result;
        }

        //used for neural network
        public static int[][] MatrixInt(int rows, int cols)
        {
            int[][] result = new int[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new int[cols];
            return result;
        }
        // Matrix routines

        //used for neural network
        public static double[][] MakeMatrix(int rows, int cols) // helper for ctor
        {
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols];
            return result;
        }

        //used for neural network
        public static double[][] MakeMatrix(int rows, int cols, double v) // helper for ctor, Train
        {
            double[][] result = new double[rows][];
            for (int r = 0; r < result.Length; ++r)
                result[r] = new double[cols];
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = v;
            return result;
        }

        //used for neural network
        public static double[][] MakeMatrixRandom(int rows, int cols, int seed) // helper for ctor, Train
        {
            Random rnd = new Random(seed);
            double hi = 0.01;
            double lo = -0.01;
            double[][] result = new double[rows][];
            for (int r = 0; r < result.Length; ++r)
                result[r] = new double[cols];
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = (hi - lo) * rnd.NextDouble() + lo;
            return result;
        }

        //used for neural network
        public static float[][] MatCreate(int rows, int cols)
        {
            float[][] result = new float[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new float[cols];
            return result;
        }
        public static double[][] MatrixCreate(int rows, int cols)
        {
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols];
            return result;
        }

        //used for neural network
        public static float[][] MatFromArray(float[] arr, int rows, int cols)
        {
            if (rows * cols != arr.Length)
                throw new Exception("xxx");

            float[][] result = MatCreate(rows, cols);
            int k = 0;
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = arr[k++];
            return result;
        }

        //used for neural network
        public static float[][] MatCopy(float[][] m)
        {
            int rows = m.Length; int cols = m[0].Length;
            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = m[i][j];
            return result;
        }

        //used for neural network
        public static void MatPrint(float[][] Mat, int dec, bool nl)
        {
            for (int i = 0; i < Mat.Length; ++i)
            {
                for (int j = 0; j < Mat[0].Length; ++j)
                {
                    Console.Write(Mat[i][j].ToString("F" + dec) + " ");
                }
                Console.WriteLine("");
            }
            if (nl == true) Console.WriteLine("");
        }


        //used for neural network
        #region Activation Functions
        public static float[][] MatSig(float[][] m)
        {
            // element-wise sigmoid
            int rows = m.Length; int cols = m[0].Length;

            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i) // each row
                for (int j = 0; j < cols; ++j) // each col
                    result[i][j] = Sigmoid(m[i][j]);
            return result;
        }
        public static float[][] MatTanh(float[][] m)
        {
            // element-wise tanh
            int rows = m.Length; int cols = m[0].Length;

            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i) // each row
                for (int j = 0; j < cols; ++j) // each col
                    result[i][j] = Tanh(m[i][j]);
            return result;
        }
        public static float Sigmoid(float x)
        {
            if (x < -10.0) return 0.0f;
            else if (x > 10.0) return 1.0f;
            return (float)(1.0 / (1.0 + Math.Exp(-x)));
        }
        public static float Tanh(float x)
        {
            if (x < -10.0) return -1.0f;
            else if (x > 10.0) return 1.0f;
            return (float)(Math.Tanh(x));
        }
        #endregion

        //used for neural network
        #region Element-wise
        public static float[][] MatHada(float[][] a, float[][] b)
        {
            // Hadamard element-wise multiplication
            // assumes a, b have same shape
            int rows = a.Length; int cols = a[0].Length;

            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] * b[i][j];
            return result;
        }
        public static float[][] MatSum(float[][] a, float[][] b)
        {
            int rows = a.Length; int cols = a[0].Length;

            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] + b[i][j];
            return result;
        }
        public static float[][] MatSum(float[][] a, float[][] b, float[][] c)
        {
            int rows = a.Length; int cols = a[0].Length;

            float[][] result = MatCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] + b[i][j] + c[i][j];
            return result;
        }
        public static float[][] MatProd(float[][] a, float[][] b)
        {
            int aRows = a.Length; int aCols = a[0].Length;
            int bRows = b.Length; int bCols = b[0].Length;
            if (aCols != bRows)
                throw new Exception("xxx");
            float[][] result = MatCreate(aRows, bCols);
            for (int i = 0; i < aRows; ++i) // each row of a
                for (int j = 0; j < bCols; ++j) // each col of b
                    for (int k = 0; k < aCols; ++k) // could use k < bRows
                        result[i][j] += a[i][k] * b[k][j];
            return result;
        }
#endregion

        //used for neural network
        #region Normalize
        public static double[][] Normalize(double[][] data) => throw new NotImplementedException();
        public static double[][] Normalize(double[][] rawData, int[] columns)
        {
            // return means and sdtDevs of all columns for later use
            int numRows = rawData.Length;
            int numCols = rawData[0].Length;

            double[][] result = new double[2][]; // [0] = mean, [1] = stdDev
            for (int i = 0; i < 2; ++i)
                result[i] = new double[numCols]; // 

            for (int c = 0; c < numCols; ++c)
            {
                // means all cols
                double sum = 0.0;
                for (int r = 0; r < numRows; ++r)
                    sum += rawData[r][c];
                double mean = sum / numRows;
                result[0][c] = mean; // save

                // stdDevs all cols
                double sumSquares = 0.0;
                for (int r = 0; r < numRows; ++r)
                    sumSquares += (rawData[r][c] - mean) * (rawData[r][c] - mean);
                double stdDev = Math.Sqrt(sumSquares / numRows);
                result[1][c] = stdDev;
            }

            // normalize
            for (int c = 0; c < columns.Length; ++c)
            {
                int j = columns[c]; // column to normalize
                double mean = result[0][j]; // mean of the col
                double stdDev = result[1][j];
                for (int i = 0; i < numRows; ++i)
                    rawData[i][j] = (rawData[i][j] - mean) / stdDev;
            }
            return result;
        }
        public static void Normalize(double[][] rawData, int[] columns, double[][] means)
        {
            // normalize columns using supplied means and standard devs
            int numRows = rawData.Length;
            for (int c = 0; c < columns.Length; ++c) // each specified col
            {
                int j = columns[c]; // column to normalize
                double mean = means[0][j];
                double stdDev = means[1][j];
                for (int i = 0; i < numRows; ++i) // each row
                    rawData[i][j] = (rawData[i][j] - mean) / stdDev;
            }
        }
        #endregion

        #region Operations
        static void examplesystemsolve()
        {
            //3x0 + 7x1 + 2x2 + 5x3 = 49
            //x0 + 8x1 + 4x2 + 2x3 = 30
            //2x0 + x1 + 9x2 + 3x3 = 43
            //5x0 + 4x1 + 7x2 + x3 = 52

            double[][] m = MatrixCreate(4, 4);
            m[0][0] = 3.0; m[0][1] = 7.0; m[0][2] = 2.0; m[0][3] = 5.0;
            m[1][0] = 1.0; m[1][1] = 8.0; m[1][2] = 4.0; m[1][3] = 2.0;
            m[2][0] = 2.0; m[2][1] = 1.0; m[2][2] = 9.0; m[2][3] = 3.0;
            m[3][0] = 5.0; m[3][1] = 4.0; m[3][2] = 7.0; m[3][3] = 1.0;
            double[] b = new double[] { 49.0, 30.0, 43.0, 52.0 };
            double[] x = SystemSolve(m, b);
            Console.WriteLine("\nSolution is x = \n" + VectorAsString(x));
        }

        private static string VectorAsString(double[] x)
        {
            throw new NotImplementedException();
        }
        /*
        static void exampleunpermute3()
        {// create matrix m
         // call MatrixDecompose, returning lu and perm
         // extract the lower part of lu as matrix 'lower'
         // extract the upper part of lu as matrix 'upper'
            double[][] permMatrix = PermArrayToMatrix(perm);
            double[][] orig = MatrixProduct(permMatrix, lu);
            if (MatrixAreEqual(orig, m, 0.000000001) == true)
                Console.WriteLine("L and U unpermuted using perm matrix");
        }
        static void exampleunpermute()//examplesystemsolve
        {    // create matrix m
            // call MatrixDecompose, returning lu and perm
            // extract the lower part of lu as matrix 'lower'
            // extract the upper part of lu as matrix 'upper'
            double[][] lu = MatrixProduct(lower, upper);
            double[][] orig = UnPermute(lu, perm);
            if (MatrixAreEqual(orig, m, 0.000000001) == true)
                Console.WriteLine("L and U unpermuted using perm array");
        }*/
        static double[][] PermArrayToMatrix(int[] perm)
        {
            // Doolittle perm array to corresponding matrix
            int n = perm.Length;
            double[][] result = Create(n, n);
            for (int i = 0; i < n; ++i)
                result[i][perm[i]] = 1.0;
            return result;
        }
        static double[][] UnPermute(double[][] luProduct, int[] perm)
        {
            double[][] result = MatrixDuplicate(luProduct);
            int[] unperm = new int[perm.Length];
            for (int i = 0; i < perm.Length; ++i)
                unperm[perm[i]] = i; // create un-perm array
            for (int r = 0; r < luProduct.Length; ++r) // each row
                result[r] = luProduct[unperm[r]];
            return result;
        }
        static double[] SystemSolve(double[][] A, double[] b)
        {
            // Solve Ax = b
            int n = A.Length;
            int[] perm;
            int toggle;
            double[][] luMatrix = MatrixDecompose(A,
              out perm, out toggle);
            if (luMatrix == null)
                return null; // or throw
            double[] bp = new double[b.Length];
            for (int i = 0; i < n; ++i)
                bp[i] = b[perm[i]];
            double[] x = HelperSolve(luMatrix, bp);
            return x;
        }
        //used in neural network
        static double MatrixDeterminant(double[][] matrix)
        {
            int[] perm;
            int toggle;
            double[][] lum = MatrixDecompose(matrix, out perm, out toggle);
            if (lum == null)
                throw new Exception("Unable to compute MatrixDeterminant");
            double result = toggle;
            for (int i = 0; i < lum.Length; ++i)
                result *= lum[i][i];

            //Console.WriteLine("Determinant = " + result.ToString("F2"));
            return result;
        }
        //used in neural network
        static double[][] MatrixInverse(double[][] matrix)
        {
            int n = matrix.Length;
            double[][] result = MatrixDuplicate(matrix);
            int[] perm;
            int toggle;
            double[][] lum = MatrixDecompose(matrix, out perm, out toggle);
            if (lum == null)
                throw new Exception("Unable to compute inverse");
            double[] b = new double[n];
            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < n; ++j)
                {
                    if (i == perm[j])
                        b[j] = 1.0;
                    else
                        b[j] = 0.0;
                }
                double[] x = HelperSolve(lum, b);
                for (int j = 0; j < n; ++j)
                    result[j][i] = x[j];
            }
            return result;
        }
        static double[] HelperSolve(double[][] luMatrix, double[] b)
        {
            // solve luMatrix * x = b
            int n = luMatrix.Length;
            double[] x = new double[n];
            b.CopyTo(x, 0);
            for (int i = 1; i < n; ++i)
            {
                double sum = x[i];
                for (int j = 0; j < i; ++j)
                    sum -= luMatrix[i][j] * x[j];
                x[i] = sum;
            }
            x[n - 1] /= luMatrix[n - 1][n - 1];
            for (int i = n - 2; i >= 0; --i)
            {
                double sum = x[i];
                for (int j = i + 1; j < n; ++j)
                    sum -= luMatrix[i][j] * x[j];
                x[i] = sum / luMatrix[i][i];
            }
            return x;
        }
        static double[][] MatrixDecompose(double[][] matrix, out int[] perm, out int toggle)
        {
            // Doolittle LUP decomposition.
            // assumes matrix is square.
            int n = matrix.Length; // convenience
            double[][] result = MatrixDuplicate(matrix);
            perm = new int[n];
            for (int i = 0; i < n; ++i) { perm[i] = i; }
            toggle = 1;
            for (int j = 0; j < n - 1; ++j) // each column
            {
                double colMax = Math.Abs(result[j][j]); // largest val in col j
                int pRow = j;
                for (int i = j + 1; i < n; ++i)
                {
                    if (result[i][j] > colMax)
                    {
                        colMax = result[i][j];
                        pRow = i;
                    }
                }
                if (pRow != j) // swap rows
                {
                    double[] rowPtr = result[pRow];
                    result[pRow] = result[j];
                    result[j] = rowPtr;
                    int tmp = perm[pRow]; // and swap perm info
                    perm[pRow] = perm[j];
                    perm[j] = tmp;
                    toggle = -toggle; // row-swap toggle
                }
                if (Math.Abs(result[j][j]) < 1.0E-20)
                    return null; // consider a throw
                for (int i = j + 1; i < n; ++i)
                {
                    result[i][j] /= result[j][j];
                    for (int k = j + 1; k < n; ++k)
                        result[i][k] -= result[i][j] * result[j][k];
                }
            } // main j column loop
            return result;
        }
        static double[][] MatrixDuplicate(double[][] matrix)
        {
            // assumes matrix is not null.
            double[][] result = MatrixCreate(matrix.Length, matrix[0].Length);
            for (int i = 0; i < matrix.Length; ++i) // copy the  arrayss
                for (int j = 0; j < matrix[i].Length; ++j)
                    result[i][j] = matrix[i][j];
            return result;
        }
        //used in neural network
        static double[][] MatrixProduct(double[][] matrixA, double[][] matrixB)
        {
            // [[1 2 3], [4 5 6]]
            // [[7 8 9 10], [11 12 13 14], [15 16 17 18]]
            // [[74 80 86 92], [173 188 203 218]]
            //4*7+5*11+6*15=173
            int aRows = matrixA.Length; int aCols = matrixA[0].Length;
            int bRows = matrixB.Length; int bCols = matrixB[0].Length;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");
            double[][] result = MatrixCreate(aRows, bCols);
            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k)
                        result[i][j] += matrixA[i][k] * matrixB[k][j];
            return result;
        }
        /*static double[][] MatrixProduct(double[][] matrixA, double[][] matrixB)
        {
            // error check, compute aRows, aCols, bCols
            double[][] result = MatrixCreate(aRows, bCols);
            Parallel.For(0, aRows, i =>
            {
                for (int j = 0; j < bCols; ++j)
                    for (int k = 0; k < aCols; ++k)
                        result[i][j] += matrixA[i][k] * matrixB[k][j];
            }
            );
            return result;
        }*/
        static double[][] MatrixRandom(int rows, int cols, double minVal, double maxVal, int seed)
        {
            // return matrix with  arrayss between minVal and maxVal
            Random ran = new Random(seed);
            double[][] result = MatrixCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = (maxVal - minVal) * ran.NextDouble() + minVal;
            return result;
        }
        static double[][] MatrixIdentity(int n)
        {
            double[][] result = MatrixCreate(n, n);
            for (int i = 0; i < n; ++i)
                result[i][i] = 1.0;
            return result;
        }
        static bool MatrixAreEqual(double[][] matrixA, double[][] matrixB, double epsilon)
        {
            // true if all  arrayss in A == corresponding  arrayss in B
            int aRows = matrixA.Length;
            int bCols = matrixB[0].Length;
            for (int i = 0; i < aRows; ++i) // each row of A and B
                for (int j = 0; j < bCols; ++j) // each col of A and B
                    if (Math.Abs(matrixA[i][j] - matrixB[i][j]) > epsilon)
                        return false;
            return true;
        }
     
        #endregion

    }

    partial class Matrix
    {
        public double[][] arrays;
        public int rows;
        public int cols;
        /*
        private Matrix(int rows, int cols)
        {
            arrays = new double[rows][];

            for (var i = 0; i < rows; i++)
            {
                arrays[i] = new double[cols];
            }
        }

        private Matrix(double[][] array)
        {
            arrays = array;
        }
*/
        
        //public static Matrix Create(int rows, int cols)=>new Matrix(rows, cols);

        //public static Matrix Create(double[][] array)=> new Matrix(array);
        
        
        public void Initialize(Func<double> elementInitializer)
        {
            for (var x = 0; x < arrays.Length; x++)
            {
                for (var y = 0; y < arrays[x].Length; y++)
                {
                    arrays[x][y] = elementInitializer();
                }
            }
        }
        public Matrix Transpose()
        {
            var rows = arrays.Length;

            var newMatrix = CreateJagged(arrays[0].Length, rows); //rows --> cols, cols --> rows

            for (var row = 0; row < rows; row++)
            {
                for (var col = 0; col < arrays[row].Length; col++)
                {
                    newMatrix[col][row] = arrays[row][col];
                }
            }

            return new Matrix(newMatrix);
        }



        #region Operation Implicit

        public static Matrix operator -(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a. arrays.Length, b. arrays[0].Length);

            for (var x = 0; x < a. arrays.Length; x++)
            {
                for (var y = 0; y < a. arrays[x].Length; y++)
                {
                    newMatrix[x][y] = a. arrays[x][y] - b. arrays[x][y];
                }
            }

            return new Matrix(newMatrix);
        }

        public static Matrix operator +(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a. arrays.Length, b. arrays[0].Length);

            for (var x = 0; x < a. arrays.Length; x++)
            {
                for (var y = 0; y < a. arrays[x].Length; y++)
                {
                    newMatrix[x][y] = a. arrays[x][y] + b. arrays[x][y];
                }
            }

            return new Matrix(newMatrix);
        }

        public static Matrix operator +(Matrix a, double b)
        {
            for (var x = 0; x < a. arrays.Length; x++)
            {
                for (var y = 0; y < a. arrays[x].Length; y++)
                {
                    a. arrays[x][y] = a. arrays[x][y] + b;
                }
            }

            return a;
        }

        public static Matrix operator -(double a, Matrix m)
        {
            for (var x = 0; x < m. arrays.Length; x++)
            {
                for (var y = 0; y < m. arrays[x].Length; y++)
                {
                    m. arrays[x][y] = a - m. arrays[x][y];
                }
            }

            return m;
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a. arrays.Length == b. arrays.Length && a. arrays[0].Length == b. arrays[0].Length)
            {
                var m = CreateJagged(a. arrays.Length, a. arrays[0].Length);

                Parallel.For(0, a. arrays.Length, i =>
                {
                    for (var j = 0; j < a. arrays[i].Length; j++)
                    {
                        m[i][j] = a. arrays[i][j] * b. arrays[i][j];
                    }
                });

                return new Matrix(m);
            }

            var newMatrix = CreateJagged(a. arrays.Length, b. arrays[0].Length);

            if (a. arrays[0].Length == b. arrays.Length)
            {
                var length = a. arrays[0].Length;

                Parallel.For(0, a. arrays.Length, i =>
                {
                    for (var j = 0; j < b. arrays[0].Length; j++)
                    {
                        var temp = 0.0;

                        for (var k = 0; k < length; k++)
                        {
                            temp += a. arrays[i][k] * b. arrays[k][j];
                        }

                        newMatrix[i][j] = temp;
                    }
                });
            }

            return new Matrix(newMatrix);
        }

        public static Matrix operator *(double scalar, Matrix b)
        {
            var newMatrix = CreateJagged(b. arrays.Length, b. arrays[0].Length);

            for (var x = 0; x < b. arrays.Length; x++)
            {
                for (var y = 0; y < b. arrays[x].Length; y++)
                {
                    newMatrix[x][y] = b. arrays[x][y] * scalar;
                }
            }

            return new Matrix(newMatrix);
        }
        #endregion

        #region MarkovChain
        public double[,] GetCoOccurence(string input)
        {
            string[] bigrams = RegularExpressionsExtension.GetBiGrams(input);
            string[] onegrams = RegularExpressionsExtension.GetOneGram(input);

            double[,] cooccurence = new double[,] { };
            for (int i = 0; i <= onegrams.Count() - 1; i++)
            {
                for (int j = 0; j <= onegrams.Count() - 1; j++)
                {
                    foreach (string bi in bigrams)
                        if (bi.Contains(onegrams[i]) == true && bi.Contains(onegrams[j]) == true)
                            cooccurence[i, j] += 1;
                        else cooccurence[i, j] += 0;
                }
            }
            return cooccurence;
        }
        public double[,] normalizearrays(double[,] input)
        {
            double[,] output = new double[,] { };
            double sum = sum_matrix(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = input[i, j] / sum;
            return output;
        }
        public double[,] PositivePointwiseMutalInformation(double[,] input)
        {
            double[,] output = PointwiseMutalInformation(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Max(output[i, j], 0);
            return output;
        }
        public double[,] PointwiseMutalInformation(double[,] input)
        {
            double[,] output = new double[,] { };

            double[] frwords = new double[] { };
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    frwords[i] *= input[i, j];

            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Log(input[i, j] / (frwords[i] * frwords[j]));

            return output;
        }



        public double GetProbability(double[,] input, int row, int col) =>
            row <= Math.Sqrt(input.Length) && col <= Math.Sqrt(input.Length) ? input[row, col] : 0;

        public static double multiply_vector(double[] vector)
        {
            double prod = 0;
            for (int i = 0; i <= vector.Count() - 1; i++)
                prod *= vector[i];
            return prod;
        }
        public static double sum_matrix(double[,] input)
        {
            double sum = 0;
            double[,] output = new double[,] { };
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    sum += input[i, j];

            return sum;
        }
        #endregion

        #region Constructor
        private Matrix()
        {
            this.rows = 0;
            this.cols = 0;
        }
        private Matrix(int card) => new Matrix(card, card);
        private Matrix(int rows, int cols)
        {
            arrays = Create(rows, cols);
            this.rows = rows;
            this.cols = cols;
        }
        public Matrix(double[] array)
        {
            for (int i = 0; i <= rows; i++)
                arrays[i] = array;
        }
        public Matrix(double[][] array)
        {
            arrays = array;
        }
        public Matrix(Matrix matrix)
        {
            arrays = matrix. arrays;
        }
        #endregion

        #region Routine
        private static double[][] CreateJagged(int rows, int cols)
        {
            var jagged = new double[rows][];

            for (var i = 0; i < rows; i++)
            {
                jagged[i] = new double[cols];
            }

            return jagged;
        }
        public static double[][] Create(int rows, int cols)
        {
            // creates a matrix initialized to all 0.0s
            // do error checking here?
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols]; // auto init to 0.0
            return result;
        }
        public static double[][] Create(double[][] matrix)
        {
            int rows = matrix.Length;
            int cols = matrix.Length;
            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = matrix[i][j];
            return result;
        }
        public static double[][] Create(Matrix matrix) => Create(matrix. arrays);
        public static double[][] Create(double[] arr, int rows, int cols)
        {
            if (rows * cols != arr.Length)
                throw new Exception("xxx");

            double[][] result = Create(rows, cols);
            int k = 0;
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = arr[k++];
            return result;
        }
        public static double[][] Create(double arr, int rows, int cols)
        {
            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = arr;
            return result;
        }
        public static double[] Create(double arr, int rows)
        {
            double[] result = new double[rows];
            for (int i = 0; i < rows; ++i)
                result[i] = arr;
            return result;
        }

        public static double[] ToVector(int card, double var)
        {
            double[] output = new double[] { };
            for (int i = 0; i <= card; i++)
                output[i] = var;
            return output;
        }
        public static double[][] ToMatrix(int rows, int cols, double var)
        {
            double[][] output = new double[][] { };
            for (int i = 0; i <= rows; i++)
                for (int j = 0; j <= cols; j++)
                    output[i][j] = var;
            return output;
        }
        public static double[][] ReplaceRow(string method, double[][] matrix, double[] replace, int trg) => Replace("row", matrix, replace, trg);
        public static double[][] ReplaceCol(string method, double[][] matrix, double[] replace, int trg) => Replace("col", matrix, replace, trg);
        public static double[][] Replace(string method, double[][] matrix, double[] replace, int trg)
        {
            double[][] output = new double[][] { };
            switch (method.ToUpper())
            {
                case "row":
                    for (int i = 0; i <= matrix[trg].Length; i++)
                        matrix[trg][i] = replace[i];
                    break;
                case "col":
                    for (int i = 0; i <= matrix[trg].Length; i++)
                        matrix[i][trg] = replace[i];
                    break;
                default:
                    break;

            }
            return output;
        }
        public static void Show(double[][] Mat, int dec, bool nl)
        {
            for (int i = 0; i < Mat.Length; ++i)
            {
                for (int j = 0; j < Mat[0].Length; ++j)
                {
                    Console.Write(Mat[i][j].ToString("F" + dec) + " ");
                }
                Console.WriteLine("");
            }
            if (nl == true) Console.WriteLine("");
        }

        public override string ToString() => ToString(this. arrays);
        static string ToString(double[][] matrix)
        {
            string s = "";
            for (int i = 0; i < matrix.Length; ++i)
            {
                for (int j = 0; j < matrix[i].Length; ++j)
                    s += matrix[i][j].ToString("F3").PadLeft(8) + " ";
                s += Environment.NewLine;
            }
            return s;
        }
        #endregion

        #region element-wise
        //Element-wise
        public static double[][] elementwise_addition(double[][] a, double[][] b)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] + b[i][j];
            return result;
        }
        public static double[][] elementwise_addition(double[][] a, double[][] b, double[][] c)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] + b[i][j] + c[i][j];
            return result;
        }
        public static double[] elementwise_addition(double[] a, double[] b)
        {
            int rows = a.Length;

            double[] result = new double[rows];
            for (int i = 0; i < rows; ++i)
                result[i] = a[i] + b[i];
            return result;
        }
        public static double[] elementwise_addition(double[] a, double[] b, double[] c)
        {
            int rows = a.Length;

            double[] result = new double[rows];
            for (int i = 0; i < rows; ++i)
                result[i] = a[i] + b[i] + c[i];
            return result;
        }
        //public static Matrix operator +(Matrix a, Matrix b) => new Matrix(elementwise_addition(a. arrays, b. arrays));
        //public static Matrix operator +(Matrix a, double b) => new Matrix(elementwise_addition(a. arrays, ToMatrix(a.rows, a.cols, b)));
        public static Matrix operator +(double b, Matrix a) => new Matrix(elementwise_addition(ToMatrix(a.rows, a.cols, b), a. arrays));

        public static double[][] elementwise_sottration(double[][] a, double[][] b)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] - b[i][j];
            return result;
        }
        public static double[] elementwise_sottration(double[] a, double[] b)
        {
            int rows = a.Length;

            double[] result = new double[rows];
            for (int i = 0; i < rows; ++i)
                result[i] = a[i] - b[i];
            return result;
        }

        //public static Matrix operator -(Matrix a, Matrix b) => new Matrix(elementwise_sottration(a. arrays, b. arrays));
        public static Matrix operator -(Matrix a, double b) => new Matrix(elementwise_sottration(a. arrays, ToMatrix(a.rows, a.cols, b)));
        //public static Matrix operator -(double b, Matrix a) => new Matrix(elementwise_sottration(ToMatrix(a.rows, a.cols, b), a. arrays));

        public static double[][] DotProduct(double[][] a, double[][] b)
        {
            if (a.Length == b.Length && a[0].Length == b[0].Length)
            {
                double[][] m = Create(a.Length, a[0].Length);

                Parallel.For(0, a.Length, i =>
                {
                    for (var j = 0; j < a[i].Length; j++)
                    {
                        m[i][j] = a[i][j] * b[i][j];
                    }
                });

                return Create(m);
            }

            double[][] newMatrix = Create(a.Length, b[0].Length);

            if (a[0].Length == b.Length)
            {
                var length = a[0].Length;

                Parallel.For(0, a.Length, i =>
                {
                    for (var j = 0; j < b[0].Length; j++)
                    {
                        var temp = 0.0;

                        for (var k = 0; k < length; k++)
                        {
                            temp += a[i][k] * b[k][j];
                        }

                        newMatrix[i][j] = temp;
                    }
                });
            }

            return Create(newMatrix);
        }
        public static double[][] DotProduct(double[] a, double[] b)
        {
            if (a.Length == b.Length && a.Length == b.Length)
            {
                double[][] m = Create(a.Length, a.Length);

                Parallel.For(0, a.Length, i =>
                {
                    for (var j = 0; j < a.Length; j++)
                    {
                        m[i][j] = a[i] * b[j];
                    }
                });

                return Create(m);
            }

            double[][] newMatrix = Create(a.Length, b.Length);

            if (a.Length == b.Length)
            {
                var length = a.Length;

                Parallel.For(0, a.Length, i =>
                {
                    var temp = 0.0;
                    for (var j = 0; j < b.Length; j++)
                    {
                        temp += a[i] * b[j];
                        newMatrix[i][j] = temp;
                    }
                });
            }

            return Create(newMatrix);
        }
        public static double[][] elementwise_multiplication(Matrix a, Matrix b) => elementwise_multiplication(a. arrays, b. arrays);
        public static double[][] elementwise_multiplication(double[][] a, double[][] b)
        {
            // Hadamard element-wise multiplication
            // assumes a, b have same shape
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = Create(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] * b[i][j];
            return result;
        }
        public static double[] elementwise_multiplication(double[] a, double[] b)
        {
            double[] output = new double[] { };
            for (int i = 0; i <= a.Length; i++)
                output = new double[] { a[i] * b[i] };
            return output;
        }
       // public static Matrix operator *(Matrix a, Matrix b) => new Matrix(elementwise_multiplication(a, b));
        public static Matrix operator *(Matrix a, double b) => new Matrix(elementwise_multiplication(a. arrays, ToMatrix(a.rows, a.cols, b)));
        //public static Matrix operator *(double b, Matrix a) => new Matrix(elementwise_multiplication(ToMatrix(a.rows, a.cols, b), a. arrays));

        public static Matrix operator /(Matrix a, double b) => new Matrix(elementwise_multiplication(a. arrays, ToMatrix(a.rows, a.cols, 1 / b)));

        #endregion

        #region Information
        double Energy(double[][] distribution) => Information(distribution, "e");
        double Energy(double[] distribution) => Information(distribution, "e");
        double Entropy(double[][] distribution) => Information(distribution, "h");
        double Entropy(double[] distribution) => Information(distribution, "h");
        double KullbackLeiblerDivergence(double[] a, double[] b)
        {
            double output = 0;
            double H = Entropy(b);
            for (int i = 0; i <= a.Length; i++)
                output += a[i] * Math.Log(b[i]);
            output *= -1;
            return output + H;
        }
        double Contrast(double[][] distribution) => Information(distribution, "c");
        double InverseDifferenceMoment(double[][] distribution) => Information(distribution, "idm");
        double Information(double[][] distribution, string method)
        {
            double output = 0;
            for (int i = 0; i <= distribution.Length; i++)
                for (int j = 0; j <= distribution.Length; j++)
                    switch (method.ToUpper())
                    {
                        case "e":
                            output += Math.Pow(distribution[i][j], 2);
                            break;
                        case "h":
                            output += distribution[i][j] * Math.Log(distribution[i][j]);
                            break;
                        case "c":
                            output += Math.Pow((i - j + 2), 2) * distribution[i][j];
                            break;
                        case "idm":
                            output += distribution[i][j] / Math.Pow((i - j + 2), 2);
                            break;
                    }
            if (method == "h") output *= -1;
            return output;
        }
        double Information(double[] distribution, string method)
        {
            double output = 0;
            for (int i = 0; i <= distribution.Length; i++)
                switch (method.ToUpper())
                {
                    case "e":
                        output += Math.Pow(distribution[i], 2);
                        break;
                    case "h":
                        output += distribution[i] * Math.Log(distribution[i]);
                        break;
                }
            if (method == "h") output *= -1;
            return output;
        }
        #endregion

        
    }

    public static class MatrixExtension
    {

        public static double[][] Add(this double[][] A, double[][] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] + c[i][j];
                }
            }
            return C;

        }
        public static double[][] Copy(this double[][] copy)
        {
            double[][] res = MatrixCreate(copy.Length, copy[0].Length);
            for (int i = 0; i < res.Length; i++)
            {
                for (int j = 0; j < res[0].Length; j++)
                {
                    res[i][j] = copy[i][j];
                }
            }
            return res;
        }
        public static double[][] MatrixCreate(int rows, int cols)
        {
            // do error checking here
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols];
            return result;
        }
        private static double[][] CreateJagged(int rows, int cols)
        {
            var jagged = new double[rows][];

            for (var i = 0; i < rows; i++)
            {
                jagged[i] = new double[cols];
            }

            return jagged;
        }


        public static double[][] CreateCSRMatrix(double[] data, double[] rows, double[] columns, int rowcount)
        {
            double[][] csr = MatrixCreate(rowcount, (int)columns.Max() + 1);


            for (int i = 0; i < data.Length; i++)
            {
                int row = (int)rows[i];
                if (row == 10)
                {
                    row = 0;
                }
                csr[row][(int)columns[i]] = data[i];
            }
            return csr;
        }
        public static double[][] CreateCSRMatrix(double[] data, double[] rows, double[] columns)
        {
            double[][] csr = MatrixCreate((int)rows.Max() + 1, (int)columns.Max() + 1);


            for (int i = 0; i < data.Length; i++)
            {
                int row = (int)rows[i];
                if (row == 10)
                {
                    row = 0;
                }
                csr[row][(int)columns[i]] = data[i];
            }
            return csr;
        }
        public static double[] RangeArray(double m)
        {
            double[] csr = new double[(int)m];

            for (int i = 0; i < m; i++)
            {
                csr[i] = i;
            }

            return csr;
        }

        public static double[][] Korn(double[][] A, double[][] B)
        {
            double[][] rotate = MatrixCreate(A.Length * B.Length, A[0].Length * B[0].Length);
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    var element = A[i][j];
                    var newInd = i * B.Length;
                    var newIndj = j * B[0].Length;
                    for (int ii = newInd; ii < B.Length + newInd; ii++)
                    {
                        for (int jj = newIndj; jj < B[0].Length + newIndj; jj++)
                        {
                            rotate[ii][jj] = A[i][j] * B[ii - newInd][jj - newIndj];
                        }
                    }

                }
            }
            return rotate;
        }
        public static double[] Scale(this double[] arr, double min, double max)
        {
            double m = (max - min) / (arr.Max() - arr.Min());
            double c = min - arr.Min() * m;
            var newarr = new double[arr.Length];
            for (int i = 0; i < newarr.Length; i++)
                newarr[i] = m * arr[i] + c;
            return newarr;
        }
        public static double[][] Reshape(this double[] A, int x, int y)
        {

            double[][] means = MatrixCreate(x, y);

            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    means[i][j] = A[i * x + j];
                }
            }

            return means;

        }

        public static double[][] Diagonal(this double[] A)
        {

            double[][] means = new double[A.Length][];
            for (int i = 0; i < A.Length; i++)
            {

                means[i] = new double[A.Length];

                means[i][i] = A[i];


            }

            return means;

        }
        public static double[] Diagonal(this double[][] A)
        {

            double[] means = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {

                means[i] = A[i][i];

            }

            return means;

        }
        public static double[][] Transpose(this double[][] A)
        {

            double[][] C = MatrixCreate(A[0].Length, A.Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[j][i] = A[i][j];
                }
            }
            return C;

        }

        public static double[][] Rot90(this double[][] start)
        {
            double[][] rotate = MatrixCreate(start[0].Length, start.Length);
            for (int i = 0; i < start.Length; i++)
            {
                int ith = start[0].Length - 1;
                for (int j = 0; j < start[0].Length; j++)
                {
                    rotate[ith][i] = start[i][j];
                    ith--;
                }
            }
            return rotate;
        }
        public static double[][] Rot90(this double[][] start, int num)
        {
            double[][] res = start;
            for (int i = 0; i < num; i++)
            {
                res = Rot90(res);
            }
            return res;
        }

        public static double[][] ConcatColumnVector(this double[][] first, double[][] second)
        {
            double[][] res = MatrixCreate(1, first[0].Length + second[0].Length);
            for (int i = 0; i < first[0].Length; i++)
            {
                res[0][i] = first[0][i];
            }
            for (int i = first[0].Length; i < second[0].Length; i++)
            {
                res[0][i] = second[0][i - first[0].Length];
            }
            return res;
        }

        public static Tuple<double[][], double[][]> SplitColumnVector(this double[][] res, int firstlen)
        {
            double[][] first = MatrixCreate(1, firstlen);
            double[][] second = MatrixCreate(1, res[0].Length - firstlen);
            for (int i = 0; i < first[0].Length; i++)
            {
                first[0][i] = res[0][i];
            }
            for (int i = first[0].Length; i < second[0].Length; i++)
            {
                second[0][i - first[0].Length] = res[0][i];
            }
            return new Tuple<double[][], double[][]>(first, second);
        }

        #region Statistic
        static void MultiplyKernel(double[][] A, double[][] B, double[][] C, int i)
        {
            double[] iRowA = A[i];
            double[] iRowC = C[i];



            for (int k = 0; k < A[0].Length; k++)
            {

                double[] kRowB = B[k];
                double ikA = iRowA[k];
                for (int j = 0; j < B[0].Length; j++)
                {
                    iRowC[j] += ikA * kRowB[j];
                }
            }
        }
         
        public static double Variance(this double[] A)
        {


            double average = A.Average();
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd * sd;

        }
        public static double[] Mean(this double[][] A)
        {

            double[] means = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    means[i] += A[i][j];
                }
            }
            for (int i = 0; i < means.Length; i++)
            {
                means[i] /= A.Length;
            }
            return means;

        }
        public static double[] Mean(this double[][] A, int dim)
        {
            if (dim == 0)
            {
                return A.Mean();
            }
            else
            {

                double[] means = new double[A[0].Length];
                for (int i = 0; i < A.Length; i++)
                {
                    for (int j = 0; j < A[0].Length; j++)
                    {
                        means[j] += A[i][j];
                    }
                }
                for (int i = 0; i < means.Length; i++)
                {
                    means[i] /= A[0].Length;
                }
                return means;

            }
        }
        public static double StandardDeviation(this double[] A)
        {


            double average = A.Average();
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd;

        }
        public static double StandardDeviation(this double[] A, double average)
        {
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd;

        }
        public static double Mean(this double[] A)
        { 
            double average = A.Average();
            return average; 
        }
        public static double[][] Abs(this double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = Math.Abs(A[i][j]);
                }
            }
            return C;

        }
        public static double[] Abs(this double[] A)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < C.Length; i++)
            {

                C[i] = Math.Abs(A[i]);

            }
            return C;

        }


        #endregion

        #region Adding
        public static double[][] Add(this double[][] A, double c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] + c;
                }
            }
            return C;

        }
        public static double[][] Add(this double[][] A, double[] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] + c[j];
                }
            }
            return C;

        }
        public static double[] Add(this double[] A, double[] c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] + c[i];

            }
            return C;

        }
        public static double[] Add(this double[] A, double c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] + c;

            }
            return C;

        }
        #endregion

        #region Optimization
        public static double Max(this double[][] A)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i].Max();

            }
            return C.Max();

        }

        #endregion
                

        #region Operation Esplicit
        public static double[][] Sqrt(this double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = Math.Sqrt(A[i][j]);
                }
            }
            return C;

        }
        public static double[] Sqrt(this double[] A)
        {

            double[] C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {

                C[i] = Math.Sqrt(A[i]);

            }
            return C;

        }

        public static double[] Sum(this double[][] A, int c)
        {

            double[] C;
            if (c == 0)
            {
                C = new double[A[0].Length];

                for (int i = 0; i < A.Length; i++)
                {
                    for (int j = 0; j < A[0].Length; j++)
                    {
                        C[j] += A[i][j];
                    }
                }
                return C;
            }
            else
            {

                C = new double[A.Length];
                for (int i = 0; i < A.Length; i++)
                {
                    for (int j = 0; j < A[0].Length; j++)
                    {
                        C[i] += A[i][j];
                    }
                }
                return C;
            }


        }
        public static double[] Sum(this double[][] A)
        {

            double[] C;


            C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i] += A[i][j];
                }
            }
            return C;



        }

        public static double[][] Log(this double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = Math.Log(A[i][j]);
                }
            }
            return C;

        }

        public static double[][] Exp(this double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = Math.Exp(A[i][j]);
                }
            }
            return C;

        }

        public static double[] Divide(this double[] A, double c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] / c;

            }
            return C;

        }
        public static double[][] Divide(this double c, double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = c / A[i][j];
                }
            }
            return C;

        }
        public static double[] Divide(this double c, double[] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {
                C[i] = c / A[i];

            }
            return C;

        }
        public static double[][] Divide(this double[][] A, double c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] / c;
                }
            }
            return C;

        }
        public static double[] ElementwiseDivide(this double[] A, double[] c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] / c[i];

            }
            return C;

        }
        public static double[][] ElementwiseDivide(this double[][] A, double[] b, int dimension = 0, bool inPlace = false)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    if (dimension == 0)
                    {
                        C[i][j] = A[i][j] / b[i];

                    }
                    else
                    {

                        C[i][j] = A[i][j] / b[j];
                    }

                }
            }

            return C;
        }
        public static double[][] ElementwiseDivide(this double[][] A, double[][] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] / c[i][j];
                }
            }
            return C;

        }
         
        public static double[][] Subtract(this double[][] A, double[][] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] - c[i][j];
                }
            }
            return C;

        }
        public static double[][] Subtract(this double[][] A, double c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] - c;
                }
            }
            return C;

        }
        public static double[][] Subtract(this double[][] A, double[] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);
            if (c.Length == A[0].Length)
            {
                for (int i = 0; i < A.Length; i++)
                {
                    for (int j = 0; j < A[0].Length; j++)
                    {
                        C[i][j] = A[i][j] - c[j];
                    }
                }

            }
            else
            {

                for (int i = 0; i < A.Length; i++)
                {
                    for (int j = 0; j < A[0].Length; j++)
                    {
                        C[i][j] = A[i][j] - c[i];
                    }
                }
            }
            return C;

        }
        public static double[] Subtract(this double[] A, double c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] - c;

            }
            return C;

        }
        public static double[] Subtract(this double c, double[] A)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] - c;

            }
            return C;

        }
        public static double[] Subtract(this double[] A, double[] c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] - c[i];

            }
            return C;

        }
        public static void SubtractMatrix(double[][] A, double[][] c)
        {
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    A[i][j] -= c[i][j];
                }
            }
        }
        public static double[][] Subtract(this double c, double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = c - A[i][j];
                }
            }
            return C;

        }

        public static void MultiplyScalar(double[][] A, double c)
        {
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    A[i][j] *= c;
                }
            }
        }
        public static double[][] Multiply(this double[][] A, double[][] B)
        {

            double[][] C = MatrixCreate(A.Length, B[0].Length);

            var source = Enumerable.Range(0, A.Length);
            var pquery = from num in source.AsParallel()
                         select num;
            pquery.ForAll((e) => MultiplyKernel(A, B, C, e));
            return C;

        }
        public static double[][] Multiply(this double[][] A, double c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] * c;
                }
            }
            return C;

        }
        public static double[][] Multiply(this double c, double[][] A)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] * c;
                }
            }
            return C;
        }
        public static double[] Multiply(this double c, double[] A)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] * c;

            }
            return C;

        }
        public static double[][] ElementwiseMultiply(this double[][] A, double[][] c)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = A[i][j] * c[i][j];
                }
            }
            return C;

        }
        public static double[] Multiply(this double[] A, double c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i] * c;

            }
            return C;

        }

        public static double[][] Pow(this double[][] A, int d)
        {

            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    C[i][j] = Math.Pow(A[i][j], d);
                }
            }
            return C;

        }
        public static double[] Pow(this double[] A, int d)
        {

            double[] C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {

                C[i] = Math.Pow(A[i], d);

            }
            return C;

        }
        public static double[] ElementwisePower(this double[] A, int pow)
        {

            double[] res = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                res[i] = Math.Pow(A[i], pow);
            }
            return res;

        }

        #endregion
         
        #region Randomization
        private static Random rand = new Random(); //reuse this if you are generating many

        static Random rand3 = new Random(3);
        public static double[][] RandomN(int rows, int cols, double min, double max)
        {
            // do error checking here
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
            {
                result[i] = new double[cols];
                for (int j = 0; j < cols; j++)
                {
                    double mean = 0;
                    double stdDev = Math.Pow(10, -4);
                    double u1 = rand.NextDouble(); //these are uniform(0,1) random doubles
                    double u2 = rand.NextDouble();
                    double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) *
                                 Math.Sin(2.0 * Math.PI * u2); //random normal(0,1)
                    double randNormal =
                                 mean + stdDev * randStdNormal; //random normal(mean,stdDev^2)


                    result[i][j] = randNormal;
                }
            }
            return result;
        }

        public static double[][] Random(int rows, int cols, double min, double max)
        {
            // do error checking here
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
            {
                result[i] = new double[cols];
                for (int j = 0; j < cols; j++)
                {
                    result[i][j] = min + (rand3.NextDouble() * (max - min));
                }
            }
            return result;
        }
#endregion

        #region Normalization
        public static double Norm2(this double[][] A)
        {
            double norm = 0.0;
            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < A[0].Length; j++)
                {
                    norm += A[i][j] * A[i][j];
                }
            }
            return (double)Math.Sqrt(norm);

        }

        public static double Norm2(this double[] A)
        {
            double norm = 0.0;
            for (int i = 0; i < A.Length; i++)
            {

                norm += A[i] * A[i];

            }
            return (double)Math.Sqrt(norm);

        }
        #endregion
                
        #region Getting
        public static double[][] GetColumns(this double[][] A, int[] c)
        {

            double[][] C = MatrixCreate(A.Length, c.Length);

            for (int i = 0; i < A.Length; i++)
            {
                for (int j = 0; j < c.Length; j++)
                {
                    C[i][j] = A[i][c[j]];
                }
            }
            return C;

        }

        public static double[] GetColumn(this double[][] A, int c)
        {

            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
            {

                C[i] = A[i][c];

            }
            return C;

        }

        public static double[] GetRow(this double[][] A, int c)
        {

            double[] C = new double[A[0].Length];

            for (int i = 0; i < C.Length; i++)
            {

                C[i] = A[c][i];

            }
            return C;

        }
        public static double Get(this double[][] A, int x, int y)
        {
            return A[x][y];
        }
        #endregion

        #region Setting
        public static void Set(this double[][] A, int x, int y, double val)
        {
            A[x][y] = val;
        }
        #endregion

        #region Initialization
        public static double[] Ones(double m)
        {
            double[] csr = new double[(int)m];
            for (int i = 0; i < m; i++)
            {
                csr[i] = 1;
            }
            return csr;
        }
        public static double[] Ones(int n)
        {
            double[] res = new double[n];
            for (int i = 0; i < n; i++)
            {
                res[i] = 1;
            }
            return res;
        }
        public static double[][] Ones(int n, int m)
        {
            double[][] res = MatrixCreate(n, m);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    res[i][j] = 1;
                }
            }
            return res;
        }
         
        public static double[] Zeros(int n)
        {
            double[] res = new double[n];
            for (int i = 0; i < n; i++)
            {
                res[i] = 0;
            }
            return res;
        }
        public static double[][] Zeros(int n, int m)
        {
            double[][] res = MatrixCreate(n, m);
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < m; j++)
            //    {
            //        res[i][j] = 0;
            //    }
            //}
            return res;
        }
         
        #endregion
          
    }
 
    /*
    partial class Matrix
    {
        /// Contains the rows of the matrix as elements, which are ArrayLists as well.        
        private ArrayList  arrayss;

        /// Number of rows of the matrix.
        public int RowCount => rowCount;

        /// Number of columns of the matrix.
        public int ColumnCount => columnCount;

        /// Number of rows of the matrix.
        private int rowCount;

        /// Number of columns of the matrix.
        private int columnCount;

        #region Constructors


        /// Inits empty matrix         
        public Matrix()
        {
             arrayss = new ArrayList();
            rowCount = 0;
            columnCount = 0;
        }

        /// Creates m by n matrix filled with zeros; same as Zeros(m, n).        
        /// <param name="m">Number of rows</param>
        /// <param name="n">Number of columns</param>
        public Matrix(int m, int n)
        {
            rowCount = m;
            columnCount = n;

             arrayss = new ArrayList(m);

            for (int i = 0; i < m; i++)
            {
                 arrayss.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList) arrayss[i]).Add(Complex.Zero);
                }
            }
        }

        /// Inits square matrix        
        /// <param name="n"></param>
        public Matrix(int n)
        {
            rowCount = n;
            columnCount = n;

             arrayss = new ArrayList(n);

            for (int i = 0; i < n; i++)
            {
                 arrayss.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList) arrayss[i]).Add(Complex.Zero);
                }
            }
        }

        /// Creates one by one matrix containing x        
        /// <param name="x"></param>
        public Matrix(Complex x)
        {
            rowCount = 1;
            columnCount = 1;

             arrayss = new ArrayList(1);

             arrayss.Add(new ArrayList(1));

            ((ArrayList) arrayss[0]).Add(x);
        }

        /// Creates matrix from 2-d Complex array.        
        /// <param name=" arrayss"></param>
        public Matrix(Complex[,]  arrayss)
        {
            if ( arrayss == null)
            {
                 arrayss = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int) arrayss.GetLongLength(0);
            columnCount = (int) arrayss.GetLongLength(1);

             arrayss = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                 arrayss.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList) arrayss[i]).Add( arrayss[i, j]);
                }
            }
        }

        /// Creates column vector from Complex array.        
        /// <param name=" arrayss"></param>
        public Matrix(Complex[]  arrayss)
        {
            if ( arrayss == null)
            {
                 arrayss = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount =  arrayss.Length;
            columnCount = 1;

             arrayss = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                 arrayss.Add(new ArrayList(1));

                ((ArrayList) arrayss[i]).Add( arrayss[i]);
            }
        }

        /// Creates one by one matrix containing x        
        /// <param name="x"></param>
        public Matrix(double x)
        {
            rowCount = 1;
            columnCount = 1;

             arrayss = new ArrayList(1);

             arrayss.Add(new ArrayList(1));

            ((ArrayList) arrayss[0]).Add(new Complex(x));
        }

        /// Creates matrix from 2-d double array.        
        /// <param name=" arrayss"></param>
        public Matrix(double[,]  arrayss)
        {
            if ( arrayss == null)
            {
                 arrayss = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int) arrayss.GetLongLength(0);
            columnCount = (int) arrayss.GetLongLength(1);

             arrayss = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                 arrayss.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList) arrayss[i]).Add(new Complex( arrayss[i, j]));
                }
            }
        }

        /// Creates matrix from 2-d double array.        
        /// <param name=" arrayss"></param>
        public Matrix(double[][]  arrayss)
        {
            if ( arrayss == null)
            {
                 arrayss = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int) arrayss.GetLongLength(0);
            columnCount = (int) arrayss.GetLongLength(1);

             arrayss = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                 arrayss.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList) arrayss[i]).Add(new Complex( arrayss[i][j]));
                }
            }
        }

        /// Creates column vector from double array.        
        /// <param name=" arrayss"></param>
        public Matrix(double[]  arrayss)
        {
            if ( arrayss == null)
            {
                 arrayss = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount =  arrayss.Length;
            columnCount = 1;

             arrayss = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                 arrayss.Add(new ArrayList(1));

                ((ArrayList) arrayss[i]).Add(new Complex( arrayss[i]));
            }
        }

        /// Creates real matrix from string, e.g. "1,0;0,1" gives the 2 by 2 identity matrix.
        /// Not fast, but easy to use, if matrices are to be entered by hand or read from text files.        
        /// <param name="matrix">Matrix coded as string. Lines are separated by a semicolon, column elements by a comma.</param>
        public Matrix(string matrix_string)
        {
            // remove spaces
            matrix_string = matrix_string.Replace(" ", "");

            // split string into rows, use ';' as separator
            string[] rows = matrix_string.Split(new char[] { ';' });

            // init  arrayss, RowCount, ColumnCount
            rowCount = rows.Length;
             arrayss = new ArrayList(rowCount);
            columnCount = 0;

            for (int i = 0; i < rowCount; i++)
                 arrayss.Add(new ArrayList());

            string[] curcol;

            //try
            {
                for (int i = 1; i <= rowCount; i++)
                {
                    curcol = rows[i - 1].Split(new char[] { ',' });

                    for (int j = 1; j <= curcol.Length; j++)
                    {
                        this[i, j] = new Complex(Convert.ToDouble(curcol[j - 1]));
                    }
                }
            }

        }

        #endregion

        #region Static func

        /// Retrieves the j-th canoncical basis vector of the IR^n.        
        /// <param name="n">Dimension of the basis.</param>
        /// <param name="j">Index of canonical basis vector to be retrieved.</param>          
        public static Matrix E(int n, int j)
        {
            Matrix e = Zeros(n, 1);
            e[j] = Complex.One;

            return e;
        }

        /// Returns 1 if i = j, and 0 else.        
        /// <param name="i"></param>
        /// <param name="j"></param>          
        public static Complex KroneckerDelta(int i, int j) => new Complex(Math.Min(Math.Abs(i - j), 1));

        /// Creates m by n chessboard matrix with interchangíng ones and zeros.        
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="even">Indicates, if matrix entry (1,1) equals zero.</param>          
        public static Matrix ChessboardMatrix(int m, int n, bool even)
        {
            Matrix M = new Matrix(m, n);

            if (even)
                for (int i = 1; i <= m; i++)
                    for (int j = 1; j <= n; j++)
                        M[i, j] = KroneckerDelta((i + j) % 2, 0);
            else
                for (int i = 1; i <= m; i++)
                    for (int j = 1; j <= n; j++)
                        M[i, j] = KroneckerDelta((i + j) % 2, 1);

            return M;
        }

        /// Creates m by n chessboard matrix with interchangíng ones and zeros.
        /// <param name="n">Number of columns.</param>
        /// <param name="even">Indicates, if matrix entry (1,1) equals zero.</param>          
        public static Matrix ChessboardMatrix(int n, bool even)
        {
            Matrix M = new Matrix(n);

            if (even)
                for (int i = 1; i <= n; i++)
                    for (int j = 1; j <= n; j++)
                        M[i, j] = KroneckerDelta((i + j) % 2, 0);
            else
                for (int i = 1; i <= n; i++)
                    for (int j = 1; j <= n; j++)
                        M[i, j] = KroneckerDelta((i + j) % 2, 1);

            return M;
        }

        /// Creates m by n matrix filled with zeros.        
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <returns>m by n matrix filled with zeros.</returns>
        public static Matrix Zeros(int m, int n) => new Matrix(m, n);

        /// Creates n by n matrix filled with zeros.
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <returns>n by n matrix filled with zeros.</returns>
        public static Matrix Zeros(int n) => NewMethod(n);

        private static Matrix NewMethod(int n) => new Matrix(n);

        /// Creates m by n matrix filled with ones.
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <returns>m by n matrix filled with ones.</returns>        
        public static Matrix Ones(int m, int n)
        {
            Matrix M = new Matrix(m, n);

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)M. arrayss[i])[j] = Complex.One;
                }
            }

            return M;
        }

        /// Creates n by n matrix filled with ones.
        /// <param name="n">Number of columns.</param>
        /// <returns>n by n matrix filled with ones.</returns>        
        public static Matrix Ones(int n)
        {
            Matrix M = new Matrix(n);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)M. arrayss[i])[j] = Complex.One;
                }
            }

            return M;
        }

        /// Creates n by n identity matrix.
        /// <param name="n">Number of rows and columns respectively.</param>
        /// <returns>n by n identity matrix.</returns>
        public static Matrix Identity(int n) => Diag(Ones(n, 1));

        /// Creates teh n by n identity matrix.
        /// <param name="n">Number of rows and columns, resp.</param>
        public static Matrix Eye(int n) => Identity(n);

        /// Vertically concats matrices A and B, which do not have to be of the same height.
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns>Matrix [A|B]</returns>
        public static Matrix VerticalConcat(Matrix A, Matrix B)
        {

            Matrix C = A.Column(1);

            for (int j = 2; j <= A.ColumnCount; j++)
            {
                C.InsertColumn(A.Column(j), j);
            }


            for (int j = 1; j <= B.ColumnCount; j++)
            {
                C.InsertColumn(B.Column(j), C.ColumnCount + 1);
            }

            return C;
        }
        public static Matrix VerticalConcat(Matrix[] A)
        {
            if (A == null)
                throw new ArgumentNullException();
            else if (A.Length == 1)
                return A[0];
            else
            {
                Matrix C = VerticalConcat(A[0], A[1]);

                for (int i = 2; i < A.Length; i++)
                {
                    C = VerticalConcat(C, A[i]);
                }

                return C;
            }
        }
        public static Matrix HorizontalConcat(Matrix A, Matrix B)
        {
            Matrix C = A.Row(1);


            for (int i = 2; i <= A.RowCount; i++)
            {
                C.InsertRow(A.Row(i), i);
            }


            for (int i = 1; i <= B.RowCount; i++)
            {
                C.InsertRow(B.Row(i), C.RowCount + 1);
            }

            return C;
        }
        public static Matrix HorizontalConcat(Matrix[] A)
        {
            if (A == null)
                throw new ArgumentNullException();
            else if (A.Length == 1)
                return A[0];
            else
            {
                Matrix C = HorizontalConcat(A[0], A[1]);

                for (int i = 2; i < A.Length; i++)
                {
                    C = HorizontalConcat(C, A[i]);
                }

                return C;
            }
        }

        /// Generates diagonal matrix        
        /// <param name="diag_vector">column vector containing the diag elements</param>          
        public static Matrix Diag(Matrix diag_vector)
        {
            int dim = diag_vector.VectorLength();

            if (dim == 0)
                throw new ArgumentException("diag_vector must be 1xN or Nx1");

            Matrix M = new Matrix(dim, dim);

            for (int i = 1; i <= dim; i++)
            {
                M[i, i] = diag_vector[i];
            }

            return M;

        }

        /// Generates diagonal matrix
        /// <param name="diag_vector">column vector containing the diag elements</param>          
        public static Matrix Diag(Matrix diag_vector, int offset)
        {
            int dim = diag_vector.VectorLength();


            if (dim == 0)
                throw new ArgumentException("diag_vector must be 1xN or Nx1.");

            //if (Math.Abs(offset) >= dim)
            //    throw new ArgumentException("Absolute  arrays of offset must be less than length of diag_vector.");

            Matrix M = new Matrix(dim + Math.Abs(offset), dim + Math.Abs(offset));
            dim = M.RowCount;

            if (offset >= 0)
            {
                for (int i = 1; i <= dim - offset; i++)
                {
                    M[i, i + offset] = diag_vector[i];
                }
            }
            else
            {
                for (int i = 1; i <= dim + offset; i++)
                {
                    M[i - offset, i] = diag_vector[i];
                }
            }

            return M;

        }

        /// Generates tri-diagonal square matrix with constant  arrayss on main and secondary diagonals.        
        /// <param name="l"> arrays of lower secondary diagonal.</param>
        /// <param name="d"> arrays of main diagonal.</param>
        /// <param name="u"> arrays of upper secondary diagonal.</param>
        /// <param name="n">Dimension of the output matrix.</param>
        /// <returns>nxn tri-diagonal matrix.</returns>
        public static Matrix TriDiag(Complex l, Complex d, Complex u, int n)
        {
            if (n <= 1)
                throw new ArgumentException("Matrix dimension must greater than one.");

            return Diag(l * Ones(n - 1, 1), -1) + Diag(d * Ones(n, 1)) + Diag(u * Ones(n - 1, 1), 1);
        }

        /// Generates tri-diagonal square matrix with overloaded vectors
        /// as main and secondary diagonals. The dimension of the output
        /// matrix is determined by the length of d.

        /// <param name="l">Lower secondary diagonal vector.</param>
        /// <param name="d">Main diagonal vector.</param>
        /// <param name="u">Upper secondary diagonal vector.</param>

        public static Matrix TriDiag(Matrix l, Matrix d, Matrix u)
        {
            int sizeL = l.VectorLength();
            int sizeD = d.VectorLength();
            int sizeU = u.VectorLength();

            if (sizeL * sizeD * sizeU == 0)
                throw new ArgumentException("At least one of the paramter matrices is not a vector.");

            if (sizeL != sizeU)
                throw new ArgumentException("Lower and upper secondary diagonal must have the same length.");

            if (sizeL + 1 != sizeD)
                throw new ArgumentException("Main diagonal must have exactly one element more than the secondary diagonals.");

            return Diag(l, -1) + Diag(d) + Diag(u, 1);
        }

        /// Implements the dot product of two vectors.
        /// <param name="v">Row or column vector.</param>
        /// <param name="w">Row or column vector.</param>
        /// <returns>Dot product.</returns>
        public static Complex Dot(Matrix v, Matrix w)
        {
            int m = v.VectorLength();
            int n = w.VectorLength();

            if (m == 0 || n == 0)
                throw new ArgumentException("Arguments need to be vectors.");
            else if (m != n)
                throw new ArgumentException("Vectors must be of the same length.");

            Complex buf = Complex.Zero;

            for (int i = 1; i <= m; i++)
            {
                buf += v[i] * w[i];
            }

            return buf;
        }

        /// Calcs the n-th Fibonacci-number in O(n)
        /// <param name="n"></param>
        public static Complex Fib(int n)
        {
            Matrix M = Ones(2, 2);
            M[2, 2] = Complex.Zero;

            return (M ^ (n - 1))[1, 1];
        }

        /// Creates n by n matrix filled with random  arrayss in [0,1];
        /// all entries on the main diagonal are zero.
        /// <param name="n"></param>
        public static Matrix RandomGraph(int n)
        {
            Matrix buf = Random(n, n);

            buf -= Diag(buf.DiagVector());

            return buf;
        }

        /// Creates n by n matrix filled with random  arrayss in [0,1];
        /// all entries on the main diagonal are zero.
        /// A specified random percentage of edges has weight positive infinity.
        /// <param name="n"></param>
        /// <param name="p">Defines probability for an edge being less than +infty. Should be in [0,1],
        /// p = 1 gives complete directed graph; p = 0 gives no edges.</param>
        public static Matrix RandomGraph(int n, double p)
        {
            Matrix buf = new Matrix(n);

            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (i == j) buf[i, j] = Complex.Zero;
                    else if (r.NextDouble() < p) buf[i, j] = new Complex(r.NextDouble());
                    else buf[i, j] = new Complex(double.PositiveInfinity);

            return buf;
        }

        /// Creates m by n matrix filled with random  arrayss in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public static Matrix Random(int m, int n)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    M[i, j] = new Complex(r.NextDouble());
                }
            }

            return M;
        }

        /// Creates n by n matrix filled with random  arrayss in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public static Matrix Random(int n)
        {
            Matrix M = new Matrix(n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    M[i, j] = new Complex(r.NextDouble());
                }
            }

            return M;
        }

        /// Creates n by n matrix filled with random  arrayss in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="n">Number of rows and columns each.</param>
        public static Matrix Random(int n, int lo, int hi)
        {
            Matrix M = new Matrix(n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    M[i, j] = new Complex((double)r.Next(lo, hi));
                }
            }

            return M;
        }

        /// Creates m by n random zero one matrix with probability p for a one.
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a  arrays in [0,1].</param>
        public static Matrix RandomZeroOne(int m, int n, double p)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }

        /// Creates n by n random zero one matrix with probability p for a one.
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a  arrays in [0,1].</param>
        public static Matrix RandomZeroOne(int n, double p)
        {
            Matrix M = new Matrix(n, n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }

        /// Creates m by n matrix filled with random  arrayss in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        public static Matrix Random(int m, int n, int lo, int hi)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    M[i, j] = new Complex((double)r.Next(lo, hi));
                }
            }

            return M;
        }

        public static Matrix Vandermonde(Complex[] x)
        {
            if (x == null || x.Length < 1)
                throw new ArgumentNullException();

            int n = x.Length - 1;

            Matrix V = new Matrix(n + 1);

            for (int i = 0; i <= n; i++)
                for (int p = 0; p <= n; p++)
                    V[i + 1, p + 1] = Complex.Pow(x[i], p);

            return V;
        }

        /// Computes all shortest distance between any vertices in a given graph.        
        /// <param name="adjacence_matrix">Square adjacence matrix. The main diagonal
        /// is expected to consist of zeros, any non-existing edges should be marked
        /// positive infinity.</param>
        /// <returns>Two matrices D and P, where D[u,v] holds the distance of the shortest
        /// path between u and v, and P[u,v] holds the shortcut vertex on the way from u to v.</returns>
        public static Matrix[] Floyd(Matrix adjacence_matrix)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Expected square matrix.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.RowCount;

            Matrix D = adjacence_matrix.Clone(); // distance matrix
            Matrix P = new Matrix(n);

            double buf;

            for (int k = 1; k <= n; k++)
                for (int i = 1; i <= n; i++)
                    for (int j = 1; j <= n; j++)
                    {
                        buf = D[i, k].Re + D[k, j].Re;
                        if (buf < D[i, j].Re)
                        {
                            D[i, j].Re = buf;
                            P[i, j].Re = k;
                        }
                    }

            return new Matrix[] { D, P };
        }

        /// Returns the shortest path between two given vertices i and j as int array.        
        /// <param name="P">Path matrix as returned from Floyd().</param>
        /// <param name="i">One-based index of start vertex.</param>
        /// <param name="j">One-based index of end vertex.</param>          
        public static ArrayList FloydPath(Matrix P, int i, int j)
        {
            if (!P.IsSquare())
                throw new ArgumentException("Path matrix must be square.");
            else if (!P.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            ArrayList path = new ArrayList();
            path.Add(i);

            //int borderliner = 0;
            //int n = P.Size()[0] + 1; // shortest path cannot have more than n vertices! 

            while (P[i, j] != 0)
            {
                i = Convert.ToInt32(P[i, j]);
                path.Add(i);

                //borderliner++;

                //if (borderliner == n)
                //    throw new FormatException("P was not a Floyd path matrix.");
            }

            path.Add(j);

            return path;
        }

        /// Performs depth-first search for a graph given by its adjacence matrix.        
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero  arrays otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrix DFS(Matrix adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");


            int n = adjacence_matrix.RowCount;


            if (root < 1 || root > n)
                throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");

            Matrix spanTree = new Matrix(n);

            bool[] marked = new bool[n + 1];

            Stack todo = new Stack();
            todo.Push(root);
            marked[root] = true;

            // adajacence lists for each vertex
            ArrayList[] A = new ArrayList[n + 1];

            for (int i = 1; i <= n; i++)
            {
                A[i] = new ArrayList();

                for (int j = 1; j <= n; j++)
                    if (adjacence_matrix[i, j].Re != 0 && adjacence_matrix[i, j].Im != double.PositiveInfinity)
                        A[i].Add(j);
            }

            int v, w;

            while (todo.Count > 0)
            {
                v = (int)todo.Peek();

                if (A[v].Count > 0)
                {
                    w = (int)A[v][0];

                    if (!marked[w])
                    {
                        marked[w] = true; // mark w
                        spanTree[v, w].Re = 1; // mark vw
                        todo.Push(w); // one more to search
                    }

                    A[v].RemoveAt(0);
                }
                else
                    todo.Pop();
            }

            return spanTree;
        }

        /// Performs broad-first search for a graph given by its adjacence matrix.        
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero  arrays otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrix BFS(Matrix adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.RowCount;


            if (root < 1 || root > n)
                throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");

            Matrix spanTree = new Matrix(n);

            bool[] marked = new bool[n + 1];

            Queue todo = new Queue();
            todo.Enqueue(root);
            marked[root] = true;

            // adajacence lists for each vertex
            ArrayList[] A = new ArrayList[n + 1];

            for (int i = 1; i <= n; i++)
            {
                A[i] = new ArrayList();

                for (int j = 1; j <= n; j++)
                    if (adjacence_matrix[i, j].Re != 0 && adjacence_matrix[i, j].Re != double.PositiveInfinity)
                        A[i].Add(j);
            }

            int v, w;

            while (todo.Count > 0)
            {
                v = (int)todo.Peek();

                if (A[v].Count > 0)
                {
                    w = (int)A[v][0];

                    if (!marked[w])
                    {
                        marked[w] = true; // mark w
                        spanTree[v, w].Re = 1; // mark vw
                        todo.Enqueue(w); // one more to search
                    }

                    A[v].RemoveAt(0);
                }
                else
                    todo.Dequeue();
            }

            return spanTree;
        }

        /// Creates a random matrix filled with zeros and ones.        
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>          
        public static Matrix ZeroOneRandom(int m, int n, double p)
        {
            Random r = new Random();

            Matrix buf = Zeros(m, n);

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;
                }
            }

            return buf;
        }

        /// Creates a random matrix filled with zeros and ones.                
        /// <param name="n">Number of rows and columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>          
        public static Matrix ZeroOneRandom(int n, double p)
        {
            Random r = new Random();

            Matrix buf = Zeros(n);

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;
                }
            }

            return buf;
        }

        /// Computes the Householder vector.        
        /// <param name="x"></param>          
        private static Matrix[] HouseholderVector(Matrix x)
        {
            //throw new NotImplementedException("Supposingly buggy!");

            //if (!x.IsReal())
            //    throw new ArgumentException("Cannot compute housholder vector of non-real vector.");

            int n = x.VectorLength();

            if (n == 0)
                throw new InvalidOperationException("Expected vector as argument.");

            Matrix y = x / x.Norm();
            Matrix buf = y.Extract(2, n, 1, 1);
            Complex s = Dot(buf, buf);

            Matrix v = Zeros(n, 1);
            v[1] = Complex.One;

            v.Insert(2, 1, buf);

            double beta = 0;

            if (s != 0)
            {
                Complex mu = Complex.Sqrt(y[1] * y[1] + s);
                if (y[1].Re <= 0)
                    v[1] = y[1] - mu;
                else
                    v[1] = -s / (y[1] + mu);

                beta = 2 * v[1].Re * v[1].Re / (s.Re + v[1].Re * v[1].Re);
                v = v / v[1];
            }

            return new Matrix[] { v, new Matrix(beta) };

        }

        /// Constructs block matrix [A, B; C, D].
        /// <param name="A">Upper left sub matrix.</param>
        /// <param name="B">Upper right sub matrix.</param>
        /// <param name="C">Lower left sub matrix.</param>
        /// <param name="D">Lower right sub matrix.</param>
        public static Matrix BlockMatrix(Matrix A, Matrix B, Matrix C, Matrix D)
        {

            if (A.RowCount != B.RowCount || C.RowCount != D.RowCount
                || A.ColumnCount != C.ColumnCount || B.ColumnCount != D.ColumnCount)
                throw new ArgumentException("Matrix dimensions must agree.");

            Matrix R = new Matrix(A.RowCount + C.RowCount, A.ColumnCount + B.ColumnCount);

            for (int i = 1; i <= R.rowCount; i++)
                for (int j = 1; j <= R.columnCount; j++)
                    if (i <= A.RowCount)
                    {
                        if (j <= A.ColumnCount)
                            R[i, j] = A[i, j];
                        else
                            R[i, j] = B[i, j - A.ColumnCount];
                    }
                    else
                    {
                        if (j <= C.ColumnCount)
                            R[i, j] = C[i - A.RowCount, j];
                        else
                            R[i, j] = D[i - A.RowCount, j - C.ColumnCount];
                    }

            return R;
        }

        /// For this matrix A, this method solves Ax = b via LU factorization with column pivoting.        
        /// <param name="b">Vector of appropriate length.</param>
        /// <remarks>Approximately n^3/3 + 2n^2 dot operations ~> O(n^3)</remarks>
        public static Matrix Solve(Matrix A, Matrix b)
        {
            Matrix A2 = A.Clone();
            Matrix b2 = b.Clone();


            if (!A2.IsSquare())
                throw new InvalidOperationException("Cannot uniquely solve non-square equation system.");

            int n = A2.RowCount;

            Matrix P = A2.LUSafe();

            // We know: PA = LU => [ Ax = b <=> P'LUx = b <=> L(Ux) = (Pb)] since P is orthogonal
            // set y := Ux, solve Ly = Pb by forward insertion
            // and Ux = y by backward insertion

            b2 = P * b2;

            // this solves Ly = Pb
            (A2.ExtractLowerTrapeze() - Diag(A2.DiagVector()) + Identity(n)).ForwardInsertion(b2);

            // this solves Ux = y
            (A2.ExtractUpperTrapeze()).BackwardInsertion(b2);

            return b2;


        }

        #endregion

        #region Dynamic funcs

        #region Matrix manipulations, extractions and decompositions


        /// Returns the matrix of the real parts of the entries of this matrix.
        public Matrix Re()
        {
            Matrix M = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    M[i, j] = new Complex(this[i, j].Re);

            return M;
        }

        /// Returns the matrix of the imaginary parts of the entries of this matrix.
        public Matrix Im()
        {
            Matrix M = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    M[i, j] = new Complex(this[i, j].Im);

            return M;
        }

        /// Performs Hessenberg-Householder reduction, where {H, Q}
        /// is returned, with H Hessenbergian, Q orthogonal and H = Q'AQ.        
        public Matrix[] HessenbergHouseholder()
        {
            //throw new NotImplementedException("Still buggy!");

            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform Hessenberg Householder decomposition of non-square matrix.");

            int n = rowCount;
            Matrix Q = Identity(n);
            Matrix H = this.Clone();
            Matrix I, N, R, P;
            Matrix[] vbeta = new Matrix[2];
            int m;

            // don't try to understand from the code alone.
            // this is pure magic to me - mathematics, reborn as code.
            for (int k = 1; k <= n - 2; k++)
            {
                vbeta = HouseholderVector(H.Extract(k + 1, n, k, k));
                I = Identity(k);
                N = Zeros(k, n - k);

                m = vbeta[0].VectorLength();
                R = Identity(m) - vbeta[1][1, 1] * vbeta[0] * vbeta[0].Transpose();

                H.Insert(k + 1, k, R * H.Extract(k + 1, n, k, n));
                H.Insert(1, k + 1, H.Extract(1, n, k + 1, n) * R);

                P = BlockMatrix(I, N, N.Transpose(), R);

                Q = Q * P;
            }

            return new Matrix[] { H, Q };

        }

        /// Extract sub matrix.
        /// <param name="i1">Start row.</param>
        /// <param name="i2">End row.</param>
        /// <param name="j1">Start column.</param>
        /// <param name="j2">End column.</param>
        public Matrix Extract(int i1, int i2, int j1, int j2)
        {
            if (i2 < i1 || j2 < j1 || i1 <= 0 || j2 <= 0 || i2 > rowCount || j2 > columnCount)
                throw new ArgumentException("Index exceeds matrix dimension.");

            Matrix B = new Matrix(i2 - i1 + 1, j2 - j1 + 1);

            for (int i = i1; i <= i2; i++)
                for (int j = j1; j <= j2; j++)
                    B[i - i1 + 1, j - j1 + 1] = this[i, j];

            return B;
        }

        /// Extracts lower trapeze matrix of this matrix.
        public Matrix ExtractLowerTrapeze()
        {
            Matrix buf = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    buf[i, j] = this[i, j];
                }
            }

            return buf;
        }

        /// Extracts upper trapeze matrix of this matrix.
        public Matrix ExtractUpperTrapeze()
        {
            Matrix buf = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
            {
                for (int j = i; j <= columnCount; j++)
                {
                    buf[i, j] = this[i, j];
                }
            }

            return buf;
        }

        /// Splits matrix into its column vectors.
        /// <returns>Array of column vectors.</returns>
        public Matrix[] ColumnVectorize()
        {
            Matrix[] buf = new Matrix[columnCount];

            for (int j = 1; j <= buf.Length; j++)
            {
                buf[j] = this.Column(j);
            }

            return buf;
        }

        /// Splits matrix into its row vectors.
        /// <returns>Array of row vectors.</returns>
        public Matrix[] RowVectorize()
        {
            Matrix[] buf = new Matrix[rowCount];

            for (int i = 1; i <= buf.Length; i++)
            {
                buf[i] = this.Row(i);
            }

            return buf;
        }

        /// Flips matrix vertically.
        public void VerticalFlip() =>  arrayss.Reverse();

        /// Flips matrix horizontally.
        public void HorizontalFlip()
        {
            for (int i = 0; i < rowCount; i++)
            {
                ((ArrayList) arrayss[i]).Reverse();
            }
        }

        /// Swaps columns at specified indices. The latter do not have to be ordered.
        /// When equal, nothing is done.
        /// <param name="j1">One-based index of first col.</param>
        /// <param name="j2">One-based index of second col.</param>       
        public void SwapColumns(int j1, int j2)
        {
            if (j1 <= 0 || j1 > columnCount || j2 <= 0 || j2 > columnCount)
                throw new ArgumentException("Indices must be positive and <= number of cols.");

            if (j1 == j2)
                return;

            // ArrayList indices are zero-based
            j1--;
            j2--;
            object buf;

            for (int i = 0; i < rowCount; i++)
            {
                buf = ((ArrayList) arrayss[i])[j1];
                ((ArrayList) arrayss[i])[j1] = ((ArrayList) arrayss[i])[j2];
                ((ArrayList) arrayss[i])[j2] = buf;
            }
        }

        /// Swaps rows at specified indices. The latter do not have to be ordered.
        /// When equal, nothing is done.
        /// <param name="i1">One-based index of first row.</param>
        /// <param name="i2">One-based index of second row.</param>        
        public void SwapRows(int i1, int i2)
        {
            if (i1 <= 0 || i1 > rowCount || i2 <= 0 || i2 > rowCount)
                throw new ArgumentException("Indices must be positive and <= number of rows.");

            if (i1 == i2)
                return;

            ArrayList buf = (ArrayList) arrayss[--i1];
             arrayss[i1] =  arrayss[--i2];
             arrayss[i2] = buf;
        }

        /// Deletes row at specifies index.
        /// <param name="i">One-based index at which to delete.</param>
        public void DeleteRow(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index must be positive and <= number of rows.");

             arrayss.RemoveAt(i - 1);
            rowCount--;
        }

        /// Deletes column at specifies index.
        /// <param name="j">One-based index at which to delete.</param>
        public void DeleteColumn(int j)
        {
            if (j <= 0 || j > columnCount)
                throw new ArgumentException("Index must be positive and <= number of cols.");

            for (int i = 0; i < rowCount; i++)
            {
                ((ArrayList) arrayss[i]).RemoveAt(j - 1);
            }

            columnCount--;
        }

        /// Retrieves row vector at specfifed index and deletes it from matrix.
        /// <param name="i">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrix ExtractRow(int i)
        {
            Matrix buf = this.Row(i);
            this.DeleteRow(i);

            return buf;
        }

        /// Retrieves column vector at specfifed index and deletes it from matrix.
        /// <param name="j">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrix ExtractColumn(int j)
        {
            if (j <= 0 || j > columnCount)
                throw new ArgumentException("Index must be positive and <= number of cols.");

            Matrix buf = this.Column(j);
            this.DeleteColumn(j);

            return buf;
        }

        /// Inserts row at specified index.
        /// <param name="row">Vector to insert</param>
        /// <param name="i">One-based index at which to insert</param>
        public void InsertRow(Matrix row, int i)
        {
            int size = row.VectorLength();

            if (size == 0)
                throw new InvalidOperationException("Row must be a vector of length > 0.");

            if (i <= 0)
                throw new ArgumentException("Row index must be positive.");


            if (i > rowCount)
                this[i, size] = Complex.Zero;

            else if (size > columnCount)
            {
                this[i, size] = Complex.Zero;
                rowCount++;
            }
            else
                rowCount++;



             arrayss.Insert(--i, new ArrayList(size));
            //Debug.WriteLine( arrayss.Count.ToString());

            for (int k = 1; k <= size; k++)
            {
                ((ArrayList) arrayss[i]).Add(row[k]);
            }

            // fill w/ zeros if vector row is too short
            for (int k = size; k < columnCount; k++)
            {
                ((ArrayList) arrayss[i]).Add(Complex.Zero);
            }
        }

        /// Inserts a sub matrix M at row i and column j.
        /// <param name="i">One-based row number to insert.</param>
        /// <param name="j">One-based column number to insert.</param>
        /// <param name="M">Sub matrix to insert.</param>
        public void Insert(int i, int j, Matrix M)
        {
            for (int m = 1; m <= M.rowCount; m++)
                for (int n = 1; n <= M.columnCount; n++)
                    this[i + m - 1, j + n - 1] = M[m, n];
        }

        /// Inserts column at specified index.
        /// <param name="col">Vector to insert</param>
        /// <param name="j">One-based index at which to insert</param>
        public void InsertColumn(Matrix col, int j)
        {
            int size = col.VectorLength();

            if (size == 0)
                throw new InvalidOperationException("Row must be a vector of length > 0.");

            if (j <= 0)
                throw new ArgumentException("Row index must be positive.");


            if (j > columnCount)
            {
                this[size, j] = Complex.Zero;
            }
            else
                columnCount++;

            if (size > rowCount)
            {
                this[size, j] = Complex.Zero;
            }

            j--;

            for (int k = 0; k < size; k++)
            {
                ((ArrayList) arrayss[k]).Insert(j, col[k + 1]);
            }

            // fill w/ zeros if vector col too short
            for (int k = size; k < rowCount; k++)
            {
                ((ArrayList) arrayss[k]).Insert(j, 0);
            }

        }

        /// Inverts square matrix as long as det != 0.
        /// <returns>Inverse of matrix.</returns>
        public Matrix Inverse()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");

            Complex det = this.Determinant();

            if (det == Complex.Zero)
                throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.columnCount;

            if (n == 1) return new Matrix(1 / det);

            if (this.IsReal() && this.IsOrthogonal())
                return this.Transpose();
            else if (this.IsUnitary())
                return this.ConjTranspose();

            if (this.IsDiagonal())
            {
                Matrix d = this.DiagVector();

                for (int i = 1; i <= n; i++)
                    d[i] = 1 / d[i];

                return Diag(d);
            }

            Complex[,] buf = new Complex[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    buf[i, j] = Math.Pow(-1, i + j) * this.Minor(j + 1, i + 1).Determinant();
                }
            }

            return (new Matrix(buf) / det);
        }

        /// Alternative matrix inversion using Leverrier's formula
        /// <returns>Inverse of matrix.</returns>
        public Matrix InverseLeverrier()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");
            //else if (this.Determinant() == 0)
            //    throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.rowCount;
            Matrix Id = Identity(n);
            Matrix B = Id;
            Complex alpha;

            for (int k = 1; k < n; k++)
            {
                Matrix buf = (this * B); // DEBUG                
                Complex buf2 = buf.Trace(); // DEBUG
                alpha = ((double)1 / k) * buf.Trace();
                B = alpha * Id - buf;
            }

            Matrix buf3 = (this * B); // DEBUG                
            Complex buf4 = buf3.Trace(); // DEBUG
            alpha = (this * B).Trace() / n;
            if (alpha != Complex.Zero)
                return B / alpha;
            else
                throw new InvalidOperationException("WARNING: Matrix nearly singular or badly scaled.");
        }

        /// Calcs the matrix that results in the clearing of a
        /// specified row and a specified column
        /// <param name="row"></param>
        /// <param name="col"></param>

        public Matrix Minor(int i, int j)
        {
            // THIS IS THE LOW-LEVEL SOLUTION ~ O(n^2)
            //Complex[,] buf = new Complex[RowCount - 1, ColumnCount - 1];
            //int r = 0;
            //int c = 0;

            //for (int i = 1; i <= RowCount; i++)
            //{
            //    if (i != row)
            //    {
            //        for (int j = 1; j <= ColumnCount; j++)
            //        {
            //            if (j != col)
            //            {
            //                buf[r, c] = this[i, j];
            //                c++;
            //            }
            //        }

            //        c = 0;
            //        r++;
            //    }
            //}

            //return new Matrix(buf);  

            // THIS IS THE HIGH-LEVEL SOLUTION ~ O(n)

            Matrix A = this.Clone();

            A.DeleteRow(i);
            A.DeleteColumn(j);

            return A;
        }

        /// Provides a shallow copy of this matrix in O(m).
        public Matrix Clone()
        {
            Matrix A = new Matrix();
            A.rowCount = rowCount;
            A.columnCount = columnCount;

            for (int i = 0; i < rowCount; i++)
                A. arrayss.Add(((ArrayList)this. arrayss[i]).Clone());

            return A;
        }

        /// Extracts main diagonal vector of the matrix as a column vector.
        public Matrix DiagVector()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot get diagonal of non-square matrix.");

            Matrix v = new Matrix(this.columnCount, 1);

            for (int i = 1; i <= this.columnCount; i++)
            {
                v[i] = this[i, i];
            }

            return v;
        }

        /// Retrieves column with one-based index j.
        /// <param name="j"></param>
        /// <returns>j-th column...</returns>
        public Matrix Column(int j)
        {
            Matrix buf = new Matrix(this.rowCount, 1);

            for (int i = 1; i <= this.rowCount; i++)
            {
                buf[i] = this[i, j];
            }

            return buf;
        }

        /// Retrieves row with one-based index i.
        /// <param name="i"></param>
        /// <returns>i-th row...</returns>
        public Matrix Row(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index exceed matrix dimension.");

            //return (new Matrix((Complex[])((ArrayList) arrayss[i - 1]).ToArray(typeof(Complex)))).Transpose();

            Matrix buf = new Matrix(columnCount, 1);

            for (int j = 1; j <= this.columnCount; j++)
            {
                buf[j] = this[i, j];
            }

            return buf;
        }

        /// Swaps each matrix entry A[i, j] with A[j, i].
        /// <returns>A transposed matrix.</returns>
        public Matrix Transpose()
        {
            Matrix M = new Matrix(columnCount, rowCount);

            for (int i = 1; i <= columnCount; i++)
            {
                for (int j = 1; j <= rowCount; j++)
                {
                    M[i, j] = this[j, i];
                }
            }

            return M;
        }

        /// Replaces each matrix entry z = x + iy with x - iy.
        /// <returns>Conjugated matrix.</returns>
        public Matrix Conjugate()
        {
            Matrix M = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
            {
                for (int j = 1; j <= columnCount; j++)
                {
                    M[i, j] = Complex.Conj(this[i, j]);
                }
            }

            return M;
        }

        /// Conjuagtes and transposes a matrix.
        public Matrix ConjTranspose() => this.Transpose().Conjugate();

        /// Performs LU-decomposition of this instance and saves L and U
        /// within, where the diagonal elements belong to U
        /// (the ones of L are ones...)
        public void LU()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");

            int n = this.columnCount;

            for (int j = 1; j <= n; j++)
            {
                if (this[j, j] == 0)
                    throw new DivideByZeroException("Warning: Matrix badly scaled or close to singular. Try LUSafe() instead. Check if det != 0.");

                for (int k = 1; k < j; k++)
                {
                    for (int i = k + 1; i <= n; i++)
                    {
                        this[i, j] = this[i, j] - this[i, k] * this[k, j];
                    }
                }

                for (int i = j + 1; i <= n; i++)
                {
                    this[i, j] = this[i, j] / this[j, j];
                }
            }
        }

        /// Performs safe LU-decomposition of this instance with column pivoting 
        /// and saves L and U
        /// within, where the diagonal elements belong to U
        /// (the ones of L are ones...)
        /// <returns>Permutation matrix P with P*this = L*U</returns>
        /// <remarks>This needs additional time O(n^2).</remarks>
        public Matrix LUSafe()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");

            int n = this.columnCount;

            Matrix P = Identity(n); // permutation matrix
            int m;

            for (int j = 1; j <= n; j++)
            {
                //--> this test means probably deceleration
                //if (j < n && this.Extract(j + 1, n, j, j) == Zeros(n - j, 1))
                //    continue;

                #region Column pivoting

                // find index m with |this[m,j]| >= |this[i,j]| for all i in {j,...,n}
                if (j < n)
                {

                    m = j;

                    for (int i = j + 1; i <= n; i++)
                        if (Complex.Abs(this[i, j]) > Complex.Abs(this[m, j]))
                            m = i;

                    if (m > j) // <=> j2 != j
                    {
                        P.SwapRows(j, m);
                        this.SwapRows(j, m);
                    }

                    if (this[j, j] == 0)
                        throw new DivideByZeroException("Warning: Matrix close to singular.");
                }

                #endregion              

                for (int k = 1; k < j; k++)
                {
                    for (int i = k + 1; i <= n; i++)
                    {
                        this[i, j] = this[i, j] - this[i, k] * this[k, j];
                    }
                }

                for (int i = j + 1; i <= n; i++)
                {
                    this[i, j] = this[i, j] / this[j, j];
                }
            }

            return P;
        }


        /// Performs Cholesky decomposition of square, symmetric and positive definite
        /// matrix A = LL', where L is a lower triangular matrix. L is saved in the
        /// lower triangular part of A.</summary>
        /// <remarks>
        /// The diagonal elements can be retrieved
        /// by a_{11} = h_{11}^2, a_{ii} = h_{ii}^2 + \sum_{k=1}^{i-1}h_{ik}^2 (i = 2..n).
        /// Use CholeskyUndo() for convenience.
        /// WARNING: Cholesky decomposition only works for symmetric positive definite matrices!
        /// </remarks>        
        public void Cholesky()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform Cholesky decomposition of non-square matrix.");

            if (!this.IsSPD())
                throw new InvalidOperationException("Cannot perform Cholesky decomposition of matrix not being symmetric positive definite.");

            int n = rowCount;

            for (int k = 1; k < n; k++)
            {
                this[k, k] = Complex.Sqrt(this[k, k]);

                for (int i = 1; i <= n - k; i++)
                    this[k + i, k] = this[k + i, k] / this[k, k];

                for (int j = k + 1; j <= n; j++)
                    for (int i = 0; i <= n - j; i++)
                        this[j + i, j] = this[j + i, j] - this[j + i, k] * this[j, k];
            }

            this[n, n] = Complex.Sqrt(this[n, n]);

        }

        /// Since the cholesky decomposition is saved within the symmetric matrix to be
        /// decomposited, it can be undone to restore the initial matrix.
        public void CholeskyUndo()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot undo cholesky decomposition on non-square matrix.");

            this[1, 1] = Sqr(this[1, 1]);

            Complex buf;

            for (int i = 2; i <= rowCount; i++)
            {
                buf = Complex.Zero;

                for (int k = 1; k <= i - 1; k++)
                    buf += Sqr(this[i, k]);

                this[i, i] = Sqr(this[i, i]) + buf;
            }

            this.SymmetrizeDown();
        }

        /// Performs forward insertion for regular lower triangular matrix
        /// and right side b, such that the solution is saved right within b.
        /// The matrix is not changed.
        /// <param name="b">Vector of height n, if matrix is n by n.</param>
        public void ForwardInsertion(Matrix b)
        {
            if (!this.IsLowerTriangular())
                throw new InvalidOperationException("Cannot perform forward insertion for matrix not being lower triangular.");

            if (this.DiagProd() == 0)//(this.Determinantthis.DiagProd() == 0)
                throw new InvalidOperationException("Warning: Matrix is nearly singular.");

            int n = rowCount;

            if (b.VectorLength() != n)
                throw new ArgumentException("Parameter must vector of the same height as matrix.");

            for (int j = 1; j <= n - 1; j++)
            {
                b[j] /= this[j, j];

                for (int i = 1; i <= n - j; i++)
                    b[j + i] -= b[j] * this[j + i, j];
            }

            b[n] /= this[n, n];
        }

        /// Performs backward insertion for regular upper triangular matrix
        /// and right side b, such that the solution is saved right within b.
        /// The matrix is not changed.
        /// <param name="b">Vector of height n, if matrix is n by n.</param>
        public void BackwardInsertion(Matrix b)
        {
            if (!this.IsUpperTriangular())
                throw new InvalidOperationException("Cannot perform backward insertion for matrix not being upper triangular.");

            if (this.DiagProd() == 0)
                throw new InvalidOperationException("Warning: Matrix is nearly singular.");

            int n = rowCount;

            if (b.VectorLength() != n)
                throw new ArgumentException("Parameter must vector of the same height as matrix.");

            for (int j = n; j >= 2; j--)
            {
                b[j] /= this[j, j];

                for (int i = 1; i <= j - 1; i++)
                    b[i] -= b[j] * this[i, j];
            }

            b[1] /= this[1, 1];
        }

        /// Makes square matrix symmetric by copying the upper half to the lower half.
        public void SymmetrizeDown()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot symmetrize non-square matrix.");

            for (int j = 1; j <= columnCount; j++)
                for (int i = j + 1; i <= columnCount; i++)
                    this[i, j] = this[j, i];
        }

        /// Makes square matrix symmetric by copying the lower half to the upper half.
        public void SymmetrizeUp()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot symmetrize non-square matrix.");

            for (int i = 1; i <= rowCount; i++)
                for (int j = i + 1; j <= columnCount; j++)
                    this[i, j] = this[j, i];
        }

        /// Gram-Schmidtian orthogonalization of an m by n matrix A, such that
        /// {Q, R} is returned, where A = QR, Q is m by n and orthogonal, R is
        /// n by n and upper triangular matrix.
        public Matrix[] QRGramSchmidt()
        {
            int m = rowCount;
            int n = columnCount;

            Matrix A = this.Clone();

            Matrix Q = new Matrix(m, n);
            Matrix R = new Matrix(n, n);

            // the first column of Q equals the first column of this matrix
            for (int i = 1; i <= m; i++)
                Q[i, 1] = A[i, 1];

            R[1, 1] = Complex.One;

            for (int k = 1; k <= n; k++)
            {
                R[k, k] = new Complex(A.Column(k).Norm());

                for (int i = 1; i <= m; i++)
                    Q[i, k] = A[i, k] / R[k, k];

                for (int j = k + 1; j <= n; j++)
                {
                    R[k, j] = Dot(Q.Column(k), A.Column(j));

                    for (int i = 1; i <= m; i++)
                        A[i, j] = A[i, j] - Q[i, k] * R[k, j];
                }
            }

            return new Matrix[] { Q, R };
        }

        /// Computes approximates of the eigen arrayss of this matrix. WARNING: Computation
        /// uses basic QR iteration with Gram-Schmidtian orthogonalization. This implies that
        /// (1) only real matrices can be examined; (2) if the matrix has a multiple eigen arrays
        /// or complex eigen arrayss, partial junk is returned. This is due to the eigen arrayss having
        /// to be like |L1| > |L2| > ... > |Ln| for QR iteration to work properly.
        public Matrix Eigen arrayss() => this.QRIterationBasic(40).DiagVector();

        /// Computes eigenvector from eigen arrays.
        /// <param name="eigen arrays"></param>
        public Matrix Eigenvector(Complex eigen arrays) => throw new NotImplementedException();

        /// Solves equation this*x = b via conjugate gradient method.
        /// <param name="b"></param>
        public Matrix SolveCG(Matrix b)
        {
            throw new NotImplementedException("Still buggy!");

            if (!this.IsSPD())
                throw new InvalidOperationException("CG method only works for spd matrices.");
            else if (!this.IsReal())
                throw new InvalidOperationException("CG method only works for real matrices.");

            int n = rowCount;
            int max_iterations = 150;
            double tolerance = 1e-6;

            Matrix x = Ones(n, 1); // x will contain the solution
            Matrix r = b - this * x; // residual approaches zero as x converges to the solution
            Matrix d = r; // dir = direction of descence
            double delta = r.Norm(); // delta denotes the current error
            delta *= delta;
            tolerance *= tolerance;

            Matrix h = Zeros(n, 1);
            double alpha, gamma;
            double old_delta;

            if (delta <= tolerance)
                return x;
            else
            {
                for (int i = 0; i < max_iterations; i++)
                {
                    h = this * d;
                    gamma = Dot(h, d).Re;

                    if (Math.Abs(gamma) <= tolerance)
                        return x;

                    alpha = delta / gamma;

                    x += alpha * d; // compute new approximation of solution
                    r -= alpha * h; // compute new residual

                    old_delta = delta; // buffer delta

                    delta = r.Norm();
                    delta *= delta;

                    if (delta <= tolerance)
                        return x;

                    d = r + delta / old_delta * d; // compute new direction of descence
                }

                return x;
            }
        }

        /// Executes the QR iteration.
        /// <param name="max_iterations"></param>
        public Matrix QRIterationBasic(int max_iterations)
        {
            if (!this.IsReal())
                throw new InvalidOperationException("Basic QR iteration is possible only for real matrices.");

            Matrix T = this.Clone();
            Matrix[] QR = new Matrix[2];

            for (int i = 0; i < max_iterations; i++)
            {
                QR = T.QRGramSchmidt();
                T = QR[1] * QR[0];
            }

            return T;
        }


        /// QR iteration using Hessenberg-Householder reduction.
        /// <param name="max_iterations"></param>
        public Matrix QRIterationHessenberg(int max_iterations)
        {

            throw new NotImplementedException("Still buggy!");

            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform QR iteration of non-square matrix.");

            int n = this.RowCount;

            Matrix[] TQ = this.HessenbergHouseholder();
            Matrix T = TQ[0];

            for (int j = 1; j <= max_iterations; j++)
            {
                Matrix[] QRcs = T.QRGivens();
                T = QRcs[1];

                for (int k = 1; k <= n - 1; k++)
                {
                    T.Gacol(QRcs[2][k], QRcs[3][k], 1, k + 1, k, k + 1);
                }
            }

            return T;
        }

        /// QR factorization avec Givens rotations.
        /// <param name="H"></param>
        public Matrix[] QRGivens()
        {
            throw new NotImplementedException("Still buggy!");

            Matrix H = this.Clone();
            int m = H.RowCount;
            int n = H.ColumnCount;

            Matrix c = Zeros(n - 1, 1);
            Matrix s = Zeros(n - 1, 1);
            Complex[] cs;

            for (int k = 1; k <= n - 1; k++)
            {
                cs = GivensCS(H[k, k], H[k + 1, k]);
                c[k] = cs[0];
                s[k] = cs[1];
                this.Garow(c[k], s[k], 1, k + 1, k, k + 1);
            }

            return new Matrix[] { GivProd(c, s, n), H, c, s };
        }

        /// Givens product. Internal use for QRGivens.
        /// <param name="c"></param>
        /// <param name="s"></param>
        /// <param name="n"></param>
        private Matrix GivProd(Matrix c, Matrix s, int n)
        {
            int n1 = n - 1;
            int n2 = n - 2;

            Matrix Q = Eye(n);
            Q[n1, n1] = c[n1];
            Q[n, n] = c[n1];
            Q[n1, n] = s[n1];
            Q[n, n1] = -s[n1];

            for (int k = n2; k >= 1; k--)
            {
                int k1 = k + 1;
                Q[k, k] = c[k];
                Q[k1, k] = -s[k];
                Matrix q = Q.Extract(k1, k1, k1, n);
                Q.Insert(k, k1, s[k] * q);
                Q.Insert(k1, k1, c[k] * q);
            }

            return Q;
        }

        /// Product G(i,k,theta)'*this. Internal use for QRGivens.
        /// <param name="c"></param>
        /// <param name="s"></param>
        /// <param name="i"></param>
        /// <param name="k"></param>
        /// <param name="j1"></param>
        /// <param name="j2"></param>
        private void Garow(Complex c, Complex s, int i, int k, int j1, int j2)
        {
            for (int j = j1; j <= j2; j++)
            {
                Complex t1 = this[i, j];
                Complex t2 = this[k, j];
                this[i, j] = c * t1 - s * t2;
                this[k, j] = s * t1 + c * t2;
            }
        }


        /// Product M*G(i,k,theta). Internal use for QRGivens.
        /// <param name="c"></param>
        /// <param name="s"></param>
        /// <param name="j1"></param>
        /// <param name="j2"></param>
        /// <param name="i"></param>
        /// <param name="k"></param>
        public void Gacol(Complex c, Complex s, int j1, int j2, int i, int k)
        {
            for (int j = j1; j <= j2; j++)
            {
                Complex t1 = this[j, i];
                Complex t2 = this[j, k];

                this[j, i] = c * t1 - s * t2;
                this[j, k] = s * t1 + c * t2;
            }
        }

        /// Computes Givesn sine and cosine.
        /// <param name="xi"></param>
        /// <param name="xk"></param>
        private Complex[] GivensCS(Complex xi, Complex xk)
        {
            Complex c = Complex.Zero;
            Complex s = Complex.Zero;

            if (xk == 0)
            {
                c = Complex.One;
            }
            else
            {
                if (Complex.Abs(xk) > Complex.Abs(xi))
                {
                    Complex t = -xi / xk;
                    s = 1 / (Complex.Sqrt(1 + t * t));
                    c = s * t;
                }
                else
                {
                    Complex t = -xk / xi;
                    c = 1 / (Complex.Sqrt(1 + t * t));
                    s = c * t;
                }
            }

            return new Complex[] { c, s };
        }

        #endregion

        #region Numbers


        /// Calcs determinant of square matrix      
        public Complex Determinant()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot calc determinant of non-square matrix.");
            else if (this.columnCount == 1)
                return this[1, 1];
            else if (this.IsTrapeze()) // is square, therefore triangular
            {
                return this.DiagProd();
            }
            else
            {
                // perform LU-decomposition & return product of diagonal elements of U
                Matrix X = this.Clone();

                // for speed concerns, use this
                //X.LU();
                //return X.DiagProd();

                // this is slower and needs more memory... .
                Matrix P = X.LUSafe();
                return (double)P.Signum() * X.DiagProd();
            }
        }
        public double ColumnSumNorm() => this.TaxiNorm();
        public double RowSumNorm() => this.MaxNorm();

        /// Computes the permanent of the current instance. WARNING: This algorithm has exponential runtime.
        /// Don't use for any but very small instances.

        public Complex Permanent()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot compute permanent of non-square matrix.");

            if (this.HasZeroRowOrColumn())
                return Complex.Zero;

            if (this == Ones(rowCount))
                return new Complex(Factorial(rowCount));

            if (this.IsPermutation())
                return Complex.One;

            Complex buf = Complex.Zero;

            int minRow = this.GetMinRow();
            int minColumn = this.GetMinColumn();

            if (this.AbsRowSum(minRow) < this.AbsColumnSum(minColumn))
            {
                for (int j = 1; j <= columnCount; j++)
                    if (this[minRow, j] != 0)
                        buf += this[minRow, j] * this.Minor(minRow, j).Permanent();
            }
            else
            {
                for (int i = 1; i <= rowCount; i++)
                    if (this[i, minColumn] != 0)
                        buf += this[i, minColumn] * this.Minor(i, minColumn).Permanent();
            }

            return buf;
        }

        /// Finds index of row with minimal AbsRowSum.        
        public int GetMinRow()
        {
            double buf = this.AbsRowSum(1);
            int index = 1;

            double buf2;

            for (int i = 2; i <= rowCount; i++)
            {
                buf2 = this.AbsRowSum(i);
                if (buf2 < buf)
                {
                    buf = buf2;
                    index = i;
                }
            }

            return index;
        }

        /// Finds index of column with minimal AbsColumnSum.        
        public int GetMinColumn()
        {
            double buf = this.AbsColumnSum(1);
            int index = 1;

            double buf2;

            for (int j = 2; j <= columnCount; j++)
            {
                buf2 = this.AbsColumnSum(j);
                if (buf2 < buf)
                {
                    buf = buf2;
                    index = j;
                }
            }

            return index;
        }

        private double Factorial(int x)
        {
            double buf = 1;
            for (int i = 2; i <= x; i++)
                buf *= i;

            return buf;
        }

        /// Computes signum of a permutation matrix, which is 1 for an even
        /// number of swaps and -1 for an odd number of swaps. WARNING: 
        /// if *this is not a permutation matrix (e.i. a permutation of Id),
        /// garbage is returned.
        public double Signum()
        {
            double buf = 1;

            int n = rowCount;
            double fi, fj;

            for (int i = 1; i < n; i++)
            {
                for (fi = 1; fi < n && this[i, (int)fi] != Complex.One; fi++) ;

                for (int j = i + 1; j <= n; j++)
                {
                    for (fj = 1; fj <= n && this[j, (int)fj] != Complex.One; fj++) ;

                    buf *= (fi - fj) / (i - j);
                }
            }

            return buf;
        }

        ///  Calcs condition number with respect to inversion
        /// by using |A|*|inv(A)| and 1-Norm.
        public double Condition() => this.TaxiNorm() * this.Inverse().TaxiNorm();

        ///  Calcs condition number with respect to inversion by using |A|*|inv(A)| and p norm.
        /// <param name="p">Specifies the norm to be used. Can be one or positive infinity.</param>
        public double Condition(int p) => this.PNorm(p) * this.Inverse().PNorm(p);

        ///  Calcs condition number with respect to inversion by using |A|*|inv(A)| and frobenius norm.        
        public double ConditionFro() => this.FrobeniusNorm() * this.Inverse().FrobeniusNorm();


        /// Calcs p-norm of given matrix: p-th root of the sum
        /// of the p-th powers of the absolute  arrayss of all matrix entries.
        /// <param name="p">Which norm to compute; can be positive infinity.</param>
        /// <remarks>If p not in {i, +infty}, *this must be a vector.</remarks>
        public double PNorm(double p)
        {
            if (p <= 0)
                throw new ArgumentException("Argument must be greater than zero.");

            if (p == 1) return TaxiNorm();
            else if (p == double.PositiveInfinity) return MaxNorm();

            int dim = this.VectorLength();
            if (dim == 0)
                throw new InvalidOperationException("Cannot calc p-norm of matrix.");

            double buf = 0;

            for (int i = 1; i <= dim; i++)
                buf += Math.Pow(Complex.Abs(this[i]), p);

            return Math.Pow(buf, 1 / p);
        }


        /// 2-Norm for vectors. If *this is a matrix, you might want to choose FrobeniusNorm().
        public double Norm() => PNorm(2);

        /// Frobenius norm of a square matrix. If *this is a vector, this method
        /// is equivalent to Norm() and PNorm(2).
        public double FrobeniusNorm()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot compute frobenius norm of non-square matrix.");

            int n = this.columnCount;
            double buf = 0;

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    buf += (this[i, j] * Complex.Conj(this[i, j])).Re;

            return Math.Sqrt(buf);
        }


        /// Also known as column-sum norm.
        /// <returns>Maximal AbsColumnSum</returns>
        public double TaxiNorm()
        {
            double buf = 0;

            int dim = this.VectorLength();

            if (dim != 0) // vector case
            {
                for (int i = 1; i <= dim; i++)
                {
                    buf += Complex.Abs(this[i]);
                }
            }
            else // general case
            {
                double buf2 = 0;

                for (int j = 1; j <= columnCount; j++)
                {
                    buf2 = AbsColumnSum(j);
                    if (buf2 > buf)
                        buf = buf2;
                }
            }

            return buf;
        }

        /// Also known as row-sum norm.
        /// <returns>Maximal AbsRowSum</returns>
        public double MaxNorm()
        {
            double buf = 0;
            double buf2 = 0;

            int dim = this.VectorLength();

            if (dim != 0) // vector case
            {
                for (int i = 1; i <= dim; i++)
                {
                    buf2 = Complex.Abs(this[i]);
                    if (buf2 > buf)
                        buf = buf2;
                }
            }
            else // general case
            {
                for (int i = 1; i <= rowCount; i++)
                {
                    buf2 = AbsRowSum(i);
                    if (buf2 > buf)
                        buf = buf2;
                }
            }

            return buf;
        }

        /// Calcs sum of the elements of a certain col.
        /// <param name="i">One-based index of the col to consider.</param>
        public Complex ColumnSum(int j)
        {
            if (j <= 0 || j > columnCount)
                throw new ArgumentException("Index out of range.");

            Complex buf = Complex.Zero;

            j--;

            for (int i = 0; i < rowCount; i++)
            {
                buf += (Complex)(((ArrayList) arrayss[i])[j]);
            }

            return buf;
        }

        /// Calcs sum of the absolute  arrayss of the elements of a certain col.
        /// <param name="i">One-based index of the col to consider.</param>
        public double AbsColumnSum(int j)
        {
            if (j <= 0 || j > columnCount)
                throw new ArgumentException("Index out of range.");

            double buf = 0;

            for (int i = 1; i <= rowCount; i++)
            {
                buf += Complex.Abs(this[i, j]);
            }

            return buf;
        }

        /// Calcs sum of the elements of a certain row.
        /// <param name="i">One-based index of the row to consider.</param>
        public Complex RowSum(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index out of range.");

            Complex buf = Complex.Zero;

            ArrayList row = (ArrayList) arrayss[i - 1];

            for (int j = 0; j < columnCount; j++)
            {
                buf += (Complex)(row[j]);
            }

            return buf;
        }

        /// Calcs sum of the absolute  arrayss of the elements of a certain row.
        /// <param name="i">One-based index of the row to consider.</param>
        public double AbsRowSum(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index out of range.");

            double buf = 0;

            for (int j = 1; j <= columnCount; j++)
            {
                buf += Complex.Abs(this[i, j]);
            }

            return buf;
        }

        /// Computes product of main diagonal entries.
        /// <returns>Product of diagonal elements</returns>
        public Complex DiagProd()
        {
            Complex buf = Complex.One;
            int dim = Math.Min(this.rowCount, this.columnCount);

            for (int i = 1; i <= dim; i++)
            {
                buf *= this[i, i];
            }

            return buf;
        }

        /// Calcs trace of the matrix.
        /// <returns>Sum of diagonal elements.</returns>
        public Complex Trace()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot calc trace of non-square matrix.");

            Complex buf = Complex.Zero;

            for (int i = 1; i <= this.rowCount; i++)
            {
                buf += this[i, i];
            }

            return buf;
        }
        Complex Sqr(Complex x) => x * x;

        #endregion

        #region Checks        
        /// Matrix is normal, iff A*A^H = A^H*A, where A is the conjugated transposed of A.        
        public bool IsNormal() => (this * this.ConjTranspose() == this.ConjTranspose() * this);

        /// Matrix is unitary, iff A^H*A = id, where A^H is the conjugated transpose of A.
        /// <returns>True iff matrix is unitary.</returns>
        public bool IsUnitary()
        {
            if (!this.IsSquare())
                return false;

            return (this.ConjTranspose() * this == Identity(rowCount));
        }

        /// Matrix A is Hermitian iff A^H = A, where A^H is the conjugated transposed of A.
        /// <returns>True iff matrix is Hermitian.</returns>
        public bool IsHermitian()
        {
            if (!this.IsSquare())
                return false;

            return this.ConjTranspose() == this;
        }

        /// Checks if matrix consists only of real entries.
        /// <returns>True iff all entries are real.</returns>
        public bool IsReal()
        {
            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    if (!this[i, j].IsReal()) return false;

            return true;
        }

        /// Checks for symmetric positive definiteness.
        /// <returns>True iff matrix is symmetrix positive definite.</returns>
        public bool IsSymmetricPositiveDefinite() => (this.IsSymmetric() && this.Definiteness() == DefinitenessType.PositiveDefinite);

        /// Checks for symmetric positive definiteness.
        /// <returns>True iff matrix is symmetrix positive definite.</returns>
        public bool IsSPD() => this.IsSymmetricPositiveDefinite();

        /// Finds out the type of definiteness of a symmetric square matrix.        
        public DefinitenessType Definiteness()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Definiteness undefined for non-square matrices.");
            else if (this == Zeros(this.rowCount, this.columnCount))
                return DefinitenessType.Indefinite;
            else if (!this.IsSymmetric())
                throw new InvalidOperationException("This test works only for symmetric matrices.");
            else if (!this.IsReal())
                throw new InvalidOperationException("This test only works for real matrices.");

            // step 1: construct orthogonal basis for A
            // using Gram-Schmidt orthogonalization
            int n = this.rowCount;

            Matrix[] y = new Matrix[n + 1];
            for (int i = 0; i <= n; i++)
                y[i] = Matrix.Zeros(n, 1);

            y[1] = this.Column(1);

            Matrix xk; // to buffer this.Column(k)
            Matrix buf;

            // Gram-Schmidt:
            for (int k = 2; k <= n; k++)
            {
                xk = this.Column(k);

                buf = Zeros(n, 1);

                for (int i = 1; i < k; i++)
                {
                    buf += y[i] * Dot(xk, this * y[i]) / Dot(y[i], this * y[i]);
                }

                y[k] = xk - buf;
            }



            // step 2: test for definiteness; 
            // e.g. A pos. def. <=> A > 0 <=> y[i]'Ay[i] > 0 for all i (same for neg. def., ...)

            bool strict = true; // pos. def || neg. def.
            Complex res;

            for (int i = 1; i < n; i++)
            {
                res = Dot(y[i], this * y[i]) * Dot(y[i + 1], this * y[i + 1]);

                if (res == 0) strict = false;
                else if (res.Re < 0) return DefinitenessType.Indefinite;
            }

            if (Dot(y[1], this * y[1]).Re >= 0)
            {
                if (strict) return DefinitenessType.PositiveDefinite;
                else return DefinitenessType.PositiveSemidefinite;
            }
            else
            {
                if (strict) return DefinitenessType.NegativeDefinite;
                else return DefinitenessType.NegativeSemidefinite;
            }
        }

        /// Checks if matrix has a row or column consisting of zeros.
        /// <returns>True iff so.</returns>
        public bool HasZeroRowOrColumn()
        {
            for (int i = 1; i <= rowCount; i++)
                if (this.AbsRowSum(i) == 0) return true;

            for (int i = 1; i <= columnCount; i++)
                if (this.AbsColumnSum(i) == 0) return true;

            return false;
        }

        /// Checks if matrix consists only of zeros and ones.        
        public bool IsZeroOneMatrix()
        {
            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    if (this[i, j] != Complex.Zero && this[i, j] != Complex.One)
                        return false;

            return true;
        }

        /// Checks if matrix is permutation of the identity matrix.
        /// <returns>True iff matrix is permutation matrix.</returns>
        public bool IsPermutation() => (!this.IsSquare() && this.IsZeroOneMatrix() && this.IsInvolutary());

        /// Checks if matrix is diagonal matrix.
        /// <returns>True iff matrix is diagonal.</returns>
        public bool IsDiagonal() => (this.Clone() - Diag(this.DiagVector()) == Zeros(rowCount, columnCount));

        /// Checks if matrix is n by one or one by n.
        /// <returns>Length, if vector; zero else.</returns>
        public int VectorLength() => (columnCount > 1 && rowCount > 1) ? 0 : Math.Max(columnCount, rowCount);

        /// Checks if number of rows equals number of columns.
        /// <returns>True iff matrix is n by n.</returns>
        public bool IsSquare() => (this.columnCount == this.rowCount);

        /// Checks if matrix is involutary, e.i. if A*A = id.
        /// <returns>True iff matrix is involutary.</returns>
        public bool IsInvolutary() => (this * this == Identity(rowCount));

        /// Checks if A[i, j] == A[j, i].
        /// <returns>True iff matrix is symmetric.</returns>
        public bool IsSymmetric()
        {
            for (int i = 1; i <= this.rowCount; i++)
            {
                for (int j = 1; j <= this.columnCount; j++)
                {
                    if (this[i, j] != this[j, i])
                        return false;
                }
            }

            return true;
        }

        /// Checks for orthogonality by testing if A*A' == id.
        /// <returns>True iff matrix is orthogonal.</returns>
        public bool IsOrthogonal() => (this.IsSquare() && this * this.Transpose() == Identity(this.rowCount));

        /// Checks if matrix is lower or upper trapeze.
        /// <returns>True iff matrix is trapeze.</returns>
        public bool IsTrapeze() => (this.IsUpperTrapeze() || this.IsLowerTrapeze());

        /// Checks if matrix is trapeze and square.
        /// <returns>True iff matrix is triangular.</returns>
        public bool IsTriangular() => (this.IsLowerTriangular() || this.IsUpperTriangular());

        /// Checks if matrix is square and upper trapeze.
        /// <returns>True iff matrix is upper triangular.</returns>
        public bool IsUpperTriangular() => (this.IsSquare() && this.IsUpperTrapeze());

        /// Checks if matrix is square and lower trapeze.
        /// <returns>True iff matrix is lower triangular.</returns>
        public bool IsLowerTriangular() => (this.IsSquare() && this.IsLowerTrapeze());

        /// Checks if A[i, j] == 0 for i < j.
        /// <returns>True iff matrix is upper trapeze.</returns>
        public bool IsUpperTrapeze()
        {
            for (int j = 1; j <= columnCount; j++)
                for (int i = j + 1; i <= rowCount; i++)
                    if (this[i, j] != 0) return false;

            return true;
        }

        /// Checks if A[i, j] == 0 for i > j.
        /// <returns>True iff matrix is lower trapeze.</returns>
        public bool IsLowerTrapeze()
        {
            for (int i = 1; i <= rowCount; i++)
                for (int j = i + 1; j <= columnCount; j++)
                    if (this[i, j] != 0) return false;

            return true;
        }

        #endregion       

        #endregion                

        #region Overrides & Operators

        public override string ToString()
        {
            string s = "";
            Complex buf;

            for (int i = 1; i <= rowCount; i++)
            {
                for (int j = 1; j <= columnCount; j++)
                {
                    buf = this[i, j];
                    if (buf.Re == double.PositiveInfinity || buf.Re == double.NegativeInfinity
                        || buf.Im == double.PositiveInfinity || buf.Im == double.NegativeInfinity)
                        s += "oo";
                    else if (buf.Re == double.NaN || buf.Im == double.NaN)
                        s += "?";
                    else
                        s += buf.ToString();

                    s += ";" + "\t";
                }

                s += "\\" + System.Environment.NewLine;
            }

            return s;
        }

        public string ToString(string format)
        {
            string s = "";
            Complex buf;

            for (int i = 1; i <= rowCount; i++)
            {
                for (int j = 1; j <= columnCount; j++)
                {
                    buf = this[i, j];
                    if (buf.Re == double.PositiveInfinity || buf.Re == double.NegativeInfinity
                        || buf.Im == double.PositiveInfinity || buf.Im == double.NegativeInfinity)
                        s += "oo";
                    else if (buf.Re == double.NaN || buf.Im == double.NaN)
                        s += "?";
                    else
                        s += buf.ToString(format);

                    s += ";" + "\t";
                }

                s += "\\" + System.Environment.NewLine;
            }

            return s;
        }

        public override bool Equals(object obj)
        {
            return obj.ToString() == this.ToString();
        }

        public override int GetHashCode()
        {
            return -1;
        }

        public static bool operator ==(Matrix A, Matrix B)
        {

            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                return false;

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    if (A[i, j] != B[i, j]) return false;
                }
            }

            return true;
        }

        public static bool operator !=(Matrix A, Matrix B)
        {
            return !(A == B);
        }

        public static Matrix operator +(Matrix A, Matrix B)
        {

            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    A[i, j] += B[i, j];
                }
            }

            return A;
        }

        public static Matrix operator -(Matrix A, Matrix B)
        {

            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    A[i, j] -= B[i, j];
                }
            }

            return A;
        }

        public static Matrix operator -(Matrix A)
        {

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    A[i, j] = -A[i, j];
                }
            }

            return A;
        }

        public static Matrix operator *(Matrix A, Matrix B)
        {

            if (A.ColumnCount != B.RowCount)
                throw new ArgumentException("Inner matrix dimensions must agree.");

            Matrix C = new Matrix(A.RowCount, B.ColumnCount);

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= B.ColumnCount; j++)
                {
                    C[i, j] = Dot(A.Row(i), B.Column(j));
                }
            }

            return C;

        }

        public static Matrix operator *(Matrix A, Complex x)
        {

            Matrix B = new Matrix(A.rowCount, A.columnCount);

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    B[i, j] = A[i, j] * x;
                }
            }

            return B;
        }

        public static Matrix operator *(Complex x, Matrix A)
        {

            Matrix B = new Matrix(A.RowCount, A.ColumnCount);

            for (int i = 1; i <= A.RowCount; i++)
            {
                for (int j = 1; j <= A.ColumnCount; j++)
                {
                    B[i, j] = A[i, j] * x;
                }
            }

            return B;
        }

        public static Matrix operator *(Matrix A, double x)
        {
            return (new Complex(x)) * A;
        }

        public static Matrix operator *(double x, Matrix A)
        {
            return (new Complex(x)) * A;
        }

        public static Matrix operator /(Matrix A, Complex x)
        {
            return (1 / x) * A;
        }

        public static Matrix operator /(Matrix A, double x)
        {
            return (new Complex(1 / x)) * A;
        }

        public static Matrix operator ^(Matrix A, int k)
        {
            if (k < 0)
                if (A.IsSquare())
                    return A.InverseLeverrier() ^ (-k);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 0)
                if (A.IsSquare())
                    return Matrix.Identity(A.RowCount);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 1)
                if (A.IsSquare())
                    return A;
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of one.");
            else
            {
                Matrix M = A;
                for (int i = 1; i < k; i++)
                {
                    M *= A;
                }

                return M;
            }
        }


        #endregion

        #region Virtualös


        /// Access the component in row i, column j of a non-empty matrix.

        /// <param name="i">One-based row index.</param>
        /// <param name="j">One-based column index.</param>

        public virtual Complex this[int i, int j]
        {
            set
            {
                if (i <= 0 || j <= 0)
                    throw new ArgumentOutOfRangeException("Indices must be real positive.");

                if (i > rowCount)
                {
                    // dynamically add i-Rows new rows...
                    for (int k = 0; k < i - rowCount; k++)
                    {
                        this. arrayss.Add(new ArrayList(columnCount));

                        // ...with Cols columns
                        for (int t = 0; t < columnCount; t++)
                        {
                            ((ArrayList) arrayss[rowCount + k]).Add(Complex.Zero);
                        }
                    }

                    rowCount = i; // ha!
                }


                if (j > columnCount)
                {
                    // dynamically add j-Cols columns to each row
                    for (int k = 0; k < rowCount; k++)
                    {
                        for (int t = 0; t < j - columnCount; t++)
                        {
                            ((ArrayList) arrayss[k]).Add(Complex.Zero);
                        }
                    }

                    columnCount = j;
                }

                ((ArrayList) arrayss[i - 1])[j - 1] =  arrays;
                //this. arrayss[i - 1, j - 1] =  arrays; 
            }
            get
            {
                if (i > 0 && i <= rowCount && j > 0 && j <= columnCount)
                {
                    //Complex buf;
                    //
                    //try
                    //{
                    //    buf = (Complex)(((ArrayList) arrayss[i - 1])[j - 1]);
                    //}
                    //catch
                    //{
                    //    buf = new Complex((double)((int)(((ArrayList) arrayss[i - 1])[j - 1])));
                    //}
                    //
                    // return buf;                    

                    return (Complex)(((ArrayList) arrayss[i - 1])[j - 1]);
                }
                else
                    throw new ArgumentOutOfRangeException("Indices must not exceed size of matrix.");
            }
        }


        /// Access to the i-th component of an n by one matrix (column vector)
        /// or one by n matrix (row vector).

        /// <param name="i">One-based index.</param>

        public virtual Complex this[int i]
        {
            set
            {
                if (rowCount == 1)
                {
                    // row vector

                    // dynamically extend vector if necessary
                    if (i > columnCount)
                    {
                        // dynamically add j-Cols columns to each row
                        for (int t = 0; t < i - columnCount; t++)
                            ((ArrayList) arrayss[0]).Add(Complex.Zero);

                        columnCount = i;
                    }

                    ((ArrayList) arrayss[0])[i - 1] =  arrays;
                }
                else if (columnCount == 1)
                {
                    // column vector

                    if (i > rowCount)
                    {
                        // dynamically add i-Rows new rows...
                        for (int k = 0; k < i - rowCount; k++)
                        {
                            this. arrayss.Add(new ArrayList(columnCount));

                            // ...with one column each
                            ((ArrayList) arrayss[rowCount + k]).Add(Complex.Zero);
                        }

                        rowCount = i; // ha!
                    }

                    ((ArrayList) arrayss[i - 1])[0] =  arrays;
                }
                else
                    throw new InvalidOperationException("Cannot access multidimensional matrix via single index.");
            }
            get
            {
                //Complex buf;

                //if (this.rowCount == 1)
                //    try
                //    {
                //        buf = (Complex)(((ArrayList) arrayss[0])[i - 1]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((ArrayList) arrayss[0])[i - 1])));
                //    }
                //else
                //    try
                //    {
                //        buf = (Complex)(((ArrayList) arrayss[i - 1])[0]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((ArrayList) arrayss[i - 1])[0])));
                //    }

                //return buf;


                if (this.RowCount == 1) // row vector
                    return (Complex)(((ArrayList) arrayss[0])[i - 1]);
                else if (this.ColumnCount == 1) // coumn vector
                    return (Complex)(((ArrayList) arrayss[i - 1])[0]);
                else // neither
                    throw new InvalidOperationException("General matrix acces requires double indexing.");
            }
        }


        #endregion

        #region Structs & Enums

        public enum DefinitenessType
        {
            PositiveDefinite,
            PositiveSemidefinite,
            NegativeDefinite,
            NegativeSemidefinite,
            Indefinite
        }

        #endregion


    }*/

}
