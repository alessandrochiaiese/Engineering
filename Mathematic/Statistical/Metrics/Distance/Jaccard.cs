using Mathematic.Vectorial;
using System.Linq;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Jaccard
    {
        public double output = 0;
        public Jaccard(Vector x, Vector y)
        {
            double union = x.Union(y).Length;
            double inter = x.Intersect(y).Length;
            output = (union - inter) / union;
        }
        public Jaccard(double[] x, double[] y)
        {
            double union = x.Union(y).Count();
            double inter = x.Intersect(y).Count();
            output =(union - inter) / union;
        }
    }
}
