using System;

namespace MachineLearning
{
    public static class Distance
    {
        //Euclidian
        public static double EucDist(double x1, double x2) => Math.Sqrt((x1 - x2) * (x1 - x2));
        public static double EucDist(double[] v1, double[] v2)
        {
            double sum = 0;
            for (int i = 0; i < v1.Length; ++i)
                sum += (v1[i] - v2[i]) * (v1[i] - v2[i]);
            return Math.Sqrt(sum);
        }
        public static int ManDist(int x1, int y1, int x2, int y2) => Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
        public static double DistFunc(double[] item, double[] dataPoint)
        {
            double sum = 0.0;
            for (int i = 0; i < 2; ++i)
            {
                double diff = item[i] - dataPoint[i + 1];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }/*
        public static double DistanceArray(double[] unknown, double[] data)
        {
            //Euclidian Distance
            double sum = 0.0;
            for (int i = 0; i < unknown.Length; ++i)
                sum += (unknown[i] - data[i]) * (unknown[i] - data[i]);
            return Math.Sqrt(sum);
        }*/
        

    }
}
