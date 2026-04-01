using PatternRecognition;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Mathematic.Statistical.Metrics.Distance
{
    /// <summary>
    /// Summary description for NGram.
    /// </summary>
    public class NGram
    {
        private int n;

        /// <summary>
        /// Creates an N-Gram distance measure using n-grams of the specified size.
        /// </summary>
        /// <param name="size">The size of the n-gram to be used to compute the string distance.</param>
        public NGram(int size)
        {
            this.n = size;
        }

        /// <summary>
        /// Creates an N-Gram distance measure using n-grams of size 2.
        /// </summary>
        public NGram()
            : this(2)
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public double GetDistance(string source, string target)
        {
            int sl = source.Length;
            int tl = target.Length;

            if (sl == 0 || tl == 0)
            {
                if (sl == tl)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }

            int cost = 0;
            if (sl < n || tl < n)
            {
                for (int ii = 0, ni = Math.Min(sl, tl); ii < ni; ii++)
                {
                    if (source[ii] == target[ii])
                    {
                        cost++;
                    }
                }
                return (float)cost / Math.Max(sl, tl);
            }

            char[] sa = new char[sl + n - 1];
            float[] p; //'previous' cost array, horizontally
            float[] d; // cost array, horizontally
            float[] _d; //placeholder to assist in swapping p and d

            //construct sa with prefix
            for (int ii = 0; ii < sa.Length; ii++)
            {
                if (ii < n - 1)
                {
                    sa[ii] = (char)0; //add prefix
                }
                else
                {
                    sa[ii] = source[ii - n + 1];
                }
            }
            p = new float[sl + 1];
            d = new float[sl + 1];

            // indexes into strings s and t
            int i; // iterates through source
            int j; // iterates through target

            char[] t_j = new char[n]; // jth n-gram of t

            for (i = 0; i <= sl; i++)
            {
                p[i] = i;
            }

            for (j = 1; j <= tl; j++)
            {
                //construct t_j n-gram 
                if (j < n)
                {
                    for (int ti = 0; ti < n - j; ti++)
                    {
                        t_j[ti] = (char)0; //add prefix
                    }
                    for (int ti = n - j; ti < n; ti++)
                    {
                        t_j[ti] = target[ti - (n - j)];
                    }
                }
                else
                {
                    t_j = target.Substring(j - n, n).ToCharArray();
                }
                d[0] = j;
                for (i = 1; i <= sl; i++)
                {
                    cost = 0;
                    int tn = n;
                    //compare sa to t_j
                    for (int ni = 0; ni < n; ni++)
                    {
                        if (sa[i - 1 + ni] != t_j[ni])
                        {
                            cost++;
                        }
                        else if (sa[i - 1 + ni] == 0)
                        { //discount matches on prefix
                            tn--;
                        }
                    }
                    float ec = (float)cost / tn;
                    // minimum of cell to the left+1, to the top+1, diagonally left and up +cost
                    d[i] = Math.Min(Math.Min(d[i - 1] + 1, p[i] + 1), p[i - 1] + ec);
                }
                // copy current distance counts to 'previous row' distance counts
                _d = p;
                p = d;
                d = _d;
            }

            // our last action in the above loop was to switch d and p, so p now
            // actually has the most recent cost counts
            return 1.0f - ((float)p[sl] / Math.Max(tl, sl));
        }


        public static List<String> ngrams(int n, String str)
        {
            List<String> ngrams = new List<String>();
            String[] words = str.Split(' ');
            for (int i = 0; i < words.Length - n + 1; i++)
                ngrams.Add(concat(words, i, i + n));
            return ngrams;
        }

        public static String concat(String[] words, int start, int end)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = start; i < end; i++)
                sb.Append((i > start ? " " : "") + words[i]);
            return sb.ToString();
        }

        public List<String> getNG(String sentence)
        {
            List<String> vocab = new List<String>();
            for (int n = 1; n <= 3; n++)
            {
                foreach (String ngram in ngrams(n, sentence))
                {
                    vocab.Add(ngram);
                }

            }

            return vocab;
        }

        internal static string[] GenerateNG(string text, int gramLength)
        {
            string[] outps = new string[] { };
            string[] d = RegularExpressionsExtension.GetOnlyWord(text).ToArray();
            if (d.Count() > gramLength)
                for (int i = 0; i <= d.Count() - 2; i++)
                {
                    string buff = "";
                    buff = d[i] + " " + d[i + 1];
                    outps = new string[] { buff };
                    Console.WriteLine(buff);
                }
            return outps;
        }
        internal static string[] GenerateNGrams(string text, int gramLength)
        {
            if (text == null || text.Length == 0)
                return null;

            ArrayList grams = new ArrayList();
            int length = text.Length;
            if (length < gramLength)
            {
                string gram;
                for (int i = 1; i <= length; i++)
                {
                    gram = text.Substring(0, (i) - (0));
                    if (grams.IndexOf(gram) == -1)
                        grams.Add(gram);
                }

                gram = text.Substring(length - 1, (length) - (length - 1));
                if (grams.IndexOf(gram) == -1)
                    grams.Add(gram);

            }
            else
            {
                for (int i = 1; i <= gramLength - 1; i++)
                {
                    string gram = text.Substring(0, (i) - (0));
                    if (grams.IndexOf(gram) == -1)
                        grams.Add(gram);

                }

                for (int i = 0; i < (length - gramLength) + 1; i++)
                {
                    string gram = text.Substring(i, (i + gramLength) - (i));
                    if (grams.IndexOf(gram) == -1)
                        grams.Add(gram);
                }

                for (int i = (length - gramLength) + 1; i < length; i++)
                {
                    string gram = text.Substring(i, (length) - (i));
                    if (grams.IndexOf(gram) == -1)
                        grams.Add(gram);
                }
            }
            return ArrayListToArray(grams);
        }

        public static float ComputeNGramSimilarity(string text1, string text2, int gramlength)
        {
            if ((object)text1 == null || (object)text2 == null || text1.Length == 0 || text2.Length == 0)
                return 0.0F;
            string[] grams1 = GenerateNGrams(text1, gramlength);
            string[] grams2 = GenerateNGrams(text2, gramlength);
            int count = 0;
            for (int i = 0; i < grams1.Length; i++)
            {
                for (int j = 0; j < grams2.Length; j++)
                {
                    if (!grams1[i].Equals(grams2[j]))
                        continue;
                    count++;
                    break;
                }
            }

            float sim = (2.0F * (float)count) / (float)(grams1.Length + grams2.Length);
            return sim;
        }

        public static float GetBigramSimilarity(string text1, string text2)
        {
            return ComputeNGramSimilarity(text1, text2, 2);
        }

        public static float GetTrigramSimilarity(string text1, string text2)
        {
            return ComputeNGramSimilarity(text1, text2, 3);
        }

        public static float GetQuadGramSimilarity(string text1, string text2)
        {
            return ComputeNGramSimilarity(text1, text2, 4);
        }
        public static IEnumerable<string> makeNGrams(string text, byte nGramSize)
        {
            StringBuilder nGram = new StringBuilder();
            Queue<int> wordLenghts = new Queue<int>();
            int wordCount = 0;
            int lastWordLen = 0;

            if (text != "" && char.IsLetterOrDigit(text[0]))
            {
                nGram.Append(text[0]);
                lastWordLen++;
            }
            for (int i = 1; i < text.Length - 1; i++)
            {
                char before = text[i - 1];
                char after = text[i + 1];
                if (char.IsLetterOrDigit(text[i]) || text[i] != ' '
                    && (char.IsSeparator(text[i]) || char.IsPunctuation(text[i]))
                    && (char.IsLetterOrDigit(before) && char.IsLetterOrDigit(after)))
                {
                    nGram.Append(text[i]);
                    lastWordLen++;
                }
                else
                {
                    if (lastWordLen > 0)
                    {
                        wordLenghts.Enqueue(lastWordLen);
                        lastWordLen = 0;
                        wordCount++;
                        if (wordCount >= nGramSize)
                        {
                            yield return nGram.ToString();
                            nGram.Remove(0, wordLenghts.Dequeue() + 1);
                            wordCount -= 1;
                        }
                        nGram.Append(" ");
                    }
                }
            }
        }
    }    
}
