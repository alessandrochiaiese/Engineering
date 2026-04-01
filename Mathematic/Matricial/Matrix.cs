using Mathematic.Stochastical.RandomVariables;
using Mathematic.Vectorial;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace Mathematic.Matricial
{
    /*
    public class Matrix
    {
        private double[][] _matrix;
        // Contains the RowCount of the matrix as elements, which are ArrayLists as well.        
        private ArrayList Values;

        public double[][] Value
        {
            get { return _matrix; }
            set { value = _matrix; }
        }

        /// Number of RowCount of the matrix.
        public int RowCount { get; set; }

        /// Number of columns of the matrix.
        public int ColumnCount { get; set; }

        /// Number of RowCount of the matrix.
        private int rowCount;

        /// Number of columns of the matrix.
        private int columnCount;

        #region Constructor

        /// Inits empty matrix         
        public Matrix()
        {
            Values = new ArrayList();
            rowCount = 0;
            columnCount = 0;
        }
        //public Matrix(int sizex, int sizey) => _matrix = new double[sizex, sizey];
        //public Matrix(double[,] matrix) => _matrix = matrix;

        public Matrix(int RowCount, int columnCount)
        {
            _matrix = new double[RowCount][];

            for (var i = 0; i < RowCount; i++)
                _matrix[i] = new double[columnCount];
        }

        #endregion

        #region Static func

        #endregion

        #region Dynamic funcs
        #endregion

        #region Overrides
        public override string ToString() => ToString(this.Value);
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
        public string ToString()
        {
            String result = "";
            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < columnCount; c++)
                {
                    result += String.Format("{0:N5}", GetW(r, c)) + "\t";
                    //c += _matrix[i, j].ToString(dec) + " ";}
                result += "\n";
            }
            return result;
        #endregion

        }
        #region Operators
        /// <summary>
        /// Matrix inverse using pivoted Gauss-Jordan elimination with partial pivoting
        /// See:http://www.cse.illinois.edu/iem/linear_equations/gauss_jordan/
        /// for python implementaion
        /// </summary>
        /// <param name="mat">Matrix</param>
        /// <param name="n">-1</param>
        /// <returns>Inverse (or exception if matrix is singular)</returns>
        public static Matrix operator ^(Matrix mat, int n)
        {
            if (n != -1)
                throw new InvalidOperationException("This is a hack for the inverse, please use it as such!");
            if (mat.RowCount != mat.columnCount)
                throw new InvalidOperationException("Can only find inverse of square matrix!");

            // working space
            Matrix matrix = new Matrix(mat.RowCount, 2 * mat.columnCount);
            // copy over colums
            for (int i = 0; i < mat.columnCount; i++)
                matrix[i, VectorType.Column] = mat[i, VectorType.Column];

            // fill in identity
            for (int i = mat.columnCount; i < 2 * mat.columnCount; i++)
                matrix[i - mat.columnCount, i] = 1;

            int maxrow;
            double c;
            for (int y = 0; y < matrix.RowCount; y++)
            {
                maxrow = y;
                for (int y2 = y + 1; y2 < matrix.RowCount; y2++)
                    if (System.Math.Abs(matrix[y2, y]) > System.Math.Abs(matrix[maxrow, y]))
                        maxrow = y2;

                // swap RowCount
                matrix.Swap(maxrow, y);

                // uh oh
                if (System.Math.Abs(matrix[y][y]) <= 0.00000000001) throw new SingularMatrixException("Matrix is becoming unstable!");

                for (int y2 = y + 1; y2 < matrix.RowCount; y2++)
                {
                    c = matrix[y2, y] / matrix[y, y];
                    for (int x = y; x < matrix.columnCount; x++)
                        matrix[y2, x] -= matrix[y, x] * c;
                }
            }

            // back substitute
            for (int y = matrix.RowCount - 1; y >= 0; y--)
            {
                c = matrix[y][y];
                for (int y2 = 0; y2 < y; y2++)
                    for (int x = matrix.columnCount - 1; x > y - 1; x--)
                        matrix[y2, x] -= matrix[y, x] * matrix[y2, y] / c;

                matrix[y, y] /= c;
                for (int x = matrix.RowCount; x < matrix.columnCount; x++)
                    matrix[y, x] /= c;
            }

            // generate result
            Matrix result = new Matrix(mat.RowCount);
            for (int i = mat.columnCount; i < 2 * mat.columnCount; i++)
                result[i - mat.columnCount, VectorType.Column] = matrix[i, VectorType.Column];

            return result;
        }
        public static Matrix operator -(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    newMatrix[x][y] = a.Value[x][y] - b.Value[x][y];

            return Create(newMatrix);
        }
        public static Matrix operator +(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    newMatrix[x][y] = a.Value[x][y] + b.Value[x][y];

            return Create(newMatrix);
        }
        public static Matrix operator +(Matrix a, double b)
        {
            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    a.Value[x][y] = a.Value[x][y] + b;

            return a;
        }
        public static Matrix operator -(double a, Matrix m)
        {
            for (var x = 0; x < m.Value.Length; x++)
                for (var y = 0; y < m.Value[x].Length; y++)
                    m.Value[x][y] = a - m.Value[x][y];

            return m;
        }
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.Value.Length == b.Value.Length && a.Value[0].Length == b.Value[0].Length)
            {
                var m = CreateJagged(a.Value.Length, a.Value[0].Length);

                Parallel.For(0, a.Value.Length, i =>
                {
                    for (var j = 0; j < a.Value[i].Length; j++)
                        m[i][j] = a.Value[i][j] * b.Value[i][j];
                });

                return Create(m);
            }

            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            if (a.Value[0].Length == b.Value.Length)
            {
                var length = a.Value[0].Length;

                Parallel.For(0, a.Value.Length, i =>
                {
                    for (var j = 0; j < b.Value[0].Length; j++)
                    {
                        var temp = 0.0;

                        for (var k = 0; k < length; k++)
                            temp += a.Value[i][k] * b.Value[k][j];

                        newMatrix[i][j] = temp;
                    }
                });
            }

            return Create(newMatrix);
        }
        public static Matrix operator *(double scalar, Matrix b)
        {
            var newMatrix = CreateJagged(b.Value.Length, b.Value[0].Length);

            for (var x = 0; x < b.Value.Length; x++)
                for (var y = 0; y < b.Value[x].Length; y++)
                    newMatrix[x][y] = b.Value[x][y] * scalar;

            return Create(newMatrix);
        }

        public static implicit operator Matrix(double[,] matrix) => new Matrix(matrix);
        public static implicit operator double[,] (Matrix matrix) => matrix.matrix;
        public static implicit operator Matrix(double[,] m)
        {
            return new Matrix(m);
        }

        public static implicit operator Matrix(int[,] m)
        {
            Matrix matrix = new Matrix();
            matrix._asTransposeRef = false;
            matrix.RowCount = m.GetLength(0);
            matrix.columnCount = m.GetLength(1);
            matrix._matrix = new double[matrix.RowCount][];
            for (int i = 0; i < matrix.RowCount; i++)
            {
                matrix._matrix[i] = new double[matrix.columnCount];
                for (int j = 0; j < matrix.columnCount; j++)
                    matrix._matrix[i][j] = m[i, j];
            }

            return matrix;
        }
        public static Matrix operator +(Matrix m1, Matrix m2) => MatSum(m1, m2);
        public static Matrix operator +(Matrix m2, double m1) => MatdoubleSum(m1, m2);
        public static Matrix operator -(Matrix m1, Matrix m2) => MatSum(m1, m2, true);
        public static Matrix operator -(Matrix m2, double m1) => MatdoubleSum(-m1, m2);
        public static Matrix operator *(Matrix m2, double m1) => MatdoubleMult(m2, m1);
        public static Matrix operator *(Matrix m1, Matrix m2)
        {
            if (m1.x == m2.x && m1.y == m2.y)
                return DeltaMult(m1, m2);
            return MatMult(m1, m2);
        }
        public static Matrix operator /(Matrix m2, double m1) => MatdoubleMult(m2, 1 / m1);
        public static Matrix operator ^(Matrix m2, double m1) => Pow(m2, m1);

        public static bool operator ==(Matrix m1, Matrix m2)
        {
            return m1.Equals(m2);
        }

        public static bool operator !=(Matrix m1, Matrix m2)
        {
            return !m1.Equals(m2);
        }

        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            if (m1.RowCount != m2.RowCount || m1.columnCount != m2.columnCount)
                throw new InvalidOperationException("Dimensions do not match");

            var result = Matrix.Zeros(m1.RowCount, m1.columnCount);
            for (int i = 0; i < m1.RowCount; i++)
                for (int j = 0; j < m1.columnCount; j++)
                    result[i, j] = m1[i, j] + m2[i, j];

            return result;
        }

        public static Matrix operator -(Matrix m1, Matrix m2)
        {
            if (m1.RowCount != m2.RowCount || m1.columnCount != m2.columnCount)
                throw new InvalidOperationException("Dimensions do not match");

            var result = Matrix.Zeros(m1.RowCount, m1.columnCount);
            for (int i = 0; i < m1.RowCount; i++)
                for (int j = 0; j < m1.columnCount; j++)
                    result[i, j] = m1[i, j] - m2[i, j];

            return result;
        }
        public static Matrix operator -(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    newMatrix[x][y] = a.Value[x][y] - b.Value[x][y];

            return Create(newMatrix);
        }
        public static Matrix operator +(Matrix a, Matrix b)
        {
            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    newMatrix[x][y] = a.Value[x][y] + b.Value[x][y];

            return Create(newMatrix);
        }
        public static Matrix operator +(Matrix a, double b)
        {
            for (var x = 0; x < a.Value.Length; x++)
                for (var y = 0; y < a.Value[x].Length; y++)
                    a.Value[x][y] = a.Value[x][y] + b;

            return a;
        }
        public static Matrix operator -(double a, Matrix m)
        {
            for (var x = 0; x < m.Value.Length; x++)
                for (var y = 0; y < m.Value[x].Length; y++)
                    m.Value[x][y] = a - m.Value[x][y];

            return m;
        }
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.Value.Length == b.Value.Length && a.Value[0].Length == b.Value[0].Length)
            {
                var m = CreateJagged(a.Value.Length, a.Value[0].Length);

                Parallel.For(0, a.Value.Length, i =>
                {
                    for (var j = 0; j < a.Value[i].Length; j++)
                        m[i][j] = a.Value[i][j] * b.Value[i][j];
                });

                return Create(m);
            }

            var newMatrix = CreateJagged(a.Value.Length, b.Value[0].Length);

            if (a.Value[0].Length == b.Value.Length)
            {
                var length = a.Value[0].Length;

                Parallel.For(0, a.Value.Length, i =>
                {
                    for (var j = 0; j < b.Value[0].Length; j++)
                    {
                        var temp = 0.0;

                        for (var k = 0; k < length; k++)
                            temp += a.Value[i][k] * b.Value[k][j];

                        newMatrix[i][j] = temp;
                    }
                });
            }

            return Create(newMatrix);
        }
        public static Matrix operator *(double scalar, Matrix b)
        {
            var newMatrix = CreateJagged(b.Value.Length, b.Value[0].Length);

            for (var x = 0; x < b.Value.Length; x++)
                for (var y = 0; y < b.Value[x].Length; y++)
                    newMatrix[x][y] = b.Value[x][y] * scalar;

            return Create(newMatrix);
        }
        /// <summary>
        /// In memory addition of double to matrix
        /// </summary>
        /// <param name="m">Matrix</param>
        /// <param name="s">double</param>
        /// <returns></returns>
        public static Matrix operator +(Matrix m, double s)
        {
            for (int i = 0; i < m.RowCount; i++)
                for (int j = 0; j < m.columnCount; j++)
                    m[i, j] += s;
            return m;
        }

        public static Matrix operator +(double s, Matrix m)
        {
            return m + s;
        }

        /// <summary>
        /// Subtract double from every element in the Matrix
        /// </summary>
        /// <param name="m">Matrix</param>
        /// <param name="s">Double</param>
        /// <returns></returns>
        public static Matrix operator -(Matrix m, double s)
        {
            for (int i = 0; i < m.RowCount; i++)
                for (int j = 0; j < m.columnCount; j++)
                    m[i, j] -= s;
            return m;
        }

        public static Matrix operator -(double s, Matrix m)
        {
            return m - s;
        }

        /// <summary>
        /// matrix multiplication
        /// </summary>
        /// <param name="m1">left hand side</param>
        /// <param name="m2">right hand side</param>
        /// <returns>matrix</returns>
        public static Matrix operator *(Matrix m1, Matrix m2)
        {
            if (m1.columnCount != m2.RowCount)
                throw new InvalidOperationException("Invalid multiplication dimenstion");

            var result = Matrix.Zeros(m1.RowCount, m2.columnCount);
            for (int i = 0; i < m1.RowCount; i++)
                for (int j = 0; j < m2.columnCount; j++)
                    for (int k = 0; k < m1.columnCount; k++)
                        result[i, j] += m1[i, k] * m2[k, j];

            return result;
        }

        /// <summary>
        /// Scalar matrix multiplication
        /// </summary>
        /// <param name="s">scalar</param>
        /// <param name="m">matrix</param>
        /// <returns>matrix</returns>
        public static Matrix operator *(double s, Matrix m)
        {
            var result = Matrix.Zeros(m.RowCount, m.columnCount);
            for (int i = 0; i < m.RowCount; i++)
                for (int j = 0; j < m.columnCount; j++)
                    result[i, j] = s * m[i, j];

            return result;
        }

        /// <summary>
        /// reverse
        /// </summary>
        /// <param name="m"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public static Matrix operator *(Matrix m, double s)
        {
            return s * m;
        }

        public static Matrix operator *(Matrix m, Vector v)
        {
            Vector ans = Matrix.Dot(m, v);
            return ans.ToMatrix(VectorType.Column);
        }

        public static Matrix operator *(Vector v, Matrix m)
        {
            Vector ans = Matrix.Dot(v, m);
            return ans.ToMatrix(VectorType.Row);
        }

        /// <summary>
        /// Solves Ax = b for x
        /// If A is not square or the system is overdetermined, this operation
        /// solves the linear least squares A.T * A x = A.T * b
        /// </summary>
        /// <param name="A">Matrix A</param>
        /// <param name="b">Vector b</param>
        /// <returns>x</returns>
        public static Vector operator /(Matrix A, Vector b)
        {
            if (A.RowCount != b.Length)
                throw new InvalidOperationException("Matrix row count does not match vector length!");

            // LLS
            if (A.RowCount != A.columnCount)
            {
                Matrix C = A.T * A;
                Matrix L = C.Cholesky();
                Vector d = (A.T * b).ToVector();
                Vector z = Matrix.Forward(L, d);
                Vector x = Matrix.Backward(L.T, z);
                return x;
            }
            // regular solve
            else
            {
                // need to be smarter here....
                return ((A ^ -1) * b).ToVector();
            }


        }

        public static Matrix operator /(Matrix A, double b)
        {
            for (int i = 0; i < A.RowCount; i++)
                for (int j = 0; j < A.columnCount; j++)
                    A[i, j] /= b;
            return A;
        }
        public static Matrix operator -(Matrix a, Matrix b) => new Matrix(elementwise_sottration(a.Value, b.Value));
        public static Matrix operator -(Matrix a, double b) => new Matrix(elementwise_sottration(a.Value, ToMatrix(a.RowCount, a.ColumnCount, b)));
        public static Matrix operator -(double b, Matrix a) => new Matrix(elementwise_sottration(ToMatrix(a.RowCount, a.ColumnCount, b), a.Value));

        public static Matrix operator +(Matrix a, Matrix b) => new Matrix(elementwise_addition(a.Value, b.Value));
        public static Matrix operator +(Matrix a, double b) => new Matrix(elementwise_addition(a.Value, ToMatrix(a.RowCount, a.ColumnCount, b)));
        public static Matrix operator +(double b, Matrix a) => new Matrix(elementwise_addition(ToMatrix(a.RowCount, a.ColumnCount, b), a.Value));

        public static Matrix operator *(Matrix a, Matrix b) => new Matrix(elementwise_multiplication(a, b));
        public static Matrix operator *(Matrix a, double b) => new Matrix(elementwise_multiplication(a.Value, ToMatrix(a.RowCount, a.ColumnCount, b)));
        public static Matrix operator *(double b, Matrix a) => new Matrix(elementwise_multiplication(ToMatrix(a.RowCount, a.ColumnCount, b), a.Value));

        public static Matrix operator /(Matrix a, double b) => new Matrix(elementwise_multiplication(a.Value, ToMatrix(a.RowCount, a.ColumnCount, 1 / b)));

        #endregion
    }
    */

    /*
    partial class Matrix
    {
        #region Parameters
        public int Rows { get; set; }
        public int Cols { get; set; }

        /// Number of rows of the matrix.
        private int rowCount;

        /// Number of columns of the matrix.
        private int columnCount;

        private double[][] value;
        public double[][] Value
        {
            get { return value; }
            set { value = this.value; }
        }


        public Matrix T => this.Transpose();
        #endregion

        public static void Initialize(Func<double> elementInitializer)
        {
            for (var x = 0; x < value.Length; x++)
                for (var y = 0; y < value[x].Length; y++)
                    value[x][y] = elementInitializer();
        }


        #region Constructors


        public Matrix(Complex complex)
        {
            this.complex = complex;
        }

        public Matrix(Complex[,] buf)
        {
            this.buf = buf;
        }

        #endregion

        #region Static Functions


        #region Zeros

        //public Matrix Zeros(int x, int y)
        //{
        //    double[,] zeros = new double[x, y];
        //    MatrixLoop((i, j) => {
        //        zeros[i, j] = 0;
        //    }, x, y);
        //    return (zeros);
        //}


        #endregion

        #region Ones

        //public Matrix Ones(int x, int y)
        //{
        //    double[,] ones = new double[x, y];
        //    MatrixLoop((i, j) => {
        //        ones[i, j] = 1;
        //    }, x, y);
        //    return (ones);
        //}

        #endregion

        #region Identity
        /// Creates n by n identity matrix.
        /// <param name="n">Number of rows and columns respectively.</param>
        /// <returns>n by n identity matrix.</returns>
        public Matrix Identy(int x)
        {
            double[,] identy = new double[x, x];
            MatrixLoop((i, j) => {
                if (i == j)
                    identy[i, j] = 1;
                else
                    identy[i, j] = 0;
            }, x, x);
            return new Matrix(identy);
        }
        #endregion

        #region Diagonal
        #endregion
        
        /// <summary>
        /// Matrix Roundoff
        /// </summary>
        /// <param name="m">Input Matrix</param>
        /// <param name="decimals">Max number of decimals (default 0 - integral members)</param>
        /// <returns>Rounded Matrix</returns>
        public Matrix Round(Matrix m, int decimals = 0)
        {
            for (int i = 0; i < m.Cols; i++)
                for (int j = 0; j < m.Rows; j++)
                    m.value[i][j] = Math.Round(m.value[i][j], decimals);
            return m;
        }
        #endregion

        #region Dynamic Functions

        #region Manipulation

        #region Delete Or Remove
        #endregion

        #region Insert
        #endregion

        #region Create
        public static Matrix Create(int rows, int cols) => new Matrix(rows, cols);
        public static Matrix Create(double[][] array) => new Matrix(array);

        private double[][] CreateJagged(int rows, int cols)
        {
            var jagged = new double[rows][];

            for (var i = 0; i < rows; i++)
            {
                jagged[i] = new double[cols];
            }

            return jagged;
        }
        public double[][] MatrixCreate(int rows, int cols)
        {
            // creates a matrix initialized to all 0.0s
            // do error checking here?
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols]; // auto init to 0.0
            return result;
        }
        public double[][] MatrixCreate(double[] arr, int rows, int cols)
        {
            if (rows * cols != arr.Length)
                throw new Exception("xxx");

            double[][] result = MatrixCreate(rows, cols);
            int k = 0;
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = arr[k++];
            return result;
        }
        public static double[][] Clone(double arr, int rows, int cols)
        {
            double[][] result = MatrixCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = arr;
            return result;
        }
        public static double[][] Clone(double[][] matrix)
        {
            int rows = matrix.Length;
            int cols = matrix.Length;
            double[][] result = MatrixCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = matrix[i][j];
            return result;
        }

        public double[][] CreateCSRMatrix(double[] data, double[] rows, double[] columns, int rowCount)
        {
            double[][] csr = MatrixCreate(rowCount, (int)columns.Max() + 1);

            for (int i = 0; i < data.Length; i++)
            {
                int row = (int)rows[i];
                if (row == 10)
                    row = 0;

                csr[row][(int)columns[i]] = data[i];
            }
            return csr;
        }
        public double[][] CreateCSRMatrix(double[] data, double[] rows, double[] columns)
        {
            double[][] csr = MatrixCreate((int)rows.Max() + 1, (int)columns.Max() + 1);

            for (int i = 0; i < data.Length; i++)
            {
                int row = (int)rows[i];
                if (row == 10)
                    row = 0;

                csr[row][(int)columns[i]] = data[i];
            }
            return csr;
        }

        #endregion

        #region Convert
        public double[][] ToDouble(Matrix matrix) => Clone(matrix.value);
        #endregion

        #region Copy
        /// <summary>
        /// create deep copy of matrix
        /// </summary>
        /// <returns>Matrix</returns>
        public Matrix Copy()
        {
            var m = Zeros(Rows, Cols);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    m[i, j] = this[i, j];
            return m;

        }
        public double[][] Copy(this double[][] copy)
        {
            double[][] res = MatrixCreate(copy.Length, copy[0].Length);
            for (int i = 0; i < res.Length; i++)
                for (int j = 0; j < res[0].Length; j++)
                    res[i][j] = copy[i][j];

            return res;
        }

        #endregion

        #region Concat
        public double[][] ConcatColumnVector(this double[][] first, double[][] second)
        {
            double[][] res = MatrixCreate(1, first[0].Length + second[0].Length);
            for (int i = 0; i < first[0].Length; i++)
                res[0][i] = first[0][i];

            for (int i = first[0].Length; i < second[0].Length; i++)
                res[0][i] = second[0][i - first[0].Length];

            return res;
        }

        #endregion

        #region Split
        public Tuple<double[][], double[][]> SplitColumnVector(this double[][] res, int firstlen)
        {
            double[][] first = MatrixCreate(1, firstlen);
            double[][] second = MatrixCreate(1, res[0].Length - firstlen);
            for (int i = 0; i < first[0].Length; i++)
                first[0][i] = res[0][i];

            for (int i = first[0].Length; i < second[0].Length; i++)
                second[0][i - first[0].Length] = res[0][i];

            return new Tuple<double[][], double[][]>(first, second);
        }
        #endregion

        #region Replace
        public static double[][] ReplaceRow(string method, double[][] matrix, double[] replace, int trg) => Replace("col", matrix, replace, trg);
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
        public Matrix AddColumn(Matrix m2)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");
            if (m2.columnCount != 1 || m2.rowCount != rowCount)
                throw new ArgumentException("Invalid dimensions");

            double[,] newMatrix = new double[rowCount, columnCount + 1];
            double[][] m = this.value;

            for (int i = 0; i < rowCount; i++)
            {
                newMatrix[i, 0] = m2.Getvalue(i, 0);
            }
            MatrixLoop((i, j) =>
            {
                newMatrix[i, j + 1] = m[i][j];
            }, rowCount, columnCount);
            return new Matrix(newMatrix);
        }
        public Matrix AddRow(Matrix m2)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");
            if (m2.rowCount != 1 || m2.columnCount != columnCount)
                throw new ArgumentException("Invalid dimensions");

            double[,] newMatrix = new double[rowCount + 1, columnCount];
            double[][] m = value;

            for (int j = 0; j < columnCount; j++)
            {
                newMatrix[0, j] = m2.Getvalue(0, j);
            }
            MatrixLoop((i, j) =>
            {
                newMatrix[i + 1, j] = m[i][j];
            }, rowCount, columnCount);
            return new Matrix(newMatrix);
        }

        #endregion

        #region Get
        public Matrix GetRow(int x)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");

            double[,] row = new double[1, columnCount];
            for (int j = 0; j < columnCount; j++)
            {
                row[0, j] = value[rowCount][columnCount];
            }
            return new Matrix(row);
        }
        public Matrix GetColumn(int y)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");

            double[,] column = new double[rowCount, 1];
            for (int i = 0; i < rowCount; i++)
            {
                column[i, 0] = value[i][columnCount];
            }
            return new Matrix(column);
        }

        private int GetByIndex(int row, int col)
        {
            int ix = Cols * row + col;
            return ix;
        }
        
        public double Getvalue(int x, int y)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");
            return value[x][y];
        }
        #endregion

        #region Set
        public void Setvalue(int x, int y, double val)
        {
            if (val == null)
                throw new ArgumentException("Matrix can not be null");
            value[x][y] = val;
        }
        public void Set(double[][] A, int x, int y, double val)
        {
            A[x][y] = val;
        }
        #endregion

        #region Show  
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
        #endregion

        
        public static double[][] Rot90(double[][] start)
        {
            double[][] rotate = new double[start.Length][];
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
        public static double[][] Rot90(double[][] start, int num)
        {
            double[][] res = start;
            for (int i = 0; i < num; i++)
                res = Rot90(res);

            return res;
        }
        public static Matrix Stack(this Matrix m, Matrix t)
        {
            if (m.Cols != t.Cols)
                throw new InvalidOperationException("Invalid dimension for stack operation!");

            Matrix p = new Matrix(m.Rows + t.Rows, t.Cols);
            for (int i = 0; i < p.Rows; i++)
                for (int j = 0; j < p.Cols; j++)
                    if (i < m.Rows)
                        p[i, j] = m[i, j];
                    else
                        p[i, j] = t[i - m.Rows, j];
            return p;
        }

        #endregion

        #region Extractions
        public Matrix Extract(this Matrix m, int x, int y, int width, int height, bool safe = true)
        {
            Matrix m2 = Zeros(height, width);
            for (int i = y; i < y + height; i++)
                for (int j = x; j < x + width; j++)
                    if (safe && i < m.Rows && j < m.Cols)
                        m2[i - y, j - x] = m[i, j];

            return m2;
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
                for (int j = 1; j <= i; j++)
                    buf[i, j] = this[i, j];

            return buf;
        }

        /// Extracts upper trapeze matrix of this matrix.
        public Matrix ExtractUpperTrapeze()
        {
            Matrix buf = new Matrix(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = i; j <= columnCount; j++)
                    buf[i, j] = this[i, j];

            return buf;
        }
        #endregion

        #region Reduction  
        #endregion

        #region Inverse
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
        static double[][] Inverse(double[][] matrix)
        {
            int n = matrix.Length;
            double[][] result = Clone(matrix);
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
        #endregion

        #region Determinant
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
            return result;
        }
        static double Determinant(double[][] matrix)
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
        #endregion

        #region Transpose
        /// Swaps each matrix entry A[i, j] with A[j, i].
        /// <returns>A transposed matrix.</returns>
        public Matrix Transpose()
        {
            Matrix M = new Matrix(columnCount, rowCount);

            for (int i = 1; i <= columnCount; i++)
                for (int j = 1; j <= rowCount; j++)
                    M[i, j] = this[j, i];

            return M;
        }

        public double[,] Transpose(Matrix m)
        {
            double[,] mT = new double[m.Cols, m.Rows];
            MatrixLoop((i, j) => {
                mT[j, i] = m.Getvalue(i, j);
            }, m.Rows, m.Cols);
            return mT;
        }
        public Matrix Transpose()
        {
            var rows = value.Length;

            var newMatrix = CreateJagged(value[0].Length, rows); //rows --> cols, cols --> rows

            for (var row = 0; row < rows; row++)
                for (var col = 0; col < value[row].Length; col++)
                    newMatrix[col][row] = value[row][col];

            return Create(newMatrix);
        }

        public double[][] Transpose(double[][] A)
        {
            double[][] C = MatrixCreate(A[0].Length, A.Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[j][i] = A[i][j];

            return C;
        }
        //
        //public static Matrix Transpose(Matrix m)
        //{
        //    Matrix result = new Matrix(m.Cols, m.Rows);
        //    for (int r = 0; r < m.Rows; r++)
        //        for (int c = 0; c < m.Cols; c++)
        //            result.SetW(c, r, m.GetW(r, c));

        //    return result;
        //}
        #endregion

        #region Conjugate      
        #endregion

        #region Decomposition  

        #region Cholesky Decomposition

        /// Performs Cholesky decomposition of square, symmetric and positive definite
        /// matrix A = LL', where L is a lower triangular matrix. L is saved in the
        /// lower triangular part of A.</summary>
        /// <remarks>
        /// The diagonal elements can be retrieved
        /// by a_{11} = h_{11}^2, a_{ii} = h_{ii}^2 + \sum_{k=1}^{i-1}h_{ik}^2 (i = 2..n).
        /// Use CholeskyUndo() for convenience.
        /// WARNING: Cholesky decomposition only works for symmetric positive definite matrices!
        /// </remarks>        
        public void Cholesky(Matrix matrix)
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform Cholesky decomposition of non-square matrix.");

            if (!this.IsSPD())
                throw new InvalidOperationException("Cannot perform Cholesky decomposition of matrix not being symmetric positive definite.");

            int n = matrix.rowCount;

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
        public void CholeskyUndo(Matrix matrix)
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot undo cholesky decomposition on non-square matrix.");

            this[1, 1] = Sqr(this[1, 1]);

            Complex buf;

            for (int i = 2; i <= matrix.rowCount; i++)
            {
                buf = Complex.Zero;

                for (int k = 1; k <= i - 1; k++)
                    buf += Sqr(this[i, k]);

                this[i, i] = Sqr(this[i, i]) + buf;
            }

            this.SymmetrizeDown();
        }
        
            /// <summary>
            /// Cholesky Factorization of a Matrix
            /// </summary>
            /// <param name="m">Input Matrix</param>
            /// <returns>Cholesky Faxtorization (R.T would be other matrix)</returns>
            public Matrix Cholesky(Matrix m)
            {
                if (m.Rows != m.Cols)
                    throw new InvalidOperationException("Factorization requires a symmetric positive semi-definite matrix!");

                int n = m.Rows;
                Matrix A = m.Copy();

                for (int k = 0; k < n; k++)
                {
                    if (A.value[k][k] <= 0)
                        throw new SingularMatrixException("Matrix is not symmetric positive semi-definite!");

                    A.value[k][k] = System.Math.Sqrt(A.value[k][k]);
                    for (int j = k + 1; j < n; j++)
                        A[j, k] = A[j, k] / A[k, k];

                    for (int j = k + 1; j < n; j++)
                        for (int i = j; i < n; i++)
                            A[i, j] = A[i, j] - A[i, k] * A[j, k];
                }

                // put back zeros...
                for (int i = 0; i < n; i++)
                    for (int j = i + 1; j < n; j++)
                        A.value[i][j] = 0;

                return A;
            }

        #endregion

        #region LU Decomposition
        /*
        /// <summary>
        /// NOT IMPLEMENTED!
        /// </summary>
        /// <param name="A"></param>
        /// <returns></returns>
        public Tuple<Matrix, Matrix> LU(Matrix A)
        {
            // TODO: FINISH ALGORITHM
            if (A.Rows != A.Cols)
                throw new InvalidOperationException("Factorization requires a symmetric positive semidefinite matrix!");

            int n = A.Rows;

            Matrix L = Identity(n);
            Matrix U = Zeros(n);
            Vector v = Vector.Zeros(n);
            for (int j = 0; j < n; j++)
            {
                if (j == 0)
                {
                    for (int i = j; i < n; i++)
                        v[i] = A[i, j];
                }
                else
                {

                }

                if (j < n)
                {

                }

                U[j, j] = v[j];
            }


            return new Tuple<Matrix, Matrix>(L, U);
        }

        /// Performs LU-decomposition of this instance and saves L and U
        /// within, where the diagonal elements belong to U
        /// (the ones of L are ones...)
        public Matrix LU()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");

            int n = this.columnCount;

            for (int j = 1; j <= n; j++)
            {
                if (this[j, j] == 0)
                    throw new DivideByZeroException("Warning: Matrix badly scaled or close to singular. Try LUSafe() instead. Check if det != 0.");

                for (int k = 1; k < j; k++)
                    for (int i = k + 1; i <= n; i++)
                        this[i, j] = this[i, j] - this[i, k] * this[k, j];

                for (int i = j + 1; i <= n; i++)
                    this[i, j] = this[i, j] / this[j, j];
            }
            return this;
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
                    for (int i = k + 1; i <= n; i++)
                        this[i, j] = this[i, j] - this[i, k] * this[k, j];

                for (int i = j + 1; i <= n; i++)
                    this[i, j] = this[i, j] / this[j, j];
            }
            return P;
        }

        #endregion
        
        double[][] MatrixCreate(int rows, int cols)
        {
            // creates a matrix initialized to all 0.0s
            // do error checking here?
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols]; // auto init to 0.0
            return result;
        }
        double[][] MatrixProduct(double[][] matrixA, double[][] matrixB)
        {
            // error check, compute aRows, aCols, bCols
            double[][] result = MatrixCreate(Rows, Cols);
            Parallel.For(0, Rows, i =>
            {
                for (int j = 0; j < Cols; ++j)
                    for (int k = 0; k < Cols; ++k)
                        result[i][j] += matrixA[i][k] * matrixB[k][j];
            }
            );
            return result;
        }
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
        static double[][] MatrixRandom(int rows, int cols, double minVal, double maxVal, int seed)
        {
            // return matrix with values between minVal and maxVal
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
            for (int i = 0; i < matrix.Length; ++i) // copy the values
                for (int j = 0; j < matrix[i].Length; ++j)
                    result[i][j] = matrix[i][j];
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

        static double[] SystemSolve(double[][] A, double[] b)
        {
            // Solve Ax = b
            int n = A.Length;
            int[] perm;
            int toggle;
            double[][] luMatrix = MatrixDecompose(A, out perm, out toggle);
            if (luMatrix == null)
                return null; // or throw
            double[] bp = new double[b.Length];
            for (int i = 0; i < n; ++i)
                bp[i] = b[perm[i]];
            double[] x = HelperSolve(luMatrix, bp);
            return x;
        }
        static double[][] DoolittleLUPDecomposition(double[][] matrix, out int[] perm, out int toggle)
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
        static double[][] UnPermute(double[][] luProduct, int[] perm)
        {
            //per rigenerare una matrice originale dalla sua decomposizione LUP
            double[][] result = MatrixDuplicate(luProduct);
            int[] unperm = new int[perm.Length];
            for (int i = 0; i < perm.Length; ++i)
                unperm[perm[i]] = i; // create un-perm array
            for (int r = 0; r < luProduct.Length; ++r) // each row
                result[r] = luProduct[unperm[r]];
            return result;
        }
        static double[][] PermArrayToMatrix(int[] perm)
        {
            // Doolittle perm array to corresponding matrix
            int n = perm.Length;
            double[][] result = MatrixCreate(n, n);
            for (int i = 0; i < n; ++i)
                result[i][perm[i]] = 1.0;
            return result;
        }

        /*#region Examples
        void examplesystemsolve()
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
        void exampleunpermute()
        {  
            // create matrix m
            // call MatrixDecompose, returning lu and perm
            // extract the lower part of lu as matrix 'lower'
            // extract the upper part of lu as matrix 'upper'
            double[][] lu = MatrixProduct(lower, upper);
            double[][] orig = UnPermute(lu, perm);
            if (MatrixAreEqual(orig, m, 0.000000001) == true)
                Console.WriteLine("L and U unpermuted using perm array");
        }             
        #endregion

        //public double Norm(this Matrix m) => Matrix.Norm(m);
        //public Tuple<Vector, Matrix> Eigs(this Matrix m) => Matrix.Eigs(m);
        //public Tuple<Matrix, Vector, Matrix> SVD(this Matrix m) => Matrix.SVD(m);


        #endregion

        #region Normalization     
        public static double[,] normalize_matrix(double[,] input)
        {
            double[,] output = new double[,] { };
            double sum = sumvalue(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = input[i, j] / sum;
            return output;
        }
        public static double Norm2(double[][] A)
        {
            double norm = 0.0;
            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    norm += A[i][j] * A[i][j];

            return (double)Math.Sqrt(norm);
        }
        public static double Norm2(double[] A)
        {
            double norm = 0.0;
            for (int i = 0; i < A.Length; i++)
                norm += A[i] * A[i];

            return (double)Math.Sqrt(norm);
        }
        /// <summary>
        /// Standard Matrix Norm
        /// </summary>
        /// <param name="A">Input Matrix</param>
        /// <returns>Standard Norm (double)</returns>
        
        public double Norm()
        {
            double norm = 0;
            for (int i = 0; i < this.Rows; i++)
                for (int j = 0; j < this.Cols; j++)
                    norm += System.Math.Pow(System.Math.Abs(this.value[i][j]), 2);
            return System.Math.Sqrt(norm);
        }

        /// <summary>
        /// Matrix Frobenius Norm
        /// </summary>
        /// <param name="A">Input Matrix</param>
        /// <returns>Frobenius Norm (double)</returns>
        public static double FrobeniusNorm(Matrix A)
        {
            return Math.Sqrt((A.T * A).Trace());
        }

        public double ColumnSumNorm() => this.TaxiNorm();
        public double RowSumNorm() => this.MaxNorm();
        #endregion

        #region Orhogonalization
        /// <summary>
        /// Modified Gram-Schmidt QR Factorization
        /// </summary>
        /// <param name="A">Matrix A</param>
        /// <returns>Tuple(Q, R)</returns>
        public static Tuple<Matrix, Matrix> QR(Matrix A)
        {
            int m = A.Rows;
            int n = A.Cols;
            Matrix R = Matrix.Zeros(m);
            Matrix Q = A.Copy();
            for (int k = 0; k < m; k++)
            {
                R[k, k] = Q[k, n].Norm();
                Q[k, VectorType.Column] = Q[k, VectorType.Column] / R[k, k];

                for (int j = k + 1; j < m; j++)
                {
                    R[k, j] = Dot(Q[k, VectorType.Column], A[j, VectorType.Column]);
                    Q[j, VectorType.Column] = Q[j, VectorType.Column] - (R[k, j] * Q[k, VectorType.Column]);
                }
            }

            return new Tuple<Matrix, Matrix>(Q, R);
        }


        #endregion

        #region Overrides
        public static double[][] ToArray(this Matrix matrix) => matrix.Value;
        string MatrixAsString(double[][] matrix)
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

                s += "\\" + Environment.NewLine;
            }

            return s;
        }
        //public override bool Equals(object obj) => obj.ToString() == this.ToString();

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            if (obj is Matrix)
            {
                var m = obj as Matrix;
                if (Rows != m.Rows || Cols != m.Cols)
                    return false;

                for (int i = 0; i < Rows; i++)
                    for (int j = 0; j < Cols; j++)
                        if (this.value[i][j] != m.value[i][j])
                            return false;

                return true;
            }
            else
                return false;
        }
        public override string ToString()
        {
            StringBuilder matrix = new StringBuilder();
            matrix.Append("[");
            for (int i = 0; i < Rows; i++)
            {
                if (i == 0)
                    matrix.Append("[ ");
                else
                    matrix.Append(" [ ");

                for (int j = 0; j < Cols; j++)
                {
                    matrix.Append(" ");
                    matrix.Append(this.value[i][j].ToString("G3", CultureInfo.InvariantCulture));
                    if (j < Cols - 1)
                        matrix.Append(",");
                }

                if (i < Rows - 1)
                    matrix.Append("]\n");
                else
                    matrix.Append("]]\n");
            }
            return matrix.ToString();
        }
        public static double[][] ToMatrix(int rows, int cols, double var)
        {
            double[][] output = new double[][] { };
            for(int i = 0; i <= rows; i++)
                for (int j=0; j<=cols;j++)
                    output[i][j] = var;
            return output;
        }
        #endregion

        #region Operators

        #region Condition
        public static bool operator ==(Matrix A, Matrix B)
        {
            if (A.rowCount != B.rowCount || A.columnCount != B.columnCount)
                return false;

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    if (A[i, j] != B[i, j]) return false;

            return true;
        }
        public static bool operator !=(Matrix A, Matrix B) => !(A == B);
        bool MatrixAreEqual(double[][] matrixA, double[][] matrixB, double epsilon)
        {
            // true if all values in A == corresponding values in B
            int aRows = matrixA.Length;
            int bCols = matrixB[0].Length;
            for (int i = 0; i < aRows; ++i) // each row of A and B
                for (int j = 0; j < bCols; ++j) // each col of A and B
                    if (Math.Abs(matrixA[i][j] - matrixB[i][j]) > epsilon)
                        return false;
            return true;
        }
        #endregion

        #region Sum
        public static Matrix operator +(Matrix A, Matrix B)
        {
            if (A.rowCount != B.rowCount || A.columnCount != B.columnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    A[i, j] += B[i, j];

            return A;
        }
        public static Matrix operator +(Matrix a, double b)
        {
            for (var x = 0; x < a.value.Length; x++)
                for (var y = 0; y < a.value[x].Length; y++)
                    a.value[x][y] = a.value[x][y] + b;

            return a;
        }
        public static double[] Sum(double[][] A, int c)
        {
            double[] C;
            if (c == 0)
            {
                C = new double[A[0].Length];

                for (int i = 0; i < A.Length; i++)
                    for (int j = 0; j < A[0].Length; j++)
                        C[j] += A[i][j];

                return C;
            }
            else
            {
                C = new double[A.Length];
                for (int i = 0; i < A.Length; i++)
                    for (int j = 0; j < A[0].Length; j++)
                        C[i] += A[i][j];

                return C;
            }
        }
        public static double[] Sum(double[][] A)
        {
            double[] C;

            C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i] += A[i][j];

            return C;
        }
        public double[][] elementwise_addition(double[][] a, double[][] b)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = MatrixCreate(rows, cols);
            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[i][j] = a[i][j] + b[i][j];
            return result;
        }
        public double[][] elementwise_addition(double[][] a, double[][] b, double[][] c)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = MatrixCreate(rows, cols);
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
        public Matrix MatdoubleSum(double m1, Matrix m2)
        {
            double[][] a = m2.value;
            double[][] b = MatrixCreate(m2.rowCount, m2.columnCount);

            MatrixLoop((i, j) => {

                b[i][j] = a[i][j] + m1;

            }, b.GetLength(0), b.GetLength(1));

            return new Matrix(b);
        }
        public Matrix MatSum(Matrix m1, Matrix m2, bool neg = false)
        {
            if (m1.rowCount != m2.rowCount || m1.columnCount != m2.columnCount)
                throw new ArgumentException("Matrix must have the same dimensions");

            double[][] a = m1.value;
            double[][] b = m2.value;
            double[][] c = MatrixCreate(m1.rowCount, m2.columnCount);
            MatrixLoop((i, j) => {
                if (!neg)
                    c[i][j] = a[i][j] + b[i][j];
                else
                    c[i][j] = a[i][j] - b[i][j];
            }, c.GetLength(0), c.GetLength(1));
            return new Matrix(c);
        }
        public Matrix Sumatory(Matrix m, int dimension)
        {
            double[,] output;
            if (dimension == -1)
                output = new double[1, 1];
            else if (dimension == 0)
                output = new double[m.rowCount, 1];
            else if (dimension == 1)
                output = new double[1, m.columnCount];
            else
                throw new ArgumentException("The dimension must be -1, 0 or 1");

            if (dimension == -1)
            {
                MatrixLoop((i, j) =>
                {
                    output[0, 0] += m.value[i][j];
                }, m.rowCount, m.columnCount);
            }
            else if (dimension == 0)
            {
                MatrixLoop((i, j) =>
                {
                    output[i, 0] += m.value[i][j];
                }, m.rowCount, m.columnCount);
            }
            else if (dimension == 1)
            {
                MatrixLoop((i, j) =>
                {
                    output[0, j] += m.value[i][j];
                }, m.rowCount, m.columnCount);
            }
            return new Matrix(output);
        }
        public Matrix Sumatory(Matrix matrix) => Sumatory(matrix, -1);

        #endregion

        #region Subtract
        public static Matrix operator -(Matrix A, Matrix B)
        {
            if (A.rowCount != B.rowCount || A.columnCount != B.columnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    A[i, j] -= B[i, j];

            return A;
        }
        public static Matrix operator -(Matrix A)
        {
            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    A[i, j] = -A[i, j];

            return A;
        }
        public static Matrix operator -(double a, Matrix m)
        {
            for (var x = 0; x < m.value.Length; x++)
                for (var y = 0; y < m.value[x].Length; y++)
                    m.value[x][y] = a - m.value[x][y];

            return m;
        }
        public double[][] Subtract(double[][] A, double[][] c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] - c[i][j];

            return C;
        }
        public double[][] Subtract(double[][] A, double c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] - c;

            return C;
        }
        public double[][] Subtract(double[][] A, double[] c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);
            if (c.Length == A[0].Length)
                for (int i = 0; i < A.Length; i++)
                    for (int j = 0; j < A[0].Length; j++)
                        C[i][j] = A[i][j] - c[j];
            else
                for (int i = 0; i < A.Length; i++)
                    for (int j = 0; j < A[0].Length; j++)
                        C[i][j] = A[i][j] - c[i];
            return C;
        }
        public static double[] Subtract(double[] A, double c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] - c;

            return C;
        }
        public static double[] Subtract(double c, double[] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] - c;

            return C;
        }
        public static double[] Subtract(double[] A, double[] c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] - c[i];

            return C;
        }
        public double[][] Subtract(double c, double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = c - A[i][j];

            return C;
        }

        public double[][] elementwise_sottration(double[][] a, double[][] b)
        {
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = MatrixCreate(rows, cols);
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

        #endregion

        #region Product
        public void MultiplyScalar(double[][] A, double c)
        {
            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    A[i][j] *= c;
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
        }
        private double DotProduct(double[] vecA, double[] vecB)
        {
            double dotProduct = 0;
            for (var i = 0; i < vecA.Length; i++)
            {
                dotProduct += (vecA[i] * vecB[i]);
            }
            return dotProduct;
        }
        /*public double[][] DotProduct(double[] a, double[] b)
        {
            if (a.Length == b.Length && a.Length == b.Length)
            {
                double[][] m = MatrixCreate(a.Length, a.Length);

                Parallel.For(0, a.Length, i =>
                {
                    for (var j = 0; j < a.Length; j++)
                    {
                        m[i][j] = a[i] * b[j];
                    }
                });

                return m;
            }

            double[][] newMatrix = MatrixCreate(a.Length, b.Length);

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

            return newMatrix;
        }

        private double Magnitude(double[] vector) => Math.Sqrt(DotProduct(vector, vector));
        public double[][] DotProduct(double[][] a, double[][] b)
        {
            if (a.Length == b.Length && a[0].Length == b[0].Length)
            {
                double[][] m = MatrixCreate(a.Length, a[0].Length);

                Parallel.For(0, a.Length, i =>
                {
                    for (var j = 0; j < a[i].Length; j++)
                    {
                        m[i][j] = a[i][j] * b[i][j];
                    }
                });

                return m;
            }

            double[][] newMatrix = MatrixCreate(a.Length, b[0].Length);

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

            return newMatrix;
        }
        
        // public Matrix Dot(Matrix m2) => Dot(this, m2);
        //public static Matrix Dot(Matrix m1, Matrix m2) => m1 * m2.T;
        /// <summary>
        /// Dot product between a matrix and a vector
        /// </summary>
        /// <param name="x">Matrix x</param>
        /// <param name="v">Vector v</param>
        /// <returns>Vector dot product</returns>
        public Vector Dot(Matrix x, Vector v)
        {
            if (v.Length != x.Cols)
                throw new InvalidOperationException("objects are not aligned");

            Vector toReturn = Vector.Zeros(x.Rows);
            for (int i = 0; i < toReturn.Length; i++)
                toReturn[i] = Vector.Dot(x[i, VectorType.Row], v);
            return toReturn;
        }
        public Vector Dot(Vector v, Matrix x)
        {
            if (v.Length != x.Rows)
                throw new InvalidOperationException("objects are not aligned");

            Vector toReturn = Vector.Zeros(x.Cols);
            for (int i = 0; i < toReturn.Length; i++)
                toReturn[i] = Vector.Dot(x[i, VectorType.Column], v);
            return toReturn;
        }
        

        #endregion

        #region Multiply
        /*public static Matrix operator *(Matrix A, Matrix B)
        {
            if (A.columnCount != B.rowCount)
                throw new ArgumentException("Inner matrix dimensions must agree.");

            Matrix C = new Matrix(A.rowCount, B.columnCount);

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= B.columnCount; j++)
                    C[i, j] = Dot(A.Row(i), B.Column(j));

            return C;

        }
        public static Matrix operator *(Matrix A, Complex x)
        {
            Matrix B = new Matrix(A.rowCount, A.columnCount);

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    B[i, j] = A[i, j] * x;

            return B;
        }

        public static Matrix operator *(Complex x, Matrix A)
        {
            Matrix B = new Matrix(A.rowCount, A.columnCount);

            for (int i = 1; i <= A.rowCount; i++)
                for (int j = 1; j <= A.columnCount; j++)
                    B[i, j] = A[i, j] * x;

            return B;
        }
        public static Matrix operator *(Matrix A, double x) => (new Complex(x)) * A;
        public static Matrix operator *(double x, Matrix A) => (new Complex(x)) * A;
        
        public double[][] Multiply(this double[][] A, double[][] B)
        {
            double[][] C = MatrixCreate(A.Length, B[0].Length);

            var source = Enumerable.Range(0, A.Length);
            var pquery = from num in source.AsParallel()
                         select num;
            pquery.ForAll((e) => MultiplyKernel(A, B, C, e));
            return C;
        }
        public double[][] Multiply(this double[][] A, double c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] * c;

            return C;

        }
        public double[][] Multiply(this double c, double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] * c;

            return C;
        }
        public static double[] Multiply(this double c, double[] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] * c;

            return C;
        }
        public static double[] Multiply(this double[] A, double c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] * c;

            return C;
        }
        public static void MultiplyKernel(double[][] A, double[][] B, double[][] C, int i)
        {
            double[] iRowA = A[i];
            double[] iRowC = C[i];

            for (int k = 0; k < A[0].Length; k++)
            {
                double[] kRowB = B[k];
                double ikA = iRowA[k];
                for (int j = 0; j < B[0].Length; j++)
                    iRowC[j] += ikA * kRowB[j];
            }
        }
        public double[][] elementwise_multiplication(Matrix a, Matrix b) => elementwise_multiplication(a.Value, b.Value);
        public double[][] elementwise_multiplication(double[][] a, double[][] b)
        {
            // Hadamard element-wise multiplication
            // assumes a, b have same shape
            int rows = a.Length; int cols = a[0].Length;

            double[][] result = MatrixCreate(rows, cols);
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
        public Matrix MatdoubleMult(Matrix m2, double m1)
        {
            double[][] a = m2.value;
            double[,] b = new double[m2.rowCount, m2.columnCount];

            MatrixLoop((i, j) => {

                b[i, j] = a[i][j] * m1;

            }, b.GetLength(0), b.GetLength(1));

            return new Matrix(b);
        }
        public Matrix MatMult(Matrix m1, Matrix m2)
        {
            if (m1.columnCount != m2.rowCount)
                throw new ArgumentException("Matrix must have compatible dimensions");
            int n = m1.rowCount;
            int m = m1.columnCount;
            int p = m2.columnCount;

            double[][] a = m1.value;
            double[][] b = m2.value;
            double[,] c = new double[n, p];
            MatrixLoop((i, j) => {
                double sum = 0;
                for (int k = 0; k < m; k++)
                {
                    sum += a[i][k] * b[k][j];
                }
                c[i, j] = sum;

            }, n, p);
            return new Matrix(c);
        }
        public Matrix DeltaMult(Matrix m1, Matrix m2)
        {
            if (m1.rowCount != m2.rowCount || m1.columnCount != m2.columnCount)
                throw new ArgumentException("Matrix must have the same dimensions");
            double[,] output = new double[m1.rowCount, m2.columnCount];
            MatrixLoop((i, j) =>
            {
                output[i, j] = m1.value[i][j] * m2.value[i][j];
            }, m1.rowCount, m2.columnCount);
            return new Matrix(output);
        }

        #endregion

        #region Divide
        public static Matrix operator /(Matrix A, Complex x) => (1 / x) * A;
        public static Matrix operator /(Matrix A, double x) => (new Complex(1 / x)) * A;
        public double[][] Divide(double[][] A, double c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] / c;

            return C;
        }
        public static double[] Divide(this double[] A, double c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] / c;

            return C;
        }

        public static double[] ElementwiseDivide(this double[] A, double[] c)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i] / c[i];

            return C;
        }

        public double[][] Divide(double c, double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = c / A[i][j];

            return C;
        }

        public static double[] Divide(double c, double[] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = c / A[i];

            return C;
        }
        public double[][] ElementwiseDivide(double[][] A, double[] b, int dimension = 0, bool inPlace = false)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    if (dimension == 0)
                        C[i][j] = A[i][j] / b[i];
                    else
                        C[i][j] = A[i][j] / b[j];

            return C;
        }
        public double[][] ElementwiseDivide(double[][] A, double[][] c)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = A[i][j] / c[i][j];

            return C;
        }
        #endregion

        #region Pow

        public static Matrix operator ^(Matrix A, int k)
        {
            if (k < 0)
                if (A.IsSquare())
                    return A.InverseLeverrier() ^ (-k);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 0)
                if (A.IsSquare())
                    return Identity(A.rowCount);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 1)
                if (A.IsSquare())
                    return A;
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of one.");
            else
            {
                Matrix M = A;
                for (int i = 1; i < k; i++)
                    M *= A;

                return M;
            }
        }
        public double[][] Pow(this double[][] A, int d)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = Math.Pow(A[i][j], d);

            return C;
        }
        public static double[] Pow(this double[] A, int d)
        {
            double[] C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                C[i] = Math.Pow(A[i], d);

            return C;
        }
        public static double[] ElementwisePower(double[] A, int pow)
        {
            double[] res = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                res[i] = Math.Pow(A[i], pow);

            return res;
        }
        public Matrix Pow(Matrix m2, double m1)
        {
            double[,] output = new double[m2.rowCount, m2.columnCount];
            MatrixLoop((i, j) => {
                output[i, j] = Math.Pow(m2.value[i][j], m1);
            }, m2.rowCount, m2.columnCount);
            return new Matrix(output);
        }
        //public Matrix Pow(double m1) => Pow(this, m1);

        #endregion

        #region Sqrt
        public double[][] Sqrt(double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = Math.Sqrt(A[i][j]);

            return C;
        }

        public static double[] Sqrt(double[] A)
        {
            double[] C = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                C[i] = Math.Sqrt(A[i]);

            return C;
        }

        #endregion

        #region Log

        public double[][] Log(double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = Math.Log(A[i][j]);

            return C;
        }
        #endregion

        #region Exp
        public double[][] Exp(double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = Math.Exp(A[i][j]);

            return C;
        }
        #endregion

        public Matrix Cosine(double[] x, double[] y)
        {
            var dotProduct = DotProduct(x, y);
            var magnitudeOfA = Magnitude(x);
            var magnitudeOfB = Magnitude(y);

            var output = dotProduct / (magnitudeOfA * magnitudeOfB);
            return new Matrix(output);
        }
        #endregion

        #region Operators Implicit

         * 
        internal Vector Backward(Matrix A, Vector b)
        {
            Vector x = Vector.Zeros(b.Length);
            for (int i = b.Length - 1; i > -1; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < b.Length; j++)
                    sum += A[i, j] * x[j];

                x[i] = (b[i] - sum) / A[i, i];
            }

            return x;
        }
        internal Vector Forward(Matrix A, Vector b)
        {
            Vector x = Vector.Zeros(b.Length);
            for (int i = 0; i < b.Length; i++)
            {
                double sum = 0;
                for (int j = 0; j < i; j++)
                    sum += A[i, j] * x[j];

                x[i] = (b[i] - sum) / A[i, i];
            }

            return x;
        }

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
        
        #endregion

        #region Checks        
        
        #endregion

        #endregion

        /*#region Kernel
        
        public Vector PolyKernel(Vector x, double d)
        {
            var K = Vector.Zeros(m.Rows);
            for (int i = 0; i < K.Length; i++)
                K[i] = System.Math.Pow((1 + value[i, VectorType.Row].Dot(x)), d);

            return K;
        }
        public Vector RBFKernel(this Matrix m, Vector x, double sigma)
        {
            var K = Vector.Zeros(m.Rows);
            for (int i = 0; i < K.Length; i++)
            {
                var xy = -1 * (value[i, VectorType.Row] - x).Dot(value[i, VectorType.Row] - x);

                K[i] = System.Math.Exp(xy / (2 * System.Math.Pow(sigma, 2)));
            }
            return K;
        }
        public Matrix PolyKernel(this Matrix m, double d)
        {
            var K = new Matrix(m.Rows, m.Rows);
            for (int i = 0; i < m.Rows; i++)
                for (int j = 0; j < m.Rows; j++)
                    K[i, j] = System.Math.Pow((1 + m[i, VectorType.Row].Dot(m[j, VectorType.Row])), d);

            return K;
        }
        public Matrix RBFKernel(this Matrix m, double sigma)
        {
            var K = new Matrix(m.Rows, m.Rows);
            for (int i = 0; i < m.Rows; i++)
                for (int j = 0; j < m.Rows; j++)
                {
                    var xy = -1 * (m[i, VectorType.Row] - m[j, VectorType.Row])
                                    .Dot(m[i, VectorType.Row] - m[j, VectorType.Row]);

                    K[i, j] = System.Math.Exp(xy / (2 * System.Math.Pow(sigma, 2)));
                }

            return K;
        }
        #endregion

        #region Optimization


        public double Max(double[][] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < A.Length; i++)
                C[i] = A[i].Max();

            return C.Max();
        }

        public double[] Scale(double[] arr, double min, double max)
        {
            double m = (max - min) / (arr.Max() - arr.Min());
            double c = min - arr.Min() * m;
            var newarr = new double[arr.Length];
            for (int i = 0; i < newarr.Length; i++)
                newarr[i] = m * arr[i] + c;
            return newarr;
        }

        public double[][] Korn(double[][] A, double[][] B)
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

        public double[][] Reshape(double[] A, int x, int y)
        {
            double[][] means = MatrixCreate(x, y);

            for (int i = 0; i < x; i++)
                for (int j = 0; j < y; j++)
                    means[i][j] = A[i * x + j];

            return means;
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


        #endregion
    }

        */
    public class Matrix
    {

        /// <summary>
        /// Contains the rows of the matrix as elements, which
        /// are ArrayLists as well.
        /// </summary>
        private ArrayList values;
        public ArrayList Values
        {
            get { return values; }
            set { value = this.values; }
        }
        private double[][] value;
        public double[][] Value
        {
            get { return value; }
            set { value = this.value; }
        }
        /// <summary>
        /// Number of rows of the matrix.
        /// </summary>
        public int Rows
        {
            get { return row; }
        }

        /// <summary>
        /// Number of columns of the matrix.
        /// </summary>
        public int Columns
        {
            get { return column; }
        }

        /// <summary>
        /// Number of rows of the matrix.
        /// </summary>
        private int row;

        /// <summary>
        /// Number of columns of the matrix.
        /// </summary>
        private int column;

        #region Constructors

        /// <summary>
        /// Inits empty matrix 
        /// </summary>
        public Matrix()
        {
            values = new ArrayList();
            row = 0;
            column = 0;
        }

        /// <summary>
        /// Creates m by n matrix filled with zeros; same as Zeros(m, n).
        /// </summary>
        /// <param name="m">Number of rows</param>
        /// <param name="n">Number of columns</param>
        public Matrix(int m, int n)
        {
            row = m;
            column = n;

            values = new ArrayList(m);

            for (int i = 0; i < m; i++)
            {
                values.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)values[i]).Add(Complex.Zero);
                }
            }
        }

        /// <summary>
        /// Inits square matrix
        /// </summary>
        /// <param name="n"></param>
        public Matrix(int n)
        {
            row = n;
            column = n;

            values = new ArrayList(n);

            for (int i = 0; i < n; i++)
            {
                values.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)values[i]).Add(Complex.Zero);
                }
            }
        }

        /// <summary>
        /// Creates one by one matrix containing x
        /// </summary>
        /// <param name="x"></param>
        public Matrix(Complex x)
        {
            row = 1;
            column = 1;

            values = new ArrayList(1);

            values.Add(new ArrayList(1));

            ((ArrayList)values[0]).Add(x);
        }

        /// <summary>
        /// Creates matrix from 2-d Complex array.
        /// </summary>
        /// <param name="values"></param>
        public Matrix(Complex[,] values)
        {
            if (values == null)
            {
                this.values = new ArrayList();
                column = 0;
                row = 0;
            }

            row = (int)values.GetLongLength(0);
            column = (int)values.GetLongLength(1);

            this.values = new ArrayList(row);

            for (int i = 0; i < row; i++)
            {
                this.values.Add(new ArrayList(column));

                for (int j = 0; j < column; j++)
                {
                    ((ArrayList)this.values[i]).Add(values[i, j]);
                }
            }
        }

        /// <summary>
        /// Creates column vector from Complex array.
        /// </summary>
        /// <param name="values"></param>
        public Matrix(Complex[] values)
        {
            if (values == null)
            {
                this.values = new ArrayList();
                column = 0;
                row = 0;
            }

            row = values.Length;
            column = 1;

            this.values = new ArrayList(row);

            for (int i = 0; i < row; i++)
            {
                this.values.Add(new ArrayList(1));

                ((ArrayList)this.values[i]).Add(values[i]);
            }
        }

        /// <summary>
        /// Creates one by one matrix containing x
        /// </summary>
        /// <param name="x"></param>
        public Matrix(double x)
        {
            row = 1;
            column = 1;

            values = new ArrayList(1);

            values.Add(new ArrayList(1));

            ((ArrayList)values[0]).Add(new Complex(x));
        }

        /// <summary>
        /// Creates matrix from 2-d double array.
        /// </summary>
        /// <param name="values"></param>
        public Matrix(double[,] values)
        {
            if (values == null)
            {
                this.values = new ArrayList();
                column = 0;
                row = 0;
            }

            row = (int)values.GetLongLength(0);
            column = (int)values.GetLongLength(1);

            this.values = new ArrayList(row);

            for (int i = 0; i < row; i++)
            {
                this.values.Add(new ArrayList(column));

                for (int j = 0; j < column; j++)
                {
                    ((ArrayList)this.values[i]).Add(new Complex(values[i, j]));
                }
            }
        }
        /// Creates Matrix from 2-d double array.        
        /// <param name="value"></param>
        public Matrix(double[][] value)
        {
            if (value == null)
            {
                this.value = null;
                this.column = 0;
                this.row = 0;
            }

            row = (int)value.GetLongLength(0);
            column = (int)value.GetLongLength(1);

            this.value = new double[row][];

            for (int i = 0; i < row; i++)
            {
                this.value[1] = new double[column];

                for (int j = 0; j < column; j++)
                {
                    this.value[i][j] = value[i][j];
                }
            }
        }

        /// <summary>
        /// Creates column vector from double array.
        /// </summary>
        /// <param name="values"></param>
        public Matrix(double[] values)
        {
            if (values == null)
            {
                this.values = new ArrayList();
                column = 0;
                row = 0;
            }

            row = values.Length;
            column = 1;

            this.values = new ArrayList(row);

            for (int i = 0; i < row; i++)
            {
                this.values.Add(new ArrayList(1));

                ((ArrayList)this.values[i]).Add(new Complex(values[i]));
            }
        }

        /// <summary>
        /// Creates real matrix from string, e.g. "1,0;0,1" gives the 2 by 2 identity matrix.
        /// Not fast, but easy to use, if matrices are to be entered by hand or read from text files.
        /// </summary>
        /// <param name="matrix">Matrix coded as string. Lines are separated by a semicolon, column elements by a comma.</param>
        public Matrix(string matrix_string)
        {
            // remove spaces
            matrix_string = matrix_string.Replace(" ", "");

            // split string into rows, use ';' as separator
            string[] rows = matrix_string.Split(new char[] { ';' });

            // init Values, RowCount, ColumnCount
            row = rows.Length;
            values = new ArrayList(row);
            column = 0;

            for (int i = 0; i < row; i++)
                values.Add(new ArrayList());

            string[] curcol;

            //try
            {
                for (int i = 1; i <= row; i++)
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

        /// <summary>
        /// Retrieves the j-th canoncical basis vector of the IR^n.
        /// </summary>
        /// <param name="n">Dimension of the basis.</param>
        /// <param name="j">Index of canonical basis vector to be retrieved.</param>
        /// <returns></returns>
        public static Matrix E(int n, int j)
        {
            Matrix e = Zeros(n, 1);
            e[j] = Complex.One;

            return e;
        }

        /// <summary>
        /// Returns 1 if i = j, and 0 else.
        /// </summary>
        /// <param name="i"></param>
        /// <param name="j"></param>
        /// <returns></returns>
        public static Complex KroneckerDelta(int i, int j)
        {
            return new Complex(Math.Min(Math.Abs(i - j), 1));
        }

        /// <summary>
        /// Creates m by n chessboard matrix with interchangíng ones and zeros.
        /// 
        /// </summary>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="even">Indicates, if matrix entry (1,1) equals zero.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates m by n chessboard matrix with interchangíng ones and zeros.
        /// 
        /// </summary>        
        /// <param name="n">Number of columns.</param>
        /// <param name="even">Indicates, if matrix entry (1,1) equals zero.</param>
        /// <returns></returns>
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

        #region zeros
        /// <summary>
        /// Creates m by n matrix filled with zeros.
        /// </summary>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <returns>m by n matrix filled with zeros.</returns>
        public static Matrix Zeros(int m, int n)
        {
            return new Matrix(m, n);
        }

        /// <summary>
        /// Creates n by n matrix filled with zeros.
        /// </summary>       
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <returns>n by n matrix filled with zeros.</returns>
        public static Matrix Zeros(int n)
        {
            return new Matrix(n);
        }
        #endregion

        #region ones
        /// <summary>
        /// Creates m by n matrix filled with ones.
        /// </summary>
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
                    ((ArrayList)M.values[i])[j] = Complex.One;
                }
            }

            return M;
        }

        /// <summary>
        /// Creates n by n matrix filled with ones.
        /// </summary>        
        /// <param name="n">Number of columns.</param>
        /// <returns>n by n matrix filled with ones.</returns>        
        public static Matrix Ones(int n)
        {
            Matrix M = new Matrix(n);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)M.values[i])[j] = Complex.One;
                }
            }

            return M;
        }
        public Matrix NegativeOnes(int rows, int cols) => Uniform(rows, cols, -1.0);
        //public Matrix Ones(int rows, int cols) => Uniform(rows, cols, -1.0);

        #endregion

        #region identity
        /// <summary>
        /// Creates n by n identity matrix.
        /// </summary>
        /// <param name="n">Number of rows and columns respectively.</param>
        /// <returns>n by n identity matrix.</returns>
        public static Matrix Identity(int n)
        {
            return Diag(Ones(n, 1));
        }

        /// <summary>
        /// Creates teh n by n identity matrix.
        /// </summary>
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <returns></returns>
        public static Matrix Eye(int n)
        {
            return Identity(n);
        }
        #endregion

        #region concat
        /// <summary>
        /// Vertically concats matrices A and B, which do not have to be of the same height. 
        /// </summary>
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns>Matrix [A|B]</returns>
        public static Matrix VerticalConcat(Matrix A, Matrix B)
        {

            Matrix C = A.Column(1);

            for (int j = 2; j <= A.Columns; j++)
            {
                C.InsertColumn(A.Column(j), j);
            }


            for (int j = 1; j <= B.Columns; j++)
            {
                C.InsertColumn(B.Column(j), C.Columns + 1);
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


            for (int i = 2; i <= A.Rows; i++)
            {
                C.InsertRow(A.Row(i), i);
            }


            for (int i = 1; i <= B.Rows; i++)
            {
                C.InsertRow(B.Row(i), C.Rows + 1);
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
        #endregion

        #region diagonal
        /// Extracts main diagonal vector of the matrix as a column vector.

        /// <summary>
        /// Generates diagonal matrix
        /// </summary>
        /// <param name="diag_vector">column vector containing the diag elements</param>
        /// <returns></returns>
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

        /// <summary>
        /// Generates diagonal matrix
        /// </summary>
        /// <param name="diag_vector">column vector containing the diag elements</param>
        /// <returns></returns>
        public static Matrix Diag(Matrix diag_vector, int offset)
        {
            int dim = diag_vector.VectorLength();


            if (dim == 0)
                throw new ArgumentException("diag_vector must be 1xN or Nx1.");

            //if (Math.Abs(offset) >= dim)
            //    throw new ArgumentException("Absolute value of offset must be less than length of diag_vector.");

            Matrix M = new Matrix(dim + Math.Abs(offset), dim + Math.Abs(offset));
            dim = M.Rows;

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

        /// <summary>
        /// Generates tri-diagonal square matrix with constant values on main
        /// and secondary diagonals.
        /// </summary>
        /// <param name="l">Value of lower secondary diagonal.</param>
        /// <param name="d">Value of main diagonal.</param>
        /// <param name="u">Value of upper secondary diagonal.</param>
        /// <param name="n">Dimension of the output matrix.</param>
        /// <returns>nxn tri-diagonal matrix.</returns>
        public static Matrix TriDiag(Complex l, Complex d, Complex u, int n)
        {
            if (n <= 1)
                throw new ArgumentException("Matrix dimension must greater than one.");

            return Diag(l * Ones(n - 1, 1), -1) + Diag(d * Ones(n, 1)) + Diag(u * Ones(n - 1, 1), 1);
        }

        /// <summary>
        /// Generates tri-diagonal square matrix with overloaded vectors
        /// as main and secondary diagonals. The dimension of the output
        /// matrix is determined by the length of d.
        /// </summary>
        /// <param name="l">Lower secondary diagonal vector.</param>
        /// <param name="d">Main diagonal vector.</param>
        /// <param name="u">Upper secondary diagonal vector.</param>
        /// <returns></returns>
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
        #endregion


        /// <summary>
        /// Implements the dot product of two vectors.
        /// </summary>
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

        /// <summary>
        /// Calcs the n-th Fibonacci-number in O(n)
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public static Complex Fib(int n)
        {
            Matrix M = Ones(2, 2);
            M[2, 2] = Complex.Zero;

            return (M ^ (n - 1))[1, 1];
        }

        #region Random
        /// <summary>
        /// Creates n by n matrix filled with random values in [0,1];
        /// all entries on the main diagonal are zero.
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public static Matrix RandomGraph(int n)
        {
            Matrix buf = Random(n, n);

            buf -= Diag(buf.DiagVector());

            return buf;
        }

        /// <summary>
        /// Creates n by n matrix filled with random values in [0,1];
        /// all entries on the main diagonal are zero.
        /// A specified random percentage of edges has weight positive infinity.
        /// </summary>
        /// <param name="n"></param>
        /// <param name="p">Defines probability for an edge being less than +infty. Should be in [0,1],
        /// p = 1 gives complete directed graph; p = 0 gives no edges.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates m by n matrix filled with random values in [0,1].
        /// </summary>
        /// <param name="m"></param>
        /// <param name="n"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates n by n matrix filled with random values in [0,1].
        /// </summary>
        /// <param name="m"></param>
        /// <param name="n"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates n by n matrix filled with random values in {lo,...,hi-1}.
        /// </summary>
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="n">Number of rows and columns each.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates m by n random zero one matrix with probability p for a one.
        /// </summary>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a value in [0,1].</param>
        /// <returns></returns>
        public static Matrix RandomZeroOne(int m, int n, double p)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }

        /// <summary>
        /// Creates n by n random zero one matrix with probability p for a one.
        /// </summary>        
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a value in [0,1].</param>
        /// <returns></returns>
        public static Matrix RandomZeroOne(int n, double p)
        {
            Matrix M = new Matrix(n, n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }

        /// <summary>
        /// Creates m by n matrix filled with random values in {lo,...,hi-1}.
        /// </summary>
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <returns></returns>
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
        /// <summary>
        /// Creates a random matrix filled with zeros and ones.
        /// </summary>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Creates a random matrix filled with zeros and ones.
        /// </summary>        
        /// <param name="n">Number of rows and columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>
        /// <returns></returns>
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
        #endregion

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

        /// <summary>
        /// Computes all shortest distance between any vertices in a given graph.
        /// </summary>
        /// <param name="adjacence_matrix">Square adjacence matrix. The main diagonal
        /// is expected to consist of zeros, any non-existing edges should be marked
        /// positive infinity.</param>
        /// <returns>Two matrices D and P, where D[u,v] holds the distance of the shortest
        /// path between u and v, and P[u,v] holds the shortcut vertex on the way from
        /// u to v.</returns>
        public static Matrix[] Floyd(Matrix adjacence_matrix)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Expected square matrix.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.Rows;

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

        /// <summary>
        /// Returns the shortest path between two given vertices i and j as
        /// int array.
        /// </summary>
        /// <param name="P">Path matrix as returned from Floyd().</param>
        /// <param name="i">One-based index of start vertex.</param>
        /// <param name="j">One-based index of end vertex.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Performs depth-first search for a graph given by its adjacence matrix.
        /// </summary>
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero value otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrix DFS(Matrix adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");


            int n = adjacence_matrix.Rows;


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

        /// <summary>
        /// Performs broad-first search for a graph given by its adjacence matrix.
        /// </summary>
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero value otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrix BFS(Matrix adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.Rows;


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


        /// <summary>
        /// Computes the Householder vector.
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Constructs block matrix [A, B; C, D].
        /// </summary>
        /// <param name="A">Upper left sub matrix.</param>
        /// <param name="B">Upper right sub matrix.</param>
        /// <param name="C">Lower left sub matrix.</param>
        /// <param name="D">Lower right sub matrix.</param>
        /// <returns></returns>
        public static Matrix BlockMatrix(Matrix A, Matrix B, Matrix C, Matrix D)
        {

            if (A.Rows != B.Rows || C.Rows != D.Rows
                || A.Columns != C.Columns || B.Columns != D.Columns)
                throw new ArgumentException("Matrix dimensions must agree.");

            Matrix R = new Matrix(A.Rows + C.Rows, A.Columns + B.Columns);

            for (int i = 1; i <= R.row; i++)
                for (int j = 1; j <= R.column; j++)
                    if (i <= A.Rows)
                    {
                        if (j <= A.Columns)
                            R[i, j] = A[i, j];
                        else
                            R[i, j] = B[i, j - A.Columns];
                    }
                    else
                    {
                        if (j <= C.Columns)
                            R[i, j] = C[i - A.Rows, j];
                        else
                            R[i, j] = D[i - A.Rows, j - C.Columns];
                    }

            return R;
        }

        /// <summary>
        /// For this matrix A, this method solves Ax = b via LU factorization with
        /// column pivoting.
        /// </summary>
        /// <param name="b">Vector of appropriate length.</param>
        /// <remarks>Approximately n^3/3 + 2n^2 dot operations ~> O(n^3)</remarks>
        public static Matrix Solve(Matrix A, Matrix b)
        {
            Matrix A2 = A.Clone();
            Matrix b2 = b.Clone();


            if (!A2.IsSquare())
                throw new InvalidOperationException("Cannot uniquely solve non-square equation system.");

            int n = A2.Rows;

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

        /// <summary>
        /// Returns the matrix of the real parts of the entries of this matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix Re()
        {
            Matrix M = new Matrix(row, column);

            for (int i = 1; i <= row; i++)
                for (int j = 1; j <= column; j++)
                    M[i, j] = new Complex(this[i, j].Re);

            return M;
        }

        /// <summary>
        /// Returns the matrix of the imaginary parts of the entries of this matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix Im()
        {
            Matrix M = new Matrix(row, column);

            for (int i = 1; i <= row; i++)
                for (int j = 1; j <= column; j++)
                    M[i, j] = new Complex(this[i, j].Im);

            return M;
        }

        /// <summary>
        /// Performs Hessenberg-Householder reduction, where {H, Q}
        /// is returned, with H Hessenbergian, Q orthogonal and H = Q'AQ.
        /// </summary>
        /// <returns></returns>
        public Matrix[] HessenbergHouseholder()
        {
            //throw new NotImplementedException("Still buggy!");

            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform Hessenberg Householder decomposition of non-square matrix.");

            int n = row;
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

        #region Extract
        /// <summary>
        /// Extract sub matrix.
        /// </summary>
        /// <param name="i1">Start row.</param>
        /// <param name="i2">End row.</param>
        /// <param name="j1">Start column.</param>
        /// <param name="j2">End column.</param>
        /// <returns></returns>
        public Matrix Extract(int i1, int i2, int j1, int j2)
        {
            if (i2 < i1 || j2 < j1 || i1 <= 0 || j2 <= 0 || i2 > row || j2 > column)
                throw new ArgumentException("Index exceeds matrix dimension.");

            Matrix B = new Matrix(i2 - i1 + 1, j2 - j1 + 1);

            for (int i = i1; i <= i2; i++)
                for (int j = j1; j <= j2; j++)
                    B[i - i1 + 1, j - j1 + 1] = this[i, j];

            return B;
        }

        /// <summary>
        /// Extracts lower trapeze matrix of this matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix ExtractLowerTrapeze()
        {
            Matrix buf = new Matrix(row, column);

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    buf[i, j] = this[i, j];
                }
            }

            return buf;
        }

        /// <summary>
        /// Extracts upper trapeze matrix of this matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix ExtractUpperTrapeze()
        {
            Matrix buf = new Matrix(row, column);

            for (int i = 1; i <= row; i++)
            {
                for (int j = i; j <= column; j++)
                {
                    buf[i, j] = this[i, j];
                }
            }

            return buf;
        }
        #endregion

        /// <summary>
        /// Splits matrix into its column vectors.
        /// </summary>
        /// <returns>Array of column vectors.</returns>
        public Matrix[] ColumnVectorize()
        {
            Matrix[] buf = new Matrix[column];

            for (int j = 1; j <= buf.Length; j++)
            {
                buf[j] = this.Column(j);
            }

            return buf;
        }

        /// <summary>
        /// Splits matrix into its row vectors.
        /// </summary>
        /// <returns>Array of row vectors.</returns>
        public Matrix[] RowVectorize()
        {
            Matrix[] buf = new Matrix[row];

            for (int i = 1; i <= buf.Length; i++)
            {
                buf[i] = this.Row(i);
            }

            return buf;
        }

        /// <summary>
        /// Flips matrix vertically.
        /// </summary>
        public void VerticalFlip()
        {
            values.Reverse();
        }

        /// <summary>
        /// Flips matrix horizontally.
        /// </summary>
        public void HorizontalFlip()
        {
            for (int i = 0; i < row; i++)
            {
                ((ArrayList)values[i]).Reverse();
            }
        }

        /// <summary>
        /// Swaps columns at specified indices. The latter do not have to be ordered.
        /// When equal, nothing is done.
        /// </summary>
        /// <param name="j1">One-based index of first col.</param>
        /// <param name="j2">One-based index of second col.</param>       
        public void SwapColumns(int j1, int j2)
        {
            if (j1 <= 0 || j1 > column || j2 <= 0 || j2 > column)
                throw new ArgumentException("Indices must be positive and <= number of cols.");

            if (j1 == j2)
                return;

            // ArrayList indices are zero-based
            j1--;
            j2--;
            object buf;

            for (int i = 0; i < row; i++)
            {
                buf = ((ArrayList)values[i])[j1];
                ((ArrayList)values[i])[j1] = ((ArrayList)values[i])[j2];
                ((ArrayList)values[i])[j2] = buf;
            }
        }

        /// <summary>
        /// Swaps rows at specified indices. The latter do not have to be ordered.
        /// When equal, nothing is done.
        /// </summary>
        /// <param name="i1">One-based index of first row.</param>
        /// <param name="i2">One-based index of second row.</param>        
        public void SwapRows(int i1, int i2)
        {
            if (i1 <= 0 || i1 > row || i2 <= 0 || i2 > row)
                throw new ArgumentException("Indices must be positive and <= number of rows.");

            if (i1 == i2)
                return;

            ArrayList buf = (ArrayList)values[--i1];
            values[i1] = values[--i2];
            values[i2] = buf;
        }

        /// <summary>
        /// Deletes row at specifies index.
        /// </summary>
        /// <param name="i">One-based index at which to delete.</param>
        public void DeleteRow(int i)
        {
            if (i <= 0 || i > row)
                throw new ArgumentException("Index must be positive and <= number of rows.");

            values.RemoveAt(i - 1);
            row--;
        }

        /// <summary>
        /// Deletes column at specifies index.
        /// </summary>
        /// <param name="j">One-based index at which to delete.</param>
        public void DeleteColumn(int j)
        {
            if (j <= 0 || j > column)
                throw new ArgumentException("Index must be positive and <= number of cols.");

            for (int i = 0; i < row; i++)
            {
                ((ArrayList)values[i]).RemoveAt(j - 1);
            }

            column--;
        }

        #region extract
        /// <summary>
        /// Retrieves row vector at specfifed index and deletes it from matrix.
        /// </summary>
        /// <param name="i">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrix ExtractRow(int i)
        {
            Matrix buf = this.Row(i);
            this.DeleteRow(i);

            return buf;
        }

        /// <summary>
        /// Retrieves column vector at specfifed index and deletes it from matrix.
        /// </summary>
        /// <param name="j">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrix ExtractColumn(int j)
        {
            if (j <= 0 || j > column)
                throw new ArgumentException("Index must be positive and <= number of cols.");

            Matrix buf = this.Column(j);
            this.DeleteColumn(j);

            return buf;
        }
        #endregion

        /// <summary>
        /// Inserts row at specified index.
        /// </summary>
        /// <param name="row">Vector to insert</param>
        /// <param name="i">One-based index at which to insert</param>
        public void InsertRow(Matrix row, int i)
        {
            int size = row.VectorLength();

            if (size == 0)
                throw new InvalidOperationException("Row must be a vector of length > 0.");

            if (i <= 0)
                throw new ArgumentException("Row index must be positive.");


            if (i > this.row)
                this[i, size] = Complex.Zero;

            else if (size > column)
            {
                this[i, size] = Complex.Zero;
                this.row++;
            }
            else
                this.row++;



            values.Insert(--i, new ArrayList(size));
            //Debug.WriteLine(Values.Count.ToString());

            for (int k = 1; k <= size; k++)
            {
                ((ArrayList)values[i]).Add(row[k]);
            }

            // fill w/ zeros if vector row is too short
            for (int k = size; k < column; k++)
            {
                ((ArrayList)values[i]).Add(Complex.Zero);
            }
        }

        /// <summary>
        /// Inserts a sub matrix M at row i and column j.
        /// </summary>
        /// <param name="i">One-based row number to insert.</param>
        /// <param name="j">One-based column number to insert.</param>
        /// <param name="M">Sub matrix to insert.</param>
        public void Insert(int i, int j, Matrix M)
        {
            for (int m = 1; m <= M.row; m++)
                for (int n = 1; n <= M.column; n++)
                    this[i + m - 1, j + n - 1] = M[m, n];
        }

        /// <summary>
        /// Inserts column at specified index.
        /// </summary>
        /// <param name="col">Vector to insert</param>
        /// <param name="j">One-based index at which to insert</param>
        public void InsertColumn(Matrix col, int j)
        {
            int size = col.VectorLength();

            if (size == 0)
                throw new InvalidOperationException("Row must be a vector of length > 0.");

            if (j <= 0)
                throw new ArgumentException("Row index must be positive.");


            if (j > column)
            {
                this[size, j] = Complex.Zero;
            }
            else
                column++;

            if (size > row)
            {
                this[size, j] = Complex.Zero;
            }

            j--;

            for (int k = 0; k < size; k++)
            {
                ((ArrayList)values[k]).Insert(j, col[k + 1]);
            }

            // fill w/ zeros if vector col too short
            for (int k = size; k < row; k++)
            {
                ((ArrayList)values[k]).Insert(j, 0);
            }

        }

        #region Inverse
        /// <summary>
        /// Inverts square matrix as long as det != 0.
        /// </summary>
        /// <returns>Inverse of matrix.</returns>
        public Matrix Inverse()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");

            Complex det = this.Determinant();

            if (det == Complex.Zero)
                throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.column;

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

        /// <summary>
        /// Alternative matrix inversion using Leverrier's formula
        /// </summary>
        /// <returns>Inverse of matrix.</returns>
        public Matrix InverseLeverrier()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");
            //else if (this.Determinant() == 0)
            //    throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.row;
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
        #endregion

        /// <summary>
        /// Calcs the matrix that results in the clearing of a
        /// specified row and a specified column
        /// </summary>        
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Provides a shallow copy of this matrix in O(m).
        /// </summary>
        /// <returns></returns>
        public Matrix Clone()
        {
            Matrix A = new Matrix();
            A.row = row;
            A.column = column;

            for (int i = 0; i < row; i++)
                A.values.Add(((ArrayList)this.values[i]).Clone());

            return A;
        }

        /// <summary>
        /// Extracts main diagonal vector of the matrix as a column vector.
        /// </summary>
        /// <returns></returns>
        public Matrix DiagVector()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot get diagonal of non-square matrix.");

            Matrix v = new Matrix(this.column, 1);

            for (int i = 1; i <= this.column; i++)
            {
                v[i] = this[i, i];
            }

            return v;
        }

        /// <summary>
        /// Retrieves column with one-based index j.
        /// </summary>
        /// <param name="j"></param>
        /// <returns>j-th column...</returns>
        public Matrix Column(int j)
        {
            Matrix buf = new Matrix(this.row, 1);

            for (int i = 1; i <= this.row; i++)
            {
                buf[i] = this[i, j];
            }

            return buf;
        }

        /// <summary>
        /// Retrieves row with one-based index i.
        /// </summary>
        /// <param name="i"></param>
        /// <returns>i-th row...</returns>
        public Matrix Row(int i)
        {
            if (i <= 0 || i > row)
                throw new ArgumentException("Index exceed matrix dimension.");

            //return (new Matrix((Complex[])((ArrayList)Values[i - 1]).ToArray(typeof(Complex)))).Transpose();

            Matrix buf = new Matrix(column, 1);

            for (int j = 1; j <= this.column; j++)
            {
                buf[j] = this[i, j];
            }

            return buf;
        }

        /// <summary>
        /// Swaps each matrix entry A[i, j] with A[j, i].
        /// </summary>
        /// <returns>A transposed matrix.</returns>
        public Matrix Transpose()
        {
            Matrix M = new Matrix(column, row);

            for (int i = 1; i <= column; i++)
            {
                for (int j = 1; j <= row; j++)
                {
                    M[i, j] = this[j, i];
                }
            }

            return M;
        }

        /// <summary>
        /// Replaces each matrix entry z = x + iy with x - iy.
        /// </summary>
        /// <returns>Conjugated matrix.</returns>
        public Matrix Conjugate()
        {
            Matrix M = new Matrix(row, column);

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= column; j++)
                {
                    M[i, j] = Complex.Conj(this[i, j]);
                }
            }

            return M;
        }

        /// <summary>
        /// Conjuagtes and transposes a matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix ConjTranspose()
        {
            return this.Transpose().Conjugate();
        }

        /// <summary>
        /// Performs LU-decomposition of this instance and saves L and U
        /// within, where the diagonal elements belong to U
        /// (the ones of L are ones...)
        /// </summary>
        public void LU()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");

            int n = this.column;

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

        /// <summary>
        /// Performs safe LU-decomposition of this instance with column pivoting 
        /// and saves L and U
        /// within, where the diagonal elements belong to U
        /// (the ones of L are ones...)
        /// </summary>
        /// <returns>Permutation matrix P with P*this = L*U</returns>
        /// <remarks>This needs additional time O(n^2).</remarks>
        public Matrix LUSafe()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");

            int n = this.column;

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


        /// <summary>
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

            int n = row;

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

        /// <summary>
        /// Since the cholesky decomposition is saved within the symmetric matrix to be
        /// decomposited, it can be undone to restore the initial matrix.
        /// </summary>
        public void CholeskyUndo()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot undo cholesky decomposition on non-square matrix.");

            this[1, 1] = Sqr(this[1, 1]);

            Complex buf;

            for (int i = 2; i <= row; i++)
            {
                buf = Complex.Zero;

                for (int k = 1; k <= i - 1; k++)
                    buf += Sqr(this[i, k]);

                this[i, i] = Sqr(this[i, i]) + buf;
            }

            this.SymmetrizeDown();
        }

        /// <summary>
        /// Performs forward insertion for regular lower triangular matrix
        /// and right side b, such that the solution is saved right within b.
        /// The matrix is not changed.
        /// </summary>
        /// <param name="b">Vector of height n, if matrix is n by n.</param>
        public void ForwardInsertion(Matrix b)
        {
            if (!this.IsLowerTriangular())
                throw new InvalidOperationException("Cannot perform forward insertion for matrix not being lower triangular.");
            //if(this.Determinant()==0)
            if (this.DiagProd() == 0)
                throw new InvalidOperationException("Warning: Matrix is nearly singular.");

            int n = row;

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

        /// <summary>
        /// Performs backward insertion for regular upper triangular matrix
        /// and right side b, such that the solution is saved right within b.
        /// The matrix is not changed.
        /// </summary>
        /// <param name="b">Vector of height n, if matrix is n by n.</param>
        public void BackwardInsertion(Matrix b)
        {
            if (!this.IsUpperTriangular())
                throw new InvalidOperationException("Cannot perform backward insertion for matrix not being upper triangular.");
            //if(this.Determinant()==0)
            if (this.DiagProd() == 0)
                throw new InvalidOperationException("Warning: Matrix is nearly singular.");

            int n = row;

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

        /// <summary>
        /// Makes square matrix symmetric by copying the upper half to the lower half.
        /// </summary>
        public void SymmetrizeDown()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot symmetrize non-square matrix.");

            for (int j = 1; j <= column; j++)
                for (int i = j + 1; i <= column; i++)
                    this[i, j] = this[j, i];
        }

        /// <summary>
        /// Makes square matrix symmetric by copying the lower half to the upper half.
        /// </summary>
        public void SymmetrizeUp()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot symmetrize non-square matrix.");

            for (int i = 1; i <= row; i++)
                for (int j = i + 1; j <= column; j++)
                    this[i, j] = this[j, i];
        }

        /// <summary>
        /// Gram-Schmidtian orthogonalization of an m by n matrix A, such that
        /// {Q, R} is returned, where A = QR, Q is m by n and orthogonal, R is
        /// n by n and upper triangular matrix.
        /// </summary>
        /// <returns></returns>
        public Matrix[] QRGramSchmidt()
        {
            int m = row;
            int n = column;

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

        /// <summary>
        /// Computes approximates of the eigenvalues of this matrix. WARNING: Computation
        /// uses basic QR iteration with Gram-Schmidtian orthogonalization. This implies that
        /// (1) only real matrices can be examined; (2) if the matrix has a multiple eigenvalue
        /// or complex eigenvalues, partial junk is returned. This is due to the eigenvalues having
        /// to be like |L1| > |L2| > ... > |Ln| for QR iteration to work properly.
        /// </summary>
        /// <returns></returns>
        public Matrix Eigenvalues()
        {
            return this.QRIterationBasic(40).DiagVector();

        }

        /// <summary>
        /// Computes eigenvector from eigenvalue.
        /// </summary>
        /// <param name="eigenvalue"></param>
        /// <returns></returns>
        public Matrix Eigenvector(Complex eigenvalue)
        {

            throw new NotImplementedException();

        }

        /// <summary>
        /// Solves equation this*x = b via conjugate gradient method.
        /// </summary>
        /// <param name="b"></param>
        /// <returns></returns>
        public Matrix SolveCG(Matrix b)
        {
            throw new NotImplementedException("Still buggy!");

            if (!this.IsSPD())
                throw new InvalidOperationException("CG method only works for spd matrices.");
            else if (!this.IsReal())
                throw new InvalidOperationException("CG method only works for real matrices.");

            int n = row;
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

        /// <summary>
        /// Executes the QR iteration.
        /// </summary>
        /// <param name="max_iterations"></param>
        /// <returns></returns>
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

        /// <summary>
        /// QR iteration using Hessenberg-Householder reduction.
        /// </summary>
        /// <param name="max_iterations"></param>
        /// <returns></returns>
        public Matrix QRIterationHessenberg(int max_iterations)
        {

            throw new NotImplementedException("Still buggy!");

            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform QR iteration of non-square matrix.");

            int n = this.Rows;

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

        /// <summary>
        /// QR factorization avec Givens rotations.
        /// </summary>
        /// <param name="H"></param>
        /// <returns></returns>
        public Matrix[] QRGivens()
        {

            throw new NotImplementedException("Still buggy!");

            Matrix H = this.Clone();
            int m = H.Rows;
            int n = H.Columns;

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

        /// <summary>
        /// Givens product. Internal use for QRGivens.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="s"></param>
        /// <param name="n"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Product G(i,k,theta)'*this. Internal use for QRGivens.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="s"></param>
        /// <param name="i"></param>
        /// <param name="k"></param>
        /// <param name="j1"></param>
        /// <param name="j2"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Product M*G(i,k,theta). Internal use for QRGivens.
        /// </summary>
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

        /// <summary>
        /// Computes Givesn sine and cosine.
        /// </summary>
        /// <param name="xi"></param>
        /// <param name="xk"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Calcs determinant of square matrix
        /// </summary>
        /// <returns></returns>
        public Complex Determinant()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot calc determinant of non-square matrix.");
            else if (this.column == 1)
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

        public double ColumnSumNorm()
        {
            return this.TaxiNorm();
        }

        public double RowSumNorm()
        {
            return this.MaxNorm();
        }

        /// <summary>
        /// Computes the permanent of the current instance. WARNING: This algorithm has exponential runtime.
        /// Don't use for any but very small instances.
        /// </summary>
        /// <returns></returns>
        public Complex Permanent()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot compute permanent of non-square matrix.");

            if (this.HasZeroRowOrColumn())
                return Complex.Zero;

            if (this == Ones(row))
                return new Complex(Factorial(row));

            if (this.IsPermutation())
                return Complex.One;

            Complex buf = Complex.Zero;

            int minRow = this.GetMinRow();
            int minColumn = this.GetMinColumn();

            if (this.AbsRowSum(minRow) < this.AbsColumnSum(minColumn))
            {
                for (int j = 1; j <= column; j++)
                    if (this[minRow, j] != 0)
                        buf += this[minRow, j] * this.Minor(minRow, j).Permanent();
            }
            else
            {
                for (int i = 1; i <= row; i++)
                    if (this[i, minColumn] != 0)
                        buf += this[i, minColumn] * this.Minor(i, minColumn).Permanent();
            }

            return buf;
        }

        /// <summary>
        /// Finds index of row with minimal AbsRowSum.
        /// </summary>
        /// <returns></returns>
        public int GetMinRow()
        {
            double buf = this.AbsRowSum(1);
            int index = 1;

            double buf2;

            for (int i = 2; i <= row; i++)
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

        /// <summary>
        /// Finds index of column with minimal AbsColumnSum.
        /// </summary>
        /// <returns></returns>
        public int GetMinColumn()
        {
            double buf = this.AbsColumnSum(1);
            int index = 1;

            double buf2;

            for (int j = 2; j <= column; j++)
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

        /// <summary>
        /// Computes signum of a permutation matrix, which is 1 for an even
        /// number of swaps and -1 for an odd number of swaps. WARNING: 
        /// if *this is not a permutation matrix (e.i. a permutation of Id),
        /// garbage is returned.
        /// </summary>
        /// <returns></returns>
        public double Signum()
        {
            double buf = 1;

            int n = row;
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

        /// <summary>
        ///  Calcs condition number with respect to inversion
        /// by using |A|*|inv(A)| and 1-Norm.
        /// </summary>
        /// <returns></returns>
        public double Condition()
        {
            return this.TaxiNorm() * this.Inverse().TaxiNorm();
        }

        /// <summary>
        ///  Calcs condition number with respect to inversion
        /// by using |A|*|inv(A)| and p norm.
        /// </summary>
        /// <param name="p">Specifies the norm to be used. Can be one or positive infinity.</param>
        /// <returns></returns>
        public double Condition(int p)
        {
            return this.PNorm(p) * this.Inverse().PNorm(p);
        }

        /// <summary>
        ///  Calcs condition number with respect to inversion
        /// by using |A|*|inv(A)| and frobenius norm.
        /// </summary>
        /// <returns></returns>
        public double ConditionFro()
        {
            return this.FrobeniusNorm() * this.Inverse().FrobeniusNorm();
        }

        /// <summary>
        /// Calcs p-norm of given matrix: p-th root of the sum
        /// of the p-th powers of the absolute values of all matrix entries.
        /// </summary>
        /// <param name="p">Which norm to compute; can be positive infinity.</param>
        /// <returns></returns>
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

        /// <summary>
        /// 2-Norm for vectors. If *this is a matrix, you might want to choose
        /// FrobeniusNorm().
        /// </summary>
        /// <returns></returns>
        public double Norm()
        {
            return PNorm(2);
        }

        /// <summary>
        /// Frobenius norm of a square matrix. If *this is a vector, this method
        /// is equivalent to Norm() and PNorm(2).
        /// </summary>
        /// <returns></returns>
        public double FrobeniusNorm()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot compute frobenius norm of non-square matrix.");

            int n = this.column;
            double buf = 0;

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    buf += (this[i, j] * Complex.Conj(this[i, j])).Re;

            return Math.Sqrt(buf);
        }

        /// <summary>
        /// Also known as column-sum norm.
        /// </summary>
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

                for (int j = 1; j <= column; j++)
                {
                    buf2 = AbsColumnSum(j);
                    if (buf2 > buf)
                        buf = buf2;
                }
            }

            return buf;
        }

        /// <summary>
        /// Also known as row-sum norm.
        /// </summary>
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
                for (int i = 1; i <= row; i++)
                {
                    buf2 = AbsRowSum(i);
                    if (buf2 > buf)
                        buf = buf2;
                }
            }

            return buf;
        }

        /// <summary>
        /// Calcs sum of the elements of a certain col.
        /// </summary>
        /// <param name="i">One-based index of the col to consider.</param>
        /// <returns></returns>
        public Complex ColumnSum(int j)
        {
            if (j <= 0 || j > column)
                throw new ArgumentException("Index out of range.");

            Complex buf = Complex.Zero;

            j--;

            for (int i = 0; i < row; i++)
            {
                buf += (Complex)(((ArrayList)values[i])[j]);
            }

            return buf;
        }

        /// <summary>
        /// Calcs sum of the absolute values of the elements of a certain col.
        /// </summary>
        /// <param name="i">One-based index of the col to consider.</param>
        /// <returns></returns>
        public double AbsColumnSum(int j)
        {
            if (j <= 0 || j > column)
                throw new ArgumentException("Index out of range.");

            double buf = 0;

            for (int i = 1; i <= row; i++)
            {
                buf += Complex.Abs(this[i, j]);
            }

            return buf;
        }

        /// <summary>
        /// Calcs sum of the elements of a certain row.
        /// </summary>
        /// <param name="i">One-based index of the row to consider.</param>
        /// <returns></returns>
        public Complex RowSum(int i)
        {
            if (i <= 0 || i > this.row)
                throw new ArgumentException("Index out of range.");

            Complex buf = Complex.Zero;

            ArrayList row = (ArrayList)values[i - 1];

            for (int j = 0; j < column; j++)
            {
                buf += (Complex)(row[j]);
            }

            return buf;
        }

        /// <summary>
        /// Calcs sum of the absolute values of the elements of a certain row.
        /// </summary>
        /// <param name="i">One-based index of the row to consider.</param>
        /// <returns></returns>
        public double AbsRowSum(int i)
        {
            if (i <= 0 || i > row)
                throw new ArgumentException("Index out of range.");

            double buf = 0;

            for (int j = 1; j <= column; j++)
            {
                buf += Complex.Abs(this[i, j]);
            }

            return buf;
        }

        /// <summary>
        /// Computes product of main diagonal entries.
        /// </summary>
        /// <returns>Product of diagonal elements</returns>
        public Complex DiagProd()
        {
            Complex buf = Complex.One;
            int dim = Math.Min(this.row, this.column);

            for (int i = 1; i <= dim; i++)
            {
                buf *= this[i, i];
            }

            return buf;
        }

        /// <summary>
        /// Calcs trace of the matrix.
        /// </summary>
        /// <returns>Sum of diagonal elements.</returns>
        public Complex Trace()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot calc trace of non-square matrix.");

            Complex buf = Complex.Zero;

            for (int i = 1; i <= this.row; i++)
            {
                buf += this[i, i];
            }

            return buf;
        }

        Complex Sqr(Complex x)
        {
            return x * x;
        }

        #endregion

        #region Checks

        /// <summary>
        /// Matrix is normal, iff A*A^H = A^H*A, where A is the conjugated transposed of A.
        /// </summary>
        /// <returns></returns>
        public bool IsNormal()
        {
            return (this * this.ConjTranspose() == this.ConjTranspose() * this);
        }

        /// <summary>
        /// Matrix is unitary, iff A^H*A = id, where A^H is the conjugated transpose of A.
        /// </summary>
        /// <returns>True iff matrix is unitary.</returns>
        public bool IsUnitary()
        {
            if (!this.IsSquare())
                return false;

            return (this.ConjTranspose() * this == Identity(row));
        }

        /// <summary>
        /// Matrix A is Hermitian iff A^H = A, where A^H is the conjugated transposed of A.
        /// </summary>
        /// <returns>True iff matrix is Hermitian.</returns>
        public bool IsHermitian()
        {
            if (!this.IsSquare())
                return false;

            return this.ConjTranspose() == this;
        }

        /// <summary>
        /// Checks if matrix consists only of real entries.
        /// </summary>
        /// <returns>True iff all entries are real.</returns>
        public bool IsReal()
        {
            for (int i = 1; i <= row; i++)
                for (int j = 1; j <= column; j++)
                    if (!this[i, j].IsReal()) return false;

            return true;
        }

        /// <summary>
        /// Checks for symmetric positive definiteness.
        /// </summary>
        /// <returns>True iff matrix is symmetrix positive definite.</returns>
        public bool IsSymmetricPositiveDefinite()
        {
            return (this.IsSymmetric() && this.Definiteness() == DefinitenessType.PositiveDefinite);
        }

        /// <summary>
        /// Checks for symmetric positive definiteness.
        /// </summary>
        /// <returns>True iff matrix is symmetrix positive definite.</returns>
        public bool IsSPD()
        {
            return this.IsSymmetricPositiveDefinite();
        }

        /// <summary>
        /// Finds out the type of definiteness of a symmetric square matrix.
        /// </summary>
        /// <returns></returns>
        public DefinitenessType Definiteness()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Definiteness undefined for non-square matrices.");
            else if (this == Zeros(this.row, this.column))
                return DefinitenessType.Indefinite;
            else if (!this.IsSymmetric())
                throw new InvalidOperationException("This test works only for symmetric matrices.");
            else if (!this.IsReal())
                throw new InvalidOperationException("This test only works for real matrices.");

            // step 1: construct orthogonal basis for A
            // using Gram-Schmidt orthogonalization
            int n = this.row;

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

        /// <summary>
        /// Checks if matrix has a row or column consisting of zeros.
        /// </summary>
        /// <returns>True iff so.</returns>
        public bool HasZeroRowOrColumn()
        {
            for (int i = 1; i <= row; i++)
                if (this.AbsRowSum(i) == 0) return true;

            for (int i = 1; i <= column; i++)
                if (this.AbsColumnSum(i) == 0) return true;

            return false;
        }

        /// <summary>
        /// Checks if matrix consists only of zeros and ones.
        /// </summary>
        /// <returns></returns>
        public bool IsZeroOneMatrix()
        {
            for (int i = 1; i <= row; i++)
                for (int j = 1; j <= column; j++)
                    if (this[i, j] != Complex.Zero && this[i, j] != Complex.One)
                        return false;

            return true;
        }

        /// <summary>
        /// Checks if matrix is permutation of the identity matrix.
        /// </summary>
        /// <returns>True iff matrix is permutation matrix.</returns>
        public bool IsPermutation()
        {
            return (!this.IsSquare() && this.IsZeroOneMatrix() && this.IsInvolutary());

        }

        /// <summary>
        /// Checks if matrix is diagonal matrix.
        /// </summary>
        /// <returns>True iff matrix is diagonal.</returns>
        public bool IsDiagonal()
        {
            return (this.Clone() - Diag(this.DiagVector()) == Zeros(row, column));
        }

        /// <summary>
        /// Checks if matrix is n by one or one by n.
        /// </summary>
        /// <returns>Length, if vector; zero else.</returns>
        public int VectorLength()
        {
            if (column > 1 && row > 1)
                return 0;
            else return Math.Max(column, row);
        }

        /// <summary>
        /// Checks if number of rows equals number of columns.
        /// </summary>
        /// <returns>True iff matrix is n by n.</returns>
        public bool IsSquare()
        {
            return (this.column == this.row);
        }

        /// <summary>
        /// Checks if matrix is involutary, e.i. if A*A = id.
        /// </summary>
        /// <returns>True iff matrix is involutary.</returns>
        public bool IsInvolutary()
        {
            return (this * this == Identity(row));
        }

        /// <summary>
        /// Checks if A[i, j] == A[j, i].
        /// </summary>
        /// <returns>True iff matrix is symmetric.</returns>
        public bool IsSymmetric()
        {
            for (int i = 1; i <= this.row; i++)
            {
                for (int j = 1; j <= this.column; j++)
                {
                    if (this[i, j] != this[j, i])
                        return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Checks for orthogonality by testing if A*A' == id.
        /// </summary>
        /// <returns>True iff matrix is orthogonal.</returns>
        public bool IsOrthogonal()
        {
            return (this.IsSquare() && this * this.Transpose() == Identity(this.row));
        }

        /// <summary>
        /// Checks if matrix is lower or upper trapeze.
        /// </summary>
        /// <returns>True iff matrix is trapeze.</returns>
        public bool IsTrapeze()
        {
            return (this.IsUpperTrapeze() || this.IsLowerTrapeze());
        }

        /// <summary>
        /// Checks if matrix is trapeze and square.
        /// </summary>
        /// <returns>True iff matrix is triangular.</returns>
        public bool IsTriangular()
        {
            return (this.IsLowerTriangular() || this.IsUpperTriangular());
        }

        /// <summary>
        /// Checks if matrix is square and upper trapeze.
        /// </summary>
        /// <returns>True iff matrix is upper triangular.</returns>
        public bool IsUpperTriangular()
        {
            return (this.IsSquare() && this.IsUpperTrapeze());
        }

        /// <summary>
        /// Checks if matrix is square and lower trapeze.
        /// </summary>
        /// <returns>True iff matrix is lower triangular.</returns>
        public bool IsLowerTriangular()
        {
            return (this.IsSquare() && this.IsLowerTrapeze());
        }

        /// <summary>
        /// Checks if A[i, j] == 0 for i < j.
        /// </summary>
        /// <returns>True iff matrix is upper trapeze.</returns>
        public bool IsUpperTrapeze()
        {
            for (int j = 1; j <= column; j++)
                for (int i = j + 1; i <= row; i++)
                    if (this[i, j] != 0) return false;

            return true;
        }

        /// <summary>
        /// Checks if A[i, j] == 0 for i > j.
        /// </summary>
        /// <returns>True iff matrix is lower trapeze.</returns>
        public bool IsLowerTrapeze()
        {
            for (int i = 1; i <= row; i++)
                for (int j = i + 1; j <= column; j++)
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

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= column; j++)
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

                s += "\\" + Environment.NewLine;
            }

            return s;
        }

        public string ToString(string format)
        {
            string s = "";
            Complex buf;

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= column; j++)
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

                s += "\\" + Environment.NewLine;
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

            if (A.Rows != B.Rows || A.Columns != B.Columns)
                return false;

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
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

            if (A.Rows != B.Rows || A.Columns != B.Columns)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
                {
                    A[i, j] += B[i, j];
                }
            }

            return A;
        }

        public static Matrix operator -(Matrix A, Matrix B)
        {

            if (A.Rows != B.Rows || A.Columns != B.Columns)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
                {
                    A[i, j] -= B[i, j];
                }
            }

            return A;
        }

        public static Matrix operator -(Matrix A)
        {

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
                {
                    A[i, j] = -A[i, j];
                }
            }

            return A;
        }

        public static Matrix operator *(Matrix A, Matrix B)
        {

            if (A.Columns != B.Rows)
                throw new ArgumentException("Inner matrix dimensions must agree.");

            Matrix C = new Matrix(A.Rows, B.Columns);

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= B.Columns; j++)
                {
                    C[i, j] = Dot(A.Row(i), B.Column(j));
                }
            }

            return C;

        }

        public static Matrix operator *(Matrix A, Complex x)
        {

            Matrix B = new Matrix(A.row, A.column);

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
                {
                    B[i, j] = A[i, j] * x;
                }
            }

            return B;
        }

        public static Matrix operator *(Complex x, Matrix A)
        {

            Matrix B = new Matrix(A.Rows, A.Columns);

            for (int i = 1; i <= A.Rows; i++)
            {
                for (int j = 1; j <= A.Columns; j++)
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
                    return Matrix.Identity(A.Rows);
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

        /// <summary>
        /// Access the component in row i, column j of a non-empty matrix.
        /// </summary>
        /// <param name="i">One-based row index.</param>
        /// <param name="j">One-based column index.</param>
        /// <returns></returns>
        public virtual Complex this[int i, int j]
        {
            set
            {
                if (i <= 0 || j <= 0)
                    throw new ArgumentOutOfRangeException("Indices must be real positive.");

                if (i > row)
                {
                    // dynamically add i-Rows new rows...
                    for (int k = 0; k < i - row; k++)
                    {
                        this.values.Add(new ArrayList(column));

                        // ...with Cols columns
                        for (int t = 0; t < column; t++)
                        {
                            ((ArrayList)values[row + k]).Add(Complex.Zero);
                        }
                    }

                    row = i; // ha!
                }


                if (j > column)
                {
                    // dynamically add j-Cols columns to each row
                    for (int k = 0; k < row; k++)
                    {
                        for (int t = 0; t < j - column; t++)
                        {
                            ((ArrayList)values[k]).Add(Complex.Zero);
                        }
                    }

                    column = j;
                }

                ((ArrayList)values[i - 1])[j - 1] = value;
                //this.Values[i - 1, j - 1] = value; 
            }
            get
            {
                if (i > 0 && i <= row && j > 0 && j <= column)
                {
                    //Complex buf;
                    //
                    //try
                    //{
                    //    buf = (Complex)(((ArrayList)Values[i - 1])[j - 1]);
                    //}
                    //catch
                    //{
                    //    buf = new Complex((double)((int)(((ArrayList)Values[i - 1])[j - 1])));
                    //}
                    //
                    // return buf;                    

                    return (Complex)(((ArrayList)values[i - 1])[j - 1]);
                }
                else
                    throw new ArgumentOutOfRangeException("Indices must not exceed size of matrix.");
            }
        }

        /// <summary>
        /// Access to the i-th component of an n by one matrix (column vector)
        /// or one by n matrix (row vector).
        /// </summary>
        /// <param name="i">One-based index.</param>
        /// <returns></returns>
        public virtual Complex this[int i]
        {
            set
            {
                if (row == 1)
                {
                    // row vector

                    // dynamically extend vector if necessary
                    if (i > column)
                    {
                        // dynamically add j-Cols columns to each row
                        for (int t = 0; t < i - column; t++)
                            ((ArrayList)values[0]).Add(Complex.Zero);

                        column = i;
                    }

                    ((ArrayList)values[0])[i - 1] = value;
                }
                else if (column == 1)
                {
                    // column vector

                    if (i > row)
                    {
                        // dynamically add i-Rows new rows...
                        for (int k = 0; k < i - row; k++)
                        {
                            this.values.Add(new ArrayList(column));

                            // ...with one column each
                            ((ArrayList)values[row + k]).Add(Complex.Zero);
                        }

                        row = i; // ha!
                    }

                    ((ArrayList)values[i - 1])[0] = value;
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
                //        buf = (Complex)(((ArrayList)Values[0])[i - 1]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((ArrayList)Values[0])[i - 1])));
                //    }
                //else
                //    try
                //    {
                //        buf = (Complex)(((ArrayList)Values[i - 1])[0]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((ArrayList)Values[i - 1])[0])));
                //    }

                //return buf;


                if (this.Rows == 1) // row vector
                    return (Complex)(((ArrayList)values[0])[i - 1]);
                else if (this.Columns == 1) // coumn vector
                    return (Complex)(((ArrayList)values[i - 1])[0]);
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

        //.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.

        #region XML
        private bool _asTransposeRef;


        /*
#region Constructor
/// <summary>
/// Create matrix n x n matrix
/// </summary>
/// <param name="n">size</param>
public Matrix(int n) : this(n, n)
{

}

/// <summary>
/// Create new n x d matrix
/// </summary>
/// <param name="n">rows</param>
/// <param name="d">cols</param>
public Matrix(int n, int d)
{
   _asTransposeRef = false;
   Rows = n;
   Cols = d;
   value = new double[n][];
   for (int i = 0; i < n; i++)
   {
       value[i] = new double[d];
       for (int j = 0; j < d; j++)
           value[i][j] = 0;
   }

}

/// <summary>
/// Create new matrix with prepopulated
/// vals
/// </summary>
/// <param name="m">initial matrix</param>
public Matrix(double[,] m)
{
   _asTransposeRef = false;
   Rows = m.GetLength(0);
   Cols = m.GetLength(1);
   value = new double[Rows][];
   for (int i = 0; i < Rows; i++)
   {
       value[i] = new double[Cols];
       for (int j = 0; j < Cols; j++)
           value[i][j] = m[i, j];
   }
}

public Matrix(double[][] m)
{
   _asTransposeRef = false;
   Rows = m.GetLength(0);
   if (Rows > 0)
       Cols = m[0].Length;
   else
       throw new InvalidOperationException("Insufficient information to construct Matrix");

   value = m;
}


/// <summary>
/// Accessor
/// </summary>
/// <param name="i">Row</param>
/// <param name="j">Column</param>
/// <returns></returns>
public double this[int i, int j]
{
   get
   {
       if (!_asTransposeRef)
           return value[i][j];
       else
           return value[j][i];
   }
   set
   {
       if (_asTransposeRef)
           throw new InvalidOperationException("Cannot modify matrix in read-only transpose mode!");

       value[i][j] = value;
   }
}
#endregion
public Vector GetVector(int index, int from, int to, VectorType type)
{
   double[] v = (double[])Array.CreateInstance(typeof(double), to - from + 1);
   for (int i = from, j = 0; i < to + 1; i++, j++)
       v[j] = this[index, type][i];
   return new Vector(v);
}


public IEnumerable<Vector> GetRows()
{
   for (int i = 0; i < Rows; i++)
       yield return this[i, VectorType.Row];
}
public IEnumerable<Vector> GetCols()
{
   for (int i = 0; i < Cols; i++)
       yield return this[i, VectorType.Column];
}


/// <summary>
/// Returns row vector specified at index i
/// </summary>
/// <param name="i">row index</param>
/// <returns></returns>
public Vector this[int i]
{
   get
   {
       return this[i, VectorType.Row];
   }
   set
   {
       this[i, VectorType.Row] = value;
   }
}

/// <summary>
/// returns col/row vector at index j
/// </summary>
/// <param name="j">Col/Row</param>
/// <param name="t">Row or Column</param>
/// <returns>Vector</returns>
public Vector this[int i, VectorType t]
{
   get
   {
       // switch it up if using a transposed version
       if (_asTransposeRef)
           t = t == VectorType.Row ? VectorType.Column : VectorType.Row;


       if (t == VectorType.Row)
       {
           if (i >= Rows)
               throw new IndexOutOfRangeException();

           return new Vector(value[i]);
       }
       else
       {
           if (i >= Cols)
               throw new IndexOutOfRangeException();

           return new Vector(value, i);
       }
   }
   set
   {
       if (_asTransposeRef)
           throw new InvalidOperationException("Cannot modify matrix in read-only transpose mode!");

       if (t == VectorType.Row)
       {
           if (i >= Rows)
               throw new IndexOutOfRangeException();

           if (value.Length > Cols)
               throw new InvalidOperationException(string.Format("Vector has lenght larger then {0}", Cols));

           for (int k = 0; k < Cols; k++)
               value[i][k] = value[k];
       }
       else
       {
           if (i >= Cols)
               throw new IndexOutOfRangeException();

           if (value.Length > Rows)
               throw new InvalidOperationException(string.Format("Vector has lenght larger then {0}", Cols));


           for (int k = 0; k < Rows; k++)
               value[k][i] = value[k];
       }
   }
}
public double this[Func<double, bool> f]
{
   set
   {
       for (int i = 0; i < Rows; i++)
           for (int j = 0; j < Cols; j++)
               if (f(this.value[i][j]))
                   this[i, j] =  value ;
   }
}
public Matrix this[Func<Vector, bool> f, VectorType t]
{
   get
   {
       int count = 0;
       if (t == VectorType.Row)
       {
           for (int i = 0; i < Rows; i++)
               if (f(this[i, t]))
                   count++;

           Matrix m = new Matrix(count, Cols);
           int j = -1;
           for (int i = 0; i < Rows; i++)
               if (f(this[i, t]))
                   m[++j, t] = this[i, t];

           return m;
       }
       else
       {
           for (int i = 0; i < Cols; i++)
               if (f(this[i, t]))
                   count++;

           Matrix m = new Matrix(Rows, count);
           int j = -1;
           for (int i = 0; i < Cols; i++)
               if (f(this[i, t]))
                   m[++j, t] = this[i, t];

           return m;
       }

   }
}
*/
        /*
        /// <summary>
        /// Returns read-only transpose (uses matrix reference
        /// to save space)
        /// It will throw an exception if there is an attempt
        /// to write to the matrix
        /// </summary>
        public Matrix T
        {
            get
            {
                return new Matrix
                {
                    _asTransposeRef = true,
                    value = value,
                    Cols = Rows,
                    Rows = Cols
                };
            }
        }

        /// <summary>
        /// Computes the sum of every element of the matrix
        /// </summary>
        /// <returns>sum</returns>
        public double Sum()
        {
            double sum = 0;
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    sum += this[i, j];
            return sum;
        }

        public double Sum(Func<double, bool> sumIf)
        {
            double sum = 0;
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (sumIf(this[i, j]))
                        sum += this[i, j];
            return sum;
        }

        public double Sum(Func<double, bool> sumIf, double val)
        {
            double sum = 0;
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (sumIf(this[i, j]))
                        sum += val;
            return sum;
        }

        /// <summary>
        /// Computes the sum of either the rows 
        /// or columns of a matrix and returns
        /// a vector
        /// </summary>
        /// <param name="t">Row or Column sum</param>
        /// <returns>Vector Sum</returns>
        public Vector Sum(VectorType t)
        {
            if (t == VectorType.Row)
            {
                Vector result = new Vector(Cols);
                for (int i = 0; i < Cols; i++)
                    for (int j = 0; j < Rows; j++)
                        result[i] += this[j, i];
                return result;
            }
            else
            {
                Vector result = new Vector(Rows);
                for (int i = 0; i < Rows; i++)
                    for (int j = 0; j < Cols; j++)
                        result[i] += this[i, j];
                return result;
            }
        }

        public double Sum(int i, VectorType t)
        {
            return this[i, t].Sum();
        }

        public Vector ToVector()
        {
            if (Rows == 1)
            {
                return this[0, VectorType.Row].Copy();
            }

            if (Cols == 1)
            {
                return this[0, VectorType.Column];//.Copy();
            }

            throw new InvalidOperationException("Matrix conversion failed: More then one row or one column!");
        }
        */

        /*
        //--------------------------- Static
        public static double Sum(Matrix m) => m.Sum();
        public static Vector Sum(Matrix m, VectorType t) => m.Sum(t);
            */
        /*
        /// <summary>
        /// Initial Zero Matrix (n by n)
        /// </summary>
        /// <param name="n">Size</param>
        /// <returns>Matrix</returns>
        public static Matrix Zeros(int n) => new Matrix(n, n);


        /// <summary>
        /// Initial zero matrix
        /// </summary>
        /// <param name="n"></param>
        /// <param name="d"></param>
        /// <returns></returns>
        public static Matrix Zeros(int n, int d) => new Matrix(n, d);

        /// <summary>
        /// Initial ones matrix (n by n)
        /// </summary>
        /// <param name="n">size</param>
        /// <returns>Matrix</returns>
        public static Matrix Ones(int n) => Ones(n, n);

        /// <summary>
        /// Initial ones matrix
        /// </summary>
        /// <param name="n"></param>
        /// <param name="d"></param>
        /// <returns></returns>
        public static Matrix Ones(int n, int d)
        {
            var m = new double[n][];
            for (int i = 0; i < n; i++)
            {
                m[i] = new double[d];
                for (int j = 0; j < d; j++)
                    m[i][j] = 1;

            }

            return new Matrix
            {
                value = m,
                Rows = n,
                Cols = d,
                _asTransposeRef = false
            };
        }

        /// <summary>
        /// n x n identity matrix
        /// </summary>
        /// <param name="n">Size</param>
        /// <returns>Matrix</returns>
        public Matrix Identity(int n)
        {
            return Identity(n, n);
        }

        /// <summary>
        /// Stack a set of vectors into a matrix
        /// </summary>
        /// <param name="type"></param>
        /// <param name="vectors"></param>
        /// <returns></returns>
        internal Matrix Stack(VectorType type, params Vector[] vectors)
        {
            if (vectors.Length == 0)
                throw new InvalidOperationException("Cannot construct Matrix from empty vector set!");

            if (!vectors.All(v => v.Length == vectors[0].Length))
                throw new InvalidOperationException("Vectors must all be of the same length!");

            int n = type == VectorType.Row ? vectors.Length : vectors[0].Length;
            int d = type == VectorType.Row ? vectors[0].Length : vectors.Length;

            Matrix m = Zeros(n, d);
            for (int i = 0; i < vectors.Length; i++)
                m[i, type] = vectors[i];

            return m;
        }

        public Matrix Stack(params Vector[] vectors)
        {
            return Stack(VectorType.Row, vectors);
        }

        public Matrix VStack(params Vector[] vectors)
        {
            return Stack(VectorType.Column, vectors);
        }


        /// <summary>
        /// n x d identity matrix
        /// </summary>
        /// <param name="n">rows</param>
        /// <param name="d">cols</param>
        /// <returns>Matrix</returns>
        public Matrix Identity(int n, int d)
        {
            var m = new double[n][];
            for (int i = 0; i < n; i++)
            {
                m[i] = new double[d];
                for (int j = 0; j < d; j++)
                    if (i == j)
                        m[i][j] = 1;
                    else
                        m[i][j] = 0;
            }

            return new Matrix
            {
                value = m,
                Rows = n,
                Cols = d,
                _asTransposeRef = false
            };
        }
        */
        /*         
        /// <summary>
        /// In place normalization.
        /// WARNING: WILL UPDATE MATRIX!
        /// </summary>
        /// <param name="t"></param>
        public void Normalize(VectorType t)
        {
            int max = t == VectorType.Row ? Rows : Cols;
            for (int i = 0; i < max; i++)
                this[i, t] /= this[i, t].Norm();
        }
        */



        #region Handlers
        public static void MatrixLoop(Action<int, int> e, int x, int y)
        {
            for (int i = 0; i < x; i++)
                for (int j = 0; j < y; j++)
                    e(i, j);
        }

        public bool SaveMatrix(Matrix m, string directory)
        {
            FileStream fs = new FileStream(directory, FileMode.Create);

            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, m.value);
            }
            catch (SerializationException e)
            {
                Console.WriteLine("Failed to serializate: " + e.Message);
                return false;
            }
            finally
            {
                fs.Close();
            }
            return true;
        }
        public bool LoadMatrix(out Matrix m, string directory)
        {
            FileStream fs = new FileStream(directory, FileMode.Open);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                m = new Matrix((double[][])bf.Deserialize(fs));
            }
            catch (SerializationException e)
            {
                Console.WriteLine("Failed to deserializate: " + e.Message);
                m = null;
                return false;
            }
            finally
            {
                fs.Close();
            }
            return true;
        }
        public bool SaveMatrix(Matrix[] m, string directory)
        {
            FileStream fs = new FileStream(directory, FileMode.Create);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();

                double[][][] _m = new double[m.Length][][];
                for (int i = 0; i < m.Length; i++)
                {
                    _m[i] = m[i].value;
                }

                bf.Serialize(fs, _m);
            }
            catch (SerializationException e)
            {
                Console.WriteLine("Failed to serializate: " + e.Message);
                return false;
            }
            finally
            {
                fs.Close();
            }
            return true;
        }
        public bool LoadMatrix(out Matrix[] m, string directory)
        {
            try
            {
                FileStream fs = new FileStream(directory, FileMode.Open);
                try
                {
                    BinaryFormatter bf = new BinaryFormatter();

                    double[][][] _m = (double[][][])bf.Deserialize(fs);
                    m = new Matrix[_m.Length];

                    for (int i = 0; i < _m.Length; i++)
                    {
                        m[i].value = new Matrix(_m[i]).value;
                    }
                }
                catch (SerializationException e)
                {
                    Console.WriteLine("Failed to deserializate: " + e.Message);
                    m = null;
                    return false;
                }
                finally
                {
                    fs.Close();
                }
            }
            catch (Exception)
            {
                m = null;
                return false;
            }

            return true;
        }
        public double[][] LoadMatrix(string fn, int nRows, int[] cols, char sep)
        {
            int nCols = cols.Length;
            double[][] result = MatrixCreate(nRows, nCols);
            string line = "";
            string[] tokens = null;
            FileStream ifs = new FileStream(fn, FileMode.Open);
            StreamReader sr = new StreamReader(ifs);

            int i = 0;
            while ((line = sr.ReadLine()) != null)
            {
                if (line.StartsWith("//") == true)
                    continue;
                tokens = line.Split(sep);
                for (int j = 0; j < nCols; ++j)
                {
                    int k = cols[j];  // into tokens
                    result[i][j] = double.Parse(tokens[k]);
                }
                ++i;
            }
            sr.Close(); ifs.Close();
            return result;
        }

        private double[][] MatrixCreate(int nRows, int nCols)
        {
            double[][] matrix = new double[nRows][];
            for (int i = 0; i < nRows; ++i)
                matrix[i] = new double[nCols];
            return matrix;
        }

        public bool ReadCsv(out string[][] data, string directory, char separator = ';')
        {
            string file = "";
            try
            {
                file = File.ReadAllText(directory).Replace("\r", "").Replace(".", ",");
            }
            catch
            {
                data = null;
                return false;
            }

            var columns = file.Split(Environment.NewLine.ToCharArray());
            data = new string[columns.Length][];

            for (int i = 0; i < columns.Length; i++)
            {
                data[i] = columns[i].Split(separator);
            }
            return true;
        }
        public bool SaveCsv(string[][] data, string directory, char separator = ';')
        {
            string[] s = new string[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                for (int j = 0; j < data[i].Length; j++)
                {
                    s[i] += data[i][j] + separator;
                }
            }
            try
            {
                File.WriteAllLines(directory, s);
            }
            catch
            {
                return false;
            }
            return true;
        }
        public void MapCsv(ref string[][] data, Dictionary<string, string> mapping)
        {
            for (int i = 0; i < data.Length; i++)
            {
                for (int j = 0; j < data[i].Length; j++)
                {
                    foreach (var p in mapping.Keys)
                    {
                        data[i][j] = data[i][j].Replace(p, mapping[p]);
                    }
                }
            }
        }
        public string[][] MatrixToCsv(Matrix m)
        {
            double[][] _m = m.value;
            string[][] output = new string[m.rows][];
            for (int i = 0; i < m.rows; i++)
            {
                output[i] = new string[m.colunms];
                for (int j = 0; j < m.colunms; j++)
                {
                    output[i][j] = _m[i][j].ToString();
                }
            }
            return output;
        }
        public Matrix CsvToMatrix(string[][] data)
        {
            double[,] m = new double[data.Length, data[0].Length];

            for (int i = 0; i < data.Length; i++)
            {
                for (int j = 0; j < data[i].Length; j++)
                {
                    if (!double.TryParse(data[i][j], out m[i, j]))
                        m[i, j] = 0;
                }
            }
            return new Matrix(m);
        }
        #endregion
        //---------------- Xml Serialization
        public XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(XmlReader reader)
        {
            reader.MoveToContent();

            rows = int.Parse(reader.GetAttribute("rows"));
            colunms = int.Parse(reader.GetAttribute("cols"));

            reader.ReadStartElement();


            if (Rows > 0 && colunms > 0)
            {
                _asTransposeRef = false;
                value = new double[Rows][];
                for (int i = 0; i < Rows; i++)
                {
                    reader.ReadStartElement("r");
                    value[i] = new double[colunms];
                    for (int j = 0; j < colunms; j++)
                        value[i][j] = double.Parse(reader.ReadElementString("e"));
                    reader.ReadEndElement();
                }
            }
            else
                throw new InvalidOperationException("Invalid matrix size in XML!");

            reader.ReadEndElement();

        }

        public void WriteXml(XmlWriter writer)
        {
            writer.WriteAttributeString("cols", colunms.ToString());
            writer.WriteAttributeString("rows", Rows.ToString());

            for (int i = 0; i < Rows; i++)
            {
                writer.WriteStartElement("r");
                for (int j = 0; j < colunms; j++)
                {
                    writer.WriteStartElement("e");
                    writer.WriteValue(value[i][j]);
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }
        }
        #endregion

        /// <summary>
        /// Construtti e moduuli per un approccio basato sulla matrice e il vettore che costituisce
        /// </summary>
        #region mat 1.5D
        long[] matrix_1D;
        long[][] matrix_2D;
        long determinant;
        int rows;
        int colunms;

        public Matrix(long[] matrix) { }
        public Matrix(long[][] matrix) { }
         
        public static double Determinant(double[] matrix)
        {
            // Restituisce il determinante della matrice 'matrix'.
            //
            // 'matrix': matrice quadrata, di dimensione almeno 2.
            //
            // Per semplicità la matrice è rappresentata da array con gli elementi in fila.

            int dim = Convert.ToInt32(Math.Sqrt((double)matrix.Length));   // Dimensione matrice di input.
            double ret = 0;

            if (dim == 2)
            {
                ret = matrix[0] * matrix[3] - matrix[1] * matrix[2];
            }
            else
            {
                int r = 0;   // Riga sulla quale si calcola il determinante.
                int k = 0;   // +1 o -1, coefficiente.

                for (int c = 0; c < dim; c++)
                {
                    if ((r + c) % 2 == 0)
                        k = 1;
                    else
                        k = -1;
                    ret += k * matrix[r * dim + c] * Determinant(SubMatrix(matrix, r, c));
                }
            }

            return ret;
        }
        public static double[] SubMatrix(double[] matrix, int row, int col)
        {
            // Restituisce la Sottomatrice della matrice 'matrix' eliminando la riga 'row' e la colonna 'col'.
            //
            // 'matrix': matrice quadrata, di dimensione almeno 3.
            // 'row': indice riga da eliminare, a base 0.
            // 'col': indice colonna da eliminare, a base 0.
            //
            // Per semplicità le matrici sono rappresentate da array con gli elementi in fila.

            int dim = Convert.ToInt32(Math.Sqrt((double)matrix.Length));   // Dimensione matrice di input.
            double[] ret = new double[(dim - 1) * (dim - 1)];   // Array di output.
            int index = 0;

            if (row < 0 || row > (dim - 1))
            {
                throw new Exception("Row parameter not valid.");
            }

            if (col < 0 || col > (dim - 1))
            {
                throw new Exception("Col parameter not valid.");
            }

            // Ciclo tra tutti gli elementi di matrix.
            for (int i = 0; i < dim * dim; i++)
            {
                // Si eliminano gli elementi della riga 'row'.
                if (i < (row * dim) || (i >= (row + 1) * dim))
                {
                    // Si eliminano gli elementi della colonna 'col'.
                    if (i % dim != col)
                    {
                        ret[index] = matrix[i];
                        index++;
                    }
                }
            }

            return ret;
        }
        public static double[] ReplaceMatrixColumn(double[] matrix, int col, double[] vector)
        {
            // Restituisce una nuova matrice dove si sostituisce una colonna con una colonna data.
            //
            // 'matrix': matrice quadrata, di dimensione almeno 2.
            // 'col': indice colonna da sostituire, a base 0.
            // 'vector': array con i dati da inserire.
            //
            // Per semplicità le matrici sono rappresentate da array con gli elementi in fila.

            int dim = Convert.ToInt32(Math.Sqrt((double)matrix.Length));   // Dimensione matrice di input.
            double[] ret = new double[dim * dim];   // Array di output.

            if (col < 0 || col > (dim - 1))
            {
                throw new Exception("Col parameter not valid.");
            }

            if (vector.Length != dim)
            {
                throw new Exception("Vector parameter not valid.");
            }

            // Copia tutti i dati di 'matrix' in una nuova matrice.
            for (int i = 0; i < dim * dim; i++)
            {
                ret[i] = matrix[i];
            }

            // Sostituzione della colonna.
            for (int i = 0; i < dim; i++)
            {
                ret[col + i * dim] = vector[i];
            }

            return ret;
        }

        public void Determinant_Example_1()
        =>   Console.WriteLine(Determinant(new double[] { 1, 2, 1, 1, 2, 1, 3, 1, 0, 2, 2, 0, 1, 2, 0, 0 })); // Risultato: 10        
        public void Determinant_Example_2()
        =>   Console.WriteLine(Determinant(new double[] { -1, 0, 2, -3, 4, -5, 0, 6, 0, -1, 2, -3, 4, -5, 0, 0 })); // Risultato: -12
#endregion
 
        /// <summary>
        /// Random Matrix
        /// </summary>
        #region Random
        Random rng = new Random(3);
        private Complex complex;
        private Complex[,] buf;

        public Matrix Random(int x, int y, Random r)
        {
            double[,] random = new double[x, y];
            MatrixLoop((i, j) => {
                random[i, j] = r.NextDouble();
            }, x, y);
            Matrix m = new Matrix(random);
            return m;
        }
        public Matrix Random(int rows, int cols, double initParamsStdDev, Random rng)
        {
            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < result.row; i++)
                for (int j = 0; j < result.column; j++)
                    result.value[i][j] = rng.NextDouble() * initParamsStdDev;

            return result;
        }
        private Random rand = new Random(); //reuse this if you are generating many

        MLRandom mlr = new MLRandom();
        
        public Matrix NormRand(int n, int d, int min = 0)
        {
            var m = new double[n][];
            for (int i = 0; i < n; i++)
            {
                m[i] = new double[d];
                for (int j = 0; j < d; j++)
                    m[i][j] = MLRandom.GetNormal() + min;
            }

            return new Matrix { value = m, _asTransposeRef = false, column= d, row= n };
        }

        /// <summary>
        /// Generate a matrix n x d with numbers
        /// 0 &lt; x &lt 1 drawn uniformly at
        /// random
        /// </summary>
        /// <param name="n">rows</param>
        /// <param name="d">cols</param>
        /// <returns>n x d Matrix</returns>
        public Matrix Rand(int n, int d, int min = 0)
        {
            var m = new double[n][];
            for (int i = 0; i < n; i++)
            {
                m[i] = new double[d];
                for (int j = 0; j < d; j++)
                    m[i][j] = MLRandom.GetUniform() + min;
            }

            return new Matrix { value = m, _asTransposeRef = false, column= d, row= n };
        }
        public double[][] RandomN(int rows, int cols, double min, double max)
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
                    double randNormal = mean + stdDev * randStdNormal; //random normal(mean,stdDev^2)

                    result[i][j] = randNormal;
                }
            }
            return result;
        }

        public void SetMatrixRandom()
        {
            Random rnd = new Random();

            for (int i = 0; i <= rows * colunms; i++)
                matrix_1D[i] = (int)rnd.NextDouble() - 9;

            int k = 0;
            for (int i = 0; i <= rows; i++)
                for (int j = 0; j <= colunms; j++)
                {
                    matrix_2D[i][j] = matrix_1D[k];
                    k++;
                }
        }
        public double[][] Random(int rows, int cols, double min, double max)
        {
            // do error checking here
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
            {
                result[i] = new double[cols];
                for (int j = 0; j < cols; j++)
                    result[i][j] = min + (rng.NextDouble() * (max - min));
            }
            return result;
        }
        public int PickIndexFromRandomVector(Matrix probs, Random r)
        {
            double mass = 1.0;
            for (int i = 0; i < probs.W.Length; i++)
            {
                double prob = probs.W[i] / mass;
                if (r.NextDouble() < prob)
                    return i;
                mass -= probs.W[i];
            }
            throw new Exception("no target index selected");
        }

        /*#region Random Functions

        /// Creates n by n matrix filled with random value in [0,1];
        /// all entries on the main diagonal are zero.
        /// <param name="n"></param>
        public Matrix RandomGraph(int n)
        {
            Matrix buf = Random(n, n);

            buf -= Diag(buf.DiagVector());

            return buf;
        }

        /// Creates n by n matrix filled with random value in [0,1];
        /// all entries on the main diagonal are zero.
        /// A specified random percentage of edges has weight positive infinity.
        /// <param name="n"></param>
        /// <param name="p">Defines probability for an edge being less than +infty. Should be in [0,1],
        /// p = 1 gives complete directed graph; p = 0 gives no edges.</param>
        public Matrix RandomGraph(int n, double p)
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

        /// Creates m by n matrix filled with random value in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public Matrix Random(int m, int n)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    M[i, j] = new Complex(r.NextDouble());

            return M;
        }

        /// Creates n by n matrix filled with random value in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public Matrix Random(int n)
        {
            Matrix M = new Matrix(n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    M[i, j] = new Complex(r.NextDouble());

            return M;
        }

        /// Creates n by n matrix filled with random value in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="n">Number of rows and columns each.</param>
        public Matrix Random(int n, int lo, int hi)
        {
            Matrix M = new Matrix(n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    M[i, j] = new Complex((double)r.Next(lo, hi));

            return M;
        }

        /// Creates m by n random zero one matrix with probability p for a one.
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a value in [0,1].</param>
        public Matrix RandomZeroOne(int m, int n, double p)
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
        /// <param name="p">Probability fro an entry to be one, expecting a value in [0,1].</param>
        public Matrix RandomZeroOne(int n, double p)
        {
            Matrix M = new Matrix(n, n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }

        /// Creates m by n matrix filled with random value in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        public Matrix Random(int m, int n, int lo, int hi)
        {
            Matrix M = new Matrix(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    M[i, j] = new Complex((double)r.Next(lo, hi));

            return M;
        }
        /// Creates a random matrix filled with zeros and ones.        
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>          
        public Matrix ZeroOneRandom(int m, int n, double p)
        {
            Random r = new Random();

            Matrix buf = Zeros(m, n);

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;

            return buf;
        }

        /// Creates a random matrix filled with zeros and ones.                
        /// <param name="n">Number of rows and columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>          
        public Matrix ZeroOneRandom(int n, double p)
        {
            Random r = new Random();

            Matrix buf = Zeros(n);

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;

            return buf;
        }

        #endregion*/

        #region Information
        public double[,] Slice(int x1, int y1, int x2, int y2)
        {
            if (value == null)
                throw new ArgumentException("Matrix can not be null");

            if (x1 > x2 || y1 > y2 || x1 < 0 || x2 < 0 || y1 < 0 || y2 < 0)
                throw new ArgumentException("Dimensions are not valid");

            double[,] slice = new double[x2 - x1, y2 - y1];

            for (int i = x1; i < x2; i++)
            {
                for (int j = y1; j < y2; j++)
                {
                    slice[i - x1, j - y1] = value[i][j];
                }
            }
            return (slice);
        }
        public double[,] Slice(int x, int y) => Slice(0, 0, x, y);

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

        #region Probability

        public double GetProbability(double[,] input, int row, int col) =>
            row <= Math.Sqrt(input.Length) && col <= Math.Sqrt(input.Length) ? input[row, col] : 0;

        public static double multiply_vector(double[] vector)
        {
            double prod = 0;
            for (int i = 0; i <= vector.Count() - 1; i++)
                prod *= vector[i];
            return prod;
        }
        public static double sumvalue(double[,] input)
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

        #region Statistic
        public Matrix Abs(Matrix m)
        {
            double[][] d = m.value;
            MatrixLoop((i, j) => { d[i][j] = Math.Abs(m.value[i][j]); }, m.rows, m.colunms);
            return new Matrix(d);
        }
        public double Average(Matrix m)
        {
            double d = 0;
            MatrixLoop((i, j) => { d += m.value[i][j]; }, m.rows, m.colunms);
            return d / (m.rows* m.colunms);
        }
        public double Max(Matrix m)
        {
            double max = -999999;
            MatrixLoop((i, j) =>
            {
                if (m.value[i][j] > max)
                    max = m.value[i][j];
            }, m.rows, m.colunms);
            return max;
        }

        public double[][] Flat(Matrix m)
        {
            double[][] output = new double[m.rows * m.colunms][];

            MatrixLoop((i, j) =>
            {
                output[i] = new double[1];
                output[m.rows* i + j][0] = m.value[i][j];
            }, m.rows, m.colunms);

            return output;
        }
        public double[] Abs(double[] A)
        {
            double[] C = new double[A.Length];

            for (int i = 0; i < C.Length; i++)
                C[i] = Math.Abs(A[i]);

            return C;
        }
        public double[][] Abs(double[][] A)
        {
            double[][] C = MatrixCreate(A.Length, A[0].Length);

            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    C[i][j] = Math.Abs(A[i][j]);

            return C;
        }
        public double Variance(double[] A)
        {
            double average = A.Average();
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd * sd;
        }
        public double[] Mean(double[][] A)
        {
            double[] means = new double[A.Length];
            for (int i = 0; i < A.Length; i++)
                for (int j = 0; j < A[0].Length; j++)
                    means[i] += A[i][j];

            for (int i = 0; i < means.Length; i++)
                means[i] /= A.Length;

            return means;
        }
        public double[] Mean(double[][] A, int dim)
        {
            if (dim == 0)
                return Mean(A);
            else
            {
                double[] means = new double[A[0].Length];
                for (int i = 0; i < A.Length; i++)
                    for (int j = 0; j < A[0].Length; j++)
                        means[j] += A[i][j];

                for (int i = 0; i < means.Length; i++)
                    means[i] /= A[0].Length;

                return means;
            }
        }
        public double Mean(double[] A)
        {
            double average = A.Average();
            return average;
        }
        public double StandardDeviation(double[] A)
        {
            double average = A.Average();
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd;
        }
        public double StandardDeviation(double[] A, double average)
        {
            double sumOfSquaresOfDifferences = A.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / A.Length);
            return sd;
        }
        #endregion

        #endregion
        //  ...
        /*
        #region errr
        public IEnumerable<int> Indices(Matrix source, Func<Vector, bool> f, VectorType t)
        {
            int max = (t == VectorType.Row) ? source.Rows : source.Cols;
            for (int i = 0; i < max; i++)
                if (f(source[i, t]))
                    yield return i;
        }
        internal void Swap(int from, int to) => Swap(from, to, VectorType.Row);

        internal void Swap(int from, int to, VectorType t)
        {
            var temp = this[from, t].Copy();
            this[from, t] = this[to, t];
            this[to, t] = temp;
        }

        public Vector Mean(Matrix source, VectorType t)
        {
            int count = t == VectorType.Row ? source.Cols : source.Rows;
            VectorType type = t == VectorType.Row ? VectorType.Column : VectorType.Row;
            Vector v = new Vector(count);
            for (int i = 0; i < count; i++)
                v[i] = source[i][type].Mean();
            return v;
        }
        public Matrix Slice(Matrix m, IEnumerable<int> indices, VectorType t)
        {
            int rows = t == VectorType.Row ? indices.Count() : m.Rows;
            int cols = t == VectorType.Column ? indices.Count() : m.Cols;
            Matrix n = new Matrix(rows, cols);

            int i = -1;
            foreach (var j in indices)
                n[++i, t] = m[j, t];

            return n;
        }

        /*public Matrix Remove(int index, VectorType t)
        {
            int max = t == VectorType.Row ? Rows : Cols;
            int row = t == VectorType.Row ? Rows - 1 : Rows;
            int col = t == VectorType.Column ? Cols - 1 : Cols;

            Matrix m = new Matrix(row, col);
            int j = -1;
            for (int i = 0; i < max; i++)
            {
                if (i == index) continue;
                m[++j, t] = this[i, t];
            }

            return m;
        }
        #endregion
        */
   
        /// <summary>
        /// Step Matrix
        /// </summary>
        #region stepMatrix
        public double[] W { get; }
        public double[] Dw { get; }
        public double[] StepCache { get; }

        /*
        public Matrix(int dim)
        {
            this.Rows = dim;
            this.Cols = 1;
            this.W = new double[Rows * Cols];
            this.Dw = new double[Rows * Cols];
            this.StepCache = new double[Rows * Cols];
        }*/

        public Matrix(int rows, int cols, bool MoreParameter)
        {
            this.rows = rows;
            this.colunms= cols;
            if (MoreParameter == true)
            {
                this.W = new double[rows * cols];
                this.Dw = new double[rows * cols];
                this.StepCache = new double[rows * cols];
            }
        }
        public Matrix(double[] vector, bool MoreParameter)
        {
            this.rows = vector.Length;
            this.colunms= 1;
            if (MoreParameter == true)
            {
                this.W = vector;
                this.Dw = new double[vector.Length];
                this.StepCache = new double[vector.Length];
            }
        }
        public void ResetDw()
        {
            for (int i = 0; i < Dw.Length; i++)
                Dw[i] = 0;
        }
        public void ResetStepCache()
        {
            for (int i = 0; i < StepCache.Length; i++)
                StepCache[i] = 0;
        }
        private void SetW(int row, int col, double val) => W[GetByIndex(row, col)] = val;

        private int GetByIndex(int row, int col)
        {
            throw new NotImplementedException();
        }

        private double GetW(int row, int col)
        {
            return W[GetByIndex(row, col)];
        }
        /*
        public static Matrix Identity(int dim)
        {
            Matrix result = new Matrix(dim, dim);
            for (int i = 0; i < dim; i++)
            {
                result.SetW(i, i, 1.0);
            }
            return result;
        }*/
        public Matrix Uniform(int rows, int cols, double s)
        {
            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < result.W.Length; i++)
                result.W[i] = s;

            return result;
        }
        #endregion

        //.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.-^-._.--._._.-^-.-^-.
    }
    /*
    partial class Matrix
    {
        #region Parameters
        /// Contains the rows of the matrix as elements, which are ArrayLists as well.        
        private ArrayList values;
        public ArrayList Values
        {
            get
            {
                if (values == null)
                {
                    int k = 0;
                    for (int i = 0; i <= rowCount; i++)
                        for (int j = 0; j <= columnCount; j++)
                        {
                            Values[k] = value[i][j];
                            k++;

                        }
                }
                return values;

            }
            set { value = values; }
        }

        /// Returns the shortest path between two given vertices i and j as int array.        
        /// <param name="P">Path matrix as returned from Floyd().</param>
        /// <param name="i">One-based index of start vertex.</param>
        /// <param name="j">One-based index of end vertex.</param>          
        public ArrayList FloydPath(Matrix P, int i, int j)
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

        #endregion

        #region Dynamic
        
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
                        this.value = new double[columnCount][];

                        // ...with Cols columns
                        for (int t = 0; t < columnCount; t++)
                        {
                            ((ArrayList)this.values[rowCount + k]).Add(Complex.Zero);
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
                            ((ArrayList)this.values[k]).Add(Complex.Zero);
                        }
                    }

                    columnCount = j;
                }

                ((ArrayList)this.values[i - 1])[j - 1] = value;
                //this.value[i - 1, j - 1] = value; 
            }
            get
            {
                if (i > 0 && i <= rowCount && j > 0 && j <= columnCount)
                {
                    //Complex buf;
                    //
                    //try
                    //{
                    //    buf = (Complex)(((double[][])value[i - 1])[j - 1]);
                    //}
                    //catch
                    //{
                    //    buf = new Complex((double)((int)(((double[][])value[i - 1])[j - 1])));
                    //}
                    //
                    // return buf;                    

                    return (Complex)(((ArrayList)values[i - 1])[j - 1]);
                }
                else
                    throw new ArgumentOutOfRangeException("Indices must not exceed size of matrix.");
            }
        }

        /// Access to the i-th component of an n by one matrix (column vector) or one by n matrix (row vector).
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
                            ((ArrayList)this.values[0]).Add(Complex.Zero);

                        columnCount = i;
                    }

                    ((ArrayList)this.values[0])[i - 1] = value;
                }
                else if (columnCount == 1)
                {
                    // column vector

                    if (i > rowCount)
                    {
                        // dynamically add i-Rows new rows...
                        for (int k = 0; k < i - rowCount; k++)
                        {
                            this.values.Add(new ArrayList(columnCount));

                            // ...with one column each
                            ((ArrayList)this.values[rowCount + k]).Add(Complex.Zero);
                        }

                        rowCount = i; // ha!
                    }

                    ((ArrayList)this.values[i - 1])[0] = value;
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
                //        buf = (Complex)(((double[][])value[0])[i - 1]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((double[][])value[0])[i - 1])));
                //    }
                //else
                //    try
                //    {
                //        buf = (Complex)(((double[][])value[i - 1])[0]);
                //    }
                //    catch
                //    {
                //        buf = new Complex((double)((int)(((double[][])value[i - 1])[0])));
                //    }

                //return buf;


                if (this.rowCount == 1) // row vector
                    return (Complex)(((ArrayList)values[0])[i - 1]);
                else if (this.columnCount == 1) // coumn vector
                    return (Complex)(((ArrayList)values[i - 1])[0]);
                else // neither
                    throw new InvalidOperationException("General matrix acces requires double indexing.");
            }
        }

        #endregion
        #endregion
    }*/

    /*
    partial class Matrix
    {

        #region _Routines

        #region Create
        #endregion

        #region Replace      
        #endregion

        #region Add

        #endregion

        #region Get 

        #endregion

        #region Set

        #endregion

        #region Convert
        #endregion

        #region Show

        #endregion

        #endregion

        #region _Modules

        #region Algebra
        //sum
        //moltiplication scalar
        //product
        #endregion

        #region Linear System
        #endregion

        #region Squared Matrix
        //product of squared Matrix
        //determinant
        //caracteristical polinomial, eigenvalue, eigenvector, diagonalisation
        #endregion

        #region Real and Complex
        #endregion

        #region Space
        //Algebra on floor ("campo")
        #endregion

        #region Neural Network
        //Util
        #endregion

        #endregion

    }*/
}