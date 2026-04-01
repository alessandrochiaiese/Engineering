using IntelligencBook.Window;
using Language.NaturalProcessingLanguage.Languages.en_EN;
using Language.NaturalProcessingLanguage.Processing;
using Language.NaturalProcessingLanguage.Processing.Steammin;
using Language.NaturalProcessingLanguage.Processing.WordsFilter;
using PatternRecognition;
using Statistic.InformationRetrival;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessinglanguage.InformationRetrival
{
    public class WordFrequency
    {
        string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents";
        List<string> pathdocs;
        List<string> docs;
        public WordFrequency()
        {
            pathdocs = new List<string>();
            docs = new List<string>();
            List<string> pdcs = Explorer.GetListFileInDirectory(path);
            foreach (string pdc in pdcs)
                pathdocs.Add(path + "\\" + pdc);

            foreach (string pathdoc in pathdocs)
            {
                Encoding isoLatin1 = Encoding.GetEncoding(28591);
                docs.Add(Cleaning.ReplaceApostropheItalian((File.ReadAllText(pathdoc, isoLatin1))).ToLower());
            }

            TermFrequency_InverseDocumentFrequency td_idf = new TermFrequency_InverseDocumentFrequency(docs.ToArray());
            td_idf.Showweights();
        }

        public class TermFrequency
        {
            string text;
            string[] words;
            public Dictionary<string, int> wordcounting = new Dictionary<string, int>();
            public Dictionary<string, double> wordfrequencynatural = new Dictionary<string, double>();
            public Dictionary<string, double> wordfrequencylogarithm = new Dictionary<string, double>();
            public Dictionary<string, double> wordfrequencyaugmented = new Dictionary<string, double>();
            public Dictionary<string, bool> wordfrequencyboolean = new Dictionary<string, bool>();
            public Dictionary<string, double> wordfrequencylogave = new Dictionary<string, double>();
            public TermFrequency()
            { }
            public TermFrequency(string text)
            {
                words = new string[] { };
                wordcounting = new Dictionary<string, int>();
                wordfrequencynatural = new Dictionary<string, double>();

                List<string> sequence = new List<string>();
                sequence = RegularExpressionsExtension.GetOnlyWord(text);
                //Regex.Replace(text, "[^A-Za-z]"+String.Join("|",File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt"))+ "[^A-Za-zàèéòìù]", "")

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
                    wordcounting.Add(words[i], coun);
                }

                wordfrequencynatural = GetFrequencyNatural(wordcounting);
                wordfrequencylogarithm = GetFrequencyLogarithm(wordfrequencynatural);
                wordfrequencyaugmented = GetFrequencyAugmented(wordfrequencynatural);
                wordfrequencyboolean = GetFrequencyBoolean(wordfrequencynatural);
                wordfrequencylogave = GetFrequencyLogAve(wordfrequencynatural);

            }
            public bool IsStopWord(string word)
            {
                string[] stopword = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt");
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

            public Dictionary<string, int> GetWordCountin(string[] wdoc)
            {
                Dictionary<string, int> wordcounting = new Dictionary<string, int>();
                foreach (string s in wdoc)
                {
                    wordcounting.Add(s, CountOccourance(text, s));
                }
                return wordcounting;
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
                    wordfrequencyaugmented.Add(ro.Key, (1 + Math.Log(ro.Value)));
                return wordfrequencylogarithm;
            }
            public Dictionary<string, double> GetFrequencyAugmented(Dictionary<string, double> wordfrequencynatural)
            {
                Dictionary<string, double> wordfrequencyaugmented = new Dictionary<string, double>();
                double maxtf = 0;

                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    if (ro.Value > maxtf) maxtf = ro.Value;

                foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                    wordfrequencylogarithm.Add(ro.Key, (double)0.5 + ((0.5 * ro.Value) / (maxtf)));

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

            public void ShowFrequency()
            {
                foreach (KeyValuePair<string, double> s in wordfrequencynatural.OrderBy(x => x.Value))
                    Console.WriteLine("{0} {1}", s.Key, s.Value);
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
        public class InverseDocumentFrequency
        {
            public List<TermFrequency> tfs;
            public Dictionary<string, double> sharedwordsweight;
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


                /*double[][] inputs = TFIDFITA.Transform(pathdocs.ToArray(), 0);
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
                }*/

                Console.WriteLine("Press any key ..");
                Console.ReadKey();

            }
            public void Showidf()
            {
                foreach (KeyValuePair<string, double> s in sharedwordsweight) Console.WriteLine("{0} {1}", s.Key, s.Value);
            }


            /*
            public InverseDocumentFrequency(string a="")
            {
                List<string> pathdocs = new List<string>();
                pathdocs = ExplorerUtil.GetListFileInDirectory(path);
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
                Console.WriteLine((double)Math.Log(1000/50));
                Console.WriteLine(tf.GetSimilarity(0, 1));

                Console.WriteLine("generate Grams:");


                string[] _3grams = NGram.GenerateNG(docs.First(), 3);
                foreach (string gr in _3grams)
                {
                    Console.WriteLine(gr);
                }
            }
           
            */

        }
        public class TermFrequency_InverseDocumentFrequency
        {
            public double[][] weights;//[numberdoc][wordordered]
            public double[][] weightsnormal;//[numberdoc][wordordered]
            public int ndoc, nwor;
            string[] docs;
            public TermFrequency_InverseDocumentFrequency(string[] docs)
            {
                this.docs = docs;
                double[] wgs = new double[] { };
                InverseDocumentFrequency idf = new InverseDocumentFrequency(docs);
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

            public static double[][] Normalize(double[][] vectors)
            {
                List<double[]> normalizedVectors = new List<double[]>();
                foreach (var vector in vectors)
                {
                    var normalized = Normalize(vector);
                    // Normalize the vectors using L2-Norm.               
                    normalizedVectors.Add(normalized);
                }

                return normalizedVectors.ToArray();
            }
            /// Cosine Normalization
            /// Normalizes a TF*IDF vector using L2-Norm.
            /// Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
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

        }


        public class BagOfWords
        {
            public BagOfWords(string path)
            {
                Encoding isoLatin1 = Encoding.GetEncoding(28591);
                string text = File.ReadAllText(path, isoLatin1);
                text = Cleaning.ReplaceApostropheItalian(text);
                text = text.ToLower();

                List<string> li = new List<string>();
                li = RegularExpressionsExtension.GetOnlyWord(text);

                FrequencyDist<string> cs = new FrequencyDist<string>(li);
                foreach (var v in cs.ItemFreq.Values)
                {
                    Console.WriteLine(v.value + " : " + v.count);
                }
            }
            ///<summary>
            /// Manages Frequency Distributions for items of type T
            /// </summary>

            /// <typeparam name="T">Type for item</typeparam>
            public class FrequencyDist<T>
            {
                ///<summary>
                /// Construct Frequency Distribution for the given list of items
                /// </summary>

                /// <param name="li">List of items to calculate for</param>
                public FrequencyDist(List<T> li)
                {
                    CalcFreqDist(li);
                }

                ///<summary>
                /// Construct Frequency Distribution for the given list of items, across all keys in itemValues
                /// </summary>

                /// <param name="li">List of items to calculate for</param>
                /// <param name="itemValues">Entire list of itemValues to include in the frequency distribution</param>
                public FrequencyDist(List<T> li, List<T> itemValues)
                {
                    CalcFreqDist(li);
                    // add items to frequency distribution that are in itemValues but missing from the frequency distribution
                    foreach (var v in itemValues)
                    {
                        if (!ItemFreq.Keys.Contains(v))
                        {
                            ItemFreq.Add(v, new Item { value = v, count = 0 });
                        }
                    }
                    // check that all values in li are in the itemValues list
                    foreach (var v in li)
                    {
                        if (!itemValues.Contains(v))
                            throw new Exception(string.Format("FrequencyDist: Value in list for frequency distribution not in supplied list of values: '{0}'.", v));
                    }
                }

                ///<summary>
                /// Calculate the frequency distribution for the values in list
                /// </summary>

                /// <param name="li">List of items to calculate for</param>
                void CalcFreqDist(List<T> li)
                {
                    itemFreq = new SortedList<T, Item>((from item in li
                                                        group item by item into theGroup
                                                        select new Item { value = theGroup.FirstOrDefault(), count = theGroup.Count() }).ToDictionary(q => q.value, q => q));
                }
                SortedList<T, Item> itemFreq = new SortedList<T, Item>();

                ///<summary>
                /// Getter for the Item Frequency list
                /// </summary>

                public SortedList<T, Item> ItemFreq { get { return itemFreq; } }

                public int Freq(T value)
                {
                    if (itemFreq.Keys.Contains(value))
                    {
                        return itemFreq[value].count;
                    }
                    else
                    {
                        return 0;
                    }
                }

                ///<summary>
                /// Returns the list of distinct values between two lists
                /// </summary>

                /// <param name="l1"></param>
                /// <param name="l2"></param>
                /// <returns></returns>
                public static List<T> GetDistinctValues(List<T> l1, List<T> l2)
                {
                    return l1.Concat(l2).ToList().Distinct().ToList();
                }

                ///<summary>
                /// Manages a count of items (int, string etc) for frequency counts
                /// </summary>

                /// <typeparam name="T">The type for item</typeparam>
                public class Item
                {
                    ///<summary>
                    /// The value of the item, e.g. int or string
                    /// </summary>
                    public T value { get; set; }

                    ///<summary>
                    /// The count of the item
                    /// </summary>
                    public int count { get; set; }
                }
            }
        }

        /// <summary>
        /// Summary description for TF_IDFLib.
        /// </summary>
        public class TFIDFMeasure
        {
            private string[] _docs;
            private string[][] _ngramDoc;
            private int _numDocs = 0;
            private int _numTerms = 0;
            private ArrayList _terms;
            private int[][] _termFreq;
            private float[][] _termWeight;
            private int[] _maxTermFreq;
            private int[] _docFreq;


            public class TermVector
            {
                public static float ComputeCosineSimilarity(float[] vector1, float[] vector2)
                {
                    if (vector1.Length != vector2.Length)
                        throw new Exception("DIFER LENGTH");


                    float denom = (VectorLength(vector1) * VectorLength(vector2));
                    if (denom == 0F)
                        return 0F;
                    else
                        return (InnerProduct(vector1, vector2) / denom);

                }

                public static float InnerProduct(float[] vector1, float[] vector2)
                {

                    if (vector1.Length != vector2.Length)
                        throw new Exception("DIFFER LENGTH ARE NOT ALLOWED");


                    float result = 0F;
                    for (int i = 0; i < vector1.Length; i++)
                        result += vector1[i] * vector2[i];

                    return result;
                }

                public static float VectorLength(float[] vector)
                {
                    float sum = 0.0F;
                    for (int i = 0; i < vector.Length; i++)
                        sum = sum + (vector[i] * vector[i]);

                    return (float)Math.Sqrt(sum);
                }

            }

            private IDictionary _wordsIndex = new Hashtable();

            public TFIDFMeasure(string[] documents)
            {
                _docs = documents;
                _numDocs = documents.Length;
                MyInit();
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
                    Tokeniser tokenizer = new Tokeniser();
                    string[] words = RegularExpressionsExtension.Partition(docs[i]);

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

            private void MyInit()
            {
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

                Tokeniser tokenizer = new Tokeniser();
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

            private string[] Partition(string convertedInput)
            {
                throw new NotImplementedException();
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

                    return Util.ArrayListToArray(list);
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
        }


        /// <summary>
        /// 
        /// Description:
        /// Performs a TF*IDF (Term Frequency * Inverse Document Frequency) transformation on an array of documents.
        /// Each document string is transformed into an array of doubles, cooresponding to their associated TF*IDF values.
        /// Usage:
        /// string[] documents = LoadYourDocuments();
        /// double[][] inputs = TFIDF.Transform(documents);
        /// inputs = TFIDF.Normalize(inputs);
        /// 
        /// </summary>
        public static class TFIDF
        {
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

        }
    }

    public class ItalianWordFrequency
    {
        string[] documents;
        public ItalianWordFrequency()
        {
            documents = new string[]
               {
                "Il sole nel cielo brilla.",
                "Noi vediamo l'irragiamento del sole, il brillante sole.",
                File.ReadAllText(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents\BookBlock.txt"),
                File.ReadAllText(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents\BookBlock2.txt")};
            new ItalianWordFrequency(documents);
        }
        public ItalianWordFrequency(string[] documents)
        {

            // Apply TF*IDF to the documents and get the resulting vectors.
            double[][] inputs = TFIDFITA.Transform(documents, 0);
            inputs = TFIDFITA.Normalize(inputs);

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
    }
    public static class TFIDFITA
        {

            private static Dictionary<string, double> _vocabularyIDF = new Dictionary<string, double>();

            public static double[][] Transform(string[] documents, int vocabularyThreshold = 3)
            {
                List<List<string>> stemmedDocs;
                List<string> vocabulary;

                // Get the vocabulary and stem the documents at the same time.
                vocabulary = GetVocabulary(documents, out stemmedDocs, vocabularyThreshold);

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
                                var italian = new Stemmer(stripped);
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

            /// Converts a list of stemmed documents (lists of stemmed words) and their associated vocabulary + idf values, into an array of TF*IDF values.        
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

            /// Normalizes a TF*IDF array of vectors using L2-Norm.
            /// Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)            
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

            /// Normalizes a TF*IDF vector using L2-Norm.
            /// Xi = Xi / Sqrt(X0^2 + X1^2 + .. + Xn^2)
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

            /// Saves the TFIDF vocabulary to disk.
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

            /// Loads the TFIDF vocabulary from disk.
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

        }

}
