using System;
using System.Collections.Generic;

namespace MachineLearning.SuperevisedLearning.Classification.DecisionTrees
{
    public class DecisionTree
    {
        public int numNodes;
        public int numClasses;
        public List<Node> tree;

        public DecisionTree(int numNodes, int numClasses)
        {
            this.numNodes = numNodes;
            this.numClasses = numClasses;
            this.tree = new List<Node>();
            for (int i = 0; i < numNodes; ++i)
                this.tree.Add(new Node());
        }

        public void BuildTree(double[][] dataX, int[] dataY)
        {
            // prep the list and the root node
            int n = dataX.Length;

            List<int> allRows = new List<int>();
            for (int i = 0; i < n; ++i)
                allRows.Add(i);

            this.tree[0].rows = new List<int>(allRows);

            for (int i = 0; i < this.numNodes; ++i)  // finish root, and do remaining
            {
                this.tree[i].nodeID = i;

                SplitInfo si = GetSplitInfo(dataX, dataY, this.tree[i].rows, this.numClasses);  // get the split info
                tree[i].splitCol = si.splitCol;
                tree[i].splitVal = si.splitVal;

                tree[i].classCounts = ComputeClassCts(dataY, this.tree[i].rows, this.numClasses);
                tree[i].predictedClass = Vector.IndexMax(tree[i].classCounts);

                int leftChild = (2 * i) + 1;
                int rightChild = (2 * i) + 2;

                if (leftChild < numNodes)
                    tree[leftChild].rows = new List<int>(si.lessRows);
                if (rightChild < numNodes)
                    tree[rightChild].rows = new List<int>(si.greaterRows);
            } // i

        } // BuildTree()

        public void Show()
        {
            for (int i = 0; i < this.numNodes; ++i)
                ShowNode(i);
        }

        public void ShowNode(int nodeID)
        {
            Console.WriteLine("\n==========");
            Console.WriteLine("Node ID: " + this.tree[nodeID].nodeID);
            Console.WriteLine("Node split column: " + this.tree[nodeID].splitCol);
            Console.WriteLine("Node split value: " + this.tree[nodeID].splitVal.ToString("F2"));
            Console.Write("Node class counts: ");
            for (int c = 0; c < this.numClasses; ++c)
                Console.Write(this.tree[nodeID].classCounts[c] + "  ");
            Console.WriteLine("");
            Console.WriteLine("Node predicted class: " + Vector.IndexMax(this.tree[nodeID].classCounts));
            Console.WriteLine("==========");
        }

        public int Predict(double[] x, bool verbose)
        {
            bool vb = verbose;
            int result = -1;
            int currNodeID = 0;
            string rule = "IF (*)";  // if any column is any value . . 
            while (true)
            {
                if (this.tree[currNodeID].rows.Count == 0)  // at an empty node
                    break;

                if (vb) Console.WriteLine("\ncurr node id = " + currNodeID);

                int sc = this.tree[currNodeID].splitCol;
                double sv = this.tree[currNodeID].splitVal;
                double v = x[sc];
                if (vb) Console.WriteLine("Comparing " + sv + " in column " + sc + " with " + v);

                if (v < sv)
                {
                    if (vb) Console.WriteLine("attempting move left");

                    currNodeID = (2 * currNodeID) + 1;
                    if (currNodeID >= this.tree.Count)
                        break;
                    result = this.tree[currNodeID].predictedClass;
                    rule += " AND (column " + sc + " < " + sv + ")";
                }
                else
                {
                    if (vb) Console.WriteLine("attempting move right");
                    currNodeID = (2 * currNodeID) + 2;
                    if (currNodeID >= this.tree.Count)
                        break;
                    result = this.tree[currNodeID].predictedClass;
                    rule += " AND (column " + sc + " >= " + sv + ")";
                }

                if (vb) Console.WriteLine("new node id = " + currNodeID);
            }

            if (vb) Console.WriteLine("\n" + rule);
            if (vb) Console.WriteLine("Predcited class = " + result);

            return result;
        } // Prediction

        private static SplitInfo GetSplitInfo(double[][] dataX, int[] dataY, List<int> rows, int numClasses)
        {
            // given a set of parent rows, find the col and value, and less-rows and greater-rows of
            // partition that gives lowest resulting mean impurity or entropy
            int nCols = dataX[0].Length;
            SplitInfo result = new SplitInfo();

            int bestSplitCol = 0;
            double bestSplitVal = 0.0;
            double bestImpurity = double.MaxValue;
            List<int> bestLessRows = new List<int>();
            List<int> bestGreaterRows = new List<int>();  // actually >=

            foreach (int i in rows)  // traverse the specified rows of the ref data
            {
                for (int j = 0; j < nCols; ++j)
                {
                    double splitVal = dataX[i][j];  // curr value to evaluate as possible best split value
                    List<int> lessRows = new List<int>();
                    List<int> greaterRows = new List<int>();
                    foreach (int ii in rows)  // walk down curr column
                    {
                        if (dataX[ii][j] < splitVal)
                            lessRows.Add(ii);
                        else
                            greaterRows.Add(ii);
                    } // ii

                    double meanImp = Impurity.MeanImpurity(dataY, lessRows, greaterRows, numClasses);

                    if (meanImp < bestImpurity)
                    {
                        bestImpurity = meanImp;
                        bestSplitCol = j;
                        bestSplitVal = splitVal;

                        bestLessRows = new List<int>(lessRows);  // could use a CopyOf() helper
                        bestGreaterRows = new List<int>(greaterRows);
                    }

                } // j
            } // i

            result.splitCol = bestSplitCol;
            result.splitVal = bestSplitVal;
            result.lessRows = new List<int>(bestLessRows);
            result.greaterRows = new List<int>(bestGreaterRows);

            return result;
        }

        private static int[] ComputeClassCts(int[] dataY, List<int> rows, int numClasses)
        {
            int[] result = new int[numClasses];
            foreach (int i in rows)
            {
                int c = dataY[i];
                ++result[c];
            }
            return result;
        }
        public double Accuracy(double[][] dataX, int[] dataY)
        {
            int numCorrect = 0;
            int numWrong = 0;
            for (int i = 0; i < dataX.Length; ++i)
            {
                int predicted = Predict(dataX[i], verbose: false);
                int actual = dataY[i];
                if (predicted == actual)
                    ++numCorrect;
                else
                    ++numWrong;
            }
            // Console.WriteLine("correct = " + numCorrect);
            // Console.WriteLine("wrong   = " + numWrong);
            return (numCorrect * 1.0) / (numWrong + numCorrect);
        }

        //private static List<int> CopyOf(List<int> rows)
        //{
        //  List<int> result = new List<int>();
        //  foreach (int i in rows)
        //    result.Add(i);
        //  return result;
        //}

        // ----------
        public void DecisionTreeTest()

        {
            Console.WriteLine("\nBegin decision tree demo \n");

            double[][] dataX = new double[30][];
            dataX[0] = new double[] { 5.1, 3.5, 1.4, 0.2 };  // 0
            dataX[1] = new double[] { 4.9, 3.0, 1.4, 0.2 };
            dataX[2] = new double[] { 4.7, 3.2, 1.3, 0.2 };
            dataX[3] = new double[] { 4.6, 3.1, 1.5, 0.2 };
            dataX[4] = new double[] { 5.0, 3.6, 1.4, 0.2 };
            dataX[5] = new double[] { 5.4, 3.9, 1.7, 0.4 };
            dataX[6] = new double[] { 4.6, 3.4, 1.4, 0.3 };
            dataX[7] = new double[] { 5.0, 3.4, 1.5, 0.2 };
            dataX[8] = new double[] { 4.4, 2.9, 1.4, 0.2 };
            dataX[9] = new double[] { 4.9, 3.1, 1.5, 0.1 };

            dataX[10] = new double[] { 7.0, 3.2, 4.7, 1.4 };  // 1
            dataX[11] = new double[] { 6.4, 3.2, 4.5, 1.5 };
            dataX[12] = new double[] { 6.9, 3.1, 4.9, 1.5 };
            dataX[13] = new double[] { 5.5, 2.3, 4.0, 1.3 };
            dataX[14] = new double[] { 6.5, 2.8, 4.6, 1.5 };
            dataX[15] = new double[] { 5.7, 2.8, 4.5, 1.3 };
            dataX[16] = new double[] { 6.3, 3.3, 4.7, 1.6 };
            dataX[17] = new double[] { 4.9, 2.4, 3.3, 1.0 };
            dataX[18] = new double[] { 6.6, 2.9, 4.6, 1.3 };
            dataX[19] = new double[] { 5.2, 2.7, 3.9, 1.4 };

            dataX[20] = new double[] { 6.3, 3.3, 6.0, 2.5 };   // 2
            dataX[21] = new double[] { 5.8, 2.7, 5.1, 1.9 };
            dataX[22] = new double[] { 7.1, 3.0, 5.9, 2.1 };
            dataX[23] = new double[] { 6.3, 2.9, 5.6, 1.8 };
            dataX[24] = new double[] { 6.5, 3.0, 5.8, 2.2 };
            dataX[25] = new double[] { 7.6, 3.0, 6.6, 2.1 };
            dataX[26] = new double[] { 4.9, 2.5, 4.5, 1.7 };
            dataX[27] = new double[] { 7.3, 2.9, 6.3, 1.8 };
            dataX[28] = new double[] { 6.7, 2.5, 5.8, 1.8 };
            dataX[29] = new double[] { 7.2, 3.6, 6.1, 2.5 };

            int[] dataY =
              new int[30] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                      1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
                      2, 2, 2, 2, 2, 2, 2, 2, 2, 2 };

            Console.WriteLine("Iris 30-item subset looks like: ");
            Console.WriteLine("5.1, 3.5, 1.4, 0.2 -> 0");
            Console.WriteLine("7.0, 3.2, 4.7, 1.4 -> 1");
            Console.WriteLine("6.3, 3.3, 6.0, 2.5 -> 2");
            Console.WriteLine(" . . . ");

            Console.WriteLine("\nBuilding 7-node 3-class decision tree");
            DecisionTree dt = new DecisionTree(7, 3);
            dt.BuildTree(dataX, dataY);

            // Console.WriteLine("\nTree is: ");
            // dt.Show();  // show all nodes in tree

            Console.WriteLine("\nDone. Nodes 0 and 4 are:");
            dt.ShowNode(0);
            dt.ShowNode(4);

            Console.WriteLine("\nComputing prediction accuracy on reference data:");
            double acc = dt.Accuracy(dataX, dataY);
            Console.WriteLine("Classification accuracy = " + acc.ToString("F4"));

            double[] x = new double[] { 6.0, 2.0, 3.0, 4.0 };
            Console.WriteLine("\nPredicting class for (6.0, 2.0, 3.0, 4.0)");
            int predClass = dt.Predict(x, verbose: true);

            Console.WriteLine("\nEnd demo ");
            Console.ReadLine();
        }
        public static void ShowData(double[][] dataX, int[] dataY)
        {
            for (int i = 0; i < dataX.Length; ++i)
            {
                for (int j = 0; j < dataX[0].Length; ++j)
                {
                    Console.Write(dataX[i][j].ToString("F1").PadRight(7));
                }
                Console.Write(" -> ");
                Console.WriteLine(dataY[i]);
            }
        }

        public static void ShowList(List<int> lst)
        {
            for (int i = 0; i < lst.Count; ++i)
                Console.Write("[" + lst[i] + "]  ");
            Console.WriteLine("");
        }

        public static void ShowClasses(int[] dataY, List<int> rows)
        {
            Console.Write("( ");
            for (int i = 0; i < rows.Count; ++i)
            {
                int row = rows[i];
                int cls = dataY[row];
                Console.Write(cls + " ");
            }
            Console.WriteLine(")");
        }

        public void DisorderDecisionTreeTest()
        {
            Console.WriteLine("\nBegin disorder for decision trees demo \n");

            int[] items1 = new int[] { 0, 0, 2, 2, 1 };
            double impurity1 = Impurity.GiniImpurity(items1, new List<int>() { 0, 1, 2, 3, 4 }, 3);
            Console.WriteLine("The impurity of (0, 0, 2, 2, 1) = ");
            Console.WriteLine(impurity1.ToString("F4"));

            int[] items2 = new int[] { 1, 1 };
            double impurity2 = Impurity.GiniImpurity(items2, new List<int>() { 0, 1 }, 3);
            Console.WriteLine("The impurity of (1, 1) = ");
            Console.WriteLine(impurity2.ToString("F4"));

            double[][] dataX = new double[8][];
            dataX[0] = new double[] { 2.0, 10.0, 21.0, 25.0 };  // 0
            dataX[1] = new double[] { 4.0, 16.0, 19.0, 27.0 };
            dataX[2] = new double[] { 6.0, 14.0, 17.0, 29.0 };
            dataX[3] = new double[] { 8.0, 12.0, 18.0, 31.0 };
            dataX[4] = new double[] { 7.0, 15.0, 20.0, 26.0 };
            dataX[5] = new double[] { 3.0, 13.0, 22.0, 28.0 };
            dataX[6] = new double[] { 2.0, 11.0, 23.0, 30.0 };
            dataX[7] = new double[] { 1.0, 9.0, 24.0, 32.0 };

            int[] dataY = new int[8] { 0, 1, 2, 0, 1, 2, 0, 1 };

            Console.WriteLine("\nDummy dataX and dataY data: \n");
            ShowData(dataX, dataY);

            Console.WriteLine("\nComputing split info for rows (0, 1, 2, 4, 5, 6, 7)");

            List<int> srcRows = new List<int>() { 0, 1, 2, 4, 5, 6, 7 };  // not row [3]
            SplitInfo si = GetSplitInfo(dataX, dataY, srcRows, 3);

            Console.WriteLine("\nSplit results: \n");
            Console.WriteLine("split column = " +
              si.splitCol);
            Console.WriteLine("split value  = " +
              si.splitVal.ToString("F1"));

            Console.Write("\nless-than rows: ");
            ShowList(si.lessRows);
            Console.Write("less-than classes: ");
            ShowClasses(dataY, si.lessRows);

            Console.Write("\ngreater-equal rows: ");
            ShowList(si.greaterRows);
            Console.Write("greater-equal classes: ");
            ShowClasses(dataY, si.greaterRows);

            Console.WriteLine("\nMean impurity of split = " + si.meanImpurity.ToString("F4"));

            Console.WriteLine("\nEnd demo");
            Console.ReadLine();
        } // Main
        public class Node
        {
            public int nodeID;
            public List<int> rows;  // which ref data rows
            public int splitCol;
            public double splitVal;
            public int[] classCounts;
            public int predictedClass;
        }


    } // DecisionTree class

}
