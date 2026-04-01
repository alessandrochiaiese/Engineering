using Mathematic.Vectorial;
using System.Linq;

namespace Mathematic.Statistical.Metrics.Similarity
{
    public sealed class JaccardSimilarity
    {
        public double Compute(Vector x, Vector y)
        {
            double union = x.Union(y).Length;
            double inter = x.Intersect(y).Length;
            return inter / union;
        }
    }
}
