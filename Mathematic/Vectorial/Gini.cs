using System;
using System.Linq;

namespace Mathematic.Vectorial
{
    public class Gini : Impurity
    {
        internal Gini()
        {
            _conditional = false;
            _width = Int16.MaxValue;
        }

        Gini Get(Vector x) => Of(x);
        public Gini(Vector x, Vector y = null, int width = 2)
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
                      select (q / (double)x.Length)).ToArray();

            var g = 1 - (from j in px
                         select j * j).Sum();

            // thought this was the right one...
            //for (int i = 0; i < px.Length; i++)
            //    for (int j = i + 1; j < px.Length; j++)
            //        imp += px[i] * px[j];

            return Math.Round(g, 4); ;
        }

        public Gini Of(Vector x)
        {
            return new Gini { _x = x, _conditional = false };
        }
    }
}
