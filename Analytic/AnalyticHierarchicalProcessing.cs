using System;
using System.Linq;

namespace Analytic
{
    class AnalyticHierarchicalProcessing
    {
        //AHP use matrix nxn
        //The more import datas are relative to prospective used: ((nxn)-n)/2
        //triangolo sinistro= prospettiva di comparazione non adottato
        //triangolo destro  = prospettiva di comparazione     adottato
        //
        // i\j 0  1   2   3   4
        //  0  1-[0]-[1]-[2]-[3]-
        //  1  |  1--[4]-[5]-[6]-
        //  2  |  |   1--[7]-[8]-
        //  3  |  |   |   1--[9]-
        //  4  |  |   |   |   1--
        //
        float[] scale = { 1 / 9, 1 / 7, 1 / 5, 1 / 3, 1, 3, 5, 7, 9 };
        float[][] matrix;
        int cardinal;
        AnalyticHierarchicalProcessing(int cardinal) {
            SetCardinal(cardinal);
            matrix = new float[cardinal][]; 
            for(int i=0; i<=cardinal;i++)
                matrix[i] = new float[cardinal];
        }

        void SetCardinal(int cardinal) => this.cardinal = cardinal; 
        void InitializeMatrix()
        {
            for (int i = 0; i <= cardinal; i++)
                for (int j = 0; j <= cardinal; j++)
                    if (i == j)
                        this.matrix[i][j] = 1;
                    else this.matrix[i][j] = 0;
        }
        void RandomConsistenceMatrix()
        {
            Random rnd = new Random();
            for (int i = 0; i <= cardinal; i++)
                for (int j = 0; j <= cardinal; j++)
                    if (i == j) { matrix[i][j] = 1; }
                    else if (i < j) // triangolo destro
                    {
                        matrix[i][j] = scale[(int)rnd.NextDouble() - scale.Count()];
                    }
                    else if (i > j) // triangolo sinistro
                    {
                        matrix[i][j] = 1 / matrix[j][i];
                    }
        }
        /*
        //Calculate Eingenvalue and eingenvector
        private Vector3 CalculateEigenvalues(ref Matrix3 A)
        {
            Vector3 val = new Vector3(0, 0, 0);

            float p1 = A.M12 * A.M12 + A.M13 * A.M13 + A.M23 * A.M23;
            if (p1 == 0)
            {
                val.X = A.M11;
                val.Y = A.M22;
                val.Z = A.M33;
            }
            else
            {
                float q = A.Trace / 3f;
                float p2 = (float)(Math.Pow(A.M11 - q, 2) + Math.Pow(A.M22 - q, 2) + Math.Pow(A.M33 - q, 2)) + 2 * p1;
                float p = (float)Math.Sqrt(p2 / 6);
                Matrix4 I = Matrix4.Identity;
                Matrix4.Mult(ref I, q, out Matrix4 tmp);
                Matrix4 tmp2 = Matrix4.Subtract(new Matrix4(A), tmp);
                Matrix4 B = Matrix4.Mult(tmp2, 1 / p);
                float r = new Matrix3(B).Determinant / 2;

                float phi = 0;
                if (r <= -1)
                    phi = (float)Math.PI / 3;
                else if (r >= 1)
                    phi = 0;
                else
                    phi = (float)Math.Acos(r) / 3;
                val.X = q + 2 * p * (float)Math.Cos(phi);
                val.Z = q + 2 * p * (float)Math.Cos(phi + (2 * Math.PI / 3));
                val.Y = 3 * q - val.X - val.Z;
            }
            return val;
        }
        
        // Observe that the function doesn't use rZ,
         // it is expected that it will become zero vector in triangular form
        static Vector3 EigenVector(Vector3 rX, Vector3 rY, Vector3 rZ, float lambda)
        {
            // Move RHS to LHS
            rX.X -= lambda;
            rY.Y -= lambda;
            // Transform to upper triangle
            rY -= rX * (rY.X / rX.X);
            // Backsubstitute
            var res = new Vector3(1f);
            res.Y = -rY.Z / rY.Y;
            res.X = -(rX.Y * res.Y + rX.Z * res.Z) / rX.X;
            return res;
        }

        // Case of eigenvalue with algebraic multiplicity two
        static (Vector3, Vector3) EigenVector2(Vector3 rX, Vector3 rY, Vector3 rZ, float lambda)
        {
            // Move RHS to LHS
            rX.X -= lambda;
            float x2 = rX.Y / rX.X;
            float x3 = rX.Z / rX.X;
            return (new Vector3(x2, 1, 0), new Vector3(x3, 0, 1));
        }

        static void Example()
        {
            var rX = new Vector3(1, -3, 3);
            var rY = new Vector3(3, -5, 3);
            var rZ = new Vector3(6, -6, 4);
            var e = EigenVector(rX, rY, rZ, 4);
            var e2 = EigenVector2(rX, rY, rZ, 2);

            System.Diagnostics.Debug.WriteLine(e.ToString());
            System.Diagnostics.Debug.WriteLine(e2.Item1.ToString());
            System.Diagnostics.Debug.WriteLine(e2.Item2.ToString());
        }*/
    }
}
