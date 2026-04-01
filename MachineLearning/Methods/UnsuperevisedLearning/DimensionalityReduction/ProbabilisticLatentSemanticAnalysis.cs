using System;
using System.Collections.Generic;
using System.IO;

namespace MachineLearning.UnsuperevisedLearning.DimensionalityReduction
{
    class ProbabilisticLatentSemanticAnalysis
    {
        private int nDocs = -1;   //number of documents or rows
        private int nWords = -1;  //number of words or columns
        private int nTopics = -1; //number of topics

        private class PositionsAndWords
        {
            public int position;
            public int nWords;
            public PositionsAndWords(int pos, int nW)
            {
                position = pos;
                nWords = nW;
            }
        }

        private List<PositionsAndWords>[] row = null;
        int[] clusters = null;
        public int[] GetClusters()
        {
            return clusters;
        }
    
        private int[,] data = new int[,]
        {
            {9, 2, 1, 0, 0, 0},
            {8, 3, 2, 1, 0, 0},
            {0, 0, 3, 3, 4, 8},
            {0, 2, 0, 2, 4, 7},
            {2, 0, 1, 1, 0, 3}
        };
        
        ProbabilisticLatentSemanticAnalysis()
        {
            if(IsCompleted()==true)
                Console.WriteLine("PLSA completed");

        }
        bool IsCompleted()
        {
            if (!doPLSA(2, 0.0000001))
                return false;
            else
                return true;
        }

        
        private void InitializeDataStructure()
        {
            row = new List<PositionsAndWords>[nDocs];
            for (int d = 0; d < nDocs; ++d)
            {
                row[d] = new List<PositionsAndWords>();
                for (int w = 0; w < nWords; ++w)
                {
                    if (data[d, w] > 0)
                    {
                        row[d].Add(new PositionsAndWords(w, data[d, w]));
                    }
                }
            }
        }
        public Boolean doPLSA(int ntopics, double accuracy)
        {
            nTopics = ntopics;
            return EM(accuracy);
        }

        public Boolean InitializeDataStructure(string FileName)
        {
            if (!File.Exists(FileName))
            {
                Console.WriteLine("File not found");
                return false;
            }

            FileInfo fi = new FileInfo(FileName);
            long nBytes = fi.Length;
            int nNonZeros = (int)(nBytes / 10);

            FileStream infile = new FileStream(FileName, FileMode.Open, FileAccess.Read);
            long position = nBytes - 10;
            infile.Seek(position, SeekOrigin.Begin);
            byte[] b = new byte[4];
            infile.Read(b, 0, 4);
            infile.Close();
            nDocs = (b[3] << 24) | (b[2] << 16) | (b[1] << 8) | b[0];
            ++nDocs;

            if (nDocs <= 0)
            {
                Console.WriteLine("File misformatted");
                return false;
            }
            if (nDocs >= 100000)
            {
                Console.WriteLine("Data is too large");
                return false;
            }

            row = new List<PositionsAndWords>[nDocs];
            int currentRow = -1;
            nWords = -1;

            using (FileStream stream = new FileStream(FileName, FileMode.Open))
            {
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    for (long i = 0; i < nNonZeros; ++i)
                    {
                        int nR = reader.ReadInt32();
                        int nC = reader.ReadInt32();
                        short sum = reader.ReadInt16();

                        if (nC > nWords) nWords = nC;

                        if (nR != currentRow)
                        {
                            currentRow = nR;
                            row[currentRow] = new List<PositionsAndWords>();
                        }
                        row[currentRow].Add(new PositionsAndWords(nC, sum));
                    }
                }
            }
            ++nWords;
            Console.WriteLine("Finished reading data. {0} documents, {1} words", nDocs, nWords);

            return true;
        }

        private Boolean EM(double accuracy)
        {
            double[] Pz = new double[nTopics];
            double[,] Pz_d = new double[nTopics, nDocs];
            double[,] Pz_w = new double[nTopics, nWords];
            double[,][] Pz_dw = new double[nTopics, nDocs][];

            // run EM algorithm
            init(Pz, Pz_d, Pz_w, Pz_dw);
            double Likelihood = calcLoglikelihood(Pz, Pz_d, Pz_w);
            Boolean isEqualPz = true;
            Boolean isOccurredOnce = false;
            while (true)
            {
                // E-step
                if (!Estep(Pz, Pz_d, Pz_w, Pz_dw))
                {
                    Console.WriteLine("E-step failed");
                    return false;
                }

                // M-step
                if (!Mstep(Pz, Pz_d, Pz_w, Pz_dw, isEqualPz))
                {
                    Console.WriteLine("M-step failed");
                    return false;
                }

                double newLikelihood = calcLoglikelihood(Pz, Pz_d, Pz_w);
                Console.Write("Likelihood: {0}\r", newLikelihood);
                if (Math.Abs(Likelihood / newLikelihood - 1.0) < accuracy)
                {
                    if (!isOccurredOnce)
                    {
                        isOccurredOnce = true;
                        isEqualPz = false;
                        Console.WriteLine("\nSwitch to unequal Pz");
                    }
                    else
                    {
                        break;
                    }
                }

                Likelihood = newLikelihood;
            }
            Console.WriteLine();

            Normalize(Pz_d, Pz_w);
            Likelihood = calcLoglikelihood(Pz, Pz_d, Pz_w);
            Console.WriteLine("Final likelihood after renormalization: {0}\n", Likelihood);
            PrintResult(Pz_d, Pz_w, Pz);
            MakeArrayOfClusters(Pz_d);
            return true;
        }

        private Boolean init(double[] Pz, double[,] Pz_d, double[,] Pz_w, double[,][] Pz_dw)
        {
            Random rnd = new Random();

            double zvalue = 1.0 / (double)nTopics;
            for (int z = 0; z < nTopics; ++z)
            {
                Pz[z] = zvalue;
            }

            for (int z = 0; z < nTopics; ++z)
            {
                double norm = 0.0;
                for (int d = 0; d < nDocs; ++d)
                {
                    Pz_d[z, d] = (double)(rnd.Next(100)) / 100.0;
                    norm += Pz_d[z, d];
                }

                for (int d = 0; d < nDocs; ++d)
                {
                    Pz_d[z, d] /= norm;
                }
            }

            for (int z = 0; z < nTopics; ++z)
            {
                double norm = 0.0;
                for (int w = 0; w < nWords; ++w)
                {
                    Pz_w[z, w] = (double)(rnd.Next(100)) / 100.0;
                    norm += Pz_w[z, w];
                }

                for (int w = 0; w < nWords; ++w)
                {
                    Pz_w[z, w] /= norm;
                }
            }

            for (int z = 0; z < nTopics; ++z)
            {
                for (int d = 0; d < nDocs; ++d)
                {
                    Pz_dw[z, d] = new double[row[d].Count];
                }
            }
            return false;
        }

        private Boolean Estep(double[] Pz, double[,] Pz_d, double[,] Pz_w, double[,][] Pz_dw)
        {
            for (int d = 0; d < nDocs; ++d)
            {
                int counter = 0;
                foreach (PositionsAndWords pw in row[d])
                {
                    int w = pw.position;
                    double norm = 0.0;
                    for (int z = 0; z < nTopics; z++)
                    {
                        Pz_dw[z, d][counter] = Pz[z] * Pz_d[z, d] * Pz_w[z, w];
                        norm += Pz_dw[z, d][counter];
                    }
                    for (int z = 0; z < nTopics; z++)
                    {
                        Pz_dw[z, d][counter] /= norm;
                    }
                    ++counter;
                }
            }
            return true;
        }

        private Boolean Mstep(double[] Pz, double[,] Pz_d, double[,] Pz_w, double[,][] Pz_dw, Boolean isEqualPz)
        {
            for (int z = 0; z < nTopics; z++)
            {
                for (int w = 0; w < nWords; ++w)
                {
                    Pz_w[z, w] = 0.0;
                }
            }

            for (int z = 0; z < nTopics; z++)
            {
                for (int d = 0; d < nDocs; ++d)
                {
                    int counter = 0;
                    foreach (PositionsAndWords pw in row[d])
                    {
                        Pz_w[z, pw.position] += pw.nWords * Pz_dw[z, d][counter];
                        ++counter;
                    }
                }
            }

            //here normalization should be this way
            for (int z = 0; z < nTopics; z++)
            {
                double norm = 0.0;
                for (int w = 0; w < nWords; ++w)
                {
                    norm += Pz_w[z, w];
                }

                for (int w = 0; w < nWords; w++)
                {
                    Pz_w[z, w] /= norm;
                }
            }//end of normalization 

            for (int z = 0; z < nTopics; ++z)
            {
                Pz[z] = 0.0;
                for (int d = 0; d < nDocs; ++d)
                {
                    Pz_d[z, d] = 0.0;
                    int counter = 0;
                    foreach (PositionsAndWords pw in row[d])
                    {
                        Pz_d[z, d] += pw.nWords * Pz_dw[z, d][counter];
                        ++counter;
                    }
                    Pz[z] += Pz_d[z, d];
                }
            }

            //here also normalization should be this way
            for (int z = 0; z < nTopics; ++z)
            {
                double norm = 0.0;
                for (int d = 0; d < nDocs; ++d)
                {
                    norm += Pz_d[z, d];
                }
                for (int d = 0; d < nDocs; d++)
                {
                    Pz_d[z, d] /= norm;
                }
            }//end of normalization

            if (isEqualPz)  //we apply equal Pz until result converge and then continue with unequal Pz
            {
                for (int z = 0; z < nTopics; z++)
                {
                    Pz[z] = 1.0 / (double)(nTopics);
                }
            }
            else
            {
                double norm = 0.0;
                for (int z = 0; z < nTopics; z++)
                {
                    norm += Pz[z];
                }
                for (int z = 0; z < nTopics; z++)
                {
                    Pz[z] /= norm;
                }
            }

            return true;
        }

        private double calcLoglikelihood(double[] Pz, double[,] Pz_d, double[,] Pz_w)
        {
            double L = 0.0;
            for (int d = 0; d < nDocs; ++d)
            {
                foreach (PositionsAndWords pw in row[d])
                {
                    double sum = 0.0;
                    for (int z = 0; z < nTopics; ++z)
                    {
                        sum += Pz[z] * Pz_d[z, d] * Pz_w[z, pw.position];
                    }
                    L += pw.nWords * Math.Log10(sum);

                }
            }
            return L;
        }

        void Normalize(double[,] Pz_d, double[,] Pz_w)
        {
            for (int d = 0; d < nDocs; ++d)
            {
                double norm = 0.0;
                for (int z = 0; z < nTopics; ++z)
                {
                    norm += Pz_d[z, d];
                }
                if (norm <= 0.0) norm = 1.0;
                for (int z = 0; z < nTopics; ++z)
                {
                    Pz_d[z, d] /= norm;
                }
            }

            for (int w = 0; w < nWords; ++w)
            {
                double norm = 0.0;
                for (int z = 0; z < nTopics; ++z)
                {
                    norm += Pz_w[z, w];
                }
                if (norm <= 0.0) norm = 1.0;
                for (int z = 0; z < nTopics; ++z)
                {
                    Pz_w[z, w] /= norm;
                }
            }
        }

        private void PrintResult(double[,] Pz_d, double[,] Pz_w, double[] Pz)
        {
            Console.WriteLine("Documents in rows, topics in columns");
            for (int d = 0; d < nDocs; ++d)
            {
                for (int z = 0; z < nTopics; ++z)
                {
                    Console.Write(" {0:#0.0000} ", Pz_d[z, d]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            //Console.WriteLine("Topics in rows, words in columns");
            //for (int z = 0; z < nTopics; ++z)
            //{
            //    for (int w = 0; w < nWords; ++w)
            //    {
            //        Console.Write(" {0:#0.0000} ", Pz_w[z, w]);
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();

            //Console.WriteLine("Topics");
            //for (int z = 0; z < nTopics; ++z)
            //{
            //    Console.Write(" {0:#0.0000} ", Pz[z]);
            //}
            //Console.WriteLine('\n');
        }

        private void MakeArrayOfClusters(double[,] Pz_d)
        {
            clusters = new int[nDocs];
            for (int d = 0; d < nDocs; ++d)
            {
                double max = -1.0;
                int maxPos = -1;
                for (int z = 0; z < nTopics; ++z)
                {
                    if (max < Pz_d[z, d])
                    {
                        max = Pz_d[z, d];
                        maxPos = z;
                    }
                }
                clusters[d] = maxPos;
            }
        }

      

       
    }
}
 