using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;


namespace Statistic.InformationRetrival
{
    public class TermDocumentQuery
    {
        static double[,] A; //term-document Array
        static double[] q; //term-query Array
        static List<string> wordlist = new List<string>(); //List of terms found in documents
        static SortedDictionary<int, string> sortedList = new SortedDictionary<int, string>(); //Documents ranked by VSM with angle value
        static string[] docs =
           {"gold silver truck", //Query
            "shipment of gold damaged in a fire",//Doc 1
            "delivery of silver arrived in a silver truck", //Doc 2
            "shipment of gold arrived in a truck"}; //Doc 3

        public TermDocumentQuery()
        {
            wordlist = createWordList(docs);
            createVector(out A, out q);
            LatentSemanticIndexing lsi = new LatentSemanticIndexing(A, q);

            foreach (KeyValuePair<int, string> kvp in sortedList)
                Console.WriteLine(kvp.Value + " " + kvp.Key);
            
            Console.ReadLine();
        }

        public static List<string> createWordList(string[] docs)
        {
            foreach (string doc in docs)            
                wordlist = getWordList(wordlist, doc);
            
            wordlist.Sort(); //sort the wordlist alphabetically

            return wordlist;
        }
        public static List<string> getWordList(List<string> wordlist, string query)
        {
            Regex exp = new Regex("\\w +", RegexOptions.IgnoreCase);
            MatchCollection MCollection = exp.Matches(query);

            foreach (Match match in MCollection)            
                if (!wordlist.Contains(match.Value))                
                    wordlist.Add(match.Value);

            return wordlist;
        }
        public static void createVector(out double[,] A, out double[] q)
        {
            double[] queryvector;
            q = new double[wordlist.Count];
            A = new double[wordlist.Count, docs.Length - 1];
            for (int j = 0; j < docs.Length; j++)
            {
                queryvector = new double[wordlist.Count];

                for (int i = 0; i < wordlist.Count; i++)
                {
                    //calculate Term Frequency
                    double tf = getTF(docs[j], wordlist[i]);

                    if (j == 0) //if Query term then add it to query array                    
                        q[i] = tf;
                    
                    else //if document term then add it to document array                    
                        A[i, j - 1] = tf;                    
                }
            }
        }
        private static double getTF(string document, string term)
        {
            string[] queryTerms = Regex.Split(document, "\\s");
            double count = 0;

            foreach (string t in queryTerms)            
                if (t == term)                
                    count++;                
            
            return count;
        }
    }

}
