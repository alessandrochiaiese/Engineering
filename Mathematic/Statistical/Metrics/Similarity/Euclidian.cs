using Mathematic.Vectorial;
using System;

namespace Mathematic.Statistical.Metrics.Similarity
{
    public  class EuclidianSimilarity
    {
        public double Compute(Vector x, Vector y)
        {
            return 1 / (1 + (x - y).Norm());
        }
    }
}
