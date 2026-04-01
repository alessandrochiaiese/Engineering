using Network;
using System;

namespace Network.optimization
{
    public class AmebaOptimization
    {//https://docs.microsoft.com/it-it/archive/msdn-magazine/2013/june/test-run-amoeba-method-optimization-using-csharp
        AmebaOptimization()
        {
            try
            {
                Console.WriteLine("\nBegin amoeba method optimization demo\n");
                int dim = 2;  // problem dimension
                int amoebaSize = 3;  // number potential solutions
                double minX = -10.0;
                double maxX = 10.0;
                int maxLoop = 50;
                Console.WriteLine("Creating amoeba with size = " + amoebaSize);
                Amoeba a = new Amoeba(amoebaSize, dim, minX, maxX, maxLoop);
                Console.WriteLine("\nInitial amoeba is: \n");
                Console.WriteLine(a.ToString());
                Solution sln = a.Solve();
                Console.WriteLine("Final amoeba is: \n" + a.ToString());
                Console.WriteLine("\nBest solution found: \n" + sln.ToString());
                Console.WriteLine("\nEnd amoeba method optimization demo\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
