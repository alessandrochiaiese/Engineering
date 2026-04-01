using Mathematic.Vectorial;
using System;

namespace Mathematic.Statistical.Metrics.Coefficient
{
    public class Tanimoto
    {
        double output = 0;
        public Tanimoto(Vector x, Vector y)
        {
            double dot = x.Dot(y);
            output = dot / (Math.Pow(x.Norm(), 2) + Math.Pow(y.Norm(), 2) - dot);
        }
    }
}
