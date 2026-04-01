using System.Collections.Generic;
using Mathematic.Type;

namespace MachineLearning.UnsuperevisedLearning.DimensionalityReduction
{
    public static class PrincipalComponentAnalysis
    { 
        static int epsilon;
        static Matrix X;
        static PrincipalComponentAnalysis()
        {
            PCA(X, epsilon);
        }
        static void PCA (Mathematic.Type.Matrix X, int epsilon)
        {
            var avg = X.Mean(1);
            X = X.Subtract(avg.repmat(X.Length).Transpose());
            //sigma = x * x' / size(x, 2);
            var sigma = X.Multiply(X.Transpose()).Divide(X[0].Length);
            //[U,S,V] = svd(sigma);
            Matrix.Decomposition.SingularValueDecomposition svd = new Mathematic.Type.Matrix.Decomposition.SingularValueDecomposition(sigma);
            var U = svd.getU();
            var S = svd.getS();
            List<double> indcies = new List<double>();
            for (int i = 0; i < 60; i++)
            {
                indcies.Add((double)i);
            }
            var xRot = U.GetColumns(new Mathematic.Type.Matrix(indcies.ToArray())).Transpose().GetColumns(indcies.ToArray()).Multiply(X);
            //xPCAwhite = diag(1./sqrt(diag(S) + epsilon)) * U' * x;
            // var xPCAwhite = (1.0d).Divide(S.Diagonal().Add(epsilon).Sqrt()).Diagonal().Multiply(U.Transpose()).Multiply(X);

            // var xZCAwhite2 = U.Multiply((1.0d).Divide(S.Diagonal().Add(epsilon).Sqrt()).Diagonal().Multiply(U.Transpose()));
            // var xZCAwhite = xZCAwhite2.Multiply(X);
            return xRot.Transpose();
        }
        public static Mathematic.Type.Matrix Whitening(Mathematic.Type.Matrix X, double epsilon)
        {
            var avg = X.Mean(1);
            X = X.Subtract(avg.repmat(X.Length).Transpose());
            //var sigma = x * x' / size(x, 2);
            //var sigma = X.Multiply(X.Transpose()).Divide(X[0].Length);
            var sigma = X * X.Transpose() / X[0].Length;
            //[U,S,V] = svd(sigma);
            Mathematic.Type.Matrix.Decomposition.SingularValueDecomposition svd = new Mathematic.Type.Matrix.Decomposition.SingularValueDecomposition(sigma);
            Mathematic.Type.Matrix U = svd.getU();
            Mathematic.Type.Matrix S = svd.getS();

            var xRot = U.Transpose().Multiply(X);
            //xPCAwhite = diag(1./sqrt(diag(S) + epsilon)) * U' * x;
            var xPCAwhite = (1.0d)/(S.Diagonal().Add(epsilon).Sqrt()).Diagonal().Multiply(U.Transpose()).Multiply(X);

            var xZCAwhite2 = U.Multiply((1.0d)/(S.Diagonal().Add(epsilon).Sqrt()).Diagonal().Multiply(U.Transpose()));
            var xZCAwhite = xZCAwhite2.Multiply(X);
            return xZCAwhite;
        }
        private static double[][] repmat(this double[] b1, int m)
        {
            double[][] r = new double[m][];
            for (int i = 0; i < m; i++)
            {
                r[i] = b1;
            }


            return new Mathematic.Type.Matrix(r).Transpose();
        }
    }

}
