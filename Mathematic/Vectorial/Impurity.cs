using System;
using System.Collections.Generic;
using System.Linq;

namespace Mathematic.Vectorial
{
    public enum ImpurityType
    {
        Entropy,
        Gini,
        Error
    }

    public abstract class Impurity
    {
        public double[] SplitValues { get; set; }
        internal Vector _x;
        internal Vector _y;
        internal bool _conditional;
        internal int _width;

        public int Width
        {
            get
            {
                return _width;
            }
        }

        private double _value = -1;
        public double Value
        {
            get
            {
                if (_value == -1)
                    // single item 
                    if (!_conditional)
                        _value = Calculate(_x);
                    else
                        _value = CalculateConditional(_y, _x);

                return _value;
            }
        }

        internal abstract double Calculate(Vector x);

        internal double CalculateConditional(Vector y, Vector x)
        {
            if (x == null && y == null)
                throw new InvalidOperationException("x and y do not exist!");

            var values = x.Distinct();
            var valueCount = values.Count();
            double result = 0;

            // binary split
            if (Width == 2)
            {
                // do binary split based on mean
                var mean = x.Mean();
                var ltSlice = y.Slice(x.Indices(d => d < mean));
                var gtSlice = y.Slice(x.Indices(d => d >= mean));

                var lh = Calculate(ltSlice);
                var rh = Calculate(gtSlice);

                result = (0.5 * lh) + (0.5 * rh);
                SplitValues = new double[] { x.Min(), mean, x.Max() + 1 };
            }
            // if valueCount has more values than
            // width allows, segment out data to
            // fit width
            else if (valueCount > Width)
            {
                double p = 0;
                double h = 0;
                // create segmentation
                // should really consider
                // some kind of distribution
                // for doing segmentation..
                SplitValues = x.Segment(Width);
                // for convenience ;)
                SplitValues[SplitValues.Length - 1] += 1;
                for (int i = 1; i < SplitValues.Length; i++)
                {
                    // get slice
                    var s = x.Indices(d => d >= SplitValues[i - 1] && d < SplitValues[i]);

                    // probability of slice
                    p = s.Count() / (double)x.Length;

                    // Impurity (y | x_i)
                    h = Calculate(y.Slice(s));

                    // sum up
                    result += p * h;
                }
            }
            // otherwise perform regular counting 
            // exercises to find cond entropy
            else
            {
                double p = 0;
                double h = 0;
                // says there is no width
                // since deterministic
                // slice values
                _width = 0;
                SplitValues = new double[valueCount];
                int k = -1;
                // each disting x value
                foreach (var i in values)
                {
                    SplitValues[++k] = i;

                    // get slice
                    var s = x.Indices(d => d == i);

                    // probability of x_i
                    p = s.Count() / (double)x.Length;

                    // Impurity (y | x_i)
                    h = Calculate(y.Slice(s));

                    // sum up
                    result += p * h;
                }
            }

            return result;
        }

        private double _gain = -1;
        public double Gain()
        {
            if (_x == null && _y == null)
                throw new InvalidOperationException("x and y do not exist!");

            if (_gain == -1)
                _gain = Calculate(_y) - CalculateConditional(_y, _x);

            return _gain;
        }

        private double _relGain = -1;
        public double RelativeGain()
        {
            if (_x == null && _y == null)
                throw new InvalidOperationException("x and y do not exist!");

            if (_relGain == -1)
            {
                var h_yx = CalculateConditional(_y, _x);
                var h_y = Calculate(_y);

                _relGain = (h_y - h_yx) / h_y;
            }

            return _relGain;
        }

        public double GiniImpurity(int[] dataY, List<int> rows, int numClasses)
        {
            // Gini impurity
            // dataY is all Y (class) values; rows tells which ones to analyze

            if (rows.Count == 0) return 0.0;

            int[] counts = new int[numClasses];  // counts for each of the classes
            double[] probs = new double[numClasses];  // frequency each class
            for (int i = 0; i < rows.Count; ++i)
            {
                int idx = rows[i];  // pts into refY
                int c = dataY[idx];  // class
                ++counts[c];
            }

            for (int c = 0; c < numClasses; ++c)
                if (counts[c] == 0) probs[c] = 0.0;
                else probs[c] = (counts[c] * 1.0) / rows.Count;

            double sum = 0.0;
            for (int c = 0; c < numClasses; ++c)
                sum += probs[c] * probs[c];

            return 1.0 - sum;
        }
        public double MeanImpurity(int[] dataY, List<int> rows1, List<int> rows2, int numClasses)
        {
            if (rows1.Count == 0 && rows2.Count == 0)
                return 0.0;

            double imp1 = GiniImpurity(dataY, rows1, numClasses); // 0.0 if rows Count is 0
            double imp2 = GiniImpurity(dataY, rows2, numClasses);
            int count1 = rows1.Count;
            int count2 = rows2.Count;
            double wt1 = (count1 * 1.0) / (count1 + count2);
            double wt2 = (count2 * 1.0) / (count1 + count2);
            double result = (wt1 * imp1) + (wt2 * imp2);
            return result;
        }
    }

    public static class ImpurityExtensions
    {
        public static Entropy Given(this Entropy e, Vector x)
        {
            if (e._x != null)
                return new Entropy { _x = x, _y = e._x, _conditional = true };
            else
                throw new InvalidOperationException("Cannot Invoke Given Clause Given Empty Operand!");
        }

        public static Entropy WithWidth(this Entropy e, int width)
        {
            e._width = width;
            return e;
        }

        public static Gini Given(this Gini e, Vector x)
        {
            if (e._x != null)
                return new Gini { _x = x, _y = e._x, _conditional = true };
            else
                throw new InvalidOperationException("Cannot Invoke Given Clause Given Empty Operand!");
        }

        public static Gini WithWidth(this Gini e, int width)
        {
            e._width = width;
            return e;
        }

        public static Error Given(this Error e, Vector x)
        {
            if (e._x != null)
                return new Error { _x = x, _y = e._x, _conditional = true };
            else
                throw new InvalidOperationException("Cannot Invoke Given Clause Given Empty Operand!");
        }

        public static Error WithWidth(this Error e, int width)
        {
            e._width = width;
            return e;
        }
    }

}
