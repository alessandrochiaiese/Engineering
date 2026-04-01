using System;

namespace Network
{
    public class Solution : IComparable<Solution>
    {
        public double[] vector;
        public double value;
        static Random random = new Random(1);
        public Solution(int dim, double minX, double maxX)
        {
            this.vector = new double[dim];
            for (int i = 0; i < dim; ++i)
                this.vector[i] = (maxX - minX) * random.NextDouble() + minX;
            this.value = ObjectiveFunction(this.vector, null);
        }
        public Solution(double[] vector)
        {
            this.vector = new double[vector.Length];
            Array.Copy(vector, this.vector, vector.Length);
            this.value = ObjectiveFunction(this.vector, null);
        }

        public static double ObjectiveFunction(double[] vector, object dataSource)
        {
            double x = vector[0];
            double y = vector[1];
            return 100.0 * Math.Pow((y - x * x), 2) + Math.Pow(1 - x, 2);
        }
        public int CompareTo(Solution other)
        {
            if (this.value < other.value) return -1;
            else if (this.value > other.value) return 1;
            else return 0;
        }
        public override string ToString()
        {
            string s = "[ ";
            for (int i = 0; i < this.vector.Length; ++i)
            {
                if (vector[i] >= 0.0) s += " ";
                s += vector[i].ToString("F2") + " ";
            }
            s += "]  val = " + this.value.ToString("F4");
            return s;
        }
    }
}
