
namespace Mathematic.Statistical.Metrics.Distance
{
    class ConvolutionSemantic
    {
        public double output = 0;
        public ConvolutionSemantic(int[] x, int[] y) //ConvolutionProximity
        {
            output = Measure(x,y);
        }
        public static double Measure(int[] x, int[] y)
        {
            if (x == null) return 0.0;
            if (y == null) return 0.0;
            if (x.Length <= 0) return 0.0;
            if (y.Length <= 0) return 0.0;

            int max = x.Length;
            if (y.Length > max) max = y.Length;

            double totalMatches = 0.0;
            bool bFlag = false;
            int count = 0;
            for (int j = y.Length - 1; j >= 0; --j)
            {
                int i = 0;
                for (int k = 0; k < max; ++k)
                {
                    int ii = i + k;
                    int jj = j + k;

                    if (ii >= x.Length) break;
                    if (jj >= y.Length) break;

                    if (x[ii] == y[jj])
                    {
                        ++count;
                        bFlag = true;
                    }
                    else
                    {
                        if (bFlag == true)
                        {
                            if (count > 0)
                                totalMatches += (double)(count * count);
                            bFlag = false;
                            count = 0;
                        }
                    }
                }

                if (bFlag == true)
                {
                    if (count > 0)
                        totalMatches += (double)(count * count);
                    bFlag = false;
                    count = 0;
                }
            }

            count = 0;
            bFlag = false;
            for (int i = 1; i < x.Length; ++i)
            {
                int j = 0;
                for (int k = j; k < max; ++k)
                {
                    int ii = i + k;
                    int jj = j + k;

                    if (ii >= x.Length) break;
                    if (jj >= y.Length) break;

                    if (x[ii] == y[jj])
                    {
                        ++count;
                        bFlag = true;
                    }
                    else
                    {
                        if (bFlag == true)
                        {
                            if (count > 0)
                                totalMatches += (double)(count * count);
                            bFlag = false;
                            count = 0;
                        }
                    }
                }

                if (bFlag == true)
                {
                    if (count > 0)
                        totalMatches += (double)(count * count);
                    bFlag = false;
                    count = 0;
                }
            }

            double proximity = totalMatches / ((double)(x.Length * y.Length));
            if (proximity > 1.0) proximity = 1.0;
            return proximity;
        }
    }
}
