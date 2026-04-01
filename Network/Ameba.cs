using System;

namespace Network
{
    public class Amoeba
    {
        public int amoebaSize;  // Number of solutions
        public int dim;         // Problem dimension
        public Solution[] solutions;  // Potential solutions (vector + value)
        public double minX;
        public double maxX;
        public double alpha;  // Reflection
        public double beta;   // Contraction
        public double gamma;  // Expansion
        public int maxLoop;   // Limits main solving loop
        public Amoeba(int amoebaSize, int dim, double minX, double maxX, int maxLoop)
        {
            this.amoebaSize = amoebaSize;
            this.dim = dim;
            this.minX = minX; this.maxX = maxX;
            this.alpha = 1.0; this.beta = 0.5; this.gamma = 2.0;
            this.maxLoop = maxLoop;
            this.solutions = new Solution[amoebaSize];
            for (int i = 0; i < solutions.Length; ++i)
                solutions[i] = new Solution(dim, minX, maxX);
            Array.Sort(solutions);
        }
        public Solution Centroid()
        {
            double[] c = new double[dim];
            for (int i = 0; i < amoebaSize - 1; ++i)
                for (int j = 0; j < dim; ++j)
                    c[j] += solutions[i].vector[j];
            // Accumulate sum of each component
            for (int j = 0; j < dim; ++j)
                c[j] = c[j] / (amoebaSize - 1);
            Solution s = new Solution(c);
            return s;
        }
        public Solution Reflected(Solution centroid)
        {
            double[] r = new double[dim];
            double[] worst = this.solutions[amoebaSize - 1].vector;  // Convenience only
            for (int j = 0; j < dim; ++j)
                r[j] = ((1 + alpha) * centroid.vector[j]) - (alpha * worst[j]);
            Solution s = new Solution(r);
            return s;
        }
        public Solution Expanded(Solution reflected, Solution centroid)
        {
            double[] e = new double[dim];
            for (int j = 0; j < dim; ++j)
                e[j] = (gamma * reflected.vector[j]) + ((1 - gamma) * centroid.vector[j]);
            Solution s = new Solution(e);
            return s;
        }
        public Solution Contracted(Solution centroid)
        {
            double[] v = new double[dim];  // Didn't want to reuse 'c' from centroid routine
            double[] worst =
              this.solutions[amoebaSize - 1].vector;  // Convenience only
            for (int j = 0; j < dim; ++j)
                v[j] = (beta * worst[j]) + ((1 - beta) * centroid.vector[j]);
            Solution s = new Solution(v);
            return s;
        }
        public void Shrink()
        {
            for (int i = 1; i < amoebaSize; ++i)  // start at [1]
            {
                for (int j = 0; j < dim; ++j)
                {
                    solutions[i].vector[j] = (solutions[i].vector[j] + solutions[0].vector[j]) / 2.0;
                    solutions[i].value = Solution.ObjectiveFunction(solutions[i].vector, null);
                }
            }
            Array.Sort(solutions);
        } 
        public void ReplaceWorst(Solution newSolution)
        {
            for (int j = 0; j < dim; ++j)
                solutions[amoebaSize - 1].vector[j] = newSolution.vector[j];
            solutions[amoebaSize - 1].value = newSolution.value;
            Array.Sort(solutions);
        }
        public bool IsWorseThanAllButWorst(Solution reflected)
        {
            for (int i = 0; i < amoebaSize - 1; ++i)
            {
                if (reflected.value <= solutions[i].value) // Found worse solution
                    return false;
            }
            return true;
        }
        public Solution Solve()
        {
            int t = 0;  // Loop counter
            while (t < maxLoop)
            {
                ++t;
                Solution centroid = Centroid();
                Solution reflected = Reflected(centroid);
                if (reflected.value < solutions[0].value)
                {
                    Solution expanded = Expanded(reflected, centroid);
                    if (expanded.value < solutions[0].value)
                        ReplaceWorst(expanded);
                    else
                        ReplaceWorst(reflected);
                    continue;
                }
                if (IsWorseThanAllButWorst(reflected) == true)
                {
                    if (reflected.value <= solutions[amoebaSize - 1].value)
                        ReplaceWorst(reflected);
                    Solution contracted = Contracted(centroid);
                    if (contracted.value > solutions[amoebaSize - 1].value)
                        Shrink();
                    else
                        ReplaceWorst(contracted);
                    continue;
                }
                ReplaceWorst(reflected);
            } // loop
            return solutions[0];  // Best solution
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < solutions.Length; ++i)
                s += "[" + i + "] " + solutions[i].ToString() + Environment.NewLine;
            return s;
        }
    }
}
