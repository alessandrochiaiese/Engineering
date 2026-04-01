using IntelligencBook.Mathematic;
using Mathematic.Matricial;
using System;
using System.Threading;

namespace Mathematic
{
    class ResolveEquation
    {
        public void Resolve()
        {
            try
            {
                string uno, due, noto;
                double sol1, sol2;
                for (int i = 0; i < 10; i++)
                {
                    Console.Beep();
                }
                Console.WriteLine("# Equazioni di secondo grado #");
                Console.WriteLine("\nScegli il coefficiente del termine di secondo grado : ");
                uno = Console.ReadLine();
                int n = Convert.ToInt32(uno);
                Console.Beep();
                Console.WriteLine("\nScegli il coefficiente del termine di primo grado : ");
                due = Console.ReadLine();
                int m = Convert.ToInt32(due);
                Console.Beep();
                Console.WriteLine("\nScegli il coefficiente del termine noto : ");
                noto = Console.ReadLine();
                int p = Convert.ToInt32(noto);
                Console.Beep();
                Console.WriteLine("L'equazione da calcolare è completa, ed è : " + uno + "x^2" + " " + " " + "+" + due + "x" + " " + " " + "+" + noto + " " + " = 0");
                Console.WriteLine("Adesso calcolo il delta, dato che tu ti scocci a farlo :|\n");
                Thread.Sleep(3000);
                Console.Beep();
                if (n == 0 && m == 0 && p == 0)
                {
                    Console.WriteLine("I valori che hai inserito sono tutti 0, quindi la soluzione è 0\n");
                    Console.ReadKey();
                }
                else
                {
                    double delta = Math.Pow(m, 2) - (4 * n * p);
                    Console.WriteLine("Il delta vale : " + delta.ToString());
                    Console.Beep();
                    if (delta > 0)
                    {
                        Console.Beep();
                        Console.WriteLine("Esistono due soluzioni\n");
                        sol1 = -m + Math.Sqrt(delta) / 2 * n;
                        sol2 = -m - Math.Sqrt(delta) / 2 * n;
                        Console.WriteLine("Prima soluzione : " + sol1 + " = 0");
                        Console.Beep();
                        Console.WriteLine("Seconda soluzione : " + sol2 + " = 0");
                        Console.Beep();

                        Console.ReadKey();
                    }
                    else if (delta == 0)
                    {
                        Console.Beep();
                        Console.WriteLine("Qualsiasi x appartenente ad R tranne - b/a\n");
                        Console.ReadKey();
                    }
                    else if (delta < 0)
                    {
                        Console.Beep();
                        Console.WriteLine("Non esistono soluzioni reali.\n");
                        Console.ReadKey();
                    }
                }
            }
            catch
            {
                Console.Beep();
                Console.WriteLine("Errore, hai sbagliato qualcosa, ricontrolla\n");
                Console.Clear();
            }
        }

        #region Methods

        public double[] Cramer_Solution(double[] matrix, double[] right)
        {
            // Risolve un sistema lineare di equazioni. Restituisce un vettore con i valori delle incognite.
            //
            // 'matrix': matrice quadrata, dei coefficienti.
            // 'right': vettore con i termini noti.
            //
            // Per semplicità le matrici sono rappresentate da array con gli elementi in fila.

            int dim = Convert.ToInt32(Math.Sqrt((double)matrix.Length));   // Dimensione matrice di input.
            double[] ret = new double[dim];   // Array di output.

            if (right.Length != dim)
            {
                throw new Exception("Right parameter not valid.");
            }

            double detA = Matrix.Determinant(matrix);

            if (detA == 0)
            {
                throw new Exception("Linear System not solvable.");
            }

            for (int i = 0; i < dim; i++)
            {
                ret[i] = (double)Matrix.Determinant(Matrix.ReplaceMatrixColumn(matrix, i, right)) / (double)detA;
            }

            return ret;
        }
        public void Get_ExampleCramer()
        {
            double[] ret1 = Cramer_Solution(new double[] { 2, 1, 1, 1, -1, -1, 1, 2, 1 }, new double[] { 3, 0, 0 });
            // Risultato: [1, -2, 3]

            double[] ret2 = Cramer_Solution(new double[] { 2, 1, 3, 2, 6, 8, 6, 8, 18 }, new double[] { 1, 3, 5 });
            // Risultato: [0.3, 0.4, 0]

            double[] ret3 = Cramer_Solution(new double[] { 1, 2, 1, 4, 2, 0, 4, 3, 4, 2, 2, 1, -3, 1, 3, 2 }, new double[] { 13, 26, 20, 6 });
            // Risultato: [2.8(3), -0.3(1), 3.7(6), 1.7(5)]

            double[] ret = Cramer_Solution(new double[] { 1, 1, 1, 4, 2, 1, 9, 3, 1 }, new double[] { 1, 683, 44287 });
            // Risultato: [1, -2, 3]
        }
        #endregion

    }

    public class Equazione
    {
        private double a;
        private double b;
        private double c;
        private string grado;
        private bool ammetteSoluzioni;
        private bool completa;
        private string tipoIncompleta;
        private double x1;
        private double x2;

        public void AcquisisciParametri()
        {
            Console.WriteLine("");
            Console.WriteLine("Il programma consente di risolvere ecquazioni di secondo grado nella forma: ax^2+bx+c=0");

            Console.WriteLine("Coefficiente di 2° grado (a): ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Coefficiente di 1° grado (b): ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Termine noto                : ");
            c = Convert.ToDouble(Console.ReadLine());


        }
        public void Risolvi()
        {
            if (a != 0)
            {
                grado = "SECONDO";
                if (b != 0 && c != 0)
                {
                    completa = true;
                    double discriminante;
                    discriminante = Math.Pow(b, 2) - 4 * a * c;

                    if (discriminante > 0)
                    {
                        ammetteSoluzioni = true;
                        x1 = (-b - Math.Sqrt(discriminante)) / (2 * a);
                        x2 = (-b + Math.Sqrt(discriminante)) / (2 * a);
                    }
                    else
                    {
                        if (discriminante == 0)
                        {
                            ammetteSoluzioni = true;
                            x2 = x1 = -b / (2 * a);
                        }
                        else
                        {
                            ammetteSoluzioni = false;
                        }
                    }

                }
                else
                {

                    completa = false;
                    if (b == 0 && c == 0)
                    {
                        tipoIncompleta = "MONOMIA";
                        ammetteSoluzioni = true;
                        x2 = x1 = 0;
                    }
                    else
                    {
                        if (b == 0)
                        {
                            tipoIncompleta = "PURA";
                            if (-c / a > 0)
                            {
                                ammetteSoluzioni = true;
                                x1 = Math.Sqrt(-c / a);
                                x2 = -Math.Sqrt(-c / a);

                            }
                            else
                            {
                                ammetteSoluzioni = false;
                            }
                        }
                        else
                        {
                            tipoIncompleta = "SPURIA";
                            ammetteSoluzioni = true;
                            x1 = 0;
                            x2 = -b / a;
                        }
                    }
                }
            }
            else
            {
                completa = false;
                if (b != 0)
                {
                    grado = "PRIMO";
                    ammetteSoluzioni = true;
                    x1 = -c / b;
                }
                else
                {
                    grado = "NON EQUAZIONE";
                    ammetteSoluzioni = false;
                }
            }
        }
        public void VisualizzaRisultati()
        {
            Console.WriteLine("\nSoluzione dell'equazione: {0}x^2+{1}x+{2}=0", a, b, c);
            if (grado == "NON EQUAZIONE")
            {
                Console.WriteLine("Non è un'equazione");
            }
            else
            {
                if (grado == "PRIMO")
                {

                    Console.WriteLine("Equazione di {0} grado", grado);
                    Console.WriteLine("x={0}", x1);
                }
                else
                {
                    Console.WriteLine("Ecquazione di {0} grado", grado);
                    if (completa)
                    {

                        Console.WriteLine("L'equazione si presenta nella forma completa");
                    }
                    else
                    {
                        Console.WriteLine("L'equazione si presenta nella forma {0}", tipoIncompleta);
                    }
                    if (ammetteSoluzioni)
                    {
                        Console.WriteLine("x1={0} x2={1}", x1, x2);
                    }
                    else
                    {
                        Console.WriteLine("Non ammette soluzioni reali");
                    }
                }
            }
        }

        public void Example()
        {
            Equazione equazione = new Equazione();
            equazione.AcquisisciParametri();
            equazione.Risolvi();
            equazione.VisualizzaRisultati();

            Console.ReadKey();
        }
    }

    class AHP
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
        AHP() { }

        void SetCardinal(int cardinal) { this.cardinal = cardinal; }
        void InitializeMatrix()
        {
            for (int i = 0; i <= cardinal; i++)
                for (int j = 0; j <= cardinal; j++)
                    if (i == j) matrix[i][j] = 1;
                    else matrix[i][j] = 0;
        }
        void RandomConsistenceMatrix()
        {
            Random rnd = new Random();
            for (int i = 0; i <= cardinal; i++)
                for (int j = 0; j <= cardinal; j++)
                    if (i == j) { matrix[i][j] = 1; }
                    else if (i < j) // triangolo destro
                    {
                        // matrix[i][j] = scale[(int)rnd.NextDouble() - scale.Count()];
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
