using System;


namespace Mathematic.Statistical.Metrics.Distance
{
    public class Levenshtein
    {
        public double output = 0;
        public Levenshtein(string s, string t)
        {
            output = Measure(s,t);
        }
        public static double Measure(string s, string t)
        {
            double output = 0;
            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            // Step 1
            if (n == 0)
            {
                output = m;
            }

            if (m == 0)
            {
                output = n;
            }

            // Step 2
            for (int i = 0; i <= n; d[i, 0] = i++)
            {
            }

            for (int j = 0; j <= m; d[0, j] = j++)
            {
            }

            // Step 3
            for (int i = 1; i <= n; i++)
            {
                //Step 4
                for (int j = 1; j <= m; j++)
                {
                    // Step 5
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    // Step 6
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            // Step 7
           return output = d[n, m];
        }

        public Levenshtein()
        {
        }

        //*****************************
        // Compute Levenshtein distance
        //*****************************
        public static int GetDistance(String other)
        {
            char[] sa = new char[] { }; ;
            int n = 0;
            int[][][] cache = new int[30][][];


            int[][] d; // matrix

            // Step 1
            char[] ta = other.ToCharArray();
            int m = ta.Length;
            if (n == 0)
            {
                return m;
            }
            if (m == 0)
            {
                return n;
            }

            if (m >= cache.Length)
            {
                d = Form(n, m);
            }
            else if (cache[m] != null)
            {
                d = cache[m];
            }
            else
            {
                d = cache[m] = Form(n, m);

                // Step 3
            }
            for (int i = 1; i <= n; i++)
            {
                char s_i = sa[i - 1];

                // Step 4

                for (int j = 1; j <= m; j++)
                {
                    char t_j = ta[j - 1];

                    // Step 5

                    int cost = s_i == t_j ? 0 : 1;
                    d[i][j] = Min3(d[i - 1][j] + 1, d[i][j - 1] + 1, d[i - 1][j - 1] + cost);
                }
            }

            // Step 7
            return d[n][m];
        }
        
        /// <summary> </summary>
        private static int[][] Form(int n, int m)
        {
            int[][] d = new int[n + 1][];
            for (int i = 0; i < n + 1; i++)
            {
                d[i] = new int[m + 1];
            }
            // Step 2

            for (int i = 0; i <= n; i++)
            {
                d[i][0] = i;
            }
            for (int j = 0; j <= m; j++)
            {
                d[0][j] = j;
            }
            return d;
        }


        //****************************
        // Get minimum of three values
        //****************************
        private static int Min3(int a, int b, int c)
        {
            int mi = a;
            if (b < mi)
            {
                mi = b;
            }
            if (c < mi)
            {
                mi = c;
            }
            return mi;
        }


        /// <summary>
        /// Returns a float between 0 and 1 based on how similar the specified strings are to one another.  
        /// Returning a value of 1 means the specified strings are identical and 0 means the
        /// string are maximally different.
        /// </summary>
        /// <param name="target">The first string.</param>
        /// <param name="other">The second string.</param>
        /// <returns>a float between 0 and 1 based on how similar the specified strings are to one another.</returns>
        public static float GetDistance(string target, string other)
        {
            char[] sa;
            int n;
            int[] p; //'previous' cost array, horizontally
            int[] d; // cost array, horizontally
            int[] _d; //placeholder to assist in swapping p and d

            //
            //   The difference between this impl. and the previous is that, rather
            //   than creating and retaining a matrix of size s.length()+1 by t.length()+1,
            //   we maintain two single-dimensional arrays of length s.length()+1.  The first, d,
            //   is the 'current working' distance array that maintains the newest distance cost
            //   counts as we iterate through the characters of String s.  Each time we increment
            //   the index of String t we are comparing, d is copied to p, the second int[].  Doing so
            //   allows us to retain the previous cost counts as required by the algorithm (taking
            //   the minimum of the cost count to the left, up one, and diagonally up and to the left
            //   of the current cost count being calculated).  (Note that the arrays aren't really
            //   copied anymore, just switched...this is clearly much better than cloning an array
            //   or doing a System.arraycopy() each time  through the outer loop.)

            //   Effectively, the difference between the two implementations is this one does not
            //   cause an out of memory condition when calculating the LD over two very large strings.


            sa = target.ToCharArray();
            n = sa.Length;
            p = new int[n + 1];
            d = new int[n + 1];
            int m = other.Length;

            if (n == 0 || m == 0)
            {
                if (n == m)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }


            // indexes into strings s and t
            int i; // iterates through s
            int j; // iterates through t

            char t_j; // jth character of t

            int cost; // cost

            for (i = 0; i <= n; i++)
            {
                p[i] = i;
            }

            for (j = 1; j <= m; j++)
            {
                t_j = other[j - 1];
                d[0] = j;

                for (i = 1; i <= n; i++)
                {
                    cost = sa[i - 1] == t_j ? 0 : 1;
                    // minimum of cell to the left+1, to the top+1, diagonally left and up +cost
                    d[i] = Math.Min(Math.Min(d[i - 1] + 1, p[i] + 1), p[i - 1] + cost);
                }

                // copy current distance counts to 'previous row' distance counts
                _d = p;
                p = d;
                d = _d;
            }

            // our last action in the above loop was to switch d and p, so p now
            // actually has the most recent cost counts
            return 1.0f - ((float)p[n] / Math.Max(other.Length, sa.Length));
        }

    }
}
