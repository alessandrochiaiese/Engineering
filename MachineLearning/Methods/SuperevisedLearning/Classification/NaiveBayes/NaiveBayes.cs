using Language.NaturalProcessingLanguage.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace MachineLearning.SuperevisedLearning.Classification.NaiveBayes
{

    public class Row
    {
        public int nClusterIndex = -1;
        public List<int> m_files = new List<int>(0);
        public List<int> m_data = new List<int>(0);
        public List<int> m_pos = new List<int>(0);
        public double norm = 0.0;
    }

    class NB
    {
        private int[] m_fileCat = null;
        private int[] m_files = null;
        private int[] m_tabooList = null;
        private string[] m_fileName = null;
        public List<Row> m_rows = new List<Row>();

        private int m_nWords = -1;
        private float[][] logP = null;
        private double[] m_sizeCoeff = null;
        NB()
        {
            string rootFolder = @"..//..//..//..//PATENTCORPUS128";
            string extension = "*.txt";
            string dataFolder = "data";
            string filesList = "ProcessedFilesList.txt";
            string dataFile = "DocWordMatrix.dat";
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            dataFolder = Path.Combine(path, dataFolder);
            filesList = Path.Combine(dataFolder, filesList);
            dataFile = Path.Combine(dataFolder, dataFile);

            DirectoryInfo di = new DirectoryInfo(rootFolder);
            if (!di.Exists)
            {
                Console.WriteLine("The data folder not found, please correct the path");
                return;
            }

            DateTime start = DateTime.Now;
            //
            //This is training sample, it is good only PATENTCORPUS128.
            //For other data training sample can be set in file ProcessedFilesList.txt
            //Example of two lines from ProcessedFilesList.txt:
            //3 0 C:\APOLAR\UTILITIES\PATENTCORPUS128\C399P7058343.txt
            //4 -1 C:\APOLAR\UTILITIES\PATENTCORPUS128\C399P7164866.txt
            //first number is index of processed file, second number is known category if >= 0 or
            //indicator that file to be categorized if < 0;
            //Make sure the full file name has no spaces or change parsing function.
            //
            int N = 128;
            int[] nChart = new int[N];
            for (int i = 0; i < N; ++i)
            {
                nChart[i] = -1;
            }
            nChart[0] = 0; nChart[1] = 0;
            nChart[16] = 1; nChart[17] = 1; nChart[18] = 1;
            nChart[32] = 2;
            nChart[48] = 3;
            nChart[64] = 4;
            nChart[80] = 5; nChart[81] = 5;
            nChart[96] = 6;
            nChart[112] = 7;
            //
            WordProcessing wp = new WordProcessing(dataFolder, filesList, dataFile);
            wp.processFiles(rootFolder, extension, nChart);

            //Following is Naive Bayes processing
            int nCategories = 8;  //that is good for PATENTCORPUS128.

            NB nb = new NB();
            nb.populateFileAndTabooLists(filesList);
            nb.readOnlyTrainingSet(dataFile, 0, nCategories);
            int nClusters = nb.getNumberOfClusters();
            if (nClusters <= 0)
            {
                Console.WriteLine("Training sample is not specified");
                return;
            }

            //nb.showClusters();
            if (!nb.mergeKnownClusters())
            {
                Console.WriteLine("Error merging known categories");
                return;
            }
            nb.showFilesInClusters();
            nb.computeCoeff();
            nb.buildMatrix();
            nb.readAndProcessAllData(dataFile, -1, nCategories);
            //nb.showActualCategories();

            //This is expected result. It is necessary only for estimation of accuracy
            //This data is good only for PATENTCORPUS128.
            int[] nExpected = new int[128];
            int nCatSize = 16;
            int nWhich = 0;
            for (int i = 0; i < 128; ++i)
            {
                nExpected[i] = nWhich;
                if ((i + 1) % nCatSize == 0)
                {
                    ++nWhich;
                }
            }
            Console.WriteLine("Accuracy {0}", nb.computeF_measure(nExpected, nCategories));

            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;
            double time = duration.Minutes * 60.0 + duration.Seconds + duration.Milliseconds / 1000.0;
            Console.WriteLine("Total processing time {0:########.00} seconds", time);
        }
        public void readOnlyTrainingSet(string datafile, int nLow, int nHigh)
        {
            m_rows.Clear();
            FileInfo fi = new FileInfo(datafile);
            long nBytes = fi.Length;
            int nNonZeros = (int)(nBytes / 10);
            int nRold = -1;
            int current_row = -1;
            bool isStarted = false;
            using (FileStream stream = new FileStream(datafile, FileMode.Open))
            {
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    for (long i = 0; i < nNonZeros; ++i)
                    {
                        int nR = reader.ReadInt32();
                        int nC = reader.ReadInt32();
                        short sum = reader.ReadInt16();
                        if (nC > m_nWords) m_nWords = nC;
                        if (nR != nRold)
                        {
                            bool isFound = false;
                            int index = 0;
                            foreach (int k in m_files)
                            {
                                if (k == nR)
                                {
                                    isFound = true;
                                    break;
                                }
                                ++index;
                            }
                            if (isFound)
                            {
                                if (m_tabooList[index] >= nLow && m_tabooList[index] <= nHigh)
                                {
                                    m_rows.Add(new Row());
                                    ++current_row;
                                    m_rows[current_row].m_files.Add(nR);
                                    if (m_rows[current_row].nClusterIndex < 0)
                                    {
                                        m_rows[current_row].nClusterIndex = m_tabooList[index];
                                    }
                                    isStarted = true;
                                }
                            }
                            else
                            {
                                isStarted = false;
                            }
                            nRold = nR;
                        }
                        else
                        {
                            if (isStarted)
                            {
                                m_rows[current_row].m_pos.Add(nC);
                                m_rows[current_row].m_data.Add(sum);
                            }
                        }
                    }
                    reader.Close();
                }
                stream.Close();
            }
            ++m_nWords;
        }

        public void readAndProcessAllData(string datafile, int nLow, int nHigh)
        {
            FileInfo fi = new FileInfo(datafile);
            long nBytes = fi.Length;
            int nNonZeros = (int)(nBytes / 10);
            int nRold = -1;
            int nR = 0;
            bool isStarted = false;
            Row row = new Row();
            int cnt = 0;
            using (FileStream stream = new FileStream(datafile, FileMode.Open))
            {
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    for (long i = 0; i < nNonZeros; ++i)
                    {
                        nR = reader.ReadInt32();
                        int nC = reader.ReadInt32();
                        short sum = reader.ReadInt16();
                        if (nR != nRold)
                        {
                            bool isFound = false;
                            int index = 0;
                            foreach (int k in m_files)
                            {
                                if (k == nR)
                                {
                                    isFound = true;
                                    break;
                                }
                                ++index;
                            }
                            if (isFound)
                            {
                                if (m_tabooList[index] >= nLow && m_tabooList[index] <= nHigh)
                                {
                                    if (row.m_data.Count > 0)
                                    {
                                        m_fileCat[nR] = getCategory(row);
                                        ++cnt;
                                    }

                                    row.m_data.Clear();
                                    row.m_files.Clear();
                                    row.m_pos.Clear();

                                    row.m_files.Add(nR);
                                    if (row.nClusterIndex < 0)
                                    {
                                        row.nClusterIndex = m_tabooList[index];
                                    }
                                    isStarted = true;
                                }
                            }
                            else
                            {
                                isStarted = false;
                            }
                            nRold = nR;
                        }
                        else
                        {
                            if (isStarted)
                            {
                                row.m_pos.Add(nC);
                                row.m_data.Add(sum);
                            }
                        }
                    }
                    reader.Close();
                }
                stream.Close();
            }

            if (row.m_data.Count > 0)
            {
                m_fileCat[nR] = getCategory(row);
                ++cnt;
            }
        }

        public int getNumberOfTrainedClusters()
        {
            return m_rows.Count;
        }

        private bool parseFileListString(string s, ref int index, ref int taboo, ref string name)
        {
            if (s == null) return false;
            string[] local = s.Split(' ');
            if (local == null) return false;
            if (local.Length < 3) return false;

            try
            {
                index = Convert.ToInt32(local[0].Trim());
                taboo = Convert.ToInt32(local[1].Trim());
                name = local[2].Trim();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Environment.Exit(1);
            }

            return true;
        }

        public bool populateFileAndTabooLists(string listFiles)
        {
            if (!File.Exists(listFiles)) return false;

            int index = 0;
            int taboo = -1;
            string name = "";
            List<int> listIndex = new List<int>();
            List<int> listTaboo = new List<int>();
            List<string> listName = new List<string>();
            StreamReader fileListStream = new StreamReader(listFiles);
            string s = string.Empty;
            while (s != null)
            {
                s = fileListStream.ReadLine();
                if (!parseFileListString(s, ref index, ref taboo, ref name))
                {
                    break;
                }
                else
                {
                    listIndex.Add(index);
                    listTaboo.Add(taboo);
                    listName.Add(name);
                }
            }
            fileListStream.Close();

            int size = listIndex.Count;
            m_files = new int[size];
            m_tabooList = new int[size];
            m_fileName = new string[size];
            m_fileCat = new int[size];

            for (int i = 0; i < size; ++i)
            {
                m_files[i] = listIndex[i];
                m_tabooList[i] = listTaboo[i];
                m_fileName[i] = listName[i];
            }
            listIndex.Clear();
            listTaboo.Clear();
            listName.Clear();

            return true;
        }

        private Row mergeTwoRows(Row r1, Row r2)
        {
            Row merged = new Row();

            for (int i = 0; i < r1.m_files.Count; ++i)
            {
                merged.m_files.Add(r1.m_files[i]);
            }
            for (int i = 0; i < r2.m_files.Count; ++i)
            {
                merged.m_files.Add(r2.m_files[i]);
            }

            int index1 = 0;
            int index2 = 0;
            while (true)
            {
                if (r1.m_pos[index1] == r2.m_pos[index2])
                {
                    merged.m_pos.Add(r1.m_pos[index1]);
                    int sum = r1.m_data[index1];
                    if (r2.m_data[index2] > r1.m_data[index1])
                    {
                        sum = r2.m_data[index2];
                    }
                    merged.m_data.Add(sum);
                    ++index1;
                    ++index2;
                }
                else if (r1.m_pos[index1] > r2.m_pos[index2])
                {
                    merged.m_pos.Add(r2.m_pos[index2]);
                    merged.m_data.Add(r2.m_data[index2]);
                    ++index2;
                }
                else if (r1.m_pos[index1] < r2.m_pos[index2])
                {
                    merged.m_pos.Add(r1.m_pos[index1]);
                    merged.m_data.Add(r1.m_data[index1]);
                    ++index1;
                }
                if (index1 >= r1.m_pos.Count) break;
                if (index2 >= r2.m_pos.Count) break;
            }

            for (int i = index1; i < r1.m_pos.Count; ++i)
            {
                merged.m_pos.Add(r1.m_pos[i]);
                merged.m_data.Add(r1.m_data[i]);
            }

            for (int i = index2; i < r2.m_pos.Count; ++i)
            {
                merged.m_pos.Add(r2.m_pos[i]);
                merged.m_data.Add(r2.m_data[i]);
            }

            if (r1.nClusterIndex >= 0 && r2.nClusterIndex >= 0)
            {
                if (r1.nClusterIndex != r2.nClusterIndex)
                {
                    Console.WriteLine("Error: merging two knowingly different clusters {0} {1}", r1.nClusterIndex, r2.nClusterIndex);
                    Environment.Exit(0);
                }
            }

            if (r1.nClusterIndex >= 0) merged.nClusterIndex = r1.nClusterIndex;
            if (r2.nClusterIndex >= 0) merged.nClusterIndex = r2.nClusterIndex;

            return merged;
        }

        public void showClusters()
        {
            int N = m_rows.Count;
            for (int i = 0; i < N; ++i)
            {
                Console.WriteLine(" {0} {1}", m_rows[i].nClusterIndex, m_rows[i].m_files[0]);
            }
            Console.WriteLine();
        }

        public int getNumberOfClusters()
        {
            return m_rows.Count;
        }

        public bool mergeKnownClusters()
        {
            int N = m_rows.Count;
            bool wasMerged = false;
            for (int i = 0; i < N; ++i)
            {
                if (m_rows[i].nClusterIndex >= 0)
                {
                    Row r1 = m_rows[i];
                    for (int j = i + 1; j < N; ++j)
                    {
                        if (m_rows[i].nClusterIndex == m_rows[j].nClusterIndex)
                        {
                            Row r2 = m_rows[j];
                            Row row = mergeTwoRows(r1, r2);
                            m_rows.Remove(r1);
                            m_rows.Remove(r2);
                            m_rows.Add(row);
                            wasMerged = true;
                            break;
                        }
                    }
                    if (wasMerged) break;
                }
            }
            if (wasMerged)
            {
                mergeKnownClusters();
            }
            return true;
        }

        public void showFilesInClusters()
        {
            Console.WriteLine("Training sample\n");
            int N = m_rows.Count;
            for (int i = 0; i < N; ++i)
            {
                for (int j = 0; j < m_rows[i].m_files.Count; ++j)
                {
                    Console.Write(" {0} ", m_rows[i].m_files[j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public void computeCoeff()
        {
            int N = m_rows.Count;
            m_sizeCoeff = new double[N];
            for (int i = 0; i < N; ++i)
            {
                long size = 0;
                for (int j = 0; j < m_rows[i].m_files.Count; ++j)
                {

                    int index = m_rows[i].m_files[j];
                    //Console.WriteLine("*{0}*", m_fileName[index]);
                    FileInfo fi = new FileInfo(m_fileName[index]);
                    size += fi.Length;
                }
                m_sizeCoeff[i] = (double)(size);
                m_sizeCoeff[i] = Math.Log(m_sizeCoeff[i]);
            }
        }

        private int getMaxElement(double[] array, int size)
        {
            int pos = 0;
            double max = array[pos];
            for (int i = 1; i < size; ++i)
            {
                if (max < array[i])
                {
                    max = array[i];
                    pos = i;
                }
            }
            return pos;
        }

        private int getCategory(Row row)
        {
            int nCat = m_rows.Count;
            double[] categories = new double[nCat];
            for (int i = 0; i < nCat; ++i)
            {
                categories[i] = 0.0;
                for (int j = 0; j < row.m_data.Count; ++j)
                {
                    categories[i] += logP[i][row.m_pos[j]] * row.m_data[j];
                }
            }

            for (int i = 0; i < nCat; ++i)
            {
                //this is computational trick a coefficient that takes into consideration
                //the size of the training file set, it can improve accuracy on about 20%
                categories[i] *= m_sizeCoeff[i];
            }
            return getMaxElement(categories, nCat);
        }

        public void buildMatrix()
        {
            int nDocs = m_rows.Count;
            logP = new float[nDocs][];
            for (int i = 0; i < nDocs; ++i)
            {
                logP[i] = new float[m_nWords];
            }
            for (int i = 0; i < nDocs; ++i)
            {
                for (int j = 0; j < m_nWords; ++j)
                {
                    logP[i][j] = 1.0f;
                }
            }
            int cnt = 0;
            foreach (Row row in m_rows)
            {
                for (int i = 0; i < row.m_data.Count; ++i)
                {
                    logP[cnt][row.m_pos[i]] += (float)(row.m_data[i]);
                }
                ++cnt;
            }

            for (int i = 0; i < m_nWords; ++i)
            {
                float total = 0.0f;
                for (int j = 0; j < nDocs; ++j)
                {
                    total += logP[j][i];
                }
                for (int j = 0; j < nDocs; ++j)
                {
                    logP[j][i] /= total;
                }
            }

            for (int i = 0; i < m_nWords; ++i)
            {
                for (int j = 0; j < nDocs; ++j)
                {
                    logP[j][i] = (float)(Math.Log((logP[j][i])));
                }
            }
        }

        public void showActualCategories()
        {
            foreach (int x in m_fileCat)
            {
                Console.WriteLine(x);
            }
        }

        public double computeF_measure(int[] nExpected, int nCategories)
        {
            int[,] nAccuracy = new int[nCategories, nCategories];
            for (int i = 0; i < nCategories; ++i)
            {
                for (int j = 0; j < nCategories; ++j)
                {
                    nAccuracy[i, j] = 0;
                }
            }


            for (int i = 0; i < nCategories; ++i)
            {
                for (int j = 0; j < nExpected.Length; ++j)
                {
                    if (nExpected[j] == i)
                    {
                        ++nAccuracy[i, m_fileCat[j]];
                    }
                }
            }

            Console.WriteLine("Table of recognized categories\n");
            for (int i = 0; i < nCategories; ++i)
            {
                for (int j = 0; j < nCategories; ++j)
                {
                    Console.Write(" {0,4} ", nAccuracy[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            int[] sumInRows = new int[nCategories];
            int[] sumInCols = new int[nCategories];
            for (int i = 0; i < nCategories; ++i)
            {
                sumInRows[i] = 0;
                sumInCols[i] = 0;
                for (int j = 0; j < nCategories; ++j)
                {
                    sumInRows[i] += nAccuracy[i, j];
                    sumInCols[i] += nAccuracy[j, i];
                }
            }

            double[,] f_measure = new double[nCategories, nCategories];
            for (int i = 0; i < nCategories; ++i)
            {
                for (int j = 0; j < nCategories; ++j)
                {
                    if (nAccuracy[i, j] > 0)
                    {
                        double f = (double)nAccuracy[i, j];
                        double prec = f / (double)(sumInRows[i]);
                        double recall = f / (double)(sumInCols[j]);

                        f_measure[i, j] = 2.0 * prec * recall / (prec + recall);
                    }
                    else
                    {
                        f_measure[i, j] = 0.0;
                    }
                }
            }

            double total = 0.0;
            for (int loop = 0; loop < nCategories; ++loop)
            {
                int RR = 0;
                int CC = 0;
                double max = f_measure[RR, CC];
                for (int i = 0; i < nCategories; ++i)
                {
                    for (int j = 0; j < nCategories; ++j)
                    {
                        if (f_measure[i, j] > max)
                        {
                            max = f_measure[i, j];
                            RR = i;
                            CC = j;
                        }
                    }
                }
                total += max;
                for (int i = 0; i < nCategories; ++i)
                {
                    f_measure[RR, i] = 0.0;
                }
                for (int j = 0; j < nCategories; ++j)
                {
                    f_measure[j, CC] = 0.0;
                }
            }
            return total / (double)(nCategories);
        }
    }
    partial class NaiveBayes
    {
        public void NaiveBayesT1()
        {
            Console.WriteLine("\nBegin numeric naive Bayes demo");

            Console.WriteLine("\nData looks like: \n");
            Console.WriteLine("Height  Weight  Foot  Sex");
            Console.WriteLine("=========================");
            Console.WriteLine("6.00,  180,  11,  0");
            Console.WriteLine("5.30,  120,   7,  1");
            Console.WriteLine(" . . .");

            //double[][] data = new double[8][];  // Wikipedia example
            //data[0] = new double[] { 6.00, 180, 12, 0 };  // 0 = male
            //data[1] = new double[] { 5.92, 190, 11, 0 };  // 0 = male
            //data[2] = new double[] { 5.58, 170, 12, 0 };  // 0 = male
            //data[3] = new double[] { 5.92, 165, 10, 0 };  // 0 = male

            //data[4] = new double[] { 5.00, 100, 6, 1 };  // 1 = female
            //data[5] = new double[] { 5.50, 150, 8, 1 };  // 1 = female
            //data[6] = new double[] { 5.42, 130, 7, 1 };  // 1 = female
            //data[7] = new double[] { 5.75, 150, 9, 1 };  // 1 = female

            double[][] data = new double[8][];  // modified, better example
            data[0] = new double[] { 6.00, 180, 11, 0 };  // 0 = male
            data[1] = new double[] { 5.90, 190, 9, 0 };  // 0 = male
            data[2] = new double[] { 5.70, 170, 8, 0 };  // 0 = male
            data[3] = new double[] { 5.60, 140, 10, 0 };  // 0 = male

            data[4] = new double[] { 5.80, 120, 9, 1 };  // 1 = female
            data[5] = new double[] { 5.50, 150, 6, 1 };  // 1 = female
            data[6] = new double[] { 5.30, 120, 7, 1 };  // 1 = female
            data[7] = new double[] { 5.00, 100, 5, 1 };  // 1 = female

            int N = data.Length;  // 8 items

            // 0. class counts
            int[] classCts = new int[2];  // male, female
            for (int i = 0; i < N; ++i)
            {
                int c = (int)data[i][3];
                ++classCts[c];
            }

            // 1. compute means of height, weight, foot for male, female
            double[][] means = new double[2][];  // [class][predictor]
            for (int c = 0; c < 2; ++c)
                means[c] = new double[3];

            for (int i = 0; i < N; ++i)
            {
                int c = (int)data[i][3];
                for (int j = 0; j < 3; ++j)  // ht, wt, foot
                    means[c][j] += data[i][j];
            }

            for (int c = 0; c < 2; ++c)
            {
                for (int j = 0; j < 3; ++j)
                    means[c][j] /= classCts[c];
            }

            // display means
            Console.WriteLine("\nMeans of height, weight, foot:");
            for (int c = 0; c < 2; ++c)
            {
                Console.Write("class: " + c + "  ");
                for (int j = 0; j < 3; ++j)
                    Console.Write(means[c][j].ToString("F2").PadLeft(8) + " ");
                Console.WriteLine("");
            }

            // 2. compute (sample) variances
            double[][] variances = new double[2][];
            for (int c = 0; c < 2; ++c)
                variances[c] = new double[3];

            for (int i = 0; i < N; ++i)
            {
                int c = (int)data[i][3];
                for (int j = 0; j < 3; ++j)
                {
                    double x = data[i][j];
                    double u = means[c][j];
                    variances[c][j] += (x - u) * (x - u);
                }
            }

            for (int c = 0; c < 2; ++c)
            {
                for (int j = 0; j < 3; ++j)
                    variances[c][j] /= classCts[c] - 1;  // sample variance
            }

            // display variances
            Console.WriteLine("\nVariances of height, weight, foot:");
            for (int c = 0; c < 2; ++c)
            {
                Console.Write("class: " + c + "  ");
                for (int j = 0; j < 3; ++j)
                    Console.Write(variances[c][j].ToString("F6").PadLeft(12));
                Console.WriteLine("");
            }

            // set up item to predict
            double[] unk = new double[] { 5.60, 150, 8 };
            Console.WriteLine("\nItem to predict:");
            Console.WriteLine("5.60   150   8");

            // 3. conditional probabilities
            double[][] condProbs = new double[2][];
            for (int c = 0; c < 2; ++c)
                condProbs[c] = new double[3];

            for (int c = 0; c < 2; ++c)  // each class
            {
                for (int j = 0; j < 3; ++j)  // each predictor
                {
                    double u = means[c][j];
                    double v = variances[c][j];
                    double x = unk[j];
                    condProbs[c][j] = ProbDensFunc(u, v, x);
                }
            }

            // display conditional probs
            Console.WriteLine("\nConditional prob vals of height, weight, foot:");
            for (int c = 0; c < 2; ++c)
            {
                Console.Write("class: " + c + "  ");
                for (int j = 0; j < 3; ++j)
                    Console.Write(condProbs[c][j].
                      ToString("F6").PadLeft(12));
                Console.WriteLine("");
            }

            // 4. unconditional prob of each class in the data
            double[] classProbs = new double[2];
            for (int c = 0; c < 2; ++c)
                classProbs[c] = (classCts[c] * 1.0) / N;

            // display class probs
            Console.WriteLine("\nUnconditional class probabilities (male, female):");
            for (int c = 0; c < 2; ++c)
                Console.WriteLine("class: " + c + "   " +
                  classProbs[c].ToString("F4"));

            // 5. compute evidence terms
            double[] evidenceTerms = new double[2];  // one value per class
            for (int c = 0; c < 2; ++c)
            {
                evidenceTerms[c] = classProbs[c];
                for (int j = 0; j < 3; ++j)
                    evidenceTerms[c] *= condProbs[c][j];
            }

            // display evidence terms
            Console.WriteLine("\nEvidence terms (male, female):");
            for (int c = 0; c < 2; ++c)
                Console.WriteLine("class: " + c +
                  "   " + evidenceTerms[c].ToString("F6"));

            // 6. compute final prediction probs
            double sumEvidence = 0.0;
            for (int c = 0; c < 2; ++c)
                sumEvidence += evidenceTerms[c];

            double[] predictProbs = new double[2];
            for (int c = 0; c < 2; ++c)
                predictProbs[c] = evidenceTerms[c] / sumEvidence;

            // display prediction probabilities
            Console.WriteLine("\nPrediction probabilities (male, female):");
            for (int c = 0; c < 2; ++c)
                Console.WriteLine("class: " + c +
                  "   " + predictProbs[c].ToString("F6"));

            Console.WriteLine("\nEnd demo");
            Console.ReadLine();
        } // Main 

        static double ProbDensFunc(double u, double v, double x)
        {
            double left = 1.0 / Math.Sqrt(2 * Math.PI * v);
            double right = Math.Exp(-(x - u) * (x - u) / (2 * v));
            return left * right;
        }
    }
    partial class NaiveBayes
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2013/february/test-run-naive-bayes-classification-with-csharp
        public void NaiveBayesT2()
        {
            try
            {
                string[] attributes = new string[] { "occupation", "dominance", "height", "sex" };
                string[][] attributeValues = new string[attributes.Length][];
                attributeValues[0] = new string[] { "administrative", "construction", "education", "technology" };
                attributeValues[1] = new string[] { "left", "right" };
                attributeValues[2] = new string[] { "short", "medium", "tall" };
                attributeValues[3] = new string[] { "male", "female" };
                double[][] numericAttributeBorders = new double[1][];
                numericAttributeBorders[0] = new double[] { 64.0, 71.0 };
                string[] data = Matrix.MakeData(40);
                for (int i = 0; i < 4; ++i)
                    Console.WriteLine(data[i]);
                string[] binnedData = BinData(data, attributeValues, numericAttributeBorders);
                for (int i = 0; i < 4; ++i)
                    Console.WriteLine(binnedData[i]);
                int[][][] jointCounts = MakeJointCounts(binnedData, attributes, attributeValues);
                int[] dependentCounts = MakeDependentCounts(jointCounts, 2);
                Console.WriteLine("Total male = " + dependentCounts[0]);
                Console.WriteLine("Total female = " + dependentCounts[1]);
                ShowJointCounts(jointCounts, attributeValues);
                string occupation = "education";
                string dominance = "right";
                string height = "tall";
                bool withLaplacian = true;
                Console.WriteLine(" occupation = " + occupation);
                Console.WriteLine(" dominance = " + dominance);
                Console.WriteLine(" height = " + height);
                int c = Classify(occupation, dominance, height, jointCounts, dependentCounts, withLaplacian, 3);
                if (c == 0)
                    Console.WriteLine("\nData case is most likely male");
                else if (c == 1)
                    Console.WriteLine("\nData case is most likely female");
                Console.WriteLine("\nEnd demo\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        } // End Main
          // Methods to create data
          // Method to bin data
        static string[] BinData(string[] data, string[][] attributeValues, double[][] numericAttributeBorders)
        {
            string[] result = new string[data.Length];
            string[] tokens;
            double heightAsDouble;
            string heightAsBinnedString;
            for (int i = 0; i < data.Length; ++i)
            {
                tokens = data[i].Split(',');
                heightAsDouble = double.Parse(tokens[2]);
                if (heightAsDouble <= numericAttributeBorders[0][0]) // Short
                    heightAsBinnedString = attributeValues[2][0];
                else if (heightAsDouble >= numericAttributeBorders[0][1]) // Tall
                    heightAsBinnedString = attributeValues[2][2];
                else
                    heightAsBinnedString = attributeValues[2][1]; // Medium
                string s = tokens[0] + "," + tokens[1] + "," + heightAsBinnedString +
                  "," + tokens[3];
                result[i] = s;
            }
            return result;
        }

        // Method to compute joint counts
        static int[][][] MakeJointCounts(string[] binnedData, string[] attributes, string[][] attributeValues)
        {
            int[][][] jointCounts = new int[attributes.Length - 1][][]; // -1 (no sex)
            jointCounts[0] = new int[4][]; // 4 occupations
            jointCounts[1] = new int[2][]; // 2 dominances
            jointCounts[2] = new int[3][]; // 3 heights
            jointCounts[0][0] = new int[2]; // 2 sexes for administrative
            jointCounts[0][1] = new int[2]; // construction
            jointCounts[0][2] = new int[2]; // education
            jointCounts[0][3] = new int[2]; // technology
            jointCounts[1][0] = new int[2]; // left
            jointCounts[1][1] = new int[2]; // right
            jointCounts[2][0] = new int[2]; // short
            jointCounts[2][1] = new int[2]; // medium
            jointCounts[2][2] = new int[2]; // tall
            for (int i = 0; i < binnedData.Length; ++i)
            {
                string[] tokens = binnedData[i].Split(',');
                int occupationIndex = AttributeValueToIndex(0, tokens[0]);
                int dominanceIndex = AttributeValueToIndex(1, tokens[1]);
                int heightIndex = AttributeValueToIndex(2, tokens[2]);
                int sexIndex = AttributeValueToIndex(3, tokens[3]);
                ++jointCounts[0][occupationIndex][sexIndex];
                ++jointCounts[1][dominanceIndex][sexIndex];
                ++jointCounts[2][heightIndex][sexIndex];
            }
            return jointCounts;
        }

        static int[] MakeDependentCounts(int[][][] jointCounts, int numDependents)
        {
            int[] result = new int[numDependents];
            for (int k = 0; k < numDependents; ++k)
                // Male then female
                for (int j = 0; j < jointCounts[0].Length; ++j)
                    // Scanning attribute 0
                    result[k] += jointCounts[0][j][k];
            return result;
        }

        // Helper method to compute partial probabilities
        static double PartialProbability(string sex, string occupation, string dominance, string height, int[][][] jointCounts, int[] dependentCounts,
            bool withSmoothing, int xClasses)
        {
            int sexIndex = AttributeValueToIndex(3, sex);
            int occupationIndex = AttributeValueToIndex(0, occupation);
            int dominanceIndex = AttributeValueToIndex(1, dominance);
            int heightIndex = AttributeValueToIndex(2, height);
            int totalMale = dependentCounts[0];
            int totalFemale = dependentCounts[1];
            int totalCases = totalMale + totalFemale;
            int totalToUse = 0;
            if (sex == "male") totalToUse = totalMale;
            else if (sex == "female") totalToUse = totalFemale;
            double p0 = (totalToUse * 1.0) / (totalCases); // Prob male or female
            double p1 = 0.0;
            double p2 = 0.0;
            double p3 = 0.0;
            if (withSmoothing == false)
            {
                p1 = (jointCounts[0][occupationIndex][sexIndex] * 1.0) / totalToUse;
                p2 = (jointCounts[1][dominanceIndex][sexIndex] * 1.0) / totalToUse;
                p3 = (jointCounts[2][heightIndex][sexIndex] * 1.0) / totalToUse;
            }
            else if (withSmoothing == true)
            {
                p1 = (jointCounts[0][occupationIndex][sexIndex] + 1) / ((totalToUse + xClasses) * 1.0);
                p2 = (jointCounts[1][dominanceIndex][sexIndex] + 1) / ((totalToUse + xClasses) * 1.0);
                p3 = (jointCounts[2][heightIndex][sexIndex] + 1) / ((totalToUse + xClasses) * 1.0);
            }
            //return p0 * p1 * p2 * p3; // Risky if any very small values
            return Math.Exp(Math.Log(p0) + Math.Log(p1) + Math.Log(p2) + Math.Log(p3));
        }

        // Method to classify a data case
        static int Classify(string occupation, string dominance, string height, int[][][] jointCounts, int[] dependentCounts,
            bool withSmoothing, int xClasses)
        {

            double partProbMale = PartialProbability("male", occupation, dominance,
            height, jointCounts, dependentCounts, withSmoothing, xClasses);
            double partProbFemale = PartialProbability("female", occupation, dominance,
            height, jointCounts, dependentCounts, withSmoothing, xClasses);
            double evidence = partProbMale + partProbFemale;
            double probMale = partProbMale / evidence;
            double probFemale = partProbFemale / evidence;
            if (probMale > probFemale) return 0;
            else return 1;
        }
        static int AnalyzeJointCounts(int[][][] jointCounts)
        {
            // check for any joint-counts that are 0 which could blow up Naive Bayes
            int zeroCounts = 0;

            for (int i = 0; i < jointCounts.Length; ++i) // attribute
                for (int j = 0; j < jointCounts[i].Length; ++j) // value
                    for (int k = 0; k < jointCounts[i][j].Length; ++k) // sex
                        if (jointCounts[i][j][k] == 0)
                            ++zeroCounts;
            return zeroCounts;
        }

        static int AttributeValueToIndex(int attribute, string attributeValue)
        {
            // we could do this programmatically (maybe with a Dictionary) but a crude approach is more clear
            if (attribute == 0)
            {
                if (attributeValue == "administrative") return 0;
                else if (attributeValue == "construction") return 1;
                else if (attributeValue == "education") return 2;
                else if (attributeValue == "technology") return 3;
            }
            else if (attribute == 1)
            {
                if (attributeValue == "left") return 0;
                else if (attributeValue == "right") return 1;
            }
            else if (attribute == 2)
            {
                if (attributeValue == "short") return 0;
                else if (attributeValue == "medium") return 1;
                else if (attributeValue == "tall") return 2;
            }
            else if (attribute == 3)
            {
                if (attributeValue == "male") return 0;
                else if (attributeValue == "female") return 1;
            }
            return -1; // error
        }

        static void ShowJointCounts(int[][][] jointCounts, string[][] attributeValues)
        {
            for (int k = 0; k < 2; ++k)
            {
                for (int i = 0; i < jointCounts.Length; ++i)
                    for (int j = 0; j < jointCounts[i].Length; ++j)
                        Console.WriteLine(attributeValues[i][j].PadRight(15) + "& " + attributeValues[3][k].PadRight(6) + " = " + jointCounts[i][j][k]);
                Console.WriteLine(""); // separate sexes
            }
        }
    } // End class Program               

}
