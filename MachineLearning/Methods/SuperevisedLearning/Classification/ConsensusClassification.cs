using System;

namespace MachineLearning.SuperevisedLearning.Classification
{
    class ConsensusClassification
    {
        ConsensusClassification()
        {
            Console.WriteLine("\nBegin consensus classification demo");
            Console.WriteLine("Goal is predict political party based on 16 votes \n");
            //string[][] allData = LoadData("..\\..\\VotingRaw.txt");
            string[][] allData = new string[100][];
            allData[0] = new string[] { "n", "y", "y", "n", "y", "y", "n", "n", "n", "n", "n", "n", "y", "y", "y", "y", "democrat" };
            allData[1] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[2] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[3] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[4] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[5] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[6] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[7] = new string[] { "y", "n", "n", "y", "y", "n", "y", "y", "y", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[8] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[9] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[10] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "y", "n", "y", "y", "democrat" };
            allData[11] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[12] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[13] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[14] = new string[] { "y", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "n", "y", "y", "n", "y", "republican" };
            allData[15] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[16] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "y", "n", "y", "y", "democrat" };
            allData[17] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "n", "y", "democrat" };
            allData[18] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[19] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "n", "y", "democrat" };
            allData[20] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "n", "n", "n", "n", "n", "y", "n", "y", "democrat" };
            allData[21] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[22] = new string[] { "y", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[23] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "republican" };
            allData[24] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "y", "republican" };
            allData[25] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[26] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[27] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[28] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "n", "y", "democrat" };
            allData[29] = new string[] { "y", "y", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[30] = new string[] { "n", "y", "n", "y", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "n", "y", "republican" };
            allData[31] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[32] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[33] = new string[] { "y", "y", "y", "y", "n", "n", "y", "y", "y", "y", "y", "n", "n", "y", "n", "y", "republican" };
            allData[34] = new string[] { "y", "n", "y", "y", "y", "n", "y", "n", "y", "y", "n", "n", "y", "y", "n", "y", "republican" };
            allData[35] = new string[] { "y", "n", "y", "n", "n", "y", "y", "y", "y", "y", "y", "n", "n", "y", "y", "y", "democrat" };
            allData[36] = new string[] { "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "n", "y", "y", "n", "n", "democrat" };
            allData[37] = new string[] { "n", "y", "y", "y", "y", "y", "n", "y", "y", "y", "y", "y", "y", "y", "n", "y", "democrat" };
            allData[38] = new string[] { "y", "y", "y", "n", "y", "y", "n", "n", "n", "y", "y", "n", "y", "y", "n", "y", "democrat" };
            allData[39] = new string[] { "n", "n", "n", "y", "y", "n", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[40] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[41] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[42] = new string[] { "n", "n", "y", "n", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "y", "democrat" };
            allData[43] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[44] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[45] = new string[] { "n", "y", "y", "n", "y", "y", "y", "n", "y", "y", "y", "n", "y", "y", "n", "y", "democrat" };
            allData[46] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[47] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[48] = new string[] { "y", "n", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[49] = new string[] { "y", "n", "y", "n", "y", "y", "n", "n", "n", "n", "n", "n", "n", "n", "n", "y", "democrat" };
            allData[50] = new string[] { "y", "n", "n", "n", "y", "y", "y", "n", "n", "y", "y", "n", "n", "y", "n", "y", "democrat" };
            allData[51] = new string[] { "y", "y", "y", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "n", "n", "y", "democrat" };
            allData[52] = new string[] { "y", "n", "n", "n", "y", "y", "n", "n", "n", "n", "y", "y", "n", "y", "n", "y", "democrat" };
            allData[53] = new string[] { "y", "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "n", "y", "n", "y", "democrat" };
            allData[54] = new string[] { "y", "y", "y", "n", "n", "n", "n", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[55] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[56] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[57] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "n", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[58] = new string[] { "y", "y", "y", "y", "y", "n", "y", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[59] = new string[] { "n", "y", "y", "n", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[60] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[61] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "n", "y", "n", "y", "republican" };
            allData[62] = new string[] { "n", "n", "y", "n", "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "democrat" };
            allData[63] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[64] = new string[] { "n", "n", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[65] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "y", "republican" };
            allData[66] = new string[] { "n", "n", "y", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "n", "y", "democrat" };
            allData[67] = new string[] { "y", "n", "y", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[68] = new string[] { "n", "n", "n", "y", "n", "n", "y", "y", "y", "y", "n", "n", "y", "y", "n", "y", "republican" };
            allData[69] = new string[] { "n", "n", "n", "y", "y", "y", "y", "y", "y", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[70] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[71] = new string[] { "n", "n", "n", "n", "n", "n", "y", "y", "y", "y", "n", "y", "y", "y", "y", "y", "democrat" };
            allData[72] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "y", "republican" };
            allData[73] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "y", "n", "y", "y", "democrat" };
            allData[74] = new string[] { "y", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "y", "republican" };
            allData[75] = new string[] { "n", "y", "y", "n", "n", "y", "n", "y", "y", "y", "y", "n", "y", "n", "y", "y", "democrat" };
            allData[76] = new string[] { "n", "n", "y", "n", "n", "y", "y", "y", "y", "y", "y", "n", "y", "y", "n", "y", "democrat" };
            allData[77] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[78] = new string[] { "y", "y", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "y", "n", "n", "republican" };
            allData[79] = new string[] { "n", "y", "n", "y", "y", "y", "n", "n", "n", "y", "n", "y", "y", "y", "n", "n", "republican" };
            allData[80] = new string[] { "n", "y", "n", "n", "y", "y", "n", "n", "n", "n", "n", "y", "y", "y", "y", "y", "democrat" };
            allData[81] = new string[] { "n", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "y", "y", "y", "n", "y", "democrat" };
            allData[82] = new string[] { "n", "y", "y", "n", "y", "y", "y", "n", "n", "n", "y", "y", "y", "y", "n", "y", "democrat" };
            allData[83] = new string[] { "n", "y", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "y", "n", "y", "republican" };
            allData[84] = new string[] { "y", "n", "y", "y", "y", "y", "y", "y", "n", "y", "n", "y", "n", "y", "y", "y", "republican" };
            allData[85] = new string[] { "y", "n", "y", "y", "y", "y", "y", "y", "n", "y", "y", "y", "n", "y", "y", "y", "republican" };
            allData[86] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "y", "n", "y", "democrat" };
            allData[87] = new string[] { "n", "n", "n", "n", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "y", "democrat" };
            allData[88] = new string[] { "n", "y", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[89] = new string[] { "n", "n", "y", "y", "n", "n", "y", "y", "y", "y", "n", "n", "n", "y", "y", "y", "republican" };
            allData[90] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "y", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[91] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[92] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[93] = new string[] { "n", "y", "y", "n", "n", "n", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };
            allData[94] = new string[] { "y", "n", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[95] = new string[] { "n", "n", "n", "n", "n", "y", "y", "y", "y", "n", "y", "n", "n", "y", "y", "y", "democrat" };
            allData[96] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[97] = new string[] { "n", "n", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "y", "y", "y", "democrat" };
            allData[98] = new string[] { "y", "y", "y", "n", "n", "n", "y", "y", "y", "n", "n", "n", "n", "n", "y", "y", "democrat" };
            allData[99] = new string[] { "y", "n", "y", "n", "n", "y", "y", "y", "y", "y", "y", "n", "n", "n", "y", "y", "democrat" };

            Console.WriteLine("All data: \n");
            Matrix.ShowMatrix(allData, 5, true);

            Console.WriteLine("Creating 80-20 train-test data");
            string[][] trainData;
            string[][] testData;
            MakeTrainTest(allData, 0, out trainData, out testData); // 0 = seed

            Console.WriteLine("Training data: \n");
            Matrix.ShowMatrix(trainData, 3, true);

            Console.WriteLine("Test data: \n");
            Matrix.ShowMatrix(testData, 3, true);

            int numConditions = 5; // conditions per rule
            int maxNumRules = 500;
            double minAccuracy = 0.90; // min % rule accuracy

            Console.WriteLine("Setting number conditions per rule = " + numConditions);
            Console.WriteLine("Setting max number simple rules    = " + maxNumRules);
            Console.WriteLine("Setting simple rule min accuracy   = " + minAccuracy.ToString("F2"));
            ConsensusClassifier cc = new ConsensusClassifier(numConditions, maxNumRules);

            Console.WriteLine("\nStarting training");
            cc.Train(trainData, minAccuracy);
            Console.WriteLine("Done");
            Console.WriteLine("Created " + cc.RuleCount() + " simple rules");

            double trainAcc = cc.Accuracy(trainData);
            Console.WriteLine("\nAccuracy on train data = " + trainAcc.ToString("F4"));

            int numCorrect, numWrong, numUnknown;
            double testAcc = cc.Accuracy(testData, out numCorrect, out numWrong, out numUnknown);
            Console.WriteLine("\nAccuracy on test data  = " + testAcc.ToString("F4"));
            Console.WriteLine("Number correct = " + numCorrect);
            Console.WriteLine("Number wrong   = " + numWrong);
            Console.WriteLine("Number unknown = " + numUnknown);

            //string[] newData = new string[] { "y", "y", "y", "y", "y", "y", "y", "y", "n", "n", "n", "n", "n", "n", "n", "n" }; // LR gives dem (0)
            //int party = cc.ComputeOutput(newData);
            //Console.WriteLine("Predicted = " + party);

            Console.WriteLine("\nEnd consensus classification demo\n");
            Console.ReadLine();
        }
        //static string[][] LoadData(string catDataFile)
        //{
        //  // republican,n,y,n,y,y,y,n,n,n,n,n,y,y,y,n,?
        //  // democrat,?,y,y,?,y,y,n,n,n,n,y,n,y,y,n,n

        //  // prelim scan
        //  FileStream ifs = new FileStream(catDataFile, FileMode.Open);
        //  StreamReader sr = new StreamReader(ifs);
        //  string line = "";
        //  int numRows = 0;
        //  while ((line = sr.ReadLine()) != null)
        //  {
        //    //if (line.IndexOf('?') < 0) // usually -1 means not found
        //      ++numRows;
        //  }
        //  sr.Close();
        //  ifs.Close();

        //  string[][] result = new string[numRows][];

        //  ifs = new FileStream(catDataFile, FileMode.Open);
        //  sr = new StreamReader(ifs);

        //  string[] tokens = null;

        //  int i = 0;
        //  while ((line = sr.ReadLine()) != null)
        //  {
        //    //if (line.IndexOf('?') >= 0)
        //    //  continue;
        //    //Console.WriteLine("allData[" + i + " ] = new string[] { \"" + line + "\" };");

        //    tokens = line.Split(',');
        //    int numCols = tokens.Length;
        //    result[i] = new string[numCols]; // data file has 17 cols
        //    result[i][numCols - 1] = tokens[0]; // put party in last col
        //    for (int j = 1; j < numCols; ++j)
        //    {
        //      if (tokens[j] == "?")
        //        tokens[j] = "n";
        //      result[i][j - 1] = tokens[j]; // 'y', 'n', not '?' (missing)

        //    }

        //    Console.Write("allData[" + i + " ] = new string[] { \"");
        //    for (int j = 0; j < result[i].Length; ++j)
        //      Console.Write(result[i][j] + ",");
        //    Console.WriteLine("\" };");

        //    ++i;
        //  }

        //  sr.Close(); ifs.Close();
        //  return result; ;
        //} // LoadData

        static void MakeTrainTest(string[][] allData, int seed, out string[][] trainData, out string[][] testData)
        {
            Random rnd = new Random(seed);
            int totRows = allData.Length;
            int numTrainRows = (int)(totRows * 0.80); // 80-20 hard-coded split
            int numTestRows = totRows - numTrainRows;
            trainData = new string[numTrainRows][];
            testData = new string[numTestRows][];

            string[][] copy = new string[allData.Length][]; // ref copy of all data
            for (int i = 0; i < copy.Length; ++i)
                copy[i] = allData[i];

            for (int i = 0; i < copy.Length; ++i) // scramble order
            {
                int r = rnd.Next(i, copy.Length);
                string[] tmp = copy[r];
                copy[r] = copy[i];
                copy[i] = tmp;
            }
            for (int i = 0; i < numTrainRows; ++i)
                trainData[i] = copy[i];

            for (int i = 0; i < numTestRows; ++i)
                testData[i] = copy[i + numTrainRows];
        } // MakeTrainTest


    }

}
