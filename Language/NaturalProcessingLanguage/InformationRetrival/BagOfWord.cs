using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Language.NaturalProcessingLanguage.Processing;  
using PatternRecognition;
using static Language.NaturalProcessinglanguage.InformationRetrival.WordFrequency.BagOfWords;

namespace Statistic.InformationRetrival
{
    partial class BagOfWord
    {
        //get one-gram
        TermFrequencyInverseDocumentFrequency BagOfOneGram(string[] periods) => new TermFrequencyInverseDocumentFrequency(periods, RegularExpressionsExtension.GetOnlyWord(string.Join(" ", periods)).ToArray());
        
        //get bi-gram
        TermFrequencyInverseDocumentFrequency BagOfBiGram(string[] periods)
        {
            string[] words = RegularExpressionsExtension.GetOnlyWord(string.Join(" ", periods)).ToArray();            
            return new TermFrequencyInverseDocumentFrequency(periods, new BiGram(words).couplewords);
        }
        //get tri-gram
        TermFrequencyInverseDocumentFrequency BagOfTriGram(string[] periods)
        {
            string[] words = RegularExpressionsExtension.GetOnlyWord(string.Join(" ", periods)).ToArray();
            return new TermFrequencyInverseDocumentFrequency(periods, new TriGram(words).triplewords);
        }
        //get alphabet
        TermFrequencyInverseDocumentFrequency BagOfChar(string[] periods)
        {
            char[] alpha = "aàbcdeèéfghiìjklmnoòpqrstuùvwxyz".ToArray();
            string[] alphas = new string[alpha.Length];
            for (int i = 0; i <= alpha.Length; i++)
                alphas[i] = alpha[i].ToString();

            string[] words = RegularExpressionsExtension.GetOnlyWord(string.Join(" ", periods)).ToArray();
            return new TermFrequencyInverseDocumentFrequency(periods, alphas);
        }
    }
    partial class BagOfWord
    {
        Dictionary<int, string> vocabulary = new Dictionary<int, string>();
        Dictionary<int, int[]> encode = new Dictionary<int, int[]>();
        public BagOfWord(string[] words)
        {
            words = words.Distinct().ToArray();
            int card = words.Count() - 1;
            for (int i = 0; i <= card; i++)
            {
                vocabulary.Add(i, words[i]);
                encode.Add(i, InitializeEncode(i, card));
            }

        }
        public BagOfWord(string path)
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
        private int[] InitializeEncode(int pos, int card)
        {
            int[] output = new int[] { };
            for (int i = 0; i <= card; i++)
                output[i] = 0;
            if (pos <= card)
                output[pos] = 1;
            return output;
        }
        public string EncodeToString(int[] encode) => encode.ToString();
        public static int[] ConcatEncode(int[] enccode1, int[] enccode2) => enccode1.Concat(enccode2).ToArray();
        public int[] BagofWords(string[] uniqueword)
        {
            int[] pos_into_dictionary = new int[uniqueword.Count() - 1];
            for (int i = 0; i < uniqueword.Count() - 1; i++)
                for (int j = 0; j < uniqueword.Count() - 1; j++)
                    pos_into_dictionary[i] += i == j ? 1 : 0;

            return pos_into_dictionary;
        }
        public int[] SumBagofWords(int[] a, int[] b)
        {
            int[] sum = new int[] { };
            if (a.Count() == b.Count())
                for (int i = 0; i <= b.Count() - 1; i++)
                    if (a[i] == 0 && b[i] == 0)
                        sum[i] = 0;
                    else if (a[i] == 1 && b[i] == 1)
                        sum[i] = 1;
                    else if ((a[i] == 0 && b[i] == 1) || (a[i] == 1 && b[i] == 0))
                        sum[i] = 1;
            return sum;
        }
        double[] MultiplyWeightsBagWords(int[] bows, double[] wgs)
        {
            double[] outputs = new double[] { };
            if (bows.Count() == wgs.Count())
                for (int i = 0; i <= wgs.Count() - 1; i++)
                    outputs[i] = bows[i] * wgs[i];
            return outputs;
        }


    }
    /*    public class BagOfWordsArray : IEnumerable
    {
        // Holds list of Sentence

        private List<BagOfWords> objectList = new List<BagOfWords>();

        public BagOfWordsArray() { }
        public BagOfWordsArray(List<BagOfWords> obj)
        {
            this.objectList = obj;
        }

        // Indexer for SentenceArray created with this[]
        public BagOfWords this[int index]
        {
            get
            {
                try
                {
                    return (BagOfWords)objectList[index];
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
        public void Add(BagOfWords obj)
        {
            objectList.Add(obj);
        }
        public static BagOfWordsArray OrderBySimilar(BagOfWordsArray list)
        {
            BagOfWordsArray outputlist = new BagOfWordsArray();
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
        IEnumerator IEnumerable.GetEnumerator() => objectList.GetEnumerator();


    }
*/
}
