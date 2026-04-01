using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PatternRecognition;


namespace Statistic.InformationRetrival
{
    public class TermFrequencyInverseDocumentFrequency
    {
        string[] periods;
        string[] words;

        int rowsCount;
        int vocabsCount;

        int[,] rawcount;

        double[,] termfrequency;
        double[,] lognormalization;
        double[,] doublenormalization;

        double[] occurancewordindocuments;
        double[] inversedocumentfrequency;
        double[] inversedocumentfrequencysmooth;
        double[] inversedocumentfrequencymax;
        double[] inversedocumentfrequencyprobabilistic;

        double[,] tfidf;

        public TermFrequencyInverseDocumentFrequency()
        {
            periods = null;
            words = null;

            rowsCount = 0;
            vocabsCount = 0;

            rawcount = new int[rowsCount, vocabsCount];
            termfrequency = new double[rowsCount, vocabsCount];
            lognormalization = new double[rowsCount, vocabsCount];
            doublenormalization = new double[rowsCount, vocabsCount];

            occurancewordindocuments = new double[vocabsCount];
            inversedocumentfrequency = new double[vocabsCount];
            inversedocumentfrequencysmooth = new double[vocabsCount];
            inversedocumentfrequencymax = new double[vocabsCount];
            inversedocumentfrequencyprobabilistic = new double[vocabsCount];
            tfidf = new double[rowsCount, vocabsCount];
        }
        public TermFrequencyInverseDocumentFrequency(string[] periods, string[] words)
        {
            this.periods = periods;
            this.words = words;
            rowsCount = periods.Length;
            vocabsCount = words.Length;

            rawcount = rawcountencoding();
            termfrequency = termfrequencyencoding();
            lognormalization = lognormalizationencoding();
            doublenormalization = doublenormalizationencoding(0.5);

            occurancewordindocuments = occurancewordindocumentsencoding();
            inversedocumentfrequency = inversedocumentfrequencyencoding();
            inversedocumentfrequencysmooth = inversedocumentfrequencysmoothencoding();
            inversedocumentfrequencymax = inversedocumentfrequencymaxencoding();
            inversedocumentfrequencyprobabilistic = inversedocumentfrequencyprobabilisticencoding();
            //tfidf;
        }

        #region Term Frequency
        //get rawcount-encoding
        int[,] rawcountencoding()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    if (periods[i].Contains(words[j]) == true)
                        rawcount[i, j] = 1;
                    else rawcount[i, j] = 0;
            return rawcount;
        }
        //get term-frequency
        double[,] termfrequencyencoding()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    if (periods[i].Contains(words[j]) == true)
                        termfrequency[i, j] = (periods[i].Length - periods[i].Replace(words[j], "").Length) / (words[j].Length);
                    else termfrequency[i, j] = 0;
            return termfrequency;
        }
        //get log-normalization
        double[,] lognormalizationencoding()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    if (periods[i].Contains(words[j]) == true)
                        lognormalization[i, j] = Math.Log(1 + termfrequency[i, j]);
                    else lognormalization[i, j] = 0;
            return lognormalization;
        }
        //get double-normalization
        double[,] doublenormalizationencoding(double K)
        {
            double[][] termfrequency = Convert(this.termfrequency);

            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    if (periods[i].Contains(words[j]) == true)
                        doublenormalization[i, j] = K + (1 - K) * rawcount[i, j] / Max(termfrequency[i]);
                    else lognormalization[i, j] = 0;
            return lognormalization;
        }
        double Max(double[] vector)
        {
            double output = vector[0];
            foreach (double v in vector) if (v > output) output = v;
            return output;
        }

        private double[][] Convert(double[,] matrix)
        {
            double[][] output = new double[rowsCount][];
            for (int i = 0; i <= rowsCount; i++)
            {
                output[i] = new double[vocabsCount];
                for (int j = 0; j <= vocabsCount; j++)
                    output[i][j] = matrix[i, j];
            }

            return output;
        }
        #endregion

        #region Inverse Document Frequency
        //get inverse-document-frequency
        double[] occurancewordindocumentsencoding()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    if (periods[i].Contains(words[j]) == true)
                        occurancewordindocuments[j] += 1;
            return occurancewordindocuments;
        }
        //get inverse-document-frequency
        double[] inversedocumentfrequencyencoding()
        {
            for (int i = 0; i <= occurancewordindocuments.Length; i++)
                inversedocumentfrequency[i] = Math.Log(periods.Length / occurancewordindocuments[i]);
            return inversedocumentfrequency;
        }
        //get inverse-document-frequency-smooth
        double[] inversedocumentfrequencysmoothencoding()
        {
            for (int i = 0; i <= occurancewordindocuments.Length; i++)
                inversedocumentfrequencysmooth[i] = Math.Log(periods.Length / (1 + occurancewordindocuments[i]) + 1);
            return inversedocumentfrequencysmooth;
        }
        //get inverse-document-frequency-max
        double[] inversedocumentfrequencymaxencoding()
        {
            for (int i = 0; i <= occurancewordindocuments.Length; i++)
                inversedocumentfrequencymax[i] = Math.Log(Max(occurancewordindocuments) / (1 + occurancewordindocuments[i]));
            return inversedocumentfrequencymax;
        }
        //get inverse-document-frequency-probabilistic
        double[] inversedocumentfrequencyprobabilisticencoding()
        {
            for (int i = 0; i <= occurancewordindocuments.Length; i++)
                inversedocumentfrequencyprobabilistic[i] = Math.Log((periods.Length - occurancewordindocuments.Length) / occurancewordindocuments[i]);
            return inversedocumentfrequencyprobabilistic;
        }
        #endregion

        //get term-frequency-inverse-document-frequency
        //document term weight
        double[,] documenttermweight1()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    tfidf[i, j] = (double)termfrequency[i, j] * inversedocumentfrequency[j];
            return tfidf;
        }
        double[,] documenttermweight2()
        {
            return lognormalization;
        }
        double[,] documenttermweight3()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    tfidf[i, j] = lognormalization[i, j] * inversedocumentfrequency[j];
            return tfidf;
        }


        //query term weight
        double[,] querytermweight1()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    tfidf[i, j] = doublenormalization[i, j] * inversedocumentfrequency[j];
            return tfidf;
        }
        double[,] querytermweight2()
        {
            return lognormalization;
        }
        double[,] querytermweight3()
        {
            for (int i = 0; i <= rowsCount; i++)
                for (int j = 0; j <= vocabsCount; j++)
                    tfidf[i, j] = lognormalization[i, j] * inversedocumentfrequency[j];
            return tfidf;
        }
    }

    public class InverseDocumentFrequency
    {
        public List<TermFrequency> tfs = new List<TermFrequency>();
        public Dictionary<string, double> tfidf = new Dictionary<string, double>();

        string[] steamfile = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
        public InverseDocumentFrequency()
        {
            string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents";
            string[] pathdocs = Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly);
            new InverseDocumentFrequency(pathdocs);
        }
        public InverseDocumentFrequency(string[] pathdocs)
        {
            string[] docs = new string[pathdocs.Count()];
            for (int i = 0; i <= pathdocs.Count() - 1; i++)
            {
                string text = File.ReadAllText(pathdocs[i], Encoding.GetEncoding(28591)).ToLower();
                if (text.Contains("n'")) text = text.Replace("n'", "na ");
                if (text.Contains("l'")) text = text.Replace("l'", "la ");
                if (text.Contains("d'")) text = text.Replace("d'", "di ");
                if (text.Contains("m'")) text = text.Replace("m'", "mi ");
                if (text.Contains("t'")) text = text.Replace("t'", "ti ");
                if (text.Contains("s'")) text = text.Replace("s'", "si ");
                if (text.Contains("c'")) text = text.Replace("c'", "ci ");
                if (text.Contains("v'")) text = text.Replace("v'", "vi ");

                docs[i] = text;
            }
            for (int i = 0; i <= docs.Count() - 1; i++) Console.WriteLine(docs[i] + "\n");
            List<string> uniques = new List<string>();
            for (int i = 0; i <= docs.Count() - 1; i++)
            {
                TermFrequency tf = new TermFrequency(docs[i]);
                uniques.AddRange(tf.words);
            }
            uniques = uniques.ToArray().Distinct().ToList();
            Dictionary<string, double> idf = new Dictionary<string, double>();
            for (int i = 0; i <= uniques.Count() - 1; i++)
            {
                int frequently = 0;
                for (int j = 0; j <= docs.Count() - 1; j++)
                {
                    TermFrequency tf = new TermFrequency(docs[j]);
                    if (tf.words[j].Contains(uniques[i]) == true)
                        frequently++;
                }

                idf.Add(uniques[i], CalculateIDF(frequently));
                //idf.Add(uniques[i], CalculateProbIDF(frequently) );
            }
            double CalculateIDF(double frequently) => Math.Log((docs.Count() + 1) / (1 + frequently));
            double CalculateProbIDF(double frequently)
            {
                double buff = Math.Log((docs.Count() + 1 - frequently) / (1 + frequently));
                return buff > 0 ? buff : 0;
            }

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            foreach (KeyValuePair<string, double> t in idf) Console.WriteLine(t.Key + " " + t.Value);
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");

            List<TermFrequency> tfs = new List<TermFrequency>();
            for (int i = 0; i <= docs.Count() - 1; i++)
                tfs.Add(new TermFrequency(docs[i]));
            foreach (TermFrequency tf in tfs)
            {
                //foreach (KeyValuePair<string, double> t in tf.frnatural) Console.WriteLine("{0} {1}",t.Key, t.Value);

                Dictionary<string, double> tfidf = new Dictionary<string, double>();
                foreach (KeyValuePair<string, double> t in idf)
                    if (tf.words.Contains(t.Key) == true)
                        tfidf.Add(t.Key, t.Value * tf.frnatural[t.Key]);
                    else tfidf.Add(t.Key, 0);
                Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
                foreach (KeyValuePair<string, double> g in NormalizeD(tfidf)) Console.WriteLine("{0}: {1}", g.Key, g.Value);
                Console.WriteLine();
            }
            this.tfs = tfs;
            this.tfidf = tfidf;

            Console.ReadKey();

            Dictionary<string, double> NormalizeD(Dictionary<string, double> vector)
            {
                Dictionary<string, double> result = new Dictionary<string, double>();

                double sumSquared = 0;
                foreach (KeyValuePair<string, double> v in vector)
                {
                    sumSquared += v.Value * v.Value;
                }

                double SqrtSumSquared = Math.Sqrt(sumSquared);

                foreach (KeyValuePair<string, double> v in vector)
                {
                    // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                    result.Add(v.Key, v.Value / SqrtSumSquared);
                }

                return result;
            }


            double[] Normalize(double[] vector)
            {
                List<double> result = new List<double>();

                double sumSquared = 0;
                foreach (var value in vector)
                {
                    sumSquared += value * value;
                }

                double SqrtSumSquared = Math.Sqrt(sumSquared);

                foreach (var value in vector)
                {
                    // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                    result.Add(value / SqrtSumSquared);
                }

                return result.ToArray();
            }
            Dictionary<string, double> ToDictionary(string[] keys, double[] values)
            {
                Dictionary<string, double> dict = new Dictionary<string, double>();
                for (int k = 0; k <= keys.Count() - 1; k++)
                    try
                    {
                        dict.Add(keys[k], values[k]);
                    }
                    catch (IndexOutOfRangeException iore) { }
                return dict;
            }

        }

        public class TermFrequencyArray : IEnumerable
        {
            // Holds list of Sentence

            private List<TermFrequency> objectList = new List<TermFrequency>();

            public TermFrequencyArray() { }
            public TermFrequencyArray(List<TermFrequency> obj)
            {
                this.objectList = obj;
            }

            // Indexer for SentenceArray created with this[]
            public TermFrequency this[int index]
            {
                get
                {
                    try
                    {
                        return (TermFrequency)objectList[index];
                    }
                    catch (ArgumentOutOfRangeException e)  // CS0168
                    {
                        return null;
                    }
                }
                set { objectList.Insert(index, value); }
            }

            // Returns the number of values in the collection
            public int Count => objectList.Count;
            //AddWord in new instance
            public void Add(TermFrequency obj)
            {
                objectList.Add(obj);
            }
            public static TermFrequencyArray OrderBySimilar(TermFrequencyArray list)
            {
                TermFrequencyArray outputlist = new TermFrequencyArray();
                int i = 0;
                do
                {
                    int j = i;
                    outputlist.Add(list.objectList[j]);
                    if (list.objectList != null)
                        do
                        {
                            if (list.objectList[j] is object == list.objectList[j + 1] is object)
                            {
                                outputlist.Add(list.objectList[j + 1]);
                            }
                            j++;
                        } while (list.objectList[j] is object != list.objectList[j + 1] is object);
                    i++;
                } while (i <= outputlist.Count);
                return outputlist;
            }
            // Returns an enumerator that is used to iterate through the collection
            IEnumerator IEnumerable.GetEnumerator()
            {
                return objectList.GetEnumerator();
            }

        }

        public class TermFrequency
        {
            string text = null;
            public string[] words = new string[] { };
            //public int[] counting = new int[] { };
            //public double[] frnatural = new double[] { };
            //public double[] frlogarithm = new double[] { };
            //public double[] fraugmented = new double[] { };
            //public bool[] frboolean = new bool[] { };
            //public double[] frlogave = new double[] { };
            public Dictionary<string, int> counting = new Dictionary<string, int>();
            public Dictionary<string, double> frnatural = new Dictionary<string, double>();
            public Dictionary<string, double> frlogarithm = new Dictionary<string, double>();
            public Dictionary<string, double> fraugmented = new Dictionary<string, double>();
            public Dictionary<string, bool> frboolean = new Dictionary<string, bool>();
            public Dictionary<string, double> frlogave = new Dictionary<string, double>();
            //public static string stpwrd = "ad,al,allo,ai,agli,all,agl,alla,alle,con,col,coi,da,dal,dallo,dai,dagli,dall,dagl,dalla,dalle,di,del,dello,dei,degli,dell,degl,della,delle,in,nel,nello,nei,negli,nell,negl,nella,nelle,su,sul,sullo,sui,sugli,sull,sugl,sulla,sulle,per,tra,contro,io,tu,lui,lei,noi,voi,loro,mio,mia,miei,mie,tuo,tua,tuoi,tue,suo,sua,suoi,sue,nostro,nostra,nostri,nostre,vostro,vostra,vostri,vostre,mi,ti,ci,vi,lo,la,li,le,gli,ne,il,un,uno,una,ma,ed,se,perché,anche,come,dov,dove,che,chi,cui,non,più,quale,quanto,quanti,quanta,quante,quello,quelli,quella,quelle,questo,questi,questa,queste,si,tutto,tutti,a,c,e,i,l,o,ho,hai,ha,abbiamo,avete,hanno,abbia,abbiate,abbiano,avrò,avrai,avrà,avremo,avrete,avranno,avrei,avresti,avrebbe,avremmo,avreste,avrebbero,avevo,avevi,aveva,avevamo,avevate,avevano,ebbi,avesti,ebbe,avemmoaveste,ebbero,avessi,avesse,avessimo,avessero,avendo,avuto,avuta,avuti,avute,sono,sei,è,siamo,siete,sia,siate,siano,sarò,sarai,sarà,saremo,sarete,saranno,sarei,saresti,sarebbe,saremmo,sareste,sarebbero,ero,eri,era,eravamo,eravate,erano,fui,fosti,fu,fummo,foste,furono,fossi,fosse,fossimo,fossero,essendo,faccio,fai,facciamo,fanno,faccia,facciate,facciano,farò,farai,farà,faremo,farete,faranno,farei,faresti,farebbe,faremmo,fareste,farebbero,facevo,facevi,faceva,facevamo,facevate,facevano,feci,facesti,fece,facemmo,faceste,fecero,facessi,facesse,facessimo,facessero,facendo,sto,stai,sta,stiamo,stanno,stia,stiate,stiano,starò,starai,starà,staremo,starete,staranno,starei,staresti,starebbe,staremmo,stareste,starebbero,stavo,stavi,stava,stavamo,stavate,stavano,stetti,stesti,stette,stemmo,steste,stettero,stessi,stesse,stessimo,stessero,stando";
            public static string[] stopword = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt");

            public TermFrequency()
            { }
            public TermFrequency(string text)
            {
                List<string> sequence = new List<string>();
                //sequence = GetOnlyWord(text);                
                //words = sequence.ToArray();
                words = RemoveAll(sequence.ToArray());
                words = words.Distinct().OrderBy(x => x).ToArray();
                for (int i = 0; i <= words.Count() - 1; i++)
                {
                    int coun = 0;
                    for (int j = 0; j <= sequence.Count() - 1; j++)
                        if (words[i] == sequence[j])
                            coun++;
                    //Console.WriteLine("{0} {1}", words[i], coun);
                    counting.Add(words[i], coun);
                }

                frnatural = GetFrequencyNatural(counting);
                frlogarithm = GetFrequencyLogarithm(frnatural);
                fraugmented = GetFrequencyAugmented(frnatural);
                frboolean = GetFrequencyBoolean(frnatural);
                frlogave = GetFrequencyLogAve(frnatural);
            }
            public static string[] GetBiGrams(string input)
            {
                string letters = RegularExpressionsExtension.ascii_letters;
                string numbers = RegularExpressionsExtension.ascii_digits;
                string puntuaction = RegularExpressionsExtension.ascii_puntuaction;
                //string patt = "([" + letters + "]*).([" + letters + "]*)";
                string patt = "([" + letters + "]*)|([" + puntuaction + "])";
                return RegularExpressionsExtension.GetSetRegex(input, patt + "." + patt);
            }
            public static List<string> GetOnlyWord(string input)
            {
                string pattern = @"(?<word>[a-zA-Zàèéìòù]*)";
                List<string> list = new List<string>();
                foreach (Match match in Regex.Matches(input, pattern))
                {
                    if (match.Value != "")
                        list.Add(match.Value);
                }
                return list;
            }
            public static List<string> Get2SequenceWord(string input)
            {
                string pattern = @"(?<word>[a-zA-Zàèéìòù]*)";
                List<string> list = new List<string>();
                foreach (Match match in Regex.Matches(input, pattern))
                {
                    if (match.Value != "")
                        list.Add(match.Value);
                }
                return list;
            }
            public bool IsStopWord(string word)
            {
                if (stopword.Contains(word) == true) return true;
                else return false;
            }

            string[] RemoveAll(string[] all) => all.Where(x => IsStopWord(x) == false).ToArray();
            string Replaces(string txt, char[] cs, char iin)
            {
                foreach (char c in cs)
                    text = text.Replace(c, iin);

                return txt;
            }

            public Dictionary<string, double> GetFrequencyNatural(Dictionary<string, int> wordcounting)
            {
                Dictionary<string, double> wordfrequency = new Dictionary<string, double>();
                double sum = 0;
                foreach (KeyValuePair<string, int> s in wordcounting)
                    sum += s.Value;
                foreach (KeyValuePair<string, int> s in wordcounting)
                    wordfrequency.Add(s.Key, s.Value / sum);

                return wordfrequency;
            }
            public Dictionary<string, double> GetFrequencyLogarithm(Dictionary<string, double> wordfrequencynatural)
            {
                Dictionary<string, double> wordfrequencylogarithm = new Dictionary<string, double>();
                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    wordfrequencylogarithm.Add(ro.Key, (1 + Math.Log(ro.Value)));
                return wordfrequencylogarithm;
            }
            public Dictionary<string, double> GetFrequencyAugmented(Dictionary<string, double> wordfrequencynatural)
            {
                Dictionary<string, double> wordfrequencyaugmented = new Dictionary<string, double>();
                double maxtf = 0;

                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    if (ro.Value > maxtf) maxtf = ro.Value;

                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    wordfrequencyaugmented.Add(ro.Key, (double)0.5 + ((0.5 * ro.Value) / (maxtf)));

                return wordfrequencyaugmented;
            }
            public Dictionary<string, bool> GetFrequencyBoolean(Dictionary<string, double> wordfrequencynatural)
            {
                Dictionary<string, bool> wordfrequencyboolean = new Dictionary<string, bool>();
                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    if (ro.Value > 0)
                        wordfrequencyboolean.Add(ro.Key, true);
                    else
                        wordfrequencyboolean.Add(ro.Key, false);

                return wordfrequencyboolean;
            }
            public Dictionary<string, double> GetFrequencyLogAve(Dictionary<string, double> wordfrequencynatural)
            {
                Dictionary<string, double> wordfrequencylogave = new Dictionary<string, double>();
                double sum = 0;
                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    sum += ro.Value;
                double avg = sum / wordfrequencynatural.Count();
                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    wordfrequencylogave.Add(ro.Key, ((1 + Math.Log(ro.Value)) / (1 + Math.Log(avg))));

                return wordfrequencylogave;
            }


            public int[] GetWordCountin(string[] wdoc)
            {
                int[] counting = new int[] { };
                foreach (string s in wdoc)
                    counting = new int[] { CountOccourance(text, s) };

                return counting;
            }
            public double[] GetFrequencyNatural(int[] counting)
            {
                double[] fr = new double[] { };
                double sum = 0;
                foreach (int s in counting)
                    sum += s;
                foreach (int s in counting)
                    fr = new double[] { s / sum };

                return fr;
            }
            public double[] GetFrequencyLogarithm(double[] frnatural)
            {
                double[] fr = new double[] { };
                foreach (double ro in frnatural)
                    fr = new double[] { 1 + Math.Log(ro) };
                return fr;
            }
            public double[] GetFrequencyAugmented(double[] frnatural)
            {
                double[] fr = new double[] { };
                double maxtf = 0;

                foreach (double ro in frnatural)
                    if (ro > maxtf) maxtf = ro;

                foreach (double ro in frnatural)
                    fr = new double[] { 0.5 + ((0.5 * ro) / (maxtf)) };

                return fr;
            }
            public bool[] GetFrequencyBoolean(double[] frnatural)
            {
                bool[] fr = new bool[] { };
                foreach (double ro in frnatural)
                    if (ro > 0)
                        fr = new bool[] { true };
                    else
                        fr = new bool[] { false };

                return fr;
            }
            public double[] GetFrequencyLogAve(double[] frnatural)
            {
                double[] fr = new double[] { };
                double sum = 0;
                foreach (double ro in frnatural)
                    sum += ro;
                double avg = sum / frnatural.Count();
                foreach (double ro in frnatural)
                    fr = new double[] { ((1 + Math.Log(ro)) / (1 + Math.Log(avg))) };

                return fr;
            }

            public void ShowFrequency(double[] frequency)
            {
                for (int i = 0; i <= frequency.Count() - 1; i++)
                    Console.WriteLine("{0} {1}", words[i], frequency[i]);
            }
            static Int32 CountOccourance(string input, string find)
            {
                string s2 = input.Replace(find, "");
                return (input.Length - s2.Length) / find.Length;
            }
            public static int CheckOccurrences(string str1, string pattern)
            {
                int count = 0;
                int a = 0;

                while ((a = str1.IndexOf(pattern, a)) != -1)
                {
                    a += pattern.Length;
                    count++;
                }
                return count;
            }

        }


        public void Show()
        {
            string[] rows = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
            List<string> unique = new List<string>();
            foreach (string s in rows)
            {
                string radix = s.Split(':')[0];
                string[] desins = s.Split(':')[1].Split('.');
                unique.AddRange(desins.Distinct());
            }
            foreach (string s in unique.Distinct()) Console.WriteLine(s);
        }
    }

    public class IDF
    {//with bagofword
        public List<TF> tfs = new List<TF>();
        public Dictionary<string, double> tfidf = new Dictionary<string, double>();
        string[] word = new string[] { };
        double[] frnatural = new double[] { };


        string[] steamfile = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
        public IDF()
        {
            string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents";
            string[] pathdocs = Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly);
            new InverseDocumentFrequency(pathdocs);
        }
        public IDF(string[] pathdocs)
        {
            string[] docs = new string[pathdocs.Count()];
            for (int i = 0; i <= pathdocs.Count() - 1; i++)
            {
                string text = File.ReadAllText(pathdocs[i], Encoding.GetEncoding(28591)).ToLower();
                if (text.Contains("n'")) text = text.Replace("n'", "na ");
                if (text.Contains("l'")) text = text.Replace("l'", "la ");
                if (text.Contains("d'")) text = text.Replace("d'", "di ");
                if (text.Contains("m'")) text = text.Replace("m'", "mi ");
                if (text.Contains("t'")) text = text.Replace("t'", "ti ");
                if (text.Contains("s'")) text = text.Replace("s'", "si ");
                if (text.Contains("c'")) text = text.Replace("c'", "ci ");
                if (text.Contains("v'")) text = text.Replace("v'", "vi ");

                docs[i] = text;
            }

            string[] uniques = new string[] { };
            for (int i = 0; i <= docs.Count() - 1; i++)
                uniques = RegularExpressionsExtension.GetOneGram(docs[i]).Distinct().ToArray();

            double[] idf = new double[uniques.Count()];
            for (int i = 0; i <= uniques.Count() - 1; i++)
            {
                int frequently = 0;
                for (int j = 0; j <= docs.Count() - 1; j++)
                {
                    string[] wor = RegularExpressionsExtension.GetOneGram(docs[i]);
                    if (wor.Contains(uniques[i]) == true)
                        frequently++;
                }
                idf[i] = Math.Log((docs.Count() + 1) / (1 + frequently));
            }

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            foreach (double t in idf) Console.WriteLine(t);
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");

            List<TF> tfs = new List<TF>();
            for (int i = 0; i <= docs.Count() - 1; i++)
                tfs.Add(new TF(uniques, docs[i]));
            foreach (TF tf in tfs)
            {
                //foreach (KeyValuePair<string, double> t in tf.frnatural) Console.WriteLine("{0} {1}",t.Key, t.Value);

                double[] tfidf = new double[] { };
                foreach (double t in idf)
                    if (tf.words.ToList().Contains(t) == true)
                        tfidf.Add(t, t * tf.frnatural);
                    else tfidf.Add(t, 0);
                Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
                foreach (double g in Normalize(tfidf)) Console.WriteLine("{0}", g);
                Console.WriteLine();
            }
            this.tfs = tfs;
            this.tfidf = tfidf;

            Console.ReadKey();

            double[] Zeros(int count)
            {
                double[] zeros = new double[] { };
                for (int i = 0; i <= count; i++) zeros[i] = 0;
                return zeros;
            }
            double[] Normalize(double[] vector)
            {
                List<double> result = new List<double>();

                double sumSquared = 0;
                foreach (var value in vector)
                {
                    sumSquared += value * value;
                }

                double SqrtSumSquared = Math.Sqrt(sumSquared);

                foreach (var value in vector)
                {
                    // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                    result.Add(value / SqrtSumSquared);
                }

                return result.ToArray();
            }

        }

        public static double[] GetFrequencyLogarithm(double[] frnatural)
        {
            double[] fr = new double[] { };
            foreach (double ro in frnatural)
                fr = new double[] { 1 + Math.Log(ro) };
            return fr;
        }
        public static double[] GetFrequencyAugmented(double[] frnatural)
        {
            double[] fr = new double[] { };
            double maxtf = 0;

            foreach (double ro in frnatural)
                if (ro > maxtf) maxtf = ro;

            foreach (double ro in frnatural)
                fr = new double[] { 0.5 + ((0.5 * ro) / (maxtf)) };

            return fr;
        }
        public static bool[] GetFrequencyBoolean(double[] frnatural)
        {
            bool[] fr = new bool[] { };
            foreach (double ro in frnatural)
                if (ro > 0)
                    fr = new bool[] { true };
                else
                    fr = new bool[] { false };

            return fr;
        }
        public static double[] GetFrequencyLogAve(double[] frnatural)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (double ro in frnatural)
                sum += ro;
            double avg = sum / frnatural.Count();
            foreach (double ro in frnatural)
                fr = new double[] { ((1 + Math.Log(ro)) / (1 + Math.Log(avg))) };

            return fr;
        }

        public void ShowFrequency(double[] words, double[] frequency)
        {
            for (int i = 0; i <= frequency.Count() - 1; i++)
                Console.WriteLine("{0} {1}", words[i], frequency[i]);
        }
        public class TermFrequencyArray : IEnumerable
        {
            // Holds list of Sentence

            private List<TF> objectList = new List<TF>();

            public TermFrequencyArray() { }
            public TermFrequencyArray(List<TF> obj)
            {
                this.objectList = obj;
            }

            // Indexer for SentenceArray created with this[]
            public TF this[int index]
            {
                get
                {
                    try
                    {
                        return (TF)objectList[index];
                    }
                    catch (ArgumentOutOfRangeException e)  // CS0168
                    {
                        return null;
                    }
                }
                set { objectList.Insert(index, value); }
            }

            // Returns the number of values in the collection
            public int Count => objectList.Count;
            //AddWord in new instance
            public void Add(TF obj)
            {
                objectList.Add(obj);
            }
            public static TermFrequencyArray OrderBySimilar(TermFrequencyArray list)
            {
                TermFrequencyArray outputlist = new TermFrequencyArray();
                int i = 0;
                do
                {
                    int j = i;
                    outputlist.Add(list.objectList[j]);
                    if (list.objectList != null)
                        do
                        {
                            if (list.objectList[j] is object == list.objectList[j + 1] is object)
                            {
                                outputlist.Add(list.objectList[j + 1]);
                            }
                            j++;
                        } while (list.objectList[j] is object != list.objectList[j + 1] is object);
                    i++;
                } while (i <= outputlist.Count);
                return outputlist;
            }
            // Returns an enumerator that is used to iterate through the collection
            IEnumerator IEnumerable.GetEnumerator()
            {
                return objectList.GetEnumerator();
            }

        }

        public class TF
        {
            string text = null;
            public string[] words;
            public int[] bow;
            public int[] counting;
            public double[] frnatural;
            public double[] frlogarithm;
            public double[] fraugmented;
            public bool[] frboolean;
            public double[] frlogave;
            //public static string stpwrd = "ad,al,allo,ai,agli,all,agl,alla,alle,con,col,coi,da,dal,dallo,dai,dagli,dall,dagl,dalla,dalle,di,del,dello,dei,degli,dell,degl,della,delle,in,nel,nello,nei,negli,nell,negl,nella,nelle,su,sul,sullo,sui,sugli,sull,sugl,sulla,sulle,per,tra,contro,io,tu,lui,lei,noi,voi,loro,mio,mia,miei,mie,tuo,tua,tuoi,tue,suo,sua,suoi,sue,nostro,nostra,nostri,nostre,vostro,vostra,vostri,vostre,mi,ti,ci,vi,lo,la,li,le,gli,ne,il,un,uno,una,ma,ed,se,perché,anche,come,dov,dove,che,chi,cui,non,più,quale,quanto,quanti,quanta,quante,quello,quelli,quella,quelle,questo,questi,questa,queste,si,tutto,tutti,a,c,e,i,l,o,ho,hai,ha,abbiamo,avete,hanno,abbia,abbiate,abbiano,avrò,avrai,avrà,avremo,avrete,avranno,avrei,avresti,avrebbe,avremmo,avreste,avrebbero,avevo,avevi,aveva,avevamo,avevate,avevano,ebbi,avesti,ebbe,avemmoaveste,ebbero,avessi,avesse,avessimo,avessero,avendo,avuto,avuta,avuti,avute,sono,sei,è,siamo,siete,sia,siate,siano,sarò,sarai,sarà,saremo,sarete,saranno,sarei,saresti,sarebbe,saremmo,sareste,sarebbero,ero,eri,era,eravamo,eravate,erano,fui,fosti,fu,fummo,foste,furono,fossi,fosse,fossimo,fossero,essendo,faccio,fai,facciamo,fanno,faccia,facciate,facciano,farò,farai,farà,faremo,farete,faranno,farei,faresti,farebbe,faremmo,fareste,farebbero,facevo,facevi,faceva,facevamo,facevate,facevano,feci,facesti,fece,facemmo,faceste,fecero,facessi,facesse,facessimo,facessero,facendo,sto,stai,sta,stiamo,stanno,stia,stiate,stiano,starò,starai,starà,staremo,starete,staranno,starei,staresti,starebbe,staremmo,stareste,starebbero,stavo,stavi,stava,stavamo,stavate,stavano,stetti,stesti,stette,stemmo,steste,stettero,stessi,stesse,stessimo,stessero,stando";
            public static string[] stopword = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt");

            public TF(int count)
            {
                this.bow = new int[count];
                this.counting = new int[count];
                this.frnatural = new double[count];
                this.frlogarithm = new double[count];
                this.fraugmented = new double[count];
                this.frboolean = new bool[count];
                this.frlogave = new double[count];
            }
            public TF(string[] uniques, string text)
            {
                string[] sequence = new string[] { };
                words = uniques;
                new TF(words.Count());
                for (int i = 0; i <= words.Count() - 1; i++)
                {
                    int coun = 0;
                    for (int j = 0; j <= sequence.Count() - 1; j++)
                        if (words[i] == sequence[j])
                            coun++;
                    //Console.WriteLine("{0} {1}", words[i], coun);
                    bow[i] = coun > 0 ? 1 : 0;
                    counting[i] = coun;
                }

                frnatural = GetFrequencyNatural(counting);
                frlogarithm = IDF.GetFrequencyLogarithm(frnatural);
                fraugmented = GetFrequencyAugmented(frnatural);
                frboolean = GetFrequencyBoolean(frnatural);
                frlogave = GetFrequencyLogAve(frnatural);
            }

            bool IsStopWord(string word)
            {
                if (stopword.Contains(word) == true) return true;
                else return false;
            }

            string[] RemoveAll(string[] all) => all.Where(x => IsStopWord(x) == false).ToArray();
            string Replaces(string txt, char[] cs, char iin)
            {
                foreach (char c in cs)
                    text = text.Replace(c, iin);

                return txt;
            }

            public int[] GetWordCountin(string[] wdoc)
            {
                int[] counting = new int[] { };
                foreach (string s in wdoc)
                    counting = new int[] { CountOccourance(text, s) };

                return counting;
            }
            public double[] GetFrequencyNatural(int[] counting)
            {
                double[] fr = new double[] { };
                double sum = 0;
                foreach (int s in counting)
                    sum += s;
                foreach (int s in counting)
                    fr = new double[] { s / sum };

                return fr;
            }

            static Int32 CountOccourance(string input, string find)
            {
                string s2 = input.Replace(find, "");
                return (input.Length - s2.Length) / find.Length;
            }
            public static int CheckOccurrences(string str1, string pattern)
            {
                int count = 0;
                int a = 0;

                while ((a = str1.IndexOf(pattern, a)) != -1)
                {
                    a += pattern.Length;
                    count++;
                }
                return count;
            }
        }

        public void Show()
        {
            string[] rows = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
            List<string> unique = new List<string>();
            foreach (string s in rows)
            {
                string radix = s.Split(':')[0];
                string[] desins = s.Split(':')[1].Split('.');
                unique.AddRange(desins.Distinct());
            }
            foreach (string s in unique.Distinct()) Console.WriteLine(s);
        }
    }

    /*
    public class TermFrequencyInverseDocumentFrequency
    {

        public List<TermFrequency> tfs = new List<TermFrequency>();

        /// <summary>
        /// Document vocabulary, containing each word's IDF value.
        /// </summary>
        public Dictionary<string, double> tfidf = new Dictionary<string, double>();

        string[] steamfile = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");

        public TermFrequencyInverseDocumentFrequency()
        {
            string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents";
            string[] pathdocs = Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly);
            new InverseDocumentFrequency(pathdocs);
        }
        public TermFrequencyInverseDocumentFrequency(string[] pathdocs)
        {
            string[] docs = new string[pathdocs.Count()];
            for (int i = 0; i <= pathdocs.Count() - 1; i++)
            {
                string text = File.ReadAllText(pathdocs[i], Encoding.GetEncoding(28591)).ToLower();
                text = CleaningItalianApostrophe(text);

                docs[i] = text;
            }
            for (int i = 0; i <= docs.Count() - 1; i++) Console.WriteLine(docs[i] + "\n");
            List<string> uniques = new List<string>();
            for (int i = 0; i <= docs.Count() - 1; i++)
            {
                TermFrequency tf = new TermFrequency(docs[i]);
                uniques.AddRange(tf.words);
            }
            uniques = uniques.ToArray().Distinct().ToList();
            Dictionary<string, double> idf = new Dictionary<string, double>();
            for (int i = 0; i <= uniques.Count() - 1; i++)
            {
                int frequently = 0;
                for (int j = 0; j <= docs.Count() - 1; j++)
                {
                    TermFrequency tf = new TermFrequency(docs[j]);
                    if (tf.words[j].Contains(uniques[i]) == true)
                        frequently++;
                }

                idf.Add(uniques[i], CalculateIDF(frequently));
                //idf.Add(uniques[i], CalculateProbIDF(frequently) );
            }
            double CalculateIDF(double frequently) => Math.Log((docs.Count() + 1) / (1 + frequently));
            double CalculateProbIDF(double frequently)
            {
                double buff = Math.Log((docs.Count() + 1 - frequently) / (1 + frequently));
                return buff > 0 ? buff : 0;
            }

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            foreach (KeyValuePair<string, double> t in idf) Console.WriteLine(t.Key + " " + t.Value);
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");

            List<TermFrequency> tfs = new List<TermFrequency>();
            for (int i = 0; i <= docs.Count() - 1; i++)
                tfs.Add(new TermFrequency(docs[i]));
            foreach (TermFrequency tf in tfs)
            {
                //foreach (KeyValuePair<string, double> t in tf.frnatural) Console.WriteLine("{0} {1}",t.Key, t.Value);

                Dictionary<string, double> tfidf = new Dictionary<string, double>();
                foreach (KeyValuePair<string, double> t in idf)
                    if (tf.words.Contains(t.Key) == true)
                        tfidf.Add(t.Key, t.Value * tf.frnatural[t.Key]);
                    else tfidf.Add(t.Key, 0);
                Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
                foreach (KeyValuePair<string, double> g in NormalizeD(tfidf)) Console.WriteLine("{0}: {1}", g.Key, g.Value);
                Console.WriteLine();
            }
            this.tfs = tfs;
            this.tfidf = tfidf;

            Console.ReadKey();

            Dictionary<string, double> NormalizeD(Dictionary<string, double> vector)
            {
                Dictionary<string, double> result = new Dictionary<string, double>();

                double sumSquared = 0;
                foreach (KeyValuePair<string, double> v in vector)
                {
                    sumSquared += v.Value * v.Value;
                }

                double SqrtSumSquared = Math.Sqrt(sumSquared);

                foreach (KeyValuePair<string, double> v in vector)
                {
                    // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                    result.Add(v.Key, v.Value / SqrtSumSquared);
                }

                return result;
            }


            double[] Normalize(double[] vector)
            {
                List<double> result = new List<double>();

                double sumSquared = 0;
                foreach (var value in vector)
                {
                    sumSquared += value * value;
                }

                double SqrtSumSquared = Math.Sqrt(sumSquared);

                foreach (var value in vector)
                {
                    // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                    result.Add(value / SqrtSumSquared);
                }

                return result.ToArray();
            }

            Dictionary<string, double> ToDictionary(string[] keys, double[] values)
            {
                Dictionary<string, double> dict = new Dictionary<string, double>();
                for (int k = 0; k <= keys.Count() - 1; k++)
                    try
                    {
                        dict.Add(keys[k], values[k]);
                    }
                    catch (IndexOutOfRangeException iore) { }
                return dict;
            }

        }

        private static string CleaningItalianApostrophe(string text)
        {
            if (text.Contains("n'")) text = text.Replace("n'", "na ");
            if (text.Contains("l'")) text = text.Replace("l'", "la ");
            if (text.Contains("d'")) text = text.Replace("d'", "di ");
            if (text.Contains("m'")) text = text.Replace("m'", "mi ");
            if (text.Contains("t'")) text = text.Replace("t'", "ti ");
            if (text.Contains("s'")) text = text.Replace("s'", "si ");
            if (text.Contains("c'")) text = text.Replace("c'", "ci ");
            if (text.Contains("v'")) text = text.Replace("v'", "vi ");
            return text;
        }

        public TermFrequencyInverseDocumentFrequency(string path)
        {
            List<string> pathdocs = new List<string>();
            pathdocs = GetListFileInDirectory(path);
            //List<string> docs = new List<string>();
            //foreach (string pathdoc in pathdocs)
            //{
            //    docs.Add(File.ReadAllText(path + "\\" + pathdoc));
            //}

            string[] docs = new string[2] {
                                           "The sun in the sky is bright.",
                                           "We can see the shining sun, the bright sun."
            };
            TFIDFMeasure tf = new TFIDFMeasure(docs.ToArray());
            Console.WriteLine((double)Math.Log(1000 / 50));
            Console.WriteLine(tf.GetSimilarity(0, 1));

            Console.WriteLine("generate Grams:");


            string[] _3grams = NGram.GenerateNG(docs.First(), 3);
            foreach (string gr in _3grams)
            {
                Console.WriteLine(gr);
            }
        }
        public void IDF(string[] pathdocs)
        {
            string[] docs = new string[pathdocs.Count()];
            for (int i = 0; i <= pathdocs.Count() - 1; i++)
            {
                docs[i] = Cleaning.ReplaceApostropheItalian(pathdocs[i]);
            }

            string[] uniques = new string[] { };
            for (int i = 0; i <= docs.Count() - 1; i++)
                uniques = Recognize.RecognizeRegex.GetOneGram(docs[i]).Distinct().ToArray();

            double[] idf = new double[uniques.Count()];
            for (int i = 0; i <= uniques.Count() - 1; i++)
            {
                int frequently = 0;
                for (int j = 0; j <= docs.Count() - 1; j++)
                {
                    string[] wor = Recognize.RecognizeRegex.GetOneGram(docs[i]);
                    if (wor.Contains(uniques[i]) == true)
                        frequently++;
                }
                idf[i] = Math.Log((docs.Count() + 1) / (1 + frequently));
            }

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            foreach (double t in idf) Console.WriteLine(t);
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");

            List<TF> tfs = new List<TF>();
            for (int i = 0; i <= docs.Count() - 1; i++)
                tfs.Add(new TF(uniques, docs[i]));
            foreach (TF tf in tfs)
            {
                //foreach (KeyValuePair<string, double> t in tf.frnatural) Console.WriteLine("{0} {1}",t.Key, t.Value);

                double[] tfidf = new double[] { };
                foreach (double t in idf)
                    if (tf.words.ToList().Contains(t) == true)
                        tfidf.Add(t, t * tf.frnatural);
                    else tfidf.Add(t, 0);
                Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
                foreach (double g in Normalize(tfidf)) Console.WriteLine("{0}", g);
                Console.WriteLine();
            }
            this.tfs = tfs;
            this.tfidf = tfidf;

            Console.ReadKey();
        }
        /*
        public InverseDocumentFrequency(string[] docs)
        {
            sharedwordsweight = new Dictionary<string, double>();
            tfs = new List<TermFrequency>();

            List<string> shdwrd = new List<string>();
            foreach (string doc in docs)
                tfs.Add(new TermFrequency(doc));
            shdwrd = UniqueWordIn(tfs);

            List<string> UniqueWordIn(List<TermFrequency> list)
            {
                List<string> olist = new List<string>();
                foreach (TermFrequency tf in list)
                {
                    olist.AddRange(tf.wordfrequencynatural.Keys.ToList());
                }
                return olist;
            }

            foreach (string unique in shdwrd.Distinct())
            {
                int frequently = 0;
                for (int i = 0; i <= tfs.Count() - 1; i++)
                {
                    if (tfs[i].wordcounting.ContainsKey(unique) == true)
                    {
                        frequently++; //frequently = new decimal[] { tfs[i].wordfrequency[unique] };
                    }
                }
                sharedwordsweight.Add(unique, Math.Log10((docs.Count() - 1) / (1 + frequently)));
                Console.WriteLine("{0} {1}", unique, Math.Log10((docs.Count() - 1) / (1 + frequently)));
                //sharedwordsweight.Add(unique, Math.Log10((docs.Count() - 1) / frequently));
                //Console.WriteLine("{0} {1}", unique, Math.Log10((docs.Count() - 1) / frequently));
            }


            double[][] inputs = TFIDFITA.Transform(pathdocs.ToArray(), 0);
            inputs = TFIDFITA.Normalize(inputs);

            // Display the output.
            for (int index = 0; index < inputs.Length; index++)
            {
                Console.WriteLine(docs[index]);

                foreach (double value in inputs[index])
                {
                    Console.Write(value + ", ");
                }

                Console.WriteLine("\n");
            }

            Console.WriteLine("Press any key ..");
            Console.ReadKey();

        }
        public void TFIDF(string[] docs)
        {
            this.docs = docs;
            double[] wgs = new double[] { };
            TermFrequencyInverseDocumentFrequency idf = new TermFrequencyInverseDocumentFrequency(docs);
            float[][] buff = new float[][] { };

            List<TermFrequency> tfss = idf.tfs;
            ndoc = tfss.Count;

            Dictionary<string, double> sww = idf.sharedwordsweight;
            nwor = sww.Count;
            string[] words = new string[] { };
            foreach (KeyValuePair<string, double> s in sww) words = new string[] { s.Key };

            //for (int i = 0; i <= words.Count() - 1; i++)
            foreach (KeyValuePair<string, double> shw in sww)
                foreach (TermFrequency tff in tfss)
                    wgs = new double[] { tff.wordfrequencynatural[shw.Key] * shw.Value };

            weights = new double[nwor][];
            for (int i = 0; i <= nwor; i++)
                for (int j = 0; j <= ndoc; j++)
                    weights[i][j] = wgs[(nwor * i) + j];

            weightsnormal = Normalize(weights);
        }


        double[] Zeros(int count)
        {
            double[] zeros = new double[] { };
            for (int i = 0; i <= count; i++) zeros[i] = 0;
            return zeros;
        }
        double[] Normalize(double[] vector)
        {
            List<double> result = new List<double>();

            double sumSquared = 0;
            foreach (var value in vector)
            {
                sumSquared += value * value;
            }

            double SqrtSumSquared = Math.Sqrt(sumSquared);

            foreach (var value in vector)
            {
                // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                result.Add(value / SqrtSumSquared);
            }

            return result.ToArray();
        }

        public static double[] GetFrequencyLogarithm(double[] frnatural)
        {
            double[] fr = new double[] { };
            foreach (double ro in frnatural)
                fr = new double[] { 1 + Math.Log(ro) };
            return fr;
        }
        public double[] GetFrequencyAugmented(double[] frnatural)
        {
            double[] fr = new double[] { };
            double maxtf = 0;

            foreach (double ro in frnatural)
                if (ro > maxtf) maxtf = ro;

            foreach (double ro in frnatural)
                fr = new double[] { 0.5 + ((0.5 * ro) / (maxtf)) };

            return fr;
        }
        public bool[] GetFrequencyBoolean(double[] frnatural)
        {
            bool[] fr = new bool[] { };
            foreach (double ro in frnatural)
                if (ro > 0)
                    fr = new bool[] { true };
                else
                    fr = new bool[] { false };

            return fr;
        }
        public double[] GetFrequencyLogAve(double[] frnatural)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (double ro in frnatural)
                sum += ro;
            double avg = sum / frnatural.Count();
            foreach (double ro in frnatural)
                fr = new double[] { ((1 + Math.Log(ro)) / (1 + Math.Log(avg))) };

            return fr;
        }

        /// <summary>
        /// Document vocabulary, containing each word's IDF value.
        /// </summary>
        private static Dictionary<string, double> _vocabularyIDF = new Dictionary<string, double>();

        /// <summary>
        /// Transforms a list of documents into their associated TF*IDF values.
        /// If a vocabulary does not yet exist, one will be created, based upon the documents' words.
        /// </summary>
        /// <param name="documents">string[]</param>
        /// <param name="vocabularyThreshold">Minimum number of occurences of the term within all documents</param>
        /// <returns>double[][]</returns>
        private static List<string> GetVocabulary(string[] documents, out List<List<string>> stemmedDocs, int vocabularyThreshold)
        {
            List<string> vocabulary = new List<string>();
            Dictionary<string, int> wordCountList = new Dictionary<string, int>();
            stemmedDocs = new List<List<string>>();

            int docIndex = 0;

            foreach (var doc in documents)
            {
                List<string> stemmedDoc = new List<string>();

                docIndex++;

                if (docIndex % 100 == 0)
                {
                    Console.WriteLine("Processing " + docIndex + "/" + documents.Length);
                }

                string[] parts2 = English.Tokenize(doc);

                List<string> words = new List<string>();
                foreach (string part in parts2)
                {
                    // Strip non-alphanumeric characters.
                    string stripped = Regex.Replace(part, "[^a-zA-Z0-9]", "");
                    StopWords sw = new StopWords("ITA");
                    if (!sw.stopWordsList.Contains(stripped.ToLower()))
                    {
                        try
                        {
                            var italian = new Steamming(stripped);
                            string stem = italian.Stem;
                            words.Add(stem);

                            if (stem.Length > 0)
                            {
                                // Build the word count list.
                                if (wordCountList.ContainsKey(stem))
                                {
                                    wordCountList[stem]++;
                                }
                                else
                                {
                                    wordCountList.Add(stem, 0);
                                }

                                stemmedDoc.Add(stem);
                            }
                        }
                        catch
                        {
                        }
                    }
                }

                stemmedDocs.Add(stemmedDoc);
            }

            // Get the top words.
            var vocabList = wordCountList.Where(w => w.Value >= vocabularyThreshold);
            foreach (var item in vocabList)
            {
                vocabulary.Add(item.Key);
            }

            return vocabulary;
        }


        public static double[][] Transform(string[] documents, int vocabularyThreshold = 3)
        {
            List<List<string>> stemmedDocs;
            List<string> vocabulary;

            // Get the vocabulary and stem the documents at the same time.
            vocabulary = English.GetVocabulary(documents, out stemmedDocs, vocabularyThreshold);

            if (_vocabularyIDF.Count == 0)
            {
                // Calculate the IDF for each vocabulary term.
                foreach (var term in vocabulary)
                {
                    double numberOfDocsContainingTerm = stemmedDocs.Where(d => d.Contains(term)).Count();
                    _vocabularyIDF[term] = Math.Log((double)stemmedDocs.Count / ((double)1 + numberOfDocsContainingTerm));
                }
            }

            // Transform each document into a vector of tfidf values.
            return TransformToTFIDFVectors(stemmedDocs, _vocabularyIDF);
        }

        /// <summary>
        /// Converts a list of stemmed documents (lists of stemmed words) and their associated vocabulary + idf values, into an array of TF*IDF values.
        /// </summary>
        /// <param name="stemmedDocs">List of List of string</param>
        /// <param name="vocabularyIDF">Dictionary of string, double (term, IDF)</param>
        /// <returns>double[][]</returns>
        private static double[][] TransformToTFIDFVectors(List<List<string>> stemmedDocs, Dictionary<string, double> vocabularyIDF)
        {
            // Transform each document into a vector of tfidf values.
            List<List<double>> vectors = new List<List<double>>();
            foreach (var doc in stemmedDocs)
            {
                List<double> vector = new List<double>();

                foreach (var vocab in vocabularyIDF)
                {
                    // Term frequency = count how many times the term appears in this document.
                    double tf = doc.Where(d => d == vocab.Key).Count();
                    double tfidf = tf * vocab.Value;

                    vector.Add(tfidf);
                }

                vectors.Add(vector);
            }

            return vectors.Select(v => v.ToArray()).ToArray();
        }

        /// <summary>
        /// Normalizes a TF*IDF array of vectors using L2-Norm.
        /// Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
        /// </summary>
        /// <param name="vectors">double[][]</param>
        /// <returns>double[][]</returns>
        public static double[][] Normalize(double[][] vectors)
        {
            // Normalize the vectors using L2-Norm.
            List<double[]> normalizedVectors = new List<double[]>();
            foreach (var vector in vectors)
            {
                var normalized = Normalize(vector);
                normalizedVectors.Add(normalized);
            }

            return normalizedVectors.ToArray();
        }

        /// <summary>
        /// Normalizes a TF*IDF vector using L2-Norm.
        /// Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
        /// </summary>
        /// <param name="vectors">double[][]</param>
        /// <returns>double[][]</returns>
        public static double[] Normalize(double[] vector)
        {
            List<double> result = new List<double>();

            double sumSquared = 0;
            foreach (var value in vector)
            {
                sumSquared += value * value;
            }

            double SqrtSumSquared = Math.Sqrt(sumSquared);

            foreach (var value in vector)
            {
                // L2-norm: Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
                result.Add(value / SqrtSumSquared);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Saves the TFIDF vocabulary to disk.
        /// </summary>
        /// <param name="filePath">File path</param>
        public static void Save(string filePath = "vocabulary.dat")
        {
            // Save result to disk.
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(fs, _vocabularyIDF);
            }
        }

        /// <summary>
        /// Loads the TFIDF vocabulary from disk.
        /// </summary>
        /// <param name="filePath">File path</param>
        public static void Load(string filePath = "vocabulary.dat")
        {
            // Load from disk.
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                _vocabularyIDF = (Dictionary<string, double>)formatter.Deserialize(fs);
            }
        }
        public void Test(string[] documents)
        {

            // Apply TF*IDF to the documents and get the resulting vectors.
            double[][] inputs = Transform(documents, 0);
            inputs = Normalize(inputs);

            // Display the output.
            for (int index = 0; index < inputs.Length; index++)
            {
                Console.WriteLine(documents[index]);

                foreach (double value in inputs[index])
                {
                    Console.Write(value + ", ");
                }

                Console.WriteLine("\n");
            }

            Console.WriteLine("Press any key ..");
            Console.ReadKey();
        }

        private string[] _docs;
        private string[][] _ngramDoc;
        private int _numDocs = 0;
        private int _numTerms = 0;
        private ArrayList _terms;
        private int[][] _termFreq;
        private float[][] _termWeight;
        private int[] _maxTermFreq;
        private int[] _docFreq;

        private IDictionary _wordsIndex = new Hashtable();

        public void Measure(string[] documents)
        {
            _docs = documents;
            _numDocs = documents.Length;
            _terms = GenerateTerms(_docs);
            _numTerms = _terms.Count;

            _maxTermFreq = new int[_numDocs];
            _docFreq = new int[_numTerms];
            _termFreq = new int[_numTerms][];
            _termWeight = new float[_numTerms][];

            for (int i = 0; i < _terms.Count; i++)
            {
                _termWeight[i] = new float[_numDocs];
                _termFreq[i] = new int[_numDocs];

                AddElement(_wordsIndex, _terms[i], i);
            }

            GenerateTermFrequency();
            GenerateTermWeight();

        }

        private void GeneratNgramText()
        {

        }
        private ArrayList GenerateTerms(string[] docs)
        {
            ArrayList uniques = new ArrayList();
            _ngramDoc = new string[_numDocs][];
            for (int i = 0; i < docs.Length; i++)
            {
                string[] words = Partition(docs[i]);

                for (int j = 0; j < words.Length; j++)
                    if (!uniques.Contains(words[j]))
                        uniques.Add(words[j]);

            }
            return uniques;
        }
        private static object AddElement(IDictionary collection, object key, object newValue)
        {
            object element = collection[key];
            collection[key] = newValue;
            return element;
        }
        private int GetTermIndex(string term)
        {
            object index = _wordsIndex[term];
            if (index == null) return -1;
            return (int)index;
        }
        private float Log(float num)
        {
            return (float)Math.Log(num);//log2
        }
        private void GenerateTermFrequency()
        {
            for (int i = 0; i < _numDocs; i++)
            {
                string curDoc = _docs[i];
                IDictionary freq = GetWordFrequency(curDoc);
                IDictionaryEnumerator enums = freq.GetEnumerator();
                _maxTermFreq[i] = int.MinValue;
                while (enums.MoveNext())
                {
                    string word = (string)enums.Key;
                    int wordFreq = (int)enums.Value;
                    int termIndex = GetTermIndex(word);

                    _termFreq[termIndex][i] = wordFreq;
                    _docFreq[termIndex]++;

                    if (wordFreq > _maxTermFreq[i]) _maxTermFreq[i] = wordFreq;
                }
            }
        }
        private void GenerateTermWeight()
        {
            for (int i = 0; i < _numTerms; i++)
            {
                for (int j = 0; j < _numDocs; j++)
                    _termWeight[i][j] = ComputeTermWeight(i, j);
            }
        }
        private float GetTermFrequency(int term, int doc)
        {
            int freq = _termFreq[term][doc];
            int maxfreq = _maxTermFreq[doc];

            return ((float)freq / (float)maxfreq);
        }
        private float GetInverseDocumentFrequency(int term)
        {
            int df = _docFreq[term];
            return Log((float)(_numDocs) / (float)df);
        }
        private float ComputeTermWeight(int term, int doc)
        {
            float tf = GetTermFrequency(term, doc);
            float idf = GetInverseDocumentFrequency(term);
            return tf * idf;
        }
        private float[] GetTermVector(int doc)
        {
            float[] w = new float[_numTerms];
            for (int i = 0; i < _numTerms - 1; i++)

                try
                {
                    w[i] = _termWeight[i][doc];
                }
                catch (IndexOutOfRangeException) { }

            return w;
        }
        public float GetSimilarity(int doc_i, int doc_j)
        {
            float[] vector1 = GetTermVector(doc_i);
            float[] vector2 = GetTermVector(doc_j);

            return TermVector.ComputeCosineSimilarity(vector1, vector2);

        }
        private IDictionary GetWordFrequency(string input)
        {
            string convertedInput = input.ToLower();

            String[] words = Partition(convertedInput);
            Array.Sort(words);

            String[] distinctWords = GetDistinctWords(words);

            IDictionary result = new Hashtable();
            for (int i = 0; i < distinctWords.Length; i++)
            {
                object tmp;
                tmp = CountWords(distinctWords[i], words);
                result[distinctWords[i]] = tmp;

            }

            return result;
        }
        private string[] GetDistinctWords(String[] input)
        {
            if (input == null)
                return new string[0];
            else
            {
                ArrayList list = new ArrayList();

                for (int i = 0; i < input.Length; i++)
                    if (!list.Contains(input[i])) // N-GRAM SIMILARITY?				
                        list.Add(input[i]);

                return ArrayListToArray(list);
            }
        }
        private int CountWords(string word, string[] words)
        {
            int itemIdx = Array.BinarySearch(words, word);

            if (itemIdx > 0)
                while (itemIdx > 0 && words[itemIdx].Equals(word))
                    itemIdx--;

            int count = 0;
            while (itemIdx < words.Length && itemIdx >= 0)
            {
                if (words[itemIdx].Equals(word)) count++;

                itemIdx++;
                if (itemIdx < words.Length)
                    if (!words[itemIdx].Equals(word)) break;

            }

            return count;
        }


        public double[][] weights;//[numberdoc][wordordered]
        public double[][] weightsnormal;//[numberdoc][wordordered]
        public int ndoc, nwor;
        string[] docs;


        public void Showidf()
        {
            foreach (KeyValuePair<string, double> s in sharedwordsweight) Console.WriteLine("{0} {1}", s.Key, s.Value);
        }
        public void Show()
        {
            string[] rows = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
            List<string> unique = new List<string>();
            foreach (string s in rows)
            {
                string radix = s.Split(':')[0];
                string[] desins = s.Split(':')[1].Split('.');
                unique.AddRange(desins.Distinct());
            }
            foreach (string s in unique.Distinct()) Console.WriteLine(s);
        }
        public void ShowFrequency(double[] frequency)
        {
            for (int i = 0; i <= frequency.Count() - 1; i++)
                Console.WriteLine("{0} {1}", words[i], frequency[i]);
        }
        public void Showweights()
        {
            for (int index = 0; index < this.weightsnormal.Length; index++)
            {
                Console.WriteLine(docs[index]);

                foreach (double value in weightsnormal[index])
                {
                    Console.Write(value + ", ");
                }

                Console.WriteLine("\n");
            }
        }
    }
    */
}


