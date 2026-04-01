using System;
using System.Collections;

namespace Mathematic.Matricial
{
    public class Matrics
    {
        /// Contains the rows of the matrix as elements, which are ArrayLists as well.        
        private ArrayList Values;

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
        public Matrics()
        {
            Values = new ArrayList();
            rowCount = 0;
            columnCount = 0;
        }
        
        /// Creates m by n matrix filled with zeros; same as Zeros(m, n).        
        /// <param name="m">Number of rows</param>
        /// <param name="n">Number of columns</param>
        public Matrics(int m, int n)
        {
            rowCount = m;
            columnCount = n;

            Values = new ArrayList(m);

            for (int i = 0; i < m; i++)
            {
                Values.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)Values[i]).Add(Complex.Zero);
                }
            }
        }
        
        /// Inits square matrix        
        /// <param name="n"></param>
        public Matrics(int n)
        {
            rowCount = n;
            columnCount = n;

            Values = new ArrayList(n);

            for (int i = 0; i < n; i++)
            {
                Values.Add(new ArrayList(n));

                for (int j = 0; j < n; j++)
                {
                    ((ArrayList)Values[i]).Add(Complex.Zero);
                }
            }
        }

        /// Creates one by one matrix containing x        
        /// <param name="x"></param>
        public Matrics(Complex x)
        {
            rowCount = 1;
            columnCount = 1;

            Values = new ArrayList(1);

            Values.Add(new ArrayList(1));

            ((ArrayList)Values[0]).Add(x);
        }

        /// Creates matrix from 2-d Complex array.        
        /// <param name="values"></param>
        public Matrics(Complex[,] values)
        {
            if (values == null)
            {
                Values = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int)values.GetLongLength(0);
            columnCount = (int)values.GetLongLength(1);

            Values = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                Values.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList)Values[i]).Add(values[i, j]);
                }
            }
        }

        /// Creates column vector from Complex array.        
        /// <param name="values"></param>
        public Matrics(Complex[] values)
        {
            if (values == null)
            {
                Values = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = values.Length;
            columnCount = 1;

            Values = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                Values.Add(new ArrayList(1));

                ((ArrayList)Values[i]).Add(values[i]);
            }
        }

        /// Creates one by one matrix containing x        
        /// <param name="x"></param>
        public Matrics(double x)
        {
            rowCount = 1;
            columnCount = 1;

            Values = new ArrayList(1);

            Values.Add(new ArrayList(1));

            ((ArrayList)Values[0]).Add(new Complex(x));
        }

        /// Creates matrix from 2-d double array.        
        /// <param name="values"></param>
        public Matrics(double[,] values)
        {
            if (values == null)
            {
                Values = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int)values.GetLongLength(0);
            columnCount = (int)values.GetLongLength(1);

            Values = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                Values.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList)Values[i]).Add(new Complex(values[i, j]));
                }
            }
        }

        /// Creates matrix from 2-d double array.        
        /// <param name="values"></param>
        public Matrics(double[][] values)
        {
            if (values == null)
            {
                Values = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = (int)values.GetLongLength(0);
            columnCount = (int)values.GetLongLength(1);

            Values = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                Values.Add(new ArrayList(columnCount));

                for (int j = 0; j < columnCount; j++)
                {
                    ((ArrayList)Values[i]).Add(new Complex(values[i][j]));
                }
            }
        }
        
        /// Creates column vector from double array.        
        /// <param name="values"></param>
        public Matrics(double[] values)
        {
            if (values == null)
            {
                Values = new ArrayList();
                columnCount = 0;
                rowCount = 0;
            }

            rowCount = values.Length;
            columnCount = 1;

            Values = new ArrayList(rowCount);

            for (int i = 0; i < rowCount; i++)
            {
                Values.Add(new ArrayList(1));

                ((ArrayList)Values[i]).Add(new Complex(values[i]));
            }
        }
        
        /// Creates real matrix from string, e.g. "1,0;0,1" gives the 2 by 2 identity matrix.
        /// Not fast, but easy to use, if matrices are to be entered by hand or read from text files.        
        /// <param name="matrix">Matrix coded as string. Lines are separated by a semicolon, column elements by a comma.</param>
        public Matrics(string matrix_string)
        {
            // remove spaces
            matrix_string = matrix_string.Replace(" ", "");

            // split string into rows, use ';' as separator
            string[] rows = matrix_string.Split(new char[] { ';' });

            // init Values, RowCount, ColumnCount
            rowCount = rows.Length;
            Values = new ArrayList(rowCount);
            columnCount = 0;

            for (int i = 0; i < rowCount; i++)
                Values.Add(new ArrayList());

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
        public static Matrics E(int n, int j)
        {
            Matrics e = Zeros(n, 1);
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
        public static Matrics ChessboardMatrix(int m, int n, bool even)
        {
            Matrics M = new Matrics(m, n);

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
        public static Matrics ChessboardMatrix(int n, bool even)
        {
            Matrics M = new Matrics(n);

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
        public static Matrics Zeros(int m, int n) => new Matrics(m, n);
        
        /// Creates n by n matrix filled with zeros.
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <returns>n by n matrix filled with zeros.</returns>
        public static Matrics Zeros(int n) => new Matrics(n);
        
        /// Creates m by n matrix filled with ones.
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        /// <returns>m by n matrix filled with ones.</returns>        
        public static Matrics Ones(int m, int n)
        {
            Matrics M = new Matrics(m, n);

            for (int i = 0; i < m; i++)            
                for (int j = 0; j < n; j++)                
                    ((ArrayList)M.Values[i])[j] = Complex.One;               
            
            return M;
        }
        
        /// Creates n by n matrix filled with ones.
        /// <param name="n">Number of columns.</param>
        /// <returns>n by n matrix filled with ones.</returns>        
        public static Matrics Ones(int n)
        {
            Matrics M = new Matrics(n);

            for (int i = 0; i < n; i++)            
                for (int j = 0; j < n; j++)                
                    ((ArrayList)M.Values[i])[j] = Complex.One;                
            
            return M;
        }
        
        /// Creates n by n identity matrix.
        /// <param name="n">Number of rows and columns respectively.</param>
        /// <returns>n by n identity matrix.</returns>
        public static Matrics Identity(int n) => Diag(Ones(n, 1));
        
        /// Creates teh n by n identity matrix.
        /// <param name="n">Number of rows and columns, resp.</param>
        public static Matrics Eye(int n) => Identity(n);

        /// Vertically concats matrices A and B, which do not have to be of the same height.
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns>Matrix [A|B]</returns>
        public static Matrics VerticalConcat(Matrics A, Matrics B)
        {
            Matrics C = A.Column(1);

            for (int j = 2; j <= A.ColumnCount; j++)            
                C.InsertColumn(A.Column(j), j);
            
            for (int j = 1; j <= B.ColumnCount; j++)
                C.InsertColumn(B.Column(j), C.ColumnCount + 1);
            
            return C;
        }
        public static Matrics VerticalConcat(Matrics[] A)
        {
            if (A == null)
                throw new ArgumentNullException();
            else if (A.Length == 1)
                return A[0];
            else
            {
                Matrics C = VerticalConcat(A[0], A[1]);
                for (int i = 2; i < A.Length; i++)                
                    C = VerticalConcat(C, A[i]);                

                return C;
            }
        }
        public static Matrics HorizontalConcat(Matrics A, Matrics B)
        {
            Matrics C = A.Row(1);


            for (int i = 2; i <= A.RowCount; i++)            
                C.InsertRow(A.Row(i), i);           
            
            for (int i = 1; i <= B.RowCount; i++)            
                C.InsertRow(B.Row(i), C.RowCount + 1);
            
            return C;
        }
        public static Matrics HorizontalConcat(Matrics[] A)
        {
            if (A == null)
                throw new ArgumentNullException();
            else if (A.Length == 1)
                return A[0];
            else
            {
                Matrics C = HorizontalConcat(A[0], A[1]);
                for (int i = 2; i < A.Length; i++)                
                    C = HorizontalConcat(C, A[i]);                

                return C;
            }
        }
        
        /// Generates diagonal matrix        
        /// <param name="diag_vector">column vector containing the diag elements</param>          
        public static Matrics Diag(Matrics diag_vector)
        {
            int dim = diag_vector.VectorLength();

            if (dim == 0)
                throw new ArgumentException("diag_vector must be 1xN or Nx1");

            Matrics M = new Matrics(dim, dim);

            for (int i = 1; i <= dim; i++)            
                M[i, i] = diag_vector[i];            

            return M;
        }
        
        /// Generates diagonal matrix
        /// <param name="diag_vector">column vector containing the diag elements</param>          
        public static Matrics Diag(Matrics diag_vector, int offset)
        {
            int dim = diag_vector.VectorLength();
            
            if (dim == 0)
                throw new ArgumentException("diag_vector must be 1xN or Nx1.");

            //if (Math.Abs(offset) >= dim)
            //    throw new ArgumentException("Absolute value of offset must be less than length of diag_vector.");

            Matrics M = new Matrics(dim + Math.Abs(offset), dim + Math.Abs(offset));
            dim = M.RowCount;

            if (offset >= 0)            
                for (int i = 1; i <= dim - offset; i++)                
                    M[i, i + offset] = diag_vector[i];               
            else            
                for (int i = 1; i <= dim + offset; i++)                
                    M[i - offset, i] = diag_vector[i];               
            
            return M;

        }
        
        /// Generates tri-diagonal square matrix with constant values on main and secondary diagonals.        
        /// <param name="l">Value of lower secondary diagonal.</param>
        /// <param name="d">Value of main diagonal.</param>
        /// <param name="u">Value of upper secondary diagonal.</param>
        /// <param name="n">Dimension of the output matrix.</param>
        /// <returns>nxn tri-diagonal matrix.</returns>
        public static Matrics TriDiag(Complex l, Complex d, Complex u, int n)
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

        public static Matrics TriDiag(Matrics l, Matrics d, Matrics u)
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
        public static Complex Dot(Matrics v, Matrics w)
        {
            int m = v.VectorLength();
            int n = w.VectorLength();

            if (m == 0 || n == 0)
                throw new ArgumentException("Arguments need to be vectors.");
            else if (m != n)
                throw new ArgumentException("Vectors must be of the same length.");

            Complex buf = Complex.Zero;

            for (int i = 1; i <= m; i++)
                buf += v[i] * w[i];
            
            return buf;
        }
        
        /// Calcs the n-th Fibonacci-number in O(n)
        /// <param name="n"></param>
        public static Complex Fib(int n)
        {
            Matrics M = Ones(2, 2);
            M[2, 2] = Complex.Zero;

            return (M ^ (n - 1))[1, 1];
        }
        
        /// Creates n by n matrix filled with random values in [0,1];
        /// all entries on the main diagonal are zero.
        /// <param name="n"></param>
        public static Matrics RandomGraph(int n)
        {
            Matrics buf = Random(n, n);

            buf -= Diag(buf.DiagVector());

            return buf;
        }
        
        /// Creates n by n matrix filled with random values in [0,1];
        /// all entries on the main diagonal are zero.
        /// A specified random percentage of edges has weight positive infinity.
        /// <param name="n"></param>
        /// <param name="p">Defines probability for an edge being less than +infty. Should be in [0,1],
        /// p = 1 gives complete directed graph; p = 0 gives no edges.</param>
        public static Matrics RandomGraph(int n, double p)
        {
            Matrics buf = new Matrics(n);

            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (i == j) buf[i, j] = Complex.Zero;
                    else if (r.NextDouble() < p) buf[i, j] = new Complex(r.NextDouble());
                    else buf[i, j] = new Complex(double.PositiveInfinity);

            return buf;
        }
        
        /// Creates m by n matrix filled with random values in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public static Matrics Random(int m, int n)
        {
            Matrics M = new Matrics(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)            
                for (int j = 1; j <= n; j++)                
                    M[i, j] = new Complex(r.NextDouble());
                            
            return M;
        }
        
        /// Creates n by n matrix filled with random values in [0,1].
        /// <param name="m"></param>
        /// <param name="n"></param>
        public static Matrics Random(int n)
        {
            Matrics M = new Matrics(n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)            
                for (int j = 1; j <= n; j++)                
                    M[i, j] = new Complex(r.NextDouble());                
            
            return M;
        }
        
        /// Creates n by n matrix filled with random values in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="n">Number of rows and columns each.</param>
        public static Matrics Random(int n, int lo, int hi)
        {
            Matrics M = new Matrics(n);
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
        public static Matrics RandomZeroOne(int m, int n, double p)
        {
            Matrics M = new Matrics(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }
        
        /// Creates n by n random zero one matrix with probability p for a one.
        /// <param name="n">Number of rows and columns, resp.</param>
        /// <param name="p">Probability fro an entry to be one, expecting a value in [0,1].</param>
        public static Matrics RandomZeroOne(int n, double p)
        {
            Matrics M = new Matrics(n, n);
            Random r = new Random();

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (r.NextDouble() <= p) M[i, j] = Complex.One;

            return M;
        }
        
        /// Creates m by n matrix filled with random values in {lo,...,hi-1}.
        ///<param name="lo">Inclusive lower bound.</param>
        /// <param name="hi">Exclusive upper bound</param>
        /// <param name="m">Number of rows.</param>
        /// <param name="n">Number of columns.</param>
        public static Matrics Random(int m, int n, int lo, int hi)
        {
            Matrics M = new Matrics(m, n);
            Random r = new Random();

            for (int i = 1; i <= m; i++)            
                for (int j = 1; j <= n; j++)                
                    M[i, j] = new Complex((double)r.Next(lo, hi));                
            
            return M;
        }

        public static Matrics Vandermonde(Complex[] x)
        {
            if (x == null || x.Length < 1)
                throw new ArgumentNullException();

            int n = x.Length - 1;

            Matrics V = new Matrics(n + 1);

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
        public static Matrics[] Floyd(Matrics adjacence_matrix)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Expected square matrix.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.RowCount;

            Matrics D = adjacence_matrix.Clone(); // distance matrix
            Matrics P = new Matrics(n);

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

            return new Matrics[] { D, P };
        }
        
        /// Returns the shortest path between two given vertices i and j as int array.        
        /// <param name="P">Path matrix as returned from Floyd().</param>
        /// <param name="i">One-based index of start vertex.</param>
        /// <param name="j">One-based index of end vertex.</param>          
        public static ArrayList FloydPath(Matrics P, int i, int j)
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
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero value otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrics DFS(Matrics adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");


            int n = adjacence_matrix.RowCount;


            if (root < 1 || root > n)
                throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");

            Matrics spanTree = new Matrics(n);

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
        /// <param name="adjacence_matrix">A[i,j] = 0 or +infty, if there is no edge from i to j; any non-zero value otherwise.</param>
        /// <param name="root">The vertex to begin the search.</param>
        /// <returns>Adjacence matrix of the computed spanning tree.</returns>
        public static Matrics BFS(Matrics adjacence_matrix, int root)
        {
            if (!adjacence_matrix.IsSquare())
                throw new ArgumentException("Adjacence matrices are expected to be square.");
            else if (!adjacence_matrix.IsReal())
                throw new ArgumentException("Adjacence matrices are expected to be real.");

            int n = adjacence_matrix.RowCount;


            if (root < 1 || root > n)
                throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");

            Matrics spanTree = new Matrics(n);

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
        public static Matrics ZeroOneRandom(int m, int n, double p)
        {
            Random r = new Random();

            Matrics buf = Zeros(m, n);

            for (int i = 1; i <= m; i++)            
                for (int j = 1; j <= n; j++)                
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;               
            
            return buf;
        }
        
        /// Creates a random matrix filled with zeros and ones.                
        /// <param name="n">Number of rows and columns.</param>
        /// <param name="p">Probability of each entry being 1.</param>          
        public static Matrics ZeroOneRandom(int n, double p)
        {
            Random r = new Random();

            Matrics buf = Zeros(n);

            for (int i = 1; i <= n; i++)            
                for (int j = 1; j <= n; j++)                
                    if (r.NextDouble() <= p)
                        buf[i, j] = Complex.One;                
            
            return buf;
        }
        
        /// Computes the Householder vector.        
        /// <param name="x"></param>          
        private static Matrics[] HouseholderVector(Matrics x)
        {
            //throw new NotImplementedException("Supposingly buggy!");

            //if (!x.IsReal())
            //    throw new ArgumentException("Cannot compute housholder vector of non-real vector.");

            int n = x.VectorLength();

            if (n == 0)
                throw new InvalidOperationException("Expected vector as argument.");

            Matrics y = x / x.Norm();
            Matrics buf = y.Extract(2, n, 1, 1);
            Complex s = Dot(buf, buf);

            Matrics v = Zeros(n, 1);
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

            return new Matrics[] { v, new Matrics(beta) };

        }
        
        /// Constructs block matrix [A, B; C, D].
        /// <param name="A">Upper left sub matrix.</param>
        /// <param name="B">Upper right sub matrix.</param>
        /// <param name="C">Lower left sub matrix.</param>
        /// <param name="D">Lower right sub matrix.</param>
        public static Matrics BlockMatrix(Matrics A, Matrics B, Matrics C, Matrics D)
        {

            if (A.RowCount != B.RowCount || C.RowCount != D.RowCount
                || A.ColumnCount != C.ColumnCount || B.ColumnCount != D.ColumnCount)
                throw new ArgumentException("Matrix dimensions must agree.");

            Matrics R = new Matrics(A.RowCount + C.RowCount, A.ColumnCount + B.ColumnCount);

            for (int i = 1; i <= R.rowCount; i++)
                for (int j = 1; j <= R.columnCount; j++)
                    if (i <= A.RowCount)                    
                        if (j <= A.ColumnCount)
                            R[i, j] = A[i, j];
                        else
                            R[i, j] = B[i, j - A.ColumnCount];                    
                    else                    
                        if (j <= C.ColumnCount)
                            R[i, j] = C[i - A.RowCount, j];
                        else
                            R[i, j] = D[i - A.RowCount, j - C.ColumnCount];                   
            return R;
        }
        
        /// For this matrix A, this method solves Ax = b via LU factorization with column pivoting.        
        /// <param name="b">Vector of appropriate length.</param>
        /// <remarks>Approximately n^3/3 + 2n^2 dot operations ~> O(n^3)</remarks>
        public static Matrics Solve(Matrics A, Matrics b)
        {
            Matrics A2 = A.Clone();
            Matrics b2 = b.Clone();


            if (!A2.IsSquare())
                throw new InvalidOperationException("Cannot uniquely solve non-square equation system.");

            int n = A2.RowCount;

            Matrics P = LUSafe(A2);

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
        public Matrics Re()
        {
            Matrics M = new Matrics(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    M[i, j] = new Complex(this[i, j].Re);

            return M;
        }
        
        /// Returns the matrix of the imaginary parts of the entries of this matrix.
        public Matrics Im()
        {
            Matrics M = new Matrics(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= columnCount; j++)
                    M[i, j] = new Complex(this[i, j].Im);

            return M;
        }
        
        /// Performs Hessenberg-Householder reduction, where {H, Q} is returned, with H Hessenbergian, Q orthogonal and H = Q'AQ.        
        public Matrics[] HessenbergHouseholder()
        {
            //throw new NotImplementedException("Still buggy!");

            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot perform Hessenberg Householder decomposition of non-square matrix.");

            int n = rowCount;
            Matrics Q = Identity(n);
            Matrics H = this.Clone();
            Matrics I, N, R, P;
            Matrics[] vbeta = new Matrics[2];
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

            return new Matrics[] { H, Q };

        }
        
        /// Extract sub matrix.
        /// <param name="i1">Start row.</param>
        /// <param name="i2">End row.</param>
        /// <param name="j1">Start column.</param>
        /// <param name="j2">End column.</param>
        public Matrics Extract(int i1, int i2, int j1, int j2)
        {
            if (i2 < i1 || j2 < j1 || i1 <= 0 || j2 <= 0 || i2 > rowCount || j2 > columnCount)
                throw new ArgumentException("Index exceeds matrix dimension.");

            Matrics B = new Matrics(i2 - i1 + 1, j2 - j1 + 1);

            for (int i = i1; i <= i2; i++)
                for (int j = j1; j <= j2; j++)
                    B[i - i1 + 1, j - j1 + 1] = this[i, j];

            return B;
        }
        
        /// Extracts lower trapeze matrix of this matrix.
        public Matrics ExtractLowerTrapeze()
        {
            Matrics buf = new Matrics(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)
                for (int j = 1; j <= i; j++)                    
                    buf[i, j] = this[i, j];              

            return buf;
        }
        
        /// Extracts upper trapeze matrix of this matrix.
        public Matrics ExtractUpperTrapeze()
        {
            Matrics buf = new Matrics(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)            
                for (int j = i; j <= columnCount; j++)                
                    buf[i, j] = this[i, j];                

            return buf;
        }
        
        /// Splits matrix into its column vectors.
        /// <returns>Array of column vectors.</returns>
        public Matrics[] ColumnVectorize()
        {
            Matrics[] buf = new Matrics[columnCount];

            for (int j = 1; j <= buf.Length; j++)            
                buf[j] = this.Column(j);            

            return buf;
        }
        
        /// Splits matrix into its row vectors.
        /// <returns>Array of row vectors.</returns>
        public Matrics[] RowVectorize()
        {
            Matrics[] buf = new Matrics[rowCount];

            for (int i = 1; i <= buf.Length; i++)            
                buf[i] = this.Row(i);
            
            return buf;
        }

        /// Flips matrix vertically.
        public void VerticalFlip() => Values.Reverse();
        
        /// Flips matrix horizontally.
        public void HorizontalFlip()
        {
            for (int i = 0; i < rowCount; i++)            
                ((ArrayList)Values[i]).Reverse();            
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
                buf = ((ArrayList)Values[i])[j1];
                ((ArrayList)Values[i])[j1] = ((ArrayList)Values[i])[j2];
                ((ArrayList)Values[i])[j2] = buf;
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

            ArrayList buf = (ArrayList)Values[--i1];
            Values[i1] = Values[--i2];
            Values[i2] = buf;
        }
        
        /// Deletes row at specifies index.
        /// <param name="i">One-based index at which to delete.</param>
        public void DeleteRow(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index must be positive and <= number of rows.");

            Values.RemoveAt(i - 1);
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
                ((ArrayList)Values[i]).RemoveAt(j - 1);
            }

            columnCount--;
        }
        
        /// Retrieves row vector at specfifed index and deletes it from matrix.
        /// <param name="i">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrics ExtractRow(int i)
        {
            Matrics buf = this.Row(i);
            this.DeleteRow(i);

            return buf;
        }
        
        /// Retrieves column vector at specfifed index and deletes it from matrix.
        /// <param name="j">One-based index at which to extract.</param>
        /// <returns>Row vector.</returns>
        public Matrics ExtractColumn(int j)
        {
            if (j <= 0 || j > columnCount)
                throw new ArgumentException("Index must be positive and <= number of cols.");

            Matrics buf = this.Column(j);
            this.DeleteColumn(j);

            return buf;
        }
        
        /// Inserts row at specified index.
        /// <param name="row">Vector to insert</param>
        /// <param name="i">One-based index at which to insert</param>
        public void InsertRow(Matrics row, int i)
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

            Values.Insert(--i, new ArrayList(size));
            //Debug.WriteLine(Values.Count.ToString());

            for (int k = 1; k <= size; k++)            
                ((ArrayList)Values[i]).Add(row[k]);
            
            // fill w/ zeros if vector row is too short
            for (int k = size; k < columnCount; k++)            
                ((ArrayList)Values[i]).Add(Complex.Zero);            
        }
        
        /// Inserts a sub matrix M at row i and column j.
        /// <param name="i">One-based row number to insert.</param>
        /// <param name="j">One-based column number to insert.</param>
        /// <param name="M">Sub matrix to insert.</param>
        public void Insert(int i, int j, Matrics M)
        {
            for (int m = 1; m <= M.rowCount; m++)
                for (int n = 1; n <= M.columnCount; n++)
                    this[i + m - 1, j + n - 1] = M[m, n];
        }
        
        /// Inserts column at specified index.
        /// <param name="col">Vector to insert</param>
        /// <param name="j">One-based index at which to insert</param>
        public void InsertColumn(Matrics col, int j)
        {
            int size = col.VectorLength();

            if (size == 0)
                throw new InvalidOperationException("Row must be a vector of length > 0.");

            if (j <= 0)
                throw new ArgumentException("Row index must be positive.");
            
            if (j > columnCount)            
                this[size, j] = Complex.Zero;            
            else
                columnCount++;

            if (size > rowCount)            
                this[size, j] = Complex.Zero;
            
            j--;

            for (int k = 0; k < size; k++)            
                ((ArrayList)Values[k]).Insert(j, col[k + 1]);
            
            // fill w/ zeros if vector col too short
            for (int k = size; k < rowCount; k++)            
                ((ArrayList)Values[k]).Insert(j, 0);
            
        }
        
        /// Inverts square matrix as long as det != 0.
        /// <returns>Inverse of matrix.</returns>
        public Matrics Inverse()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");

            Complex det = this.Determinant();

            if (det == Complex.Zero)
                throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.columnCount;

            if (n == 1) return new Matrics(1 / det);

            if (this.IsReal() && this.IsOrthogonal())
                return this.Transpose();
            else if (this.IsUnitary())
                return this.ConjTranspose();

            if (this.IsDiagonal())
            {
                Matrics d = this.DiagVector();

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

            return (new Matrics(buf) / det);
        }
        
        /// Alternative matrix inversion using Leverrier's formula
        /// <returns>Inverse of matrix.</returns>
        public Matrics InverseLeverrier()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot invert non-square matrix.");
            //else if (this.Determinant() == 0)
            //    throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");

            int n = this.rowCount;
            Matrics Id = Identity(n);
            Matrics B = Id;
            Complex alpha;

            for (int k = 1; k < n; k++)
            {
                Matrics buf = (this * B); // DEBUG                
                Complex buf2 = buf.Trace(); // DEBUG
                alpha = ((double)1 / k) * buf.Trace();
                B = alpha * Id - buf;
            }

            Matrics buf3 = (this * B); // DEBUG                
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

        public Matrics Minor(int i, int j)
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
            //            if (j != col)
            //            {
            //                buf[r, c] = this[i, j];
            //                c++;
            //            }                    

            //        c = 0;
            //        r++;
            //    }
            //}

            //return new Matrix(buf);

            // THIS IS THE HIGH-LEVEL SOLUTION ~ O(n)

            Matrics A = this.Clone();

            A.DeleteRow(i);
            A.DeleteColumn(j);

            return A;
        }
        
        /// Provides a shallow copy of this matrix in O(m).
        public Matrics Clone()
        {
            Matrics A = new Matrics();
            A.rowCount = rowCount;
            A.columnCount = columnCount;

            for (int i = 0; i < rowCount; i++)
                A.Values.Add(((ArrayList)this.Values[i]).Clone());

            return A;
        }

        /// Extracts main diagonal vector of the matrix as a column vector.
        public Matrics DiagVector()
        {
            if (!this.IsSquare())
                throw new InvalidOperationException("Cannot get diagonal of non-square matrix.");

            Matrics v = new Matrics(this.columnCount, 1);

            for (int i = 1; i <= this.columnCount; i++)            
                v[i] = this[i, i];            

            return v;
        }

        /// Retrieves column with one-based index j.
        /// <param name="j"></param>
        /// <returns>j-th column...</returns>
        public Matrics Column(int j)
        {
            Matrics buf = new Matrics(this.rowCount, 1);

            for (int i = 1; i <= this.rowCount; i++)            
                buf[i] = this[i, j];
            
            return buf;
        }
        
        /// Retrieves row with one-based index i.
        /// <param name="i"></param>
        /// <returns>i-th row...</returns>
        public Matrics Row(int i)
        {
            if (i <= 0 || i > rowCount)
                throw new ArgumentException("Index exceed matrix dimension.");

            //return (new Matrix((Complex[])((ArrayList)Values[i - 1]).ToArray(typeof(Complex)))).Transpose();

            Matrics buf = new Matrics(columnCount, 1);

            for (int j = 1; j <= this.columnCount; j++)            
                buf[j] = this[i, j];
            
            return buf;
        }
        
        /// Swaps each matrix entry A[i, j] with A[j, i].
        /// <returns>A transposed matrix.</returns>
        public Matrics Transpose()
        {
            Matrics M = new Matrics(columnCount, rowCount);

            for (int i = 1; i <= columnCount; i++)            
                for (int j = 1; j <= rowCount; j++)                
                    M[i, j] = this[j, i];               
            
            return M;
        }
        
        /// Replaces each matrix entry z = x + iy with x - iy.
        /// <returns>Conjugated matrix.</returns>
        public Matrics Conjugate()
        {
            Matrics M = new Matrics(rowCount, columnCount);

            for (int i = 1; i <= rowCount; i++)            
                for (int j = 1; j <= columnCount; j++)                
                    M[i, j] = Complex.Conj(this[i, j]);               
            
            return M;
        }

        /// Conjuagtes and transposes a matrix.
        public Matrics ConjTranspose() => this.Transpose().Conjugate();
        
        

       
        
        /// Performs forward insertion for regular lower triangular matrix
        /// and right side b, such that the solution is saved right within b.
        /// The matrix is not changed.
        /// <param name="b">Vector of height n, if matrix is n by n.</param>
        public void ForwardInsertion(Matrics b)
        {
            if (!this.IsLowerTriangular())
                throw new InvalidOperationException("Cannot perform forward insertion for matrix not being lower triangular.");

            if (/*this.Determinant*/this.DiagProd() == 0)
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
        public void BackwardInsertion(Matrics b)
        {
            if (!this.IsUpperTriangular())
                throw new InvalidOperationException("Cannot perform backward insertion for matrix not being upper triangular.");

            if (/*this.Determinant*/this.DiagProd() == 0)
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
        
       

        #endregion

        #region Numbers


        #endregion

        #region Checks        
        /// Matrix is normal, iff A*A^H = A^H*A, where A is the conjugated transposed of A.        
        public bool IsNormal()=> (this * this.ConjTranspose() == this.ConjTranspose() * this);
                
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
        public bool IsSPD()=> this.IsSymmetricPositiveDefinite();
                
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

            Matrics[] y = new Matrics[n + 1];
            for (int i = 0; i <= n; i++)
                y[i] = Matrics.Zeros(n, 1);

            y[1] = this.Column(1);

            Matrics xk; // to buffer this.Column(k)
            Matrics buf;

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
        public int VectorLength() => (columnCount > 1 && rowCount > 1)? 0 : Math.Max(columnCount, rowCount);
                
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
        public override bool Equals(object obj) => obj.ToString() == this.ToString();
        public override int GetHashCode() => -1;
        public static bool operator ==(Matrics A, Matrics B)
        {
            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                return false;

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    if (A[i, j] != B[i, j]) return false;                
            
            return true;
        }
        public static bool operator !=(Matrics A, Matrics B) => !(A == B);
        public static Matrics operator +(Matrics A, Matrics B)
        {
            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    A[i, j] += B[i, j];              
            
            return A;
        }
        public static Matrics operator -(Matrics A, Matrics B)
        {
            if (A.RowCount != B.RowCount || A.ColumnCount != B.ColumnCount)
                throw new ArgumentException("Matrices must be of the same dimension.");

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    A[i, j] -= B[i, j];               
            
            return A;
        }
        public static Matrics operator -(Matrics A)
        {
            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    A[i, j] = -A[i, j];                
            
            return A;
        }
        public static Matrics operator *(Matrics A, Matrics B)
        {
            if (A.ColumnCount != B.RowCount)
                throw new ArgumentException("Inner matrix dimensions must agree.");

            Matrics C = new Matrics(A.RowCount, B.ColumnCount);

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= B.ColumnCount; j++)                
                    C[i, j] = Dot(A.Row(i), B.Column(j));
                
            return C;

        }
        public static Matrics operator *(Matrics A, Complex x)
        {
            Matrics B = new Matrics(A.rowCount, A.columnCount);

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    B[i, j] = A[i, j] * x;                
            
            return B;
        }

        public static Matrics operator *(Complex x, Matrics A)
        {
            Matrics B = new Matrics(A.RowCount, A.ColumnCount);

            for (int i = 1; i <= A.RowCount; i++)            
                for (int j = 1; j <= A.ColumnCount; j++)                
                    B[i, j] = A[i, j] * x;                
            
            return B;
        }
        public static Matrics operator *(Matrics A, double x) => (new Complex(x)) * A;
        public static Matrics operator *(double x, Matrics A) => (new Complex(x)) * A;
        public static Matrics operator /(Matrics A, Complex x) => (1 / x) * A;
        public static Matrics operator /(Matrics A, double x) => (new Complex(1 / x)) * A;
        public static Matrics operator ^(Matrics A, int k)
        {
            if (k < 0)
                if (A.IsSquare())
                    return A.InverseLeverrier() ^ (-k);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 0)
                if (A.IsSquare())
                    return Matrics.Identity(A.RowCount);
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
            else if (k == 1)
                if (A.IsSquare())
                    return A;
                else throw new InvalidOperationException("Cannot take non-square matrix to the power of one.");
            else
            {
                Matrics M = A;
                for (int i = 1; i < k; i++)                
                    M *= A;
                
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
                        this.Values.Add(new ArrayList(columnCount));

                        // ...with Cols columns
                        for (int t = 0; t < columnCount; t++)
                        {
                            ((ArrayList)Values[rowCount + k]).Add(Complex.Zero);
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
                            ((ArrayList)Values[k]).Add(Complex.Zero);
                        }
                    }

                    columnCount = j;
                }

                ((ArrayList)Values[i - 1])[j - 1] = value;
                //this.Values[i - 1, j - 1] = value; 
            }
            get
            {
                if (i > 0 && i <= rowCount && j > 0 && j <= columnCount)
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

                    return (Complex)(((ArrayList)Values[i - 1])[j - 1]);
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
                            ((ArrayList)Values[0]).Add(Complex.Zero);

                        columnCount = i;
                    }

                    ((ArrayList)Values[0])[i - 1] = value;
                }
                else if (columnCount == 1)
                {
                    // column vector

                    if (i > rowCount)
                    {
                        // dynamically add i-Rows new rows...
                        for (int k = 0; k < i - rowCount; k++)
                        {
                            this.Values.Add(new ArrayList(columnCount));

                            // ...with one column each
                            ((ArrayList)Values[rowCount + k]).Add(Complex.Zero);
                        }

                        rowCount = i; // ha!
                    }

                    ((ArrayList)Values[i - 1])[0] = value;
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


                if (this.RowCount == 1) // row vector
                    return (Complex)(((ArrayList)Values[0])[i - 1]);
                else if (this.ColumnCount == 1) // coumn vector
                    return (Complex)(((ArrayList)Values[i - 1])[0]);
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


    }

  
}
