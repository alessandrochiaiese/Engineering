using System;
using System.Linq;

namespace Mathematic.Vectorial
{
    //entropy and error is similar
    public class Error : Impurity
    {
        internal Error()
        {
            _conditional = false;
            _width = Int16.MaxValue;
        }

        public Error(Vector x, Vector y = null, int width = 2)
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
                      select (q / (double)x.Length)).Max();

            return Math.Round(1 - px, 4);
        }

        public static Error Of(Vector x)
        {
            return new Error { _x = x, _conditional = false };
        }
    }
}
