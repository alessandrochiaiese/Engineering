using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessingLanguage.Languages.en_EN
{
    public class English
    {
        #region Private Helpers
        
        // <summary>
        /// Parses and tokenizes a list of documents, returning a vocabulary of words.
        /// </summary>
        /// <param name="docs">string[]</param>
        /// <param name="stemmedDocs">List of List of string</param>
        /// <returns>Vocabulary (list of strings)</returns>
        public static List<string> GetVocabulary(string[] docs, out List<List<string>> stemmedDocs, int vocabularyThreshold)
        {
            List<string> vocabulary = new List<string>();
            Dictionary<string, int> wordCountList = new Dictionary<string, int>();
            stemmedDocs = new List<List<string>>();

            int docIndex = 0;

            foreach (var doc in docs)
            {
                List<string> stemmedDoc = new List<string>();

                docIndex++;

                if (docIndex % 100 == 0)
                {
                    Console.WriteLine("Processing " + docIndex + "/" + docs.Length);
                }

                string[] parts2 = Tokenize(doc);

                List<string> words = new List<string>();
                foreach (string part in parts2)
                {
                    // Strip non-alphanumeric characters.
                    string stripped = Regex.Replace(part, "[^a-zA-Z0-9]", "");
                    StopWords sw = new StopWords();
                    if (!sw.stopWordsList.Contains(stripped.ToLower()))
                    {
                        try
                        {
                            var english = new EnglishWord(stripped);
                            string stem = english.Stem;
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

        /// <summary>
        /// Tokenizes a string, returning its list of words.
        /// </summary>
        /// <param name="text">string</param>
        /// <returns>string[]</returns>
        public static string[] Tokenize(string text)
        {
            // Strip all HTML.
            text = Regex.Replace(text, "<[^<>]+>", "");

            // Strip numbers.
            text = Regex.Replace(text, "[0-9]+", "number");

            // Strip urls.
            text = Regex.Replace(text, @"(http|https)://[^\s]*", "httpaddr");

            // Strip email addresses.
            text = Regex.Replace(text, @"[^\s]+@[^\s]+", "emailaddr");

            // Strip dollar sign.
            text = Regex.Replace(text, "[$]+", "dollar");

            // Strip usernames.
            text = Regex.Replace(text, @"@[^\s]+", "username");

            // Tokenize and also get rid of any punctuation
            return text.Split(" @$/#.-:&*+=[]?!(){},''\">_<;%\\".ToCharArray());
        }

        #endregion
        internal class FixedSizedQueue<T> : Queue<T>
        {
            private readonly int maxQueueSize;

            public FixedSizedQueue(int maxQueueSize)
            {
                this.maxQueueSize = maxQueueSize;
            }

            public new void Enqueue(T item)
            {
                base.Enqueue(item);
                if (Count > maxQueueSize) Dequeue(); // Throw away
            }
        }
        public static void Analyze(string text)
        {
            var wordBuilder = new StringBuilder();
            var bigramQueue = new FixedSizedQueue<string>(2);

            foreach (var c in text)
            {
                string word = "";
                if (char.IsLetter(c) || c == '\'')
                {
                    wordBuilder.Append(c);
                }
                else
                {
                    // Get the current word
                    if (wordBuilder.Length > 0)
                    {
                        word = wordBuilder.ToString();
                        Console.WriteLine("L0 {0}", word);
                        wordBuilder = new StringBuilder();
                    }

                    // Add word to the bigramQueue.
                    if (!string.IsNullOrEmpty(word)) bigramQueue.Enqueue(word);
                    if (bigramQueue.Count == 2)
                    {
                        var bigram = string.Join(" ", bigramQueue.ToArray());
                        Console.WriteLine("L1 {0}", bigram);
                    }

                    // Anything other than a space should clear the queue.
                    // Not looking for bigrams over punctuation.
                    if (c != ' ')
                    {
                        bigramQueue.Clear();
                    }
                }
            }
        }
        public static void AnalyzeText1(string text)
        {
            string word;
            int currentIndex = 0;
            int currentWordStart = -1;
            int word1Start = -1;

            foreach (char c in text)
            {

                if (Char.IsLetter(c) || c == '\'')
                {
                    if (currentWordStart == -1) currentWordStart = currentIndex;
                    if (word1Start == -1) word1Start = currentIndex;

                }
                else
                {
                    // Reached a non-letter check if we now have a word or word pairing.
                    // Start with the greatest number of words and work backwords.
                    // Look for 2 word pairings
                    if (word1Start != currentWordStart)
                    {
                        var bigram = text.Substring(word1Start, currentIndex - word1Start);
                        word1Start = currentWordStart; // reset index
                        Console.WriteLine("2: {0}", bigram);
                    }

                    // Single
                    if (currentWordStart != -1)
                    {
                        word = text.Substring(currentWordStart, currentIndex - currentWordStart);
                        currentWordStart = -1;  // reset index
                        Console.WriteLine("1: {0}", word);
                    }

                    // If this is anything other than a space (, . !) reset the previous word indexes.
                    // Do this because I am not looking for word pairs that span punctuation
                    if (c != ' ')
                    {
                        word1Start = -1;
                    }
                }

                // Increment the index
                currentIndex++;
            }

            // Look for 2 word pairings
            if (word1Start != currentWordStart)
            {
                var wordPair = text.Substring(word1Start, currentIndex - word1Start);
                word1Start = currentWordStart;
                Console.WriteLine("2: {0}", wordPair);
            }

            // Single
            if (currentWordStart != -1)
            {
                word = text.Substring(currentWordStart, currentIndex - currentWordStart);
                currentWordStart = -1;
                Console.WriteLine("1: {0}", word);
            }
        }
        public static void AnalyzeText2(string text)
        {
            int currentIndex = 0;

            int nGrams = 2;
            int[] wordStarts = new int[nGrams + 1];

            foreach (char c in text)
            {

                // If we have a letter or apostrophe we are starting a word or in one.
                if (Char.IsLetter(c) || c == '\'')
                {
                    // If any word start isn't set yet initialize it to the current index
                    for (int i = 0; i < wordStarts.Length; i++)
                    {
                        if (wordStarts[i] == -1) wordStarts[i] = currentIndex;
                    }

                }
                else
                {
                    // Loop thru the word starts in reverse order. If a word start does not equal a previous start then we have a new gram
                    for (int i = wordStarts.Length - 1; i >= 0; i--)
                    {
                        // Use -1 for the check for the first word start.
                        int previousWordStart = i == 0 ? -1 : wordStarts[i - 1];
                        if (wordStarts[i] != previousWordStart)
                        {
                            var wordPair = text.Substring(wordStarts[i], currentIndex - wordStarts[i]);
                            // Move the pointer forward to the next word.
                            wordStarts[i] = previousWordStart;
                            Console.WriteLine("{0}: {1}", i, wordPair);
                        }
                    }

                    // If this is anything other than a space (, . !) reset the previous word indexes.
                    // Do this because I am not looking for word pairs that span punctuation
                    if (c != ' ')
                    {
                        for (int i = 1; i < wordStarts.Length; i++)
                        {
                            wordStarts[i] = -1;
                        }
                    }

                }

                currentIndex++;
            }
        }

        public string[] Partition(string input)
        {
            Regex r = new Regex("([ \\t{}():;. \n])");
            input = input.ToLower();

            String[] tokens = r.Split(input);

            ArrayList filter = new ArrayList();

            for (int i = 0; i < tokens.Length; i++)
            {
                StopWords sw = new StopWords("ITA");
                MatchCollection mc = r.Matches(tokens[i]);
                if (mc.Count <= 0 && tokens[i].Trim().Length > 0
                    && !sw.IsStopword(tokens[i]))
                    filter.Add(tokens[i]);
            }

            return Tokenization.ArrayListToArray(filter);
        }
        void start()
        {
            //All Stop Words
            string[] list = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ENG\StopWord.txt");
            list.ToList().ForEach(f => Console.Write("{0} ", f));

            //Stemmer
            var stemmer = new PorterStemmer();
            var stem = stemmer.StemWord("running");
            Console.WriteLine(stem);
        }
        /// <summary>
        /// The Stemmer class transforms a word into its root form.
        /// Implementing the Porter Stemming Algorithm
        /// </summary>
        /// <remarks>
        /// Modified from: http://tartarus.org/martin/PorterStemmer/csharp2.txt
        /// </remarks>
        /// <example>
        /// var stemmer = new PorterStemmer();
        /// var stem = stemmer.StemWord(word);
        /// </example>
        public class PorterStemmer
        {

            // The passed in word turned into a char array. 
            // Quicker to use to rebuilding strings each time a change is made.
            private char[] wordArray;

            // Current index to the end of the word in the character array. This will
            // change as the end of the string gets modified.
            private int endIndex;

            // Index of the (potential) end of the stem word in the char array.
            private int stemIndex;


            /// <summary>
            /// Stem the passed in word.
            /// </summary>
            /// <param name="word">Word to evaluate</param>
            /// <returns></returns>
            public string StemWord(string word)
            {

                // Do nothing for empty strings or short words.
                if (string.IsNullOrWhiteSpace(word) || word.Length <= 2) return word;

                wordArray = word.ToCharArray();

                stemIndex = 0;
                endIndex = word.Length - 1;
                Step1();
                Step2();
                Step3();
                Step4();
                Step5();
                Step6();

                var length = endIndex + 1;
                return new String(wordArray, 0, length);
            }


            // Step1() gets rid of plurals and -ed or -ing.
            /* Examples:
                    caresses  ->  caress
                    ponies    ->  poni
                    ties      ->  ti
                    caress    ->  caress
                    cats      ->  cat

                    feed      ->  feed
                    agreed    ->  agree
                    disabled  ->  disable

                    matting   ->  mat
                    mating    ->  mate
                    meeting   ->  meet
                    milling   ->  mill
                    messing   ->  mess

                    meetings  ->  meet  		*/
            private void Step1()
            {
                // If the word ends with s take that off
                if (wordArray[endIndex] == 's')
                {
                    if (EndsWith("sses"))
                    {
                        endIndex -= 2;
                    }
                    else if (EndsWith("ies"))
                    {
                        SetEnd("i");
                    }
                    else if (wordArray[endIndex - 1] != 's')
                    {
                        endIndex--;
                    }
                }
                if (EndsWith("eed"))
                {
                    if (MeasureConsontantSequence() > 0)
                        endIndex--;
                }
                else if ((EndsWith("ed") || EndsWith("ing")) && VowelInStem())
                {
                    endIndex = stemIndex;
                    if (EndsWith("at"))
                        SetEnd("ate");
                    else if (EndsWith("bl"))
                        SetEnd("ble");
                    else if (EndsWith("iz"))
                        SetEnd("ize");
                    else if (IsDoubleConsontant(endIndex))
                    {
                        endIndex--;
                        int ch = wordArray[endIndex];
                        if (ch == 'l' || ch == 's' || ch == 'z')
                            endIndex++;
                    }
                    else if (MeasureConsontantSequence() == 1 && IsCVC(endIndex)) SetEnd("e");
                }
            }

            // Step2() turns terminal y to i when there is another vowel in the stem.
            private void Step2()
            {
                if (EndsWith("y") && VowelInStem())
                    wordArray[endIndex] = 'i';
            }

            // Step3() maps double suffices to single ones. so -ization ( = -ize plus
            // -ation) maps to -ize etc. note that the string before the suffix must give m() > 0. 
            private void Step3()
            {
                if (endIndex == 0) return;

                /* For Bug 1 */
                switch (wordArray[endIndex - 1])
                {
                    case 'a':
                        if (EndsWith("ational")) { ReplaceEnd("ate"); break; }
                        if (EndsWith("tional")) { ReplaceEnd("tion"); }
                        break;
                    case 'c':
                        if (EndsWith("enci")) { ReplaceEnd("ence"); break; }
                        if (EndsWith("anci")) { ReplaceEnd("ance"); }
                        break;
                    case 'e':
                        if (EndsWith("izer")) { ReplaceEnd("ize"); }
                        break;
                    case 'l':
                        if (EndsWith("bli")) { ReplaceEnd("ble"); break; }
                        if (EndsWith("alli")) { ReplaceEnd("al"); break; }
                        if (EndsWith("entli")) { ReplaceEnd("ent"); break; }
                        if (EndsWith("eli")) { ReplaceEnd("e"); break; }
                        if (EndsWith("ousli")) { ReplaceEnd("ous"); }
                        break;
                    case 'o':
                        if (EndsWith("ization")) { ReplaceEnd("ize"); break; }
                        if (EndsWith("ation")) { ReplaceEnd("ate"); break; }
                        if (EndsWith("ator")) { ReplaceEnd("ate"); }
                        break;
                    case 's':
                        if (EndsWith("alism")) { ReplaceEnd("al"); break; }
                        if (EndsWith("iveness")) { ReplaceEnd("ive"); break; }
                        if (EndsWith("fulness")) { ReplaceEnd("ful"); break; }
                        if (EndsWith("ousness")) { ReplaceEnd("ous"); }
                        break;
                    case 't':
                        if (EndsWith("aliti")) { ReplaceEnd("al"); break; }
                        if (EndsWith("iviti")) { ReplaceEnd("ive"); break; }
                        if (EndsWith("biliti")) { ReplaceEnd("ble"); }
                        break;
                    case 'g':
                        if (EndsWith("logi"))
                        {
                            ReplaceEnd("log");
                        }
                        break;
                }
            }

            /* step4() deals with -ic-, -full, -ness etc. similar strategy to step3. */
            private void Step4()
            {
                switch (wordArray[endIndex])
                {
                    case 'e':
                        if (EndsWith("icate")) { ReplaceEnd("ic"); break; }
                        if (EndsWith("ative")) { ReplaceEnd(""); break; }
                        if (EndsWith("alize")) { ReplaceEnd("al"); }
                        break;
                    case 'i':
                        if (EndsWith("iciti")) { ReplaceEnd("ic"); }
                        break;
                    case 'l':
                        if (EndsWith("ical")) { ReplaceEnd("ic"); break; }
                        if (EndsWith("ful")) { ReplaceEnd(""); }
                        break;
                    case 's':
                        if (EndsWith("ness")) { ReplaceEnd(""); }
                        break;
                }
            }

            /* step5() takes off -ant, -ence etc., in context <c>vcvc<v>. */
            private void Step5()
            {
                if (endIndex == 0) return;

                switch (wordArray[endIndex - 1])
                {
                    case 'a':
                        if (EndsWith("al")) break; return;
                    case 'c':
                        if (EndsWith("ance")) break;
                        if (EndsWith("ence")) break; return;
                    case 'e':
                        if (EndsWith("er")) break; return;
                    case 'i':
                        if (EndsWith("ic")) break; return;
                    case 'l':
                        if (EndsWith("able")) break;
                        if (EndsWith("ible")) break; return;
                    case 'n':
                        if (EndsWith("ant")) break;
                        if (EndsWith("ement")) break;
                        if (EndsWith("ment")) break;
                        /* element etc. not stripped before the m */
                        if (EndsWith("ent")) break; return;
                    case 'o':
                        if (EndsWith("ion") && stemIndex >= 0 && (wordArray[stemIndex] == 's' || wordArray[stemIndex] == 't')) break;
                        /* j >= 0 fixes Bug 2 */
                        if (EndsWith("ou")) break; return;
                    /* takes care of -ous */
                    case 's':
                        if (EndsWith("ism")) break; return;
                    case 't':
                        if (EndsWith("ate")) break;
                        if (EndsWith("iti")) break; return;
                    case 'u':
                        if (EndsWith("ous")) break; return;
                    case 'v':
                        if (EndsWith("ive")) break; return;
                    case 'z':
                        if (EndsWith("ize")) break; return;
                    default:
                        return;
                }
                if (MeasureConsontantSequence() > 1)
                    endIndex = stemIndex;
            }

            /* step6() removes a final -e if m() > 1. */
            private void Step6()
            {
                stemIndex = endIndex;

                if (wordArray[endIndex] == 'e')
                {
                    var a = MeasureConsontantSequence();
                    if (a > 1 || a == 1 && !IsCVC(endIndex - 1))
                        endIndex--;
                }
                if (wordArray[endIndex] == 'l' && IsDoubleConsontant(endIndex) && MeasureConsontantSequence() > 1)
                    endIndex--;
            }

            // Returns true if the character at the specified index is a consonant.
            // With special handling for 'y'.
            private bool IsConsonant(int index)
            {
                var c = wordArray[index];
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u') return false;
                return c != 'y' || (index == 0 || !IsConsonant(index - 1));
            }

            /* m() measures the number of consonant sequences between 0 and j. if c is
                a consonant sequence and v a vowel sequence, and <..> indicates arbitrary
                presence,

                    <c><v>       gives 0
                    <c>vc<v>     gives 1
                    <c>vcvc<v>   gives 2
                    <c>vcvcvc<v> gives 3
                    ....		*/
            private int MeasureConsontantSequence()
            {
                var n = 0;
                var index = 0;
                while (true)
                {
                    if (index > stemIndex) return n;
                    if (!IsConsonant(index)) break; index++;
                }
                index++;
                while (true)
                {
                    while (true)
                    {
                        if (index > stemIndex) return n;
                        if (IsConsonant(index)) break;
                        index++;
                    }
                    index++;
                    n++;
                    while (true)
                    {
                        if (index > stemIndex) return n;
                        if (!IsConsonant(index)) break;
                        index++;
                    }
                    index++;
                }
            }

            // Return true if there is a vowel in the current stem (0 ... stemIndex)
            private bool VowelInStem()
            {
                int i;
                for (i = 0; i <= stemIndex; i++)
                {
                    if (!IsConsonant(i)) return true;
                }
                return false;
            }

            // Returns true if the char at the specified index and the one preceeding it are the same consonants.
            private bool IsDoubleConsontant(int index)
            {
                if (index < 1) return false;
                return wordArray[index] == wordArray[index - 1] && IsConsonant(index);
            }

            /* cvc(i) is true <=> i-2,i-1,i has the form consonant - vowel - consonant
                and also if the second c is not w,x or y. this is used when trying to
                restore an e at the end of a short word. e.g.

                    cav(e), lov(e), hop(e), crim(e), but
                    snow, box, tray.		*/
            private bool IsCVC(int index)
            {
                if (index < 2 || !IsConsonant(index) || IsConsonant(index - 1) || !IsConsonant(index - 2)) return false;
                var c = wordArray[index];
                return c != 'w' && c != 'x' && c != 'y';
            }

            // Does the current word array end with the specified string.
            private bool EndsWith(string s)
            {
                var length = s.Length;
                var index = endIndex - length + 1;
                if (index < 0) return false;

                for (var i = 0; i < length; i++)
                {
                    if (wordArray[index + i] != s[i]) return false;
                }
                stemIndex = endIndex - length;
                return true;
            }

            // Set the end of the word to s.
            // Starting at the current stem pointer and readjusting the end pointer.
            private void SetEnd(string s)
            {
                var length = s.Length;
                var index = stemIndex + 1;
                for (var i = 0; i < length; i++)
                {
                    wordArray[index + i] = s[i];
                }
                // Set the end pointer to the new end of the word.
                endIndex = stemIndex + length;
            }

            // Conditionally replace the end of the word
            private void ReplaceEnd(string s)
            {
                if (MeasureConsontantSequence() > 0) SetEnd(s);
            }
        }

        
    }
}