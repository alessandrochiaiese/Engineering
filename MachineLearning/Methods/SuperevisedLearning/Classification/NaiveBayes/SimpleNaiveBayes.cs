using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MachineLearning.SuperevisedLearning.Classification.NaiveBayes
{
    public class SimpleNaiveBayes
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2019/june/test-run-simplified-naive-bayes-classification-using-csharp
        SimpleNaiveBayes()
        {
            Console.WriteLine("\nBegin simple naive Bayes demo\n");
            string fn = @"D:\Alecs\__OWENER__\IntelligencSharp\IntelligencBook\Algorithms\MachineLearning\Methods\SuperevisedLearning\Classification\NaiveBayes\data.txt";
            int nx = 3;  // Number predictor variables
            int nc = 2;  // Number classes
            int N = 40;  // Number data items
            string[][] data = LoadData(fn, N, nx + 1, ',');
            Console.WriteLine("Training data:");
            for (int i = 0; i < 5; ++i)
            {
                Console.Write("[" + i + "] ");
                for (int j = 0; j < nx + 1; ++j)
                {
                    Console.Write(data[i][j] + " ");
                }
                Console.WriteLine("");
            }
            Console.WriteLine(". . . \n");
            int[][] jointCts = Matrix.MatrixInt(nx, nc);
            int[] yCts = new int[nc];
            string[] X = new string[] { "Cyan", "Small", "Twisted" };
            Console.WriteLine("Item to classify: ");
            for (int i = 0; i < nx; ++i)
                Console.Write(X[i] + " ");
            Console.WriteLine("\n");
            // Compute joint counts and y counts
            for (int i = 0; i < N; ++i)
            {
                int y = int.Parse(data[i][nx]);
                ++yCts[y];
                for (int j = 0; j < nx; ++j)
                {
                    if (data[i][j] == X[j])
                        ++jointCts[j][y];
                }
            }
            // Laplacian smoothing
            for (int i = 0; i < nx; ++i)
                for (int j = 0; j < nc; ++j)
                    ++jointCts[i][j];
            Console.WriteLine("Joint counts: ");
            for (int i = 0; i < nx; ++i)
            {
                for (int j = 0; j < nc; ++j)
                {
                    Console.Write(jointCts[i][j] + " ");
                }
                Console.WriteLine("");
            }
            Console.WriteLine("\nClass counts: ");
            for (int k = 0; k < nc; ++k)
                Console.Write(yCts[k] + " ");
            Console.WriteLine("\n");
            // Compute evidence terms
            double[] eTerms = new double[nc];
            for (int k = 0; k < nc; ++k)
            {
                double v = 1.0;
                for (int j = 0; j < nx; ++j)
                {
                    v *= (double)(jointCts[j][k]) / (yCts[k] + nx);
                }
                v *= (double)(yCts[k]) / N;
                eTerms[k] = v;
            }
            Console.WriteLine("Evidence terms:");
            for (int k = 0; k < nc; ++k)
                Console.Write(eTerms[k].ToString("F4") + " ");
            Console.WriteLine("\n");
            double evidence = 0.0;
            for (int k = 0; k < nc; ++k)
                evidence += eTerms[k];
            double[] probs = new double[nc];
            for (int k = 0; k < nc; ++k)
                probs[k] = eTerms[k] / evidence;
            Console.WriteLine("Probabilities: ");
            for (int k = 0; k < nc; ++k)
                Console.Write(probs[k].ToString("F4") + " ");
            Console.WriteLine("\n");
            int pc = (int)Vector.ArgMax(probs);
            Console.WriteLine("Predicted class: ");
            Console.WriteLine(pc);
            Console.WriteLine("\nEnd naive Bayes ");
            Console.ReadLine();
        } // Main

        static string[][] LoadData(string fn, int rows, int cols, char delimit)
        {
            string[][] result = Matrix.MatrixString(rows, cols);
            FileStream ifs = new FileStream(fn, FileMode.Open);
            StreamReader sr = new StreamReader(ifs);
            string[] tokens = null;
            string line = null;
            int i = 0;
            while ((line = sr.ReadLine()) != null)
            {
                tokens = line.Split(delimit);
                for (int j = 0; j < cols; ++j)
                    result[i][j] = tokens[j];
                ++i;
            }
            sr.Close(); ifs.Close();
            return result;
        }
        static string[][] LoadData(int rows, int cols)
        {
            string[][] result = Matrix.MatrixString(rows, cols);
            List<string> datas = new List<string>() {
                    "Aqua,Small,Twisted,1",
                    "Blue,Small,Pointed,0",
                    "Dune,Large,Rounded,0",
                    "Dune,Small,Rounded,1",
                    "Cyan,Large,Rounded,0",
                    "Aqua,Small,Rounded,1",
                    "Aqua,Small,Rounded,0",
                    "Cyan,Small,Pointed,1",
                    "Cyan,Small,Pointed,1",
                    "Dune,Small,Rounded,1",
                    "Dune,Small,Rounded,0",
                    "Dune,Small,Rounded,1",
                    "Dune,Small,Rounded,1",
                    "Cyan,Small,Pointed,1",
                    "Dune,Small,Rounded,1",
                    "Dune,Large,Rounded,0",
                    "Cyan,Small,Twisted,1",
                    "Blue,Small,Rounded,0",
                    "Aqua,Small,Pointed,1",
                    "Aqua,Small,Pointed,1",
                    "Dune,Small,Twisted,0",
                    "Blue,Small,Rounded,0",
                    "Dune,Small,Rounded,0",
                    "Blue,Small,Twisted,0",
                    "Dune,Small,Rounded,0",
                    "Aqua,Large,Pointed,1",
                    "Dune,Large,Rounded,0",
                    "Dune,Small,Rounded,0",
                    "Dune,Small,Rounded,0",
                    "Cyan,Large,Rounded,0",
                    "Dune,Small,Twisted,0",
                    "Dune,Large,Twisted,0",
                    "Dune,Small,Rounded,0",
                    "Dune,Small,Rounded,0",
                    "Dune,Large,Rounded,0",
                    "Aqua,Large,Rounded,1",
                    "Aqua,Small,Rounded,0",
                    "Aqua,Small,Rounded,1",
                    "Dune,Small,Rounded,0",
                    "Blue,Small,Rounded,0" };
            int i = 0;
            foreach (string data in datas)
            {
                string[] tokens = data.Split(',');
                for (int j = 0; j < cols; ++j)
                    result[i][j] = tokens[j];
                ++i;
            }
            return result;
        }
        string[][] LoadData(string fn, int rows, int cols)
        {
            string[][] result = Matrix.MatrixString(rows, cols);
            List<string> datas = File.ReadAllLines(fn).ToList();
            int i = 0;
            foreach (string data in datas)
            {
                string[] tokens = data.Split(',');
                for (int j = 0; j < cols; ++j)
                    result[i][j] = tokens[j];
                ++i;
            }
            return result;
        }

    }

}
