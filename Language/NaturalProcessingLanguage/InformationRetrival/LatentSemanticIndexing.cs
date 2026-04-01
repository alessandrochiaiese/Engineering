
using Mathematic.Matricial;
using Mathematic.Vectorial;
using System;

namespace Statistic.InformationRetrival
{
    partial class LatentSemanticIndexing
    {
        private double[,] a;
        private double[] q;

        public LatentSemanticIndexing(double[,] a, double[] q)
        {
            this.a = a;
            this.q = q;
        }

        private LatentSemanticIndexing(double[,] a, double[][] A)
        {
            //Singular Value Decomposition
            Matrix docMatrix = new Matrix(A);
            SingularValueDecomposition svd = new SingularValueDecomposition(docMatrix);

            //A = U S VT
            Matrix U = svd.U;
            Matrix S = svd.S;
            Matrix V = svd.V;
            Matrix VT = svd.VH;

            //Dimensionality Reduction: Computing Uk, Sk, Vk and VkT
            Matrix Uk = new Matrix(U.ToArray(), U.Rows, U.Cols - 1);
            Matrix Sk = new Matrix(S.ToArray(), S.Rows - 1, S.Cols - 1);
            Matrix Vk = new Matrix(V.ToArray(), V.Rows, V.Cols - 1);
            Matrix VkT = Vk.Transpose();

            //q = qT Uk Sk-1
            Matrix queryMatrix = new Matrix(q, q.Length, 1);
            queryMatrix = queryMatrix.Transpose() * Uk * Sk.Inverse();

            //sim(q, d) = sim(qT Uk Sk-1, dT Uk Sk-1) using cosine similarities
            for (int i = 0; i < V.Rows; i++)
            {
                Vector docVector = Vk.RowVector(i);
                Vector queryVector = queryMatrix.RowVector(0);
                double sim = Vector.DotProduct(docVector, queryVector) / (docVector.Length * queryVector.Length);

                Console.WriteLine("Doc " + (i + 1).ToString() + " :" + sim);
            }

        } 

    }
}
