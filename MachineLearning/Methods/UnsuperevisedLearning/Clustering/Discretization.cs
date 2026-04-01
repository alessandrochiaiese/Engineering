using System;

namespace MachineLearning.UnsuperevisedLearning.Clustering
{
    class Discretization
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2013/august/test-run-converting-numeric-data-to-categorical-data
        Discretization()
        {
            try
            {
                Console.WriteLine("\nBegin discretization of continuous data demo\n");
                double[] rawData = new double[20] {
                          66, 66, 66, 67, 67, 67, 67, 68, 68, 69,
                          73, 73, 73, 74, 76, 78,
                          60, 61, 62, 62 };

                Console.WriteLine("Raw data:");
                Vector.ShowVector(rawData, 2, 10);

                Console.WriteLine("\nCreating a discretizer on the raw data");
                Discretizer d = new Discretizer(rawData);

                Console.WriteLine("\nDiscretizer creation complete");
                Console.WriteLine("\nDisplaying internal structure of the discretizer:\n");
                Console.WriteLine(d.ToString());

                Console.WriteLine("\nGenerating three existing and three new data values");
                double[] newData = new double[6] { 62.0, 66.0, 73.0, 59.5, 75.5, 80.5 };

                Console.WriteLine("\nData values:");
                Vector.ShowVector(newData, 2, 10);

                Console.WriteLine("\nDiscretizing the data:\n");
                for (int i = 0; i < newData.Length; ++i)
                {
                    int cat = d.Discretize(newData[i]);
                    Console.WriteLine(newData[i].ToString("F2") + " -> " + cat);
                }

                Console.WriteLine("\n\nEnd discretization demo");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }
    }

}
