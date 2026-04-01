using IntelligencBook.Mathematic.Type.Matrix.Decomposition;
using System;

namespace IntelligencBook.MachineLearning.Methods.UnsuperevisedLearning.DimensionalityReduction
{
    class LatentSemanticIndexing
    {
        Mathematic.Type.Matrix queryMatrix;
        public LatentSemanticIndexing(double[] q)
        {
            queryMatrix = new Mathematic.Type.Matrix(q, q.Length, 1);
        }

        public LatentSemanticIndexing(double[,] A, double[] q)
        {
            //Singular Value Decomposition
            Mathematic.Type.Matrix docMatrix = new Mathematic.Type.Matrix(A);
            new LatentSemanticIndexing(docMatrix, q);
        }
        public LatentSemanticIndexing(double[][] A, double[] q)
        {
            //Singular Value Decomposition
            Mathematic.Type.Matrix docMatrix = new Mathematic.Type.Matrix(A);
            new LatentSemanticIndexing(docMatrix, q);
        }

        public LatentSemanticIndexing(Mathematic.Type.Matrix docMatrix, double[] q)
        {
            Mathematic.Type.Matrix.Decomposition.SingularValueDecomposition svd = new Mathematic.Type.Matrix.Decomposition.SingularValueDecomposition(docMatrix.Value);

            //A = U S VT
            Mathematic.Type.Matrix U = new Mathematic.Type.Matrix(svd.getU());
            Mathematic.Type.Matrix S = new Mathematic.Type.Matrix(svd.getS());
            Mathematic.Type.Matrix V = new Mathematic.Type.Matrix(svd.getV());
            Mathematic.Type.Matrix VT = V.Transpose();

            //Dimensionality Reduction: Computing Uk, Sk, Vk and VkT
            Mathematic.Type.Matrix Uk = new Mathematic.Type.Matrix(Mathematic.Type.Matrix.MatrixToVector(U.Value), U._rows, U._cols - 1);
            Mathematic.Type.Matrix Sk = new Mathematic.Type.Matrix(Mathematic.Type.Matrix.MatrixToVector(S.Value), S._rows - 1, S._cols - 1);
            Mathematic.Type.Matrix Vk = new Mathematic.Type.Matrix(Mathematic.Type.Matrix.MatrixToVector(V.Value), V._rows, V._cols - 1);
            Mathematic.Type.Matrix VkT = Vk.Transpose();

            //q = qT Uk Sk-1
            queryMatrix = queryMatrix.Transpose() * Uk * Sk.Inverse();
            
            
            //sim(q, d) = sim(qT Uk Sk-1, dT Uk Sk-1) using cosine similarities
            for (int i = 0; i < V.Rows; i++)
            {
                Type.Vector docVector = Vk.RowVector(i);
                Type.Vector queryVector = queryMatrix.RowVector(0);
                double sim = Type.Vector.Dot(docVector, queryVector) / (docVector.Length * queryVector.Length);

                Console.WriteLine("Doc " + (i + 1).ToString() + " :" + sim);
            }
        }        
    }

}
