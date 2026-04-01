using System;
using System.Collections.Generic;

namespace MachineLearning.UnsuperevisedLearning.Clustering
{
    public class Discretizer
    {
        private double[] data;
        private int k;
        private double[] means;
        private int[] clustering;
        public Discretizer(double[] rawData)
        {
            double[] sortedRawData = new double[rawData.Length];
            Array.Copy(rawData, sortedRawData, rawData.Length);
            Array.Sort(sortedRawData);
            this.data = GetDistinctValues(sortedRawData);
            this.clustering = new int[data.Length];
            this.k = (int)Math.Sqrt(data.Length); // heuristic
            this.means = new double[k];
            this.Cluster();
        }
        private static double[] GetDistinctValues(double[] array)
        {
            List<double> distinctList = new List<double>();
            distinctList.Add(array[0]);
            for (int i = 0; i < array.Length - 1; ++i)
                if (AreEqual(array[i], array[i + 1]) == false)
                    distinctList.Add(array[i + 1]);
            double[] result = new double[distinctList.Count];
            distinctList.CopyTo(result);
            return result;
        }
        private static bool AreEqual(double x1, double x2)
        {
            if (Math.Abs(x1 - x2) < 0.000001) return true;
            else return false;
        }
        public int Discretize(double x)
        {
            double[] distances = new double[k];
            for (int c = 0; c < k; ++c)
                distances[c] = Distance(x, data[means[c]]);
            return IndexMin(distances);
        }
        public override string ToString() { }
        private void InitializeClustering()
        {
            int[] initialIndexes = GetInitialIndexes();
            for (int di = 0; di < data.Length; ++di)
            {
                int c = InitialCluster(di, initialIndexes);
                clustering[di] = c;
            }
        }
        private int[] GetInitialIndexes()
        {
            int interval = data.Length / k;
            int[] result = new int[k];
            for (int i = 0; i < k; ++i)
                result[i] = interval * (i + 1);
            return result;
        }
        private int InitialCluster(int di, int[] initialIndexes)
        {
            for (int i = 0; i < initialIndexes.Length; ++i)
                if (di < initialIndexes[i])
                    return i;
            return initialIndexes.Length - 1; // Last cluster
        }
        private void Cluster()
        {
            InitializeClustering();
            ComputeMeans();
            bool changed = true; bool success = true;
            int ct = 0;
            int maxCt = data.Length * 10; // Heuristic
            while (changed == true && success == true && ct < maxCt)
            {
                ++ct;
                changed = AssignAll();
                success = ComputeMeans();
            }
        }
        private bool ComputeMeans()
        {
            double[] sums = new double[k];
            int[] counts = new int[k];
            for (int i = 0; i < data.Length; ++i)
            {
                int c = clustering[i]; // Cluster ID
                sums[c] += data[i];
                counts[c]++;
            }
            for (int c = 0; c < sums.Length; ++c)
            {
                if (counts[c] == 0)
                    return false; // fail
                else
                    sums[c] = sums[c] / counts[c];
            }
            sums.CopyTo(this.means, 0);
            return true; // Success
        }
        private bool AssignAll() { }

    }

}
