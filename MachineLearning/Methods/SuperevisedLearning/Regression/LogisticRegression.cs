using System;
using System.IO;

namespace MachineLearning.SuperevisedLearning.Regression
{
    public class LogisticRegression
    {
        /// <summary>
        /// Learning Algorithm of Logistic Regression
        /// </summary>
        /// <param name="inputs">Input parameters</param>
        /// <param name="outputs">Corresponding outputs</param>
        /// <param name="theta">Terms which forms the Hypothesis</param>
        /// <param name="alpha">To Control the Rate</param>      
        public double[] Learn(double[][] inputs, double[] outputs, double[] theta, double alpha)
        {

            double[] h = new double[inputs.Length];
            int k = 0;
            double cost = 0.0;
            double[] newtheta = new double[theta.Length];
            while (true)
            {
                foreach (double[] input in inputs)
                {
                    h[k] = Normalise(VectorProduct(input, theta));
                    if (k + 1 < inputs.Length)
                    {
                        k++;
                    }
                }
                double newcost = CalculateCost(h, outputs);
                newtheta = CalculateTheta(inputs, h, outputs, theta, alpha);
                Console.WriteLine("cost: " + newcost);
                //Console.WriteLine("cost Difference : " + (Math.Abs(newcost) - Math.Abs(cost)));
                if (Math.Abs(Math.Abs(newcost) - Math.Abs(cost)) < 0.001)
                    break;
                else
                    cost = newcost;
                theta = newtheta;
            }
            return h;
        }

        static double CalculateCost(double[] h, double[] outputs)
        {
            double cost = 0.0;
            if (h.Length == outputs.Length)
            {
                for (int i = 0; i < h.Length; i++)
                {
                    cost += (-outputs[i] * Math.Log(h[i])) - ((1 - outputs[i]) * Math.Log(1 - h[i]));
                }
            }
            return cost / h.Length;
        }

        static double[] CalculateTheta(double[][] inputs, double[] h, double[] outputs, double[] theta, double alpha)
        {
            double[] newtheta = new double[theta.Length];
            double[] delta = new double[theta.Length];
            for (int i = 0; i < theta.Length; i++)
            {
                for (int j = 0; j < inputs.Length; j++)
                {
                    delta[i] += (h[j] - outputs[j]) * inputs[j][i];
                }
                delta[i] *= alpha;
            }
            for (int k = 0; k < delta.Length; k++)
            {
                newtheta[k] = theta[k] - delta[k];
            }

            return newtheta;
        }

        #region helpers 

        public static double[][] ReadInputFromFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            double[][] data = new double[lines.Length][];
            for (int i = 0; i < lines.Length; i++)
            {
                string[] entry = lines[i].Split(new char[] { ',' });
                data[i] = new double[entry.Length];
                for (int j = 0; j < entry.Length; j++)
                {
                    data[i][j] = double.Parse(entry[j]);
                }
            }
            return data;
        }

        public static double[] ReadDataFromFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            double[] data = new double[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                data[i] = double.Parse(lines[i]);
            }
            return data;
        }

        static double VectorProduct(double[] mul1, double[] mul2)
        {
            double product = 0.0;
            if (mul1.Length == mul2.Length)
            {
                for (int i = 0; i < mul1.Length; i++)
                {

                    product += mul1[i] * mul2[i];
                }
            }
            return product;
        }

        static double Normalise(double val)
        {
            return (1 / (1 + Math.Pow(Math.E, (-val))));
        }


        static void Display(double[] arr)
        {
            foreach (double elem in arr)
            {
                Console.WriteLine(elem + " ");
            }
        }

        public static double[][] PrependWithOnes(double[][] arr)
        {
            double[][] newarr = new double[arr.Length][];
            for (int i = 0; i < arr.Length; i++)
            {
                newarr[i] = new double[arr[i].Length + 1];
                newarr[i][0] = 1;
                for (int j = 0; j < arr[i].Length; j++)
                {
                    newarr[i][j + 1] = arr[i][j];
                }
            }
            return newarr;
        }
        #endregion

    }

    public class LogisticRegressionTest
    {
        #region File
        /*
        6.1101,17.592
5.5277,9.1302
8.5186,13.662
7.0032,11.854
5.8598,6.8233
8.3829,11.886
7.4764,4.3483
8.5781,12
6.4862,6.5987
5.0546,3.8166
5.7107,3.2522
14.164,15.505
5.734,3.1551
8.4084,7.2258
5.6407,0.71618
5.3794,3.5129
6.3654,5.3048
5.1301,0.56077
6.4296,3.6518
7.0708,5.3893
6.1891,3.1386
20.27,21.767
5.4901,4.263
6.3261,5.1875
5.5649,3.0825
18.945,22.638
12.828,13.501
10.957,7.0467
13.176,14.692
22.203,24.147
5.2524,-1.22
6.5894,5.9966
9.2482,12.134
5.8918,1.8495
8.2111,6.5426
7.9334,4.5623
8.0959,4.1164
5.6063,3.3928
12.836,10.117
6.3534,5.4974
5.4069,0.55657
6.8825,3.9115
11.708,5.3854
5.7737,2.4406
7.8247,6.7318
7.0931,1.0463
5.0702,5.1337
5.8014,1.844
11.7,8.0043
5.5416,1.0179
7.5402,6.7504
5.3077,1.8396
7.4239,4.2885
7.6031,4.9981
6.3328,1.4233
6.3589,-1.4211
6.2742,2.4756
5.6397,4.6042
9.3102,3.9624
9.4536,5.4141
8.8254,5.1694
5.1793,-0.74279
21.279,17.929
14.908,12.054
18.959,17.054
7.2182,4.8852
8.2951,5.7442
10.236,7.7754
5.4994,1.0173
20.341,20.992
10.136,6.6799
7.3345,4.0259
6.0062,1.2784
7.2259,3.3411
5.0269,-2.6807
6.5479,0.29678
7.5386,3.8845
5.0365,5.7014
10.274,6.7526
5.1077,2.0576
5.7292,0.47953
5.1884,0.20421
6.3557,0.67861
9.7687,7.5435
6.5159,5.3436
8.5172,4.2415
9.1802,6.7981
6.002,0.92695
5.5204,0.152
5.0594,2.8214
5.7077,1.8451
7.6366,4.2959
5.8707,7.2029
5.3054,1.9869
8.2934,0.14454
13.394,9.0551
5.4369,0.61705*/
        #endregion
        public void TestLearn()
        {
            double[][] inputs = new double[4][] { new double[] { 1, 2 }, new double[] { 1, 3 }, new double[] { 1, 4 }, new double[] { 1, 5 } };
            //double[][] inputs = LogisticRegression.ReadInputFromFile("exe1data1.txt");
            double[] outputs = new double[] { 1, 1, 1, 0 };
            //double[] outputs = LogisticRegression.ReadDataFromFile("
            double alpha = 0.03;
            double[] theta = new double[] { 1, 1 };
            LogisticRegression lr = new LogisticRegression();
            double[] newtheta = lr.Learn(inputs, outputs, theta, alpha);
            DisplayArray(newtheta);

        }

        public void TestPrependingOnes()
        {
            double[][] input = new double[1][] { new double[] { 2, 2 } };
            double[][] output = LogisticRegression.PrependWithOnes(input);
            DisplayArray(output[0]);
            //Assert.IsTrue(output[0][0] == 1);
        }

        public void TestFileRead()
        {
            double[][] filevalues = LogisticRegression.ReadInputFromFile("ex1data1.txt");
            Console.WriteLine(filevalues[0][0]);
            //Assert.IsNotNull(filevalues, "File contents not Read Properly");
        }


        static void DisplayArray(double[] arr)
        {
            foreach (double elem in arr)
            {
                Console.WriteLine(elem + " ");
            }
        }
    }

}
