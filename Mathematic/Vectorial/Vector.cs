using Mathematic.Matricial;
using Mathematic.Stochastical.RandomVariables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Mathematic.Vectorial
{
    public enum VectorType
    {
        Row,
        Column
    }

    public class Vector
    {
        public double[] _vector = null;

        private bool _asMatrixRef;
        private double[][] _matrix = null;
        private int _staticIdx = -1;
        public int Length
        {
            get
            {
                if (!_asMatrixRef)
                    return _vector.Length;
                else
                    return _matrix.Length;
            }
        }

        /*
        public double Cosine(double[] x, double[] y)
        {
            return (double)1 - (x.Dot(y) / (x.Norm() * y.Norm()));
        }*/

        public double Min() => VectorExtensions.MinIndex(_vector.ToList());
        public double Max() => VectorExtensions.MaxIndex(_vector.ToList());


        #region Constructor
        /// <summary>
        /// this is when the values are actually referencing
        /// a vector in an existing matrix
        /// </summary>
        /// <param name="m">private matrix vals</param>
        /// <param name="idx">static col reference</param>
        internal Vector(double[][] m, int idx)
        {
            _asMatrixRef = true;
            _matrix = m;
            _staticIdx = idx;
        }

        private Vector()
        {

        }

        public Vector(int n)
        {
            _asMatrixRef = false;
            _vector = new double[n];
            for (int i = 0; i < n; i++)
                _vector[i] = 0;
        }

        public Vector(double[] contents)
        {
            _asMatrixRef = false;
            _vector = contents;
        }
        #endregion

        #region Static func
        public static Vector Exp(Vector v)
        {
            return Calc(v, d => Math.Exp(d));
        }

        public static Vector Log(Vector v)
        {
            return Calc(v, d => Math.Log(d));
        }

        public static Vector Calc(Vector v, Func<double, double> f)
        {
            var result = v.Copy();
            for (int i = 0; i < v.Length; i++)
                result[i] = f(result[i]);
            return result;
        }

        internal static int DotProduct(Vector docVector, Vector queryVector)
        {
            throw new NotImplementedException();
        }

        public static double Sum(Vector v)
        {
            return v.Sum();
        }

        public static Vector Ones(int n)
        {
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = 1;

            return new Vector(x);
        }

        public static Vector Zeros(int n)
        {
            return new Vector(n);
        }

        public static Vector Rand(int n)
        {
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = MLRandom.GetUniform();

            return new Vector(x);
        }

        public static Vector NormRand(int n, double mean = 0, double stdDev = 1, int precision = -1)
        {
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
            {
                if (precision > -1)
                    x[i] =Math.Round(MLRandom.GetNormal(mean, stdDev), precision);
                else
                    x[i] = MLRandom.GetNormal(mean, stdDev);
            }

            return new Vector(x);
        }

        public static double Dot(Vector one, Vector two)
        {
            if (one.Length != two.Length)
                throw new InvalidOperationException("Dimensions do not match!");

            double total = 0;
            for (int i = 0; i < one.Length; i++)
                total += one[i] * two[i];
            return total;
        }

        public static double Norm(Vector one)
        {
            return Math.Sqrt(Vector.Dot(one, one));
        }

        public static double NormDiff(Vector one, Vector two) => Norm(one - two);

        public static double LpNormDiff(Vector one, Vector two, int p) => LpNorm(one - two, p);

        public static double LpNorm(Vector x, int p)
        {
            if (p < 1) throw new InvalidOperationException("p must be greater than 0");
            double value = 0;
            if (p == 1)
            {
                for (int i = 0; i < x.Length; i++)
                    value += Math.Abs(x[i]);

                return value;
            }
            else if (p == int.MaxValue)
            {
                for (int i = 0; i < x.Length; i++)
                    if (Math.Abs(x[i]) > value)
                        value = Math.Abs(x[i]);

                return value;
            }
            else
            {
                for (int i = 0; i < x.Length; i++)
                    value += Math.Pow(Math.Abs(x[i]), p);

                return Math.Pow(value, 1 / (double)p);
            }
        }

        public static double CosineSimilarity(Vector A, Vector B)
        {
            return Vector.Dot(A, B) / (A.Norm() * B.Norm());
        }
        /*
        public static Matrix Diag(Vector v)
        {
            Matrix m = Matrix.Zeros(v.Length);
            for (int i = 0; i < v.Length; i++)
                m[i, i] = v[i];
            return m;
        }*/

        public static Vector Round(Vector v, int decimals = 0)
        {
            for (int i = 0; i < v.Length; i++)
                v[i] = Math.Round(v[i], decimals);
            return v;
        }

        public static Vector Combine(params Vector[] v)
        {
            if (v.Length == 0)
                throw new InvalidOperationException("Need to specify vectors to combine!");

            if (v.Length == 1)
                return v[0];

            int size = 0;
            for (int i = 0; i < v.Length; i++)
                size += v[i].Length;

            Vector r = new Vector(size);
            int z = -1;
            for (int i = 0; i < v.Length; i++)
                for (int j = 0; j < v[i].Length; j++)
                    r[++z] = v[i][j];

            return r;
        }    

        public Vector Copy()
        {
            var v = new Vector(Length);
            for (int i = 0; i < Length; i++)
                v[i] = this[i];
            return v;
        }

        public void Zeros()
        {
            for (int i = 0; i < Length; i++)
                this[i] = 0;
        }

        public static Vector Range(int s, int e = -1)
        {
            if (e > 0)
            {
                Vector v = Vector.Zeros(e - s);
                for (int i = s; i < e; i++)
                    v[i - s] = i;
                return v;
            }
            else
            {
                Vector v = Vector.Zeros(s);
                for (int i = 0; i < s; i++)
                    v[i] = i;
                return v;
            }
        }
        #endregion

        #region Dynamic funcs




        #region Operators
        public static implicit operator double[] (Vector v) => v.ToArray();

        public static implicit operator Vector(double[] array) => new Vector(array);

        public static implicit operator Vector(int[] array)
        {
            Vector vector = new Vector
            {
                _asMatrixRef = false,
                _vector = new double[array.Length]
            };

            for (int i = 0; i < array.Length; i++)
                vector._vector[i] = array[i];

            return vector;
        }

        public static implicit operator Vector(float[] array)
        {
            Vector vector = new Vector
            {
                _asMatrixRef = false,
                _vector = new double[array.Length]
            };

            for (int i = 0; i < array.Length; i++)
                vector._vector[i] = array[i];

            return vector;
        }

        public static bool operator ==(Vector one, Vector two) =>
            (object.ReferenceEquals(one, null) && object.ReferenceEquals(two, null) || one.Equals(two));

        public static bool operator !=(Vector one, Vector two) => !one.Equals(two);

        public static Vector operator -(Vector one, Vector two)
        {
            if (one.Length != two.Length)
                throw new InvalidOperationException("Dimensions do not match!");

            Vector result = one.Copy();
            for (int i = 0; i < result.Length; i++)
                result[i] -= two[i];

            return result;
        }

        public static Vector operator -(Vector v, double s)
        {
            for (int i = 0; i < v.Length; i++)
                v[i] -= s;

            return v;
        }

        public static Vector operator -(double s, Vector v) => v - s;

        public static Vector operator +(Vector one, Vector two)
        {
            if (one.Length != two.Length)
                throw new InvalidOperationException("Dimensions do not match!");

            Vector result = one.Copy();
            for (int i = 0; i < result.Length; i++)
                result[i] += two[i];

            return result;
        }

        public static Vector operator +(Vector v, double s)
        {
            for (int i = 0; i < v.Length; i++)
                v[i] += s;

            return v;
        }

        public static Vector operator +(double s, Vector v) => v + s;

        public static Vector operator -(Vector one)
        {
            Vector result = one.Copy();
            for (int i = 0; i < result.Length; i++)
                result[i] *= -1;

            return result;
        }

        public static Vector operator *(Vector one, Vector two)
        {
            if (one.Length != two.Length)
                throw new InvalidOperationException("Dimensions do not match!");
            var result = one.Copy();
            for (int i = 0; i < one.Length; i++)
                result[i] *= two[i];
            return result;
        }

        public static Vector operator *(Vector one, double two)
        {
            Vector result = one.Copy();
            for (int i = 0; i < one.Length; i++)
                result[i] *= two;
            return result;
        }

        public static Vector operator *(Vector one, int two)
        {
            Vector result = one.Copy();
            for (int i = 0; i < one.Length; i++)
                result[i] *= two;
            return result;
        }

        public static Vector operator *(double one, Vector two) => two * one;

        public static Vector operator /(Vector one, double two)
        {
            Vector result = one.Copy();
            for (int i = 0; i < one.Length; i++)
                result[i] /= two;
            return result;
        }

        public static Vector operator /(Vector one, int two)
        {
            Vector result = one.Copy();
            for (int i = 0; i < one.Length; i++)
                result[i] /= two;

            return result;
        }

        public static Vector operator ^(Vector one, double power) => one.Each(d => Math.Pow(d, power));

        public static readonly Vector Empty = new[] { 0 };
        #endregion
        
        #region Operation
        internal int MaxIndex(int startAt)
        {
            int idx = startAt;
            double val = 0;
            for (int i = startAt; i < Length; i++)
            {
                if (val < this[i])
                {
                    idx = i;
                    val = this[i];
                }
            }

            return idx;
        }
        public double Sum()
        {
            double sum = 0;
            for (int i = 0; i < Length; i++)
                sum += this[i];
            return sum;
        }

        public double Sum(Func<int, double, bool> f)
        {
            double total = 0;
            for (int i = 0; i < Length; i++)
                if (f(i, this[i]))
                    total += this[i];
            return total;
        }

        public double Sum(Func<int, bool> f)
        {
            double total = 0;
            for (int i = 0; i < Length; i++)
                if (f(i))
                    total += this[i];
            return total;
        }

        public double Sum(Func<double, bool> f)
        {
            double total = 0;
            for (int i = 0; i < Length; i++)
                if (f(this[i]))
                    total += this[i];
            return total;
        }


        #endregion

        #region Overraide
        public override int GetHashCode()
        {
            return _vector.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            if (obj is Vector)
            {
                var m = obj as Vector;
                if (Length != m.Length)
                    return false;

                for (int i = 0; i < Length; i++)
                    if (this[i] != m[i])
                        return false;

                return true;
            }
            else
                return false;
        }
        #endregion

        #region Convert
        public double[] ToArray()
        {
            return _vector;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < Length; i++)
            {
                sb.Append(this[i]);
                if (i < Length - 1)
                    sb.Append(", ");
            }
            sb.Append("]");
            return sb.ToString();
        }/*
        public Matrix ToMatrix() => ToMatrix(VectorType.Row);

        public Matrix ToMatrix(VectorType t)
        {
            if (t == VectorType.Row)
            {
                var m = new Matrix(1, Length);
                for (int j = 0; j < Length; j++)
                    m[0, j] = this[j];

                return m;
            }
            else
            {
                var m = new Matrix(Length, 1);
                for (int i = 0; i < Length; i++)
                    m[i, 0] = this[i];

                return m;
            }
        }*/



        #endregion

        #region Create
        #endregion

        #region Show
        public static void VecShow(double[] vec, int dec, int wid)
        {
            for (int i = 0; i < vec.Length; ++i)
                Console.Write(vec[i].ToString("F" + dec).PadLeft(wid));
            Console.WriteLine("");
        }
        #endregion

        #region Replace
        #endregion

        #region Add
        #endregion

        #region Get
        #endregion

        #region Set
        #endregion


        #region Xml Serialization
        public XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(XmlReader reader)
        {
            reader.MoveToContent();

            int size = int.Parse(reader.GetAttribute("size"));

            reader.ReadStartElement();

            if (size > 0)
            {
                _asMatrixRef = false;
                _vector = new double[size];
                for (int i = 0; i < size; i++)
                    _vector[i] = double.Parse(reader.ReadElementString("e"));
            }
            else
                throw new InvalidOperationException("Invalid vector size in XML!");

            reader.ReadEndElement();
        }

        public void WriteXml(XmlWriter writer)
        {
            if (_asMatrixRef)
                throw new InvalidOperationException("Cannot serialize a vector that is a matrix reference!");

            writer.WriteAttributeString("size", _vector.Length.ToString());
            for (int i = 0; i < _vector.Length; i++)
            {
                writer.WriteStartElement("e");
                writer.WriteValue(_vector[i]);
                writer.WriteEndElement();
            }
        }
        #endregion

        


        public double this[Predicate<double> f]
        {
            set
            {
                for (int i = 0; i < Length; i++)
                    if (f(this[i]))
                        this[i] = value;
            }
        }

        public double this[IEnumerable<int> slice]
        {
            set
            {
                foreach (int i in slice)
                    this[i] = value;
            }
        }

        public double this[int i]
        {
            get
            {
                if (!_asMatrixRef)
                    return _vector[i];
                else
                    return _matrix[i][_staticIdx];
            }
            set
            {
                if (!_asMatrixRef)
                    _vector[i] = value;
                else
                    _matrix[i][_staticIdx] = value;
            }
        }
         
        public IEnumerator<double> GetEnumerator()
        {
            for (int i = 0; i < Length; i++)
                yield return this[i];
        }

        internal object Distinct()
        {
            throw new NotImplementedException();
        }

        internal object Where(Func<object, bool> p)
        {
            throw new NotImplementedException();
        }

        private bool Cointains(double v)
        {
            bool found = false;
            int i = 0;
            while (i <= this.Length || found == true) i++;
            return found;
        }

        internal Vector Intersect(Vector y)
        {
            double[] buf = new double[Length + y.Length];
            for (int i = 0; i < y.Length; i++)
                if(this.Cointains(y[i])==true)
                    buf[i] = this[i];
            return new Vector(buf);
        }

        internal Vector Union(Vector y)
        {
            double[] buf = new double[Length+y.Length];
            for (int i = 0; i < Length; i++)
                buf[i] = this[i];
            for (int i = 0; i < Length; i++)
                buf[Length + i] = y[i];
            return new Vector(buf);
        }

        #endregion
    }

    public static class VectorExtensions
    {
        public static Vector Each(this Vector v, Func<double, double> transform)
        {
            for (int i = 0; i < v.Length; i++)
                v[i] = transform(v[i]);
            return v;
        }

        public static Vector ToVector(this double[] array)
        {
            return new Vector(array);
        }

        public static double[] ToVector(int card, double var)
        {
            double[] output = new double[] { };
            for (int i = 0; i <= card; i++)
                output[i] = var;
                return output;
        }/*
        public static Matrix ToMatrix(this IEnumerable<Vector> source)
        {
            var c = source.Count();
            if (c == 0)
                throw new InvalidOperationException("Cannot create matrix from an empty set.");

            Matrix m = new Matrix(c, source.First().Length);
            var i = 0;
            foreach (var v in source)
            {
                m[i, VectorType.Row] = v;
                i++;
            }

            return m;
        }

        public static Matrix ToMatrix(this IEnumerable<double[]> e) => new Matrix(e.ToArray());

        public static Matrix Diag(this Vector v) => Vector.Diag(v);*/

        public static double Norm(this Vector v) => Vector.Norm(v);

        public static double LpNorm(this Vector v, int p) => Vector.LpNorm(v, p);

        public static Vector Sum(this IEnumerable<Vector> source) => source.Aggregate((s, n) => s += n);

        public static Vector Mean(this IEnumerable<Vector> source)
        {
            var c = source.Count();
            if (c == 0)
                throw new InvalidOperationException("Cannot compute average of an empty set.");

            return source.Sum() / c;
        }

        public static double Mean(this Vector source)
        {
            if (source.Length == 0)
                throw new InvalidOperationException("Cannot compute average of an empty vector.");

            return source.Sum() / source.Length;
        }
        /*
        public static double Mode(this Vector source)
        {
            var q = from i in source
                    group i by i into g
                    select new
                    {
                        key = g.Key,
                        count = source.Where(d => d == g.Key).Count()
                    };

            double mode = -1;
            var count = -1;
            foreach (var item in q)
            {
                if (item.count > count)
                {
                    count = item.count;
                    mode = item.key;
                }
            }

            return mode;
        } 
        public static Matrix Stats(this Vector x)
        {
            return (from i in x.Distinct()
                    let q = (from j in x
                             where j == i
                             select j).Count()
                    select new[] { i, q, q / (double)x.Length })
                     .ToMatrix();
        }
        */
        public static Vector Expand(this Vector source, int n) => Vector.Combine(source, new Vector(n));

        public static Vector Expand(this Vector source, Vector s) => Vector.Combine(source, s);

        public static int MinIndex(this IEnumerable<double> source)
        {
            double minValue = double.MaxValue;
            int minIndex = -1;
            int index = -1;
            foreach (double x in source)
            {
                index++;
                if (x < minValue)
                {
                    minValue = x;
                    minIndex = index;
                }
            }

            return minIndex;
        }

        public static int MaxIndex(this IEnumerable<double> source)
        {
            double maxValue = double.MinValue;
            int maxIndex = -1;
            int index = -1;
            foreach (double x in source)
            {
                index++;
                if (x > maxValue)
                {
                    maxValue = x;
                    maxIndex = index;
                }
            }

            return maxIndex;
        }

        public static int MaxIndex(this IEnumerable<double> source, Func<int, double, bool> predicate)
        {
            double maxValue = double.MinValue;
            int maxIndex = -1;
            int index = -1;
            foreach (double x in source)
            {
                index++;
                if (x > maxValue && predicate(index, x))
                {
                    maxValue = x;
                    maxIndex = index;
                }
            }

            return maxIndex;
        }

        public static IEnumerable<int> Top(this Vector source, int n)
        {
            if (source.Length < n)
                throw new InvalidOperationException(string.Format("Cannot get top {0} from a {1} length vector", n, source.Length));

            Dictionary<int, double> hash = new Dictionary<int, double>(n);
            for (int i = 0; i < source.Length; i++)
            {
                if (hash.Count < n)
                    hash.Add(i, source[i]);
                else
                {
                    if (hash.Values.Any(d => source[i] > d))
                    {
                        var idx = (from k in hash.Keys
                                   orderby hash[k] ascending
                                   select k).First();
                        hash.Remove(idx);
                        hash.Add(i, source[i]);
                    }
                }
            }

            return hash.Keys.OrderBy(i => i);
        }

        public static IEnumerable<int> TopReverse(this Vector source, int n)
        {
            if (source.Length < n)
                throw new InvalidOperationException(string.Format("Cannot get top {0} from a {1} length vector", n, source.Length));

            Dictionary<int, double> hash = new Dictionary<int, double>(n);
            for (int i = source.Length - 1; i > -1; i--)
            {
                if (hash.Count < n)
                    hash.Add(i, source[i]);
                else
                {
                    if (hash.Values.Any(d => source[i] > d))
                    {
                        var idx = (from k in hash.Keys
                                   orderby hash[k] ascending
                                   select k).First();

                        hash.Remove(idx);
                        hash.Add(i, source[i]);
                    }
                }
            }

            return hash.Keys.OrderByDescending(i => i);
        }


        public static IEnumerable<int> Indices(this IEnumerable<double> source, Func<double, bool> f)
        {
            int i = -1;
            foreach (var item in source)
            {
                ++i;
                if (f(item))
                    yield return i;
            }
        }

        public static Vector Round(this Vector v, int decimals = 0)
        {
            return Vector.Round(v, decimals);
        }

        public static Vector Slice(this Vector v, IEnumerable<int> indices)
        {
            Vector n = new Vector(indices.Count());
            int i = -1;
            foreach (var j in indices)
            {
                ++i;
                n[i] = v[j];
            }
            return n;
        }

        public static double Dot(this Vector v, Vector x) => Vector.Dot(v, x);

        public static Vector Segment(this Vector v, int segments = 2)
        {
            if (segments < 2)
                throw new InvalidOperationException("Invalid Segment Length, must > 1");

            var max = v.Max();
            var min = v.Min();

            var range = (max - min) / segments;

            Vector r = Vector.Zeros(segments + 1);
            r[0] = min;
            for (int i = 1; i <= segments; i++)
                r[i] = r[i - 1] + range;

            return r;
        }

        public static IEnumerable<double> Generate(this IEnumerable<double> seq, Func<double, double> gen)
        {
            foreach (double item in seq)
                yield return gen(item);
        }

        public static Vector ToVector(this IEnumerable<double> seq)
        {
            Vector v = Vector.Zeros(seq.Count());
            int i = -1;
            foreach (double item in seq)
                v[++i] = item;
            return v;
        }

        public static Vector ToVector(this IEnumerable<int> seq)
        {
            Vector v = Vector.Zeros(seq.Count());
            int i = -1;
            foreach (double item in seq)
                v[++i] = (double)item;
            return v;
        }

        public static int First(this Vector v, Func<int, double, bool> predicate)
        {
            for (int i = 0; i < v.Length; i++)
            {
                if (predicate(i, v[i]))
                    return i;
            }

            return -1;
        }

        public static int Last(this Vector v, Func<int, double, bool> predicate)
        {
            for (int i = v.Length - 1; i >= 0; i--)
            {
                if (predicate(i, v[i]))
                    return i;
            }

            return -1;
        }

     
    }


}