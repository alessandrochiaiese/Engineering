using PatternRecognition;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Statistic.InformationRetrival
{
    partial class NGram
    {
        string[] initial_grams;
        string[] final_grams;
        int start;
        int end;
        NGram()
        {
            initial_grams = new string[] { };
            final_grams = new string[] { };
            start = 0;
            end = 0;
        }
        NGram(string[] grams, int start, int end)
        {
            this.initial_grams= grams;
            this.start = start;
            this.end=end;
            string path = @"\AllWordUntil26.txt";

            for (int i = 0; i <= end; i++)            
                Recursion(i, " ");
            

            void Recursion(int i, string text)
            {
                if (i <= end)
                    for (int j = 0; j <= grams.Count() - 1; j++)
                    {
                        Console.WriteLine(text + " " + grams[j]);
                        try
                        {
                            final_grams = new string[] { text + grams[j] };
                            try { File.AppendAllText(path, text + grams[j] + Environment.NewLine); }
                            catch (UnauthorizedAccessException uae) { }
                        }
                        catch (OutOfMemoryException ome)
                        {

                        }
                        i++;
                        Recursion(i, text + grams[j]);
                    }
            }

          }

        void combine(string[] x, string[] y)
        {
            //for (int j = 0; j <= x.Count() - 1; j++)
            //    for (int k = 0; k <= y.Count() - 1; k++)
            //        Console.WriteLine(x[j] + y[k]);

            for (int j = 0; j <= x.Count() - 1; j++)
                combine(x[j], y);
        }
        void combine(string x, string[] y)
        {
            for (int j = 0; j <= y.Count() - 1; j++)
                Console.WriteLine(x + y[j]);
        }
      
        NGram(string path)
        {
            path = @"\AllWordUntil26.txt";         

            string alphabet = "abcdefghilmnopqrstuvz";

            //To convert Iterator to BigInter 
            int[] idxs = new int[26];
            string[] words = new string[] { };

            for (int i = 0; i <= 25; i++)
            {
                Recursion(i, " ");
            }

            void Recursion(int i, string start)
            {
                if (i <= 26)
                    for (int j = 0; j <= alphabet.Count() - 1; j++)
                    {
                        Console.WriteLine(start + alphabet[j]);
                        try
                        {
                            File.AppendAllText(path, start + alphabet[j] + Environment.NewLine);
                        }
                        catch (UnauthorizedAccessException uae) { }

                        i++;
                        Recursion(i, start + alphabet[j]);
                    }
            }            
        }
        
    }
    partial class NGram
    {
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
    }
    public class BiGram
    {
        string[] words;
        public string[] couplewords;
        public BiGram(string[] words)
        {
            words = words;
            couplewords = Couplewords(words);
            foreach (string coupleword in couplewords)
                Console.WriteLine(coupleword);
            Console.ReadLine();
        }

        //get all couple words from dictionary
        string[] Couplewords(string[] list)
        {
            List<string> cw = new List<string>();
            foreach (string word1 in list)
                foreach (string word2 in list)
                    cw.Add(word1 + " " + word2);
            return cw.ToArray();
        }
    }
    public class TriGram
    {
        string[] words;
        public string[] triplewords;
        public TriGram(string[] words)
        {
            words = words;
            triplewords = Triplewords(words);
            foreach (string coupleword in triplewords)
                Console.WriteLine(coupleword);
            Console.ReadLine();
        }

        //get all couple words from dictionary
        string[] Triplewords(string[] list)
        {
            List<string> cw = new List<string>();
            foreach (string word1 in list)
                foreach (string word2 in list)
                    foreach (string word3 in list)
                        cw.Add(word1 + " " + word2 + " " + word3);
            return cw.ToArray();
        }
    }
    
    /*class NGram
    {

        static void Main()
        {
            string alph = "abcdefghilmnopqrstuvz";
            string[] words = new string[] { };
           

            int maxlength = 5;//26

            int[] ids = new int[maxlength]; for (int i = 0; i < maxlength; i++) ids[i] = 0;
            
            int j = 0;
            Recursive();

            void Recursive()
            {
                do
                {                    
                    while(ids[j] < alph.Length && ids[j] <= alph.Length)
                    {
                        string[] seq = new string[26];
                        int k = 0;
                        while(k<= maxlength || ids[k]==0)
                        {
                            seq[k] += alph[ids[k]].ToString();
                            k++;
                        };
                        Console.WriteLine(string.Join("", seq));
                        Recursive();
                        ids[j]++;
                    }
                    j++;
                }
                while (j <= maxlength);
            }
            /*
            for (int a = 0; a < alph.Length; a++)
            {
                Console.WriteLine("{0}", alph[a]);
                words = new string[] { alph[a].ToString() };
                for (int b = 0; b < alph.Length; b++)
                {
                    Console.WriteLine("{0}{1}", alph[a], alph[b]);
                    words = new string[] { alph[a].ToString(), alph[b].ToString() };
                    for (int c = 0; c < alph.Length; c++)
                    {
                        Console.WriteLine("{0}{1}{2}", alph[a], alph[b], alph[c]);
                        words = new string[] { alph[a].ToString(), alph[b].ToString(), alph[c].ToString() };
                        for (int d = 0; d < alph.Length; d++)
                        {
                            Console.WriteLine("{0}{1}{2}{3}", alph[a], alph[b], alph[c], alph[d]);
                            words = new string[] { alph[a].ToString(), alph[b].ToString(), alph[c].ToString(), alph[d].ToString() };
                            for (int e = 0; e < alph.Length; e++)
                            {
                                Console.WriteLine("{0}{1}{2}{3}{4}", alph[a], alph[b], alph[c], alph[d], alph[e]);
                                words = new string[] { alph[a].ToString(), alph[b].ToString(), alph[c].ToString(), alph[d].ToString(), alph[e].ToString() };
                                for (int f = 0; f < alph.Length; f++)
                                {
                                    Console.WriteLine("{0}{1}{2}{3}{4}{5}", alph[a], alph[b], alph[c], alph[d], alph[e], alph[f]);
                                    words = new string[] { alph[a].ToString(), alph[b].ToString(), alph[c].ToString(), alph[d].ToString(), alph[e].ToString(), alph[f].ToString() };
                                }
                            }
                        }
                    }
                }
            }

            Console.ReadLine();
            string[] alphcop(string[] inputs)
            {
                string[] output = new string[inputs.Length];
                string[] buff = new string[inputs.Length];
                for (int i = 0; i < inputs.Length; i++)
                {
                    buff = cop(inputs, inputs[i].ToString());
                    for (int j = 0; j < inputs.Length; j++)
                    {
                        output[i]= buff[j];
                    }
                }
                return output;
            }
            string[] cop(string[] inputs, string input)
            {
                string[] output = new string[inputs.Length];
                for (int i = 0; i < inputs.Length; i++)
                {
                    output[i] = input + alph[i];
                }
                return output;
            }
        }
        */


        /*
        // Function to print all distinct combinations of length k
        public static void recur(char[] A, string outt, int i, int n, int k)
        {
            // invalid input
            if (k > n)
            {
                return;
            }

            // base case: combination size is k
            if (k == 0)
            {
                Console.WriteLine(outt);
                return;
            }

            // start from next index till last index
            for (int j = i; j < n; j++)
            {
                // add current element A[j] to solution & recur for next index
                // (j+1) with one less element (k-1)
                recur(A, outt +"" + (A[j]), j + 1, n, k - 1);

                // uncomment below code to handle duplicates
                /* while (j < n - 1 && A[j] == A[j + 1]) {
                     j++;
                }*/

        /*
        // Find all distinct combinations of given length
        public static void Main(string[] args)
        {
            char[] A = "abcdefghilmnopqrstuvz".ToArray();
            int k = 26;

            // if array contains repeated elements,
            // sort the array to handle duplicate combinations
            // Arrays.sort(A);

            // process elements from left to right
            recur(A, "", 0, A.Length, k);
            Console.ReadLine();
        }
        */
        /*
        static void Main(string[] args)
        {
            string pattern = "AA00";

            foreach (var s in Combinations(pattern))
                Console.WriteLine(s);
        }

        public static IEnumerable<string> Combinations(string pattern)
        {
            string letters = "abcdefghijklmnopqrstuvwxyz";
            string digits = "0123456789";

            var sets = pattern.Select(ch => ch == 'A' ? letters : digits);

            return Combine(sets).Select(x => new String(x.ToArray()));
        }

        public static IEnumerable<IEnumerable<T>> Combine<T>(IEnumerable<IEnumerable<T>> sequences)
        {
            IEnumerable<IEnumerable<T>> emptyProduct = new[] { Enumerable.Empty<T>() };

            return sequences.Aggregate(
              emptyProduct,
              (accumulator, sequence) =>
                from accseq in accumulator
                from item in sequence
                select accseq.Concat(new[] { item }));
        }*/
        /*
        static void Main(string[] args)
        {
            var items = "abcdefghil";

            var combinations = GetCombinations(items)
                .Where(x => x.Length == items.Length)
                .ToList();

            foreach (var combination in combinations)
            {
                Console.WriteLine(combination);
            }

            Console.WriteLine($"Item count: {combinations.Count}");
            Console.WriteLine($"Distinct count: {combinations.Distinct().Count()}");

            Console.Read();
        }

        private static IEnumerable<string> GetCombinations(IEnumerable<char> items)
        {
            var combinations = new List<string> { string.Empty };

            foreach (var item in items)
            {
                var newCombinations = new List<string>();

                foreach (var combination in combinations)
                {
                    for (var i = 0; i <= combination.Length; i++)
                    {
                        newCombinations.Add(
                          combination.Substring(0, i) +
                          item +
                          combination.Substring(i));
                    }
                }

                combinations.AddRange(newCombinations);
            }

            return combinations;
        }*/

        /*
        static void Main(string[] args)
        {
            //generation all word possible with the alphabet


            char[] alphabet = "aàbcdeèéfghiìjklmnoòpqrstuùvwxyz".ToArray();//(32-6caratteri speciali=26)
            int maxwordlength = 26; //precipitevolissimevolmente
            
            string buff = "";

            for (int i = 0; i < alphabet.Length; i++)
            {
                buff = alphabet[i].ToString();
                for (int j = 0; j < maxwordlength; j++)
                {
                    Console.WriteLine("{0}{1}", buff, alphabet[j]);
                }
            }

            Console.ReadLine();
        }*/
        /*
        class TreeWord
        {
            TreeWord PreviousNodes = new TreeWord();
            string Current = null;
            Dictionary<int, TreeWord> Childs = new Dictionary<int, TreeWord>();
            string alphabet = "aàbcdeèéfghiìjklmnoòpqrstuùvwxyz";
            TreeWord()
            {
                for (int i = 0; i <= 26; i++)
                {

                }
            }
        }
        static void Main(string[] args)
        {
            int h = 0;
            for (int i = 0; i < 26; i++)
            {
                foreach (string asdf in GenerateLetterCombinations(i))
                {
                    Console.WriteLine("{0,5} {1,10}", h, asdf);
                    h ++;
                }
                Console.WriteLine();
                Console.WriteLine();
            }
            //string[] str = new string[] { "A", "B", "C", "D", "F", "G", "H" };
            //int len = str.Length;
            //Console.WriteLine("All the permutations of the string are: ");
            //generatePermutation(str, 0, len);
            //Console.ReadLine();
        }
        // Generate words with num_letters letters.
        private static List<string> GenerateLetterCombinations(int num_letters)
        {
            List<string> values = new List<string>();

            // Build one-letter combinations.
            for (char ch = 'a'; ch <= 'z'; ch++)
            {
                values.Add(ch.ToString());
            }

            // Add onto the combinations.
            for (int i = 1; i < num_letters; i++)
            {
                // Make combinations containing i + 1 letters.
                List<string> new_values = new List<string>();
                foreach (string str in values)
                {
                    // Add all possible letters to this string.
                    for (char ch = 'a'; ch <= 'z'; ch++)
                    {
                        new_values.Add(str + ch);
                    }
                }

                // Replace the old values with the new ones.
                values = new_values;
            }

            return values;
        }
        //Function for swapping the characters at position I with character at position j  
        public static string[] swapString(string[] a, int i, int j)
        {
            string[] b = a;
            string str;
            str = b[i];
            b[i] = b[j];
            b[j] = str;
            //Converting characters from array into single string  
            return b;
        }
        //Function for generating different permutations of the string  
        public static void generatePermutation(string[] strs, int start, int end)
        {
            //Prints the permutations  
            if (start == end - 1)
                foreach(string str in strs)
                    Console.WriteLine(strs);
            else
            {
                for (int i = start; i < end; i++)
                {
                    //Swapping the string by fixing a character  
                    strs = swapString(strs, start, i);
                    //Recursively calling function generatePermutation() for rest of the characters   
                    generatePermutation(strs, start + 1, end);
                    //Backtracking and swapping the characters again.  
                    strs = swapString(strs, start, i);
                }
            }
        }
        */
        /*
        int Combination(int n, int r)
        {
            return factorial(n) / (factorial(r) *
                factorial(n - r));
        }
    }*/
    class TreeWord
    {
        string alph = "abcdefghilmnopqrstuvz";

        int index;
        int level;
        char ch;
        List<TreeWord> childrens;
        TreeWord()
        {
            index = 0;
            level = 0;
            childrens = Populate(0);

        }
        TreeWord(int index, int level, char ch)
        {
            this.index = index;
            this.level = level;
            this.ch = ch;
            this.childrens = Populate(0);

        }

        private List<TreeWord> Populate(int start)
        {
            List<TreeWord> population = new List<TreeWord>();
            for (int i = start; i <= 26; i++)
                for (int j = 0; j <= alph.Length; j++)
                    childrens.Add(new TreeWord(j, i, alph[j]));
            return population;
        }
    }

    /// <summary>
    /// Summary description for NGram.
    /// </summary>
    partial class NGram
    {
        /*public NGram()
        {
            //
            // TODO: Add constructor logic here
            //
        }*/
        public IEnumerable<string> makeNgrams(string text, byte nGramsize)
        {
            StringBuilder nGram = new StringBuilder();
            Queue<int> wordLengths = new Queue<int>();
            int wordCount = 0;
            int lastWordLen = 0;
            //append the first characterter, if valid-
            //avoids if statement for each for Ioop to check i ==0 for before and after vars.
            if (text != "" && char.IsLetterOrDigit(text[0]))
            {

                nGram.Append(text[0]);
                lastWordLen++;
            }

            //generate ngrams
            for (int i = 1; i < text.Length - 1; i++)
            {
                char before = text[i - 1];
                char after = text[i + 1];

                if (char.IsLetterOrDigit(text[i]) ||
                   (text[i] != ' ' && (char.IsSeparator(text[i])) || char.IsPunctuation(text[i])) &&
                                      (char.IsLetterOrDigit(before) && char.IsLetterOrDigit(after)))
                {
                    nGram.Append(text[i]);
                    lastWordLen++;
                }
                else
                {
                    if (lastWordLen > 0)
                    {
                        wordLengths.Enqueue(lastWordLen);
                        lastWordLen = 0;
                        wordCount++;
                        if (wordCount >= nGramsize)
                        {
                            yield return nGram.ToString();
                            try
                            {
                                nGram.Remove(0, wordLengths.Dequeue() + 1);
                            }
                            catch (ArgumentOutOfRangeException aore) { }
                            catch (InvalidOperationException ioe) { }
                            wordCount -= 1;
                        }
                        nGram.Append(" ");
                    }
                }
            }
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
            return Util.ArrayListToArray(grams);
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

    }

}
