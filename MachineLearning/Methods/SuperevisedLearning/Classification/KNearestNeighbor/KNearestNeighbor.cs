using Language.InformationRetrival.Metrics.Distance;
using Language.NaturalProcessingLanguage.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MachineLearning.SuperevisedLearning.Classification.KNearestNeighbor
{
    class KNN
    {
        class Row
        {
            public List<int> m_files = new List<int>(0);
            public List<short> m_data = new List<short>(0);
            public List<int> m_pos = new List<int>(0);
            public double norm = 0.0;
        }
        List<Row> m_rows = new List<Row>(0);
        KNN()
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
            WordProcessing wp = new WordProcessing(dataFolder, filesList, dataFile);
            wp.processFiles(rootFolder, extension);
            //
            //Training set from PATENTCORPUS128
            int[] trainingSet = new int[] {
                0,  //category 0-15
                22, //category 16-31 
                43, //category 32-47 
                54, //category 48-63
                67, //category 64-79
                85, //category 80-95
                102, //category 96-111 
                118  //category 112-127
            };

            int[] trainingLabels = new int[] {
                0,
                1,
                2,
                3,
                4,
                5,
                6,
                7
            };

            KNN knn = new KNN();
            knn.doknn(dataFile, trainingSet, trainingLabels);
            //
            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;
            double time = duration.Minutes * 60.0 + duration.Seconds + duration.Milliseconds / 1000.0;
            Console.WriteLine("Total processing time {0:########.00} seconds", time);
        }
        private float getHamming(Row r1, Row r2)
        {
            int index1 = 0;
            int index2 = 0;
            int matches = 0;
            while (true)
            {
                if (r1.m_pos[index1] == r2.m_pos[index2])
                {
                    ++matches;
                    ++index1;
                    ++index2;
                }
                else if (r1.m_pos[index1] > r2.m_pos[index2])
                {
                    ++index2;
                }
                else if (r1.m_pos[index1] < r2.m_pos[index2])
                {
                    ++index1;
                }
                if (index1 >= r1.m_pos.Count) break;
                if (index2 >= r2.m_pos.Count) break;
            }
            float min = r1.m_pos.Count;
            if (min > r2.m_pos.Count) min = r2.m_pos.Count;
            float fMatches = (float)(matches);
            fMatches /= min;
            return fMatches;
        }

        private float getCosine(Row r1, Row r2)
        {
            double product = 0.0f;
            int index1 = 0;
            int index2 = 0;
            while (true)
            {
                if (r1.m_pos[index1] == r2.m_pos[index2])
                {
                    product += r1.m_data[index1] * r2.m_data[index2];
                    ++index1;
                    ++index2;
                }
                else if (r1.m_pos[index1] > r2.m_pos[index2])
                {
                    ++index2;
                }
                else if (r1.m_pos[index1] < r2.m_pos[index2])
                {
                    ++index1;
                }
                if (index1 >= r1.m_pos.Count) break;
                if (index2 >= r2.m_pos.Count) break;
            }
            product /= r1.norm;
            product /= r2.norm;
            double min = r1.m_files.Count;
            if (min > r2.m_files.Count) min = r2.m_files.Count;
            product /= min;
            return (float)(product);
        }

        private void makeDataRows(string fileName)
        {
            FileInfo fi = new FileInfo(fileName);
            long nBytes = fi.Length;
            int nNonZeros = (int)(nBytes / 10);

            //read data
            int nR = 0;
            int nC = 0;
            short sum = 0;
            int current_row = 0;
            m_rows.Add(new Row());
            m_rows[current_row].m_files.Add(current_row);
            using (FileStream stream = new FileStream(fileName, FileMode.Open))
            {
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    for (long i = 0; i < nNonZeros; ++i)
                    {
                        int nRnew = reader.ReadInt32();
                        nC = reader.ReadInt32();
                        sum = reader.ReadInt16();
                        if (nRnew != nR)
                        {
                            m_rows.Add(new Row());
                            ++current_row;
                            m_rows[current_row].m_files.Add(current_row);
                        }
                        nR = nRnew;
                        m_rows[current_row].m_pos.Add(nC);
                        m_rows[current_row].m_data.Add(sum);
                    }
                    reader.Close();
                }
                stream.Close();
            }
            //end

            //compute norms
            foreach (Row row in m_rows)
            {
                row.norm = 0.0;
                foreach (short s in row.m_data)
                {
                    row.norm += s * s;
                }
                row.norm = Math.Sqrt(row.norm);
            }
            //end
        }

        private void showData()
        {
            foreach (Row row in m_rows)
            {
                for (int i = 0; i < row.m_data.Count; ++i)
                {
                    Console.WriteLine(" {0} {1} {2} ", row.m_files[0], row.m_pos[i], row.m_data[i]);
                }
            }
        }

        int getBestNeighbor(int prevPrevPosition, int prevPosition, int position)
        {
            if (prevPrevPosition < 0) return position;
            if (prevPosition < 0) return position;
            if (prevPrevPosition == position) return position;
            if (prevPosition == position) return position;
            if (prevPosition == prevPrevPosition) return prevPosition;
            return position;
        }

        private void showResultForPATENTCORPUS128(int[] labels, int size_of_training_set)
        {
            Console.WriteLine("Categories:");
            int correct = 0;

            for (int category = 0; category < 8; ++category)
            {
                for (int i = 0; i < 16; ++i)
                {
                    if (labels[category * 16 + i] == category) ++correct;
                    Console.Write(" {0} ", labels[category * 16 + i]);
                }
                Console.WriteLine();
            }

            int n = size_of_training_set;
            Console.WriteLine("Correct/total = {0}/{1}, accuracy = {2}\n",
                correct - n, labels.Length - n, (double)(correct - n) / (double)(labels.Length - n));
        }

        public void doknn(string dataFile, int[] trainingSet, int[] traininglabels)
        {
            makeDataRows(dataFile);

            int[] labels = new int[m_rows.Count];
            for (int i = 0; i < m_rows.Count; ++i) labels[i] = -1;
            for (int i = 0; i < trainingSet.Length; ++i)
            {
                labels[trainingSet[i]] = traininglabels[i];
            }

            for (int i = 0; i < m_rows.Count; ++i)
            {
                if (labels[i] < 0)
                {
                    float bestApproximation = -1.0f;
                    float approx = -1.0f;
                    int position = -1;
                    int prevPosition = -1;
                    int prevPrevPosition = -1;
                    for (int j = 0; j < m_rows.Count; ++j)
                    {
                        if (labels[j] >= 0)
                        {
                            approx = getCosine(m_rows[i], m_rows[j]);
                            //approx = getHamming(m_rows[i], m_rows[j]);  //Hamming distance gives very bad result.
                            if (approx > bestApproximation)
                            {
                                bestApproximation = approx;
                                prevPrevPosition = prevPosition;
                                prevPosition = position;
                                position = labels[j];
                            }
                        }
                    }
                    //labels[i] = getBestNeighbor(prevPrevPosition, prevPosition, position); //using 3 neighbors gives bad result
                    labels[i] = position;
                }
            }

            showResultForPATENTCORPUS128(labels, trainingSet.Length);
        }
    }

    class KNearestNeighbor
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2017/december/test-run-understanding-k-nn-classification-using-csharp
        KNearestNeighbor()
        {
            Console.WriteLine("Begin k-NN classification demo ");
            double[][] trainData = LoadData();
            int numFeatures = 2;
            int numClasses = 3;
            double[] unknown = new double[] { 5.25, 1.75 };
            Console.WriteLine("Predictor values: 5.25 1.75 ");
            int k = 1;
            Console.WriteLine("With k = 1");
            int predicted = Classify(unknown, trainData,
              numClasses, k);
            Console.WriteLine("Predicted class = " + predicted);
            k = 4;
            Console.WriteLine("With k = 4");
            predicted = Classify(unknown, trainData, numClasses, k);
            Console.WriteLine("Predicted class = " + predicted);
            Console.WriteLine("End k-NN demo ");
            Console.ReadLine();
        }
        static int Classify(double[] unknown, double[][] trainData, int numClasses, int k)
        {
            int n = trainData.Length;
            IndexAndDistance[] info = new IndexAndDistance[n];
            for (int i = 0; i < n; ++i)
            {
                IndexAndDistance curr = new IndexAndDistance();
                double dist = Measure.Run(unknown, trainData[i]);
                curr.idx = i;
                curr.dist = dist;
                info[i] = curr;
            }
            Array.Sort(info);  // sort by distance
            Console.WriteLine("Nearest / Distance / Class");
            Console.WriteLine("==========================");
            for (int i = 0; i < k; ++i)
            {
                int c = (int)trainData[info[i].idx][2];
                string dist = info[i].dist.ToString("F3");
                Console.WriteLine("( " + trainData[info[i].idx][0] +
                  "," + trainData[info[i].idx][1] + " )  :  " +
                  dist + "        " + c);
            }
            int result = Vote(info, trainData, numClasses, k);
            return result;
        }
        static int Vote(IndexAndDistance[] info, double[][] trainData, int numClasses, int k)
        {
            int[] votes = new int[numClasses];  // One cell per class
            for (int i = 0; i < k; ++i)
            {       // Just first k
                int idx = info[i].idx;            // Which train item
                int c = (int)trainData[idx][2];   // Class in last cell
                ++votes[c];
            }
            int mostVotes = 0;
            int classWithMostVotes = 0;
            for (int j = 0; j < numClasses; ++j)
            {
                if (votes[j] > mostVotes)
                {
                    mostVotes = votes[j];
                    classWithMostVotes = j;
                }
            }
            return classWithMostVotes;
        }

        static double[][] LoadData()
        {
            double[][] data = new double[33][];
            data[0] = new double[] { 2.0, 4.0, 0 };
            data[12] = new double[] { 3.0, 4.0, 1 };
            data[32] = new double[] { 4.0, 2.0, 2 };
            return data;
        }
        // testSamples and trainSamples consists of about 20k vectors each with 25 dimensions
        // trainClasses contains 0 or 1 signifying the corresponding class for each sample in trainSamples
        static int[] TestKnnCase(IList<double[]> trainSamples, IList<double[]> testSamples, IList<int[]> trainClasses, int K)
        {
            Console.WriteLine("Performing KNN with K = " + K);

            var testResults = new int[testSamples.Count()];

            var testNumber = testSamples.Count();
            var trainNumber = trainSamples.Count();
            // Declaring these here so that I don't have to 'new' them over and over again in the main loop, 
            // just to save some overhead
            var distances = new double[trainNumber][];
            for (var i = 0; i < trainNumber; i++)
            {
                distances[i] = new double[2]; // Will store both distance and index in here
            }

            // Performing KNN ...
            for (var tst = 0; tst < testNumber; tst++)
            {
                // For every test sample, calculate distance from every training sample
                Parallel.For(0, trainNumber, trn =>
                {
                    var dist = Measure.Run(testSamples[tst], trainSamples[trn]);
                    // Storing distance as well as index 
                    distances[trn][0] = dist;
                    distances[trn][1] = trn;
                });

                // Sort distances and take top K (?What happens in case of multiple points at the same distance?)
                var votingDistances = distances.AsParallel().OrderBy(t => t[0]).Take(K);

                // Do a 'majority vote' to classify test sample
                var yea = 0.0;
                var nay = 0.0;

                foreach (var voter in votingDistances)
                {
                    if (trainClasses[(int)voter[1]] == 1)
                        yea++;
                    else
                        nay++;
                }
                if (yea > nay)
                    testResults[tst] = 1;
                else
                    testResults[tst] = 0;

            }

            return testResults;
        }


    } // Program class

}
