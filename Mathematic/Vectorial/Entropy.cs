using System;
using System.Linq;

namespace Mathematic.Vectorial
{
    //entropy and error is similar
    public class Entropy : Impurity
    {
        internal Entropy()
        {
            _conditional = false;
            _width = Int16.MaxValue;
        }

        public Entropy(Vector x, Vector y = null, int width = 2)
        {
            _x = x;
            if (y != null)
                _y = y;
            _width = width;
            _conditional = false;
        }

        internal override double Calculate(Vector x)
        {
            if (x == null)
                throw new InvalidOperationException("x does not exist!");

            var px = (from i in x.Distinct()
                      let q = (from j in x
                               where j == i
                               select j).Count()
                      select q / (double)x.Length);

            double imp = (from p in px
                          select -1 * p * Math.Log(p, 2)).Sum();

            // rouding off to 4 sig figs...
            return Math.Round(imp, 4);
        }

        public static Entropy Of(Vector x)
        {
            return new Entropy { _x = x, _conditional = false };
        }
    }
}
