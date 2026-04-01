using System;
using System.Linq;

namespace Mathematic.Matricial
{
    public static class MatrixExtension
    {
        #region Static Function

        #region Zeros
        public static double[] Zeros(int n)
        {
            double[] res = new double[n];
            for (int i = 0; i < n; i++)
                res[i] = 0;

            return res;
        }
        public static double[][] Zeros(int n, int m)
        {
            double[][] res = new double[n][]; //double[][] res = MatrixCreate(n, m);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    res[i][j] = 0;

            return res;
        }
        #endregion

        #region Ones

        public static double[] Ones(int m)
        {
            double[] csr = new double[m];
            for (int i = 0; i < m; i++)
                csr[i] = 1;

            return csr;
        }
        public static double[][] Ones(int n, int m)
        {
            double[][] res = new double[n][]; //double[][] res = MatrixCreate(n, m);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    res[i][j] = 1;

            return res;

        }
        #endregion

        #region Identity
        public static double[][] MatrixIdentity(int n)
        {
            double[][] result = new double[n][]; //double[][] result = MatrixCreate(n, m);
            for (int i = 0; i < n; ++i)
            {
                result[i] = new double[n];
                result[i][i] = 1.0;
            }
            return result;
        }

        #endregion

        #region Diagonal
        public static double[][] Diagonal(double[] A)
        {
            double[][] means = new double[A.Length][];
            for (int i = 0; i < A.Length; i++)
            {
                means[i] = new double[A.Length];
                means[i][i] = A[i];
            }
            return means;
        }
        public static double[] Diagonal(double[][] A)
        {
            double[] means = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                means[i] = A[i][i];

            return means;
        }


        #endregion

        #region Random
        static double[][] MatrixRandom(int rows, int cols, double minVal, double maxVal, int seed)
        {
            // return matrix with values between minVal and maxVal
            Random ran = new Random(seed);
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
            {
                result[i] = new double[cols];
                for (int j = 0; j < cols; ++j)
                    result[i][j] = (maxVal - minVal) * ran.NextDouble() + minVal;
            }
            return result;
        }
        #endregion

        #endregion

        #region Dynamic funcs


        #region Manipulation

        #region Convert
        static string MatrixAsString(double[][] matrix)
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
        public static double[] ToVector(int card, double var)
        {
            double[] output = new double[] { };
            for (int i = 0; i <= card; i++)
                output[i] = var;
            return output;
        }
        public static double[] ToVector(double[][] matrix)
        {
            double[] output = new double[] { };
            for (int i = 0; i < matrix.Count(); i++)
                for (int j = 0; i < matrix[i].Count(); i++)
                    output = new double[] { matrix[i][j] };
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

        #endregion

        #region Create
        public static double[] VecCreate(int n, double val = 0.0)
        {
            double[] result = new double[n];
            for (int i = 0; i < n; ++i)
                result[i] = val;
            return result;
        }
        public static double[] VectorCreate(double arr, int rows)
        {
            double[] result = new double[rows];
            for (int i = 0; i < rows; ++i)
                result[i] = arr;
            return result;
        }

        #endregion

        #region Show
        public static void ShowMatrix(double[][] mat, int dec, int wid)
        {
            int nRows = mat.Length;
            int nCols = mat[0].Length;
            for (int i = 0; i < nRows; ++i)
            {
                for (int j = 0; j < nCols; ++j)
                {
                    double x = mat[i][j];
                    Console.Write(x.ToString("F" + dec).PadLeft(wid));
                }
                Console.WriteLine("");
                // Utils.VecShow(mat[i], dec, wid);
            }
        }
        public static void ShowMatrix(double[][] Mat, int dec, bool nl)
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

        #endregion

        #region Replace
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

        #endregion

        #region Add

        public static double[][] Add(double[][] A, double c)
        {
            double[][] C = new double[A.Length][];

            for (int i = 0; i < A.Length; i++)
            {
                C[i] = new double[A[0].Length];
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] + c;
            }
            return C;
        }
        public static double[][] Add(double[][] A, double[] c)
        {
            double[][] C = new double[A.Length][];

            for (int i = 0; i < A.Length; i++)
            {
                C[i] = new double[A[0].Length];
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] + c[j];
            }
            return C;
        }
        public static double[] Add(double[] A, double[] c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] + c[i];

            return C;
        }
        public static double[] Add(this double[] A, double c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] + c;

            return C;
        }
        public static double[][] Add(this double[][] A, double[][] c)
        {
            double[][] C = new double[A.Length][];

            for (int i = 0; i < A.Length; i++)
            {
                C[i] = new double[A[0].Length];
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] + c[i][j];
            }
            return C;
        }
        #endregion

        #region Get
        public static double[][] GetColumns(this double[][] A, int[] c)
        {
            double[][] C = new double[A.Length][];

            for (int i = 0; i < A.Length; i++)
            {
                C[i] = new double[A[0].Length];
                for (int j = 0; j < c.Length; j++)
                    C[i][j] = A[i][c[j]];
            }
            return C;
        }
        public static double[] GetColumn(this double[][] A, int c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i][c];

            return C;
        }
        public static double[] GetRow(this double[][] A, int c)
        {
            double[] C = new double[A[0].Length];

            for (int i = 0; i < C.Length; i++)
                C[i] = A[c][i];

            return C;
        }
        public static double Get(double[][] A, int x, int y)
        {
            return A[x][y];
        }

        #endregion

        #region Set
        #endregion

        #endregion

        #endregion

        public static double[] RangeArray(double m)
        {
            double[] csr = new double[(int)m];
            for (int i = 0; i < m; i++)
                csr[i] = i;

            return csr;
        }

    }

}
