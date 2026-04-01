using Statistic.InformationRetrival;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Language.NaturalProcessingLanguage.Languages.it_IT
{
    class SequenceClassification
    {
        // a)il cane è con l'uomo.
        // b)la donna è con l'uomo
        // Get Sequence of word
        //il    a
        //la    b
        //cane    a
        //donna   b
        //uomo    a+b
        //è    a+b
        //con     a+b

        string[] steamfile = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
        string[] docs = null;
        public SequenceClassification()
        {
            string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Documents";
            string[] pathdocs = Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly);
            new SequenceClassification(pathdocs);
        }
        public SequenceClassification(string[] pathdocs)
        {
            docs = new string[pathdocs.Count()];
            for (int i = 0; i <= pathdocs.Count() - 1; i++)
            {
                string text = File.ReadAllText(pathdocs[i], Encoding.GetEncoding(28591)).ToLower();
                text = text.Replace("(", ",");
                text = text.Replace(")", ",");
                text = text.Replace("\"", ",");

                text = text.Replace(",", " , ");
                text = text.Replace(";", " ; ");
                text = text.Replace(":", " : ");
                text = text.Replace(".,", " . ");
                text = text.Replace("!,", " ! ");
                text = text.Replace("?,", " ? ");
                docs[i] = Cleaning.SostituisciApostrofo(text);
            }
            for (int i = 0; i <= docs.Count() - 1; i++) Console.WriteLine(docs[i] + "\n");

            List<string> uniques = new List<string>();
            for (int i = 0; i <= docs.Count() - 1; i++)
            {
                TermFrequency tf = new TermFrequency(docs[i]);
                uniques.AddRange(tf.words);
            }
            uniques = uniques.Distinct().ToList();
            uniques.AddRange(new List<string>() { ":", ";", ",", ".", "!", "?" });
            // possible link with encoding to sort and make set and clusters
            Dictionary.DictionaryEntityRelationship dictionaryEntity = 
                new DictionaryEntityRelationship(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramword.txt");
            for (int i = 0; i <= docs.Count() - 1; i++)
            {
                string[] periods = Tokenization.GetUntilDelimiters(docs[i], ".!?");
                for (int j = 0; j <= periods.Count() - 1; j++)
                {
                    string[] wordinseq = periods[j].Split(' ');

                    //string[] phrases = Tokeniser.GetUntilDelimiters(docs[i], ":;.!?");                    
                    //for (int k = 0; k <= phrases.Count() - 1; k++)
                    //{
                    //    string[] words = phrases[k].Split(' ');
                    //    treg(uniques, words);
                    //}
                }



            }
        }
        public class NetArray : IEnumerable
        {
            // Holds list of Sentence

            private List<WordInSentence> objectList = new List<WordInSentence>();

            public NetArray() { }
            public NetArray(List<WordInSentence> obj)
            {
                this.objectList = obj;
            }

            // Indexer for SentenceArray created with this[]
            public WordInSentence this[int index]
            {
                get
                {
                    try
                    {
                        return (WordInSentence)objectList[index];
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
            public void Add(WordInSentence obj)
            {
                objectList.Add(obj);
            }
            public static NetArray OrderBySimilar(NetArray list)
            {
                NetArray outputlist = new NetArray();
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

        public class WordInSentence
        {
            Dictionary<string, float[][]> net;
            public WordInSentence()
            { }
            public WordInSentence(string[] words)
            {
                string[] wordsDistinct = words.Distinct().ToArray();
                int cwd = wordsDistinct.Count() - 1;
                int cw = words.Count() - 1;
                net = new Dictionary<string, float[][]>();
                float[][] zeros = new float[][] { };
                for (int i = 0; i <= cwd; i++)
                    for (int j = 0; j <= cw; j++)
                        zeros[i][j] = 0;
                foreach (string w in wordsDistinct)
                    net.Add(w, zeros);

                float[][] counting = new float[][] { };
                for (int i = 0; i <= cw; i++)
                {
                    int j = 0;
                    foreach (KeyValuePair<string, float[][]> s in net)
                        if (s.Key==words[i]) { }
                    float[][] buf = net[words[i]];
                   
                    //net[words[i]].SetValue(buf);
                       counting[i][j] += 1;
                }
            }
        }
        private void treg(List<string> uniques, string[] words)
        {
            int longphrase = words.Count() - 1;
            int sc = words.Count() - words.Distinct().Count();
        }        
    }
}
