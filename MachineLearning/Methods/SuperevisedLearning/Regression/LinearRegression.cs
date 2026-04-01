using System;

namespace MachineLearning.SuperevisedLearning.Regression
{
    class LinearRegression
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2015/july/test-run-linear-regression-using-csharp
        LinearRegression()
        {
            Console.WriteLine("Begin linear regression demo");
            // Generate synthetic data
            // Create design matrix
            // Solve for LR coefficients
            // Calculate R-squared value
            // Do a prediction
            Console.WriteLine("End linear regression demo");
            Console.ReadLine();
        }
        static double Income(double x1, double x2, double x3, double[] coef) { throw new NotImplementedException(); }
        static double RSquared(double[][] data, double[] coef)
        {
            //R2 = 1 - (SSres / SStot)
            { throw new NotImplementedException(); }
        }

        static double[][] DummyData(int rows, int seed) { throw new NotImplementedException(); }
        static double[][] Design(double[][] data) { throw new NotImplementedException(); }
        static double[] Solve(double[][] design)
        {
            int rows = design.Length;
            int cols = data[0].Length;
            double[][] X = Matrix.MatrixCreate(rows, cols - 1);
            double[][] Y = Matrix.MatrixCreate(rows, 1);

            int j;
            for (int i = 0; i < rows; ++i)
            {
                for (j = 0; j < cols - 1; ++j)
                {
                    X[i][j] = design[i][j];
                }
                Y[i][0] = design[i][j]; // Last column
            }

            double[][] Xt = Matrix.MatrixTranspose(X);
            double[][] XtX = Matrix.MatrixProduct(Xt, X);
            double[][] inv = Matrix.MatrixInverse(XtX);
            double[][] invXt = Matrix.MatrixProduct(inv, Xt);
            double[][] mResult = Matrix.MatrixProduct(invXt, Y);
            double[] result = Matrix.MatrixToVector(mResult);
            return result;
        }

    }

}
