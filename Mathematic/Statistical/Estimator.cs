using System;
using System.Collections.Generic;
using System.Linq;
namespace Mathematic.Statistical
{
    public class Estimator
    {
        public double[] frabsolut = new double[] { };
        public double[] frnatural;
        public double[] frcumulative;
        public double[] frlogarithm;
        public double[] fraugmented;
        public bool[] frboolean;
        public double[] frlogave;

        public double mean_arithmetic = new double();
        public double mean_geometric = new double();

        public double[] scostament = new double[] { };
        public double standard_deviation = new double();
        public double standard_deviation_correct = new double();

        public Estimator() { }
        public Estimator(double[] vector)
        {
            this.frabsolut = vector;
            this.frnatural = GetFrequencyNatural(this.frnatural);
            this.frcumulative = GetFrequencyCumulative(this.frnatural);
            this.frlogarithm = GetFrequencyLogarithm(this.frnatural);
            this.fraugmented = GetFrequencyAugmented(this.frnatural);
            this.frboolean = GetFrequencyBoolean(this.frnatural);
            this.frlogave = GetFrequencyLogAve(this.frnatural);

            this.mean_arithmetic = GetMeansArithmetic(this.frnatural);
            this.mean_geometric = GetMeansGeometric(this.frnatural);

            this.scostament = GetScostament(this.frnatural);
            this.standard_deviation = GetStandardDeviation(this.scostament);
            this.standard_deviation_correct = GetStandardDeviationCorrect(this.scostament);
        }
        public int[] GetWordCountin(string[] wdoc)
        {
            int[] counting = new int[] { };

            return counting;
        }

        public double[] GetFrequencyNatural(double[] counting)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (double s in counting)
                sum += s;
            foreach (double s in counting)
                fr = new double[] { s / sum };

            return fr;
        }
        public double[] GetFrequencyCumulative(double[] frnatural)
        {
            double[] fr = new double[] { };
            double sum = new double();
            foreach (double ro in frnatural)
            {
                sum += ro;
                fr = new double[] { sum };
            }
            return fr;
        }
        public double[] GetFrequencyLogarithm(double[] frnatural)
        {
            double[] fr = new double[] { };
            foreach (double ro in frnatural)
                fr = new double[] { 1 + Math.Log(ro) };
            return fr;
        }
        public double[] GetFrequencyAugmented(double[] frnatural)
        {
            double[] fr = new double[] { };
            double maxtf = 0;

            foreach (double ro in frnatural)
                if (ro > maxtf) maxtf = ro;

            foreach (double ro in frnatural)
                fr = new double[] { 0.5 + ((0.5 * ro) / (maxtf)) };

            return fr;
        }
        public bool[] GetFrequencyBoolean(double[] frnatural)
        {
            bool[] fr = new bool[] { };
            foreach (double ro in frnatural)
                if (ro > 0)
                    fr = new bool[] { true };
                else
                    fr = new bool[] { false };

            return fr;
        }
        public double[] GetFrequencyLogAve(double[] frnatural)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (double ro in frnatural)
                sum += ro;
            double avg = sum / frnatural.Count();
            foreach (double ro in frnatural)
                fr = new double[] { ((1 + Math.Log(ro)) / (1 + Math.Log(avg))) };

            return fr;
        }

        public double GetMeansArithmetic(double[] vector)
        {
            double mean = new double();
            double sum = new double();
            foreach (double v in vector)
                sum += v;
            return sum / (vector.Count() - 1);
        }
        public double GetMeansGeometric(double[] vector)
        {
            double mean = new double();
            double pro = new double();
            foreach (double v in vector)
                pro *= v;
            return Math.Pow(pro, 1 / vector.Count());
        }

        public double[] GetScostament(double[] vector)
        {
            double[] scostament = new double[] { };
            foreach (double v in vector)
                scostament = new double[] { v - mean_arithmetic };
            return scostament;
        }
        public double GetStandardDeviation(double[] scostament)
        {
            double variance = new double();
            double sum = new double();
            foreach (double v in scostament)
                sum += Math.Pow(v, 2);
            return Math.Sqrt(sum / scostament.Length);
        }
        public double GetStandardDeviationCorrect(double[] scostament)
        {
            double variance = new double();
            double sum = new double();
            foreach (double v in scostament)
                sum += Math.Pow(v, 2);
            return Math.Sqrt(sum / scostament.Length - 1);
        }



        public double Correlation(double[] x, double[] y)
        {
            double sx = StandardDeviation(x);
            double sy = StandardDeviation(y);
            double sum = 0.0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
                sum += x[i] * y[i];

            return (sum - n * Mean(x) * Mean(y)) / ((n - 1) * sx * sy);
        }

        public double Correlation(List<double> xl, List<double> yl) => Correlation(xl.ToArray(), yl.ToArray());

        public double Covariance(double[] x, double[] y)
        {
            double sumx = 0, sumy = 0, sumxy = 0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
            {
                sumx += x[i];
                sumy += y[i];
                sumxy += x[i] * y[i];
            }

            return (sumxy - sumx * sumy / n) / (n - 1);
        }

        public double Covariance(List<double> xl, List<double> yl) => Covariance(xl.ToArray(), yl.ToArray());

        public double FStatistic(double[] x, double[] y) => Variance(x) / Variance(y);

        public double Kurtosis(double[] x)
        {
            double m2 = Moment(x, 2);
            double m4 = Moment(x, 4);

            return m4 / (m2 * m2) - 3.0;
        }

        public double Kurtosis(List<double> list) => Kurtosis(list.ToArray());

        public double KurtosisPop(double[] x)
        {
            int n = x.Length;

            if (n >= 3)
            {
                return (n - 1) * ((n + 1) * Kurtosis(x) + 6) / ((n - 2) * (n - 3));
            }

            return 0;
        }

        public double KurtosisPop(List<double> list) => KurtosisPop(list.ToArray());

        public double Mean(double[] x)
        {
            double sum = 0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
                sum += x[i];

            return sum / n;
        }

        public double Mean(List<double> list) => Mean(list.ToArray());

        public double Max(double[] x)
        {
            double max = double.MinValue;

            for (int i = 0; i < x.Length; i++)
                if (x[i] > max)
                    max = x[i];

            return max;
        }

        public double Max(List<double> list) => Max(list.ToArray());

        public double Min(double[] x)
        {
            double min = double.MaxValue;

            for (int i = 0; i < x.Length; i++)
                if (x[i] < min)
                    min = x[i];

            return min;
        }

        public double Min(List<double> list) => Min(list.ToArray());

        public double Median(double[] x)
        {
            int n = x.Length, n2 = n / 2 - 1;

            if (n % 2 == 1)
                return x[(n + 1) / 2 - 1];

            return 0.5 * (x[n2] + x[n2 + 1]);
        }

        public static double Median(List<double> vals)
        {
            vals = vals.OrderBy(a => a).ToList();
            int mid = vals.Count / 2;
            if (vals.Count % 2 == 1)
            {
                return vals[mid];
            }
            else
            {
                return (vals[mid - 1] + vals[mid]) / 2;
            }
        }

        public double Moment(double[] x, int m)
        {
            double mean = Mean(x), sum = 0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
                sum += Math.Pow(x[i] - mean, m);

            return sum / n;
        }

        public double Moment(List<double> list, int m) => Moment(list.ToArray(), m);

        public double Skewness(double[] x)
        {
            // NIST definition of adjusted Fisher-Pearson
            // coefficient of skewness
            double m3 = Moment(x, 3);
            double sx = StandardDeviation(x);
            int n = x.Length, n1 = n - 1;

            return (Math.Sqrt(n * n1) / n1) * m3 / Math.Pow(sx, 3);
        }

        public double Skewness(List<double> list) => Skewness(list.ToArray());

        public double Variance(double[] x)
        {
            double mean = Mean(x), sumSq = 0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
            {
                double delta = x[i] - mean;

                sumSq += delta * delta;
            }

            return sumSq / (n - 1);
        }

        public double Variance(List<double> list) => Variance(list.ToArray());

        public double StandardDeviation(double[] x) => Math.Sqrt(Variance(x));

        public double StandardDeviation(List<double> list) => Math.Sqrt(Variance(list.ToArray()));

        public double StudenttStatisticIndependent(double[] x, double[] y)
        {
            // equal variances
            double xmean = Mean(x), ymean = Mean(y);
            double xvar = Variance(x), yvar = Variance(y);
            int xn = x.Length, yn = y.Length;
            double sxy = Math.Sqrt(((xn - 1) * xvar + (yn - 1) * yvar) / (xn + yn - 2));
            double denom = Math.Sqrt(xvar / xn + yvar / yn);

            return (xmean - ymean) / denom;
        }

        public double StudenttStatisticIndependent(List<double> xl, List<double> yl) => StudenttStatisticIndependent(xl.ToArray(), yl.ToArray());

        public double WelchtStatistic(double[] x, double[] y, out double df)
        {
            // unequal variances
            double xmean = Mean(x), ymean = Mean(y);
            double xvar = Variance(x), yvar = Variance(y);
            int xn = x.Length, yn = y.Length;
            double xvn = xvar / xn, yvn = yvar / yn;
            double sxy = Math.Sqrt(xvn + yvn);

            df = Math.Pow(xvn + yvn, 2) / (xvn * xvn / (xn - 1) + yvn * yvn / (yn - 1));
            return (xmean - ymean) / sxy;
        }

        public double WelchtStatistic(List<double> xl, List<double> yl, out double df) => WelchtStatistic(xl.ToArray(), yl.ToArray(), out df);

    }

}
