
using System;


namespace Mathematic.Statistical.Metrics.Distance
{
    /// <summary> Edit distance  class</summary>
    public class Distance
    {
        /// <summary> Optimized to run a bit faster than the static getDistance().
        /// In one benchmark times were 5.3sec using ctr vs 8.5sec w/ static method, thus 37% faster.
        /// </summary>
        public Distance() { }

        public Distance(String target, double[] x, double[] y)
        {
            switch (target)
            {
                case "cosine": new Cosine(x, y); break;
                case "euclidianine": new Measure(x, y); break;
                case "hamming": new Hamming(x, y); break;
                case "jaccard": new Jaccard(x, y); break;
                case "manhattan": new Manhattan(x, y); break;
                case "supremum": new Supremum(x, y); break;
            }
        }

        public Distance(String target, string x, string y)
        {
            switch (target)
            {
                case "dameraulevenshtein": new DamerauLevenshtein(x, y); break;
                case "hamming": new Hamming(x, y); break;
                case "levenshtein": new Levenshtein(x, y); break;
            }
        }
         
    }
}
