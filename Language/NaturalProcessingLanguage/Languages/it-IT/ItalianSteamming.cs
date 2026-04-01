using Language.NaturalProcessingLanguage.Languages.it_IT.Grammer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Language.NaturalProcessingLanguage.Languages.it_IT
{

    public class ItalianStemmer
    {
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

            // Current index to the end of the word in the character array. This will change as the end of the string gets modified.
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
                        if (EndsWith("azionale")) { ReplaceEnd("ato"); break; }
                        if (EndsWith("zionale")) { ReplaceEnd("zione"); }
                        break;
                    case 'c':
                        if (EndsWith("enzia")) { ReplaceEnd("ente"); break; }
                        if (EndsWith("anza")) { ReplaceEnd("ante"); }
                        break;
                    case 'e':
                        if (EndsWith("izatore")) { ReplaceEnd("iza"); }
                        break;
                    case 'l':
                        if (EndsWith("abile") ||
                            EndsWith("abili")) { ReplaceEnd("abile"); break; }
                        if (EndsWith("almente")) { ReplaceEnd("al"); break; }
                        if (EndsWith("entilmente")) { ReplaceEnd("entile"); break; }
                        if (EndsWith("amente")) { ReplaceEnd("a"); break; }
                        if (EndsWith("osamente")) { ReplaceEnd("oso"); }
                        break;
                    case 'o':
                        if (EndsWith("izzazione")) { ReplaceEnd("izza"); break; }
                        if (EndsWith("azione")) { ReplaceEnd("ato"); break; }
                        if (EndsWith("ezione")) { ReplaceEnd("etto"); break; }
                        if (EndsWith("erzione")) { ReplaceEnd("erito"); break; }
                        if (EndsWith("izione")) { ReplaceEnd("izzato"); break; }
                        if (EndsWith("atore")) { ReplaceEnd("ato"); }
                        if (EndsWith("itore")) { ReplaceEnd("uto"); }
                        break;
                    case 's':
                        if (EndsWith("alismo")) { ReplaceEnd("ale"); break; }
                        if (EndsWith("ivamente")) { ReplaceEnd("iva"); break; }
                        if (EndsWith("lmente")) { ReplaceEnd("le"); break; }
                        break;
                    case 't':
                        if (EndsWith("alità")) { ReplaceEnd("ale"); break; }
                        if (EndsWith("ività")) { ReplaceEnd("ivo"); break; }
                        if (EndsWith("bilità")) { ReplaceEnd("bile"); }
                        break;
                    case 'g':
                        if (EndsWith("logia")) { ReplaceEnd("logo"); }
                        break;
                }
            }

            /* step4() deals with -ic-, -full, -ness etc. similar strategy to step3. */
            private void Step4()
            {
                switch (wordArray[endIndex])
                {
                    case 'e':
                        if (EndsWith("icato")) ReplaceEnd("ic"); break;
                        if (EndsWith("ativo")) ReplaceEnd(""); break;
                        if (EndsWith("alizza")) ReplaceEnd("al"); break;
                    case 'i':
                        if (EndsWith("icità")) ReplaceEnd("ic"); break;
                    case 'l':
                        if (EndsWith("icale")) ReplaceEnd("ic"); break;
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
                        if (EndsWith("ante")) break;
                        if (EndsWith("ente")) break; return;
                    case 'e':
                        if (EndsWith("er")) break; return;
                    case 'i':
                        if (EndsWith("ic")) break; return;
                    case 'l':
                        if (EndsWith("abile")) break;
                        if (EndsWith("ibile")) break; return;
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
    partial class ItalianSteamming
    {
        public string[] steams;
        public string Stem { get; internal set; }

        public ItalianSteamming()
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();

            string[] allwords = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramword.txt");
            List<string> words = new List<string>() { };
            foreach (string ss in allwords)
                words.Add(ss.Substring(0, ss.IndexOf("  1")));

            string[] infinities = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\VerbiInfinito.txt").Distinct().OrderBy(x => x).ToArray();
            List<string> infinit = new List<string>();
            foreach (string s in infinities)
            {
                string radix = s.Substring(0, s.Count() - 3);
                infinit.Add(radix);
                //  Console.WriteLine(radix);
                var sre = words.Where(x => x.StartsWith(radix)).Distinct();

                string list = "";
                //string list = string.Join(".", sre);
                foreach (string sr in sre)
                    if (sre.Count() < 50000)
                        list += sr.Substring(radix.Count()) + ".";
                try
                {
                    //using (StreamWriter file = new StreamWriter(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt", true))
                    //{

                    Console.Write("{0}: {1}\n\n", radix, list);
                    //  file.WriteLine(string.Format("{0}: {1}", radix, list));
                    //}
                }
                catch (IOException ie) { }
                //if (dic.ContainsKey(list)==false)
                //        dic.Add(list, 0);
                //using (StreamWriter file = new StreamWriter(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt", true))
                //{
                //    foreach (KeyValuePair<string, int> ins in dic.Distinct())
                //    {
                //        Console.Write(ins.Key + "\n\n");
                //        file.WriteLine(ins.Key);
                //    }
                //}

            }

            //this.steams = Steamming(wordsordered);
            //foreach (string s in steams) Console.WriteLine(s);

        }
        public ItalianSteamming(string word)
        {
            Verb verb = new Verb(word);
            if (verb.founddesin != null)
            {

                string radix = word.Substring(word.Count() - verb.coniug.Count() - 1).Trim();
                word = radix + verb.founddesin;
            }
            Prefix pref = new Prefix();
            Suffix suff = new Suffix();
            foreach (string s in suff.allsuffix.OrderByDescending(x => x)) if (word.EndsWith(s) == true) word = word.Substring(0, word.Count() - s.Count() - 1).Trim();
            //foreach (string s in pref.allprefix.OrderByDescending(x => x)) if (word.StartsWith(s) == true) word = word.Substring(word.Count() - s.Count()).Trim();
            Stem = word;

        }

        public static string[] GetAllRadix()
        {

            string[] file = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
            string[] outputs = new string[] { };
            foreach (string s in file)
            {
                outputs = new string[] { s.Split(':')[0] };
            }
            return outputs;
        }
        public static List<List<string>> GetAllRelativeDesinence()
        {
            string[] file = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StemmingInfiniti.txt");
            List<List<string>> outputs = new List<List<string>>();
            foreach (string s in file)
            {
                outputs.Add(s.Split(':')[1].Split('.').ToList());
            }
            return outputs;
        }
        public static string[] GetAllDesinence(List<List<string>> Listd)
        {
            List<string> list = new List<string>();
            foreach (List<string> ss in Listd)
                foreach (string s in ss)
                    list.Add(s);
            return list.Distinct().ToArray();
        }
        static bool[] HaveSimiliarChars(string a, string b)
        {
            bool[] outputs = new bool[] { };
            string maxst = a.Length >= b.Length ? a : b;
            string minst = a.Length <= b.Length ? a : b;

            for (int i = 0; i <= maxst.Count() - 1; i++)
                try
                {
                    if (maxst[i] == minst[i])
                        outputs[i] = true;
                    else outputs[i] = false;
                }
                catch (IndexOutOfRangeException iore)
                {
                    outputs[i] = false;
                }

            return outputs;
        }

        static string Reverse(string text)
        {
            string otext = null;
            for (int i = text.Count() - 1; i == 0; i--)
                otext += text[i];
            return otext;
        }
        static string EndWith(string a, string b) => StartWith(Reverse(a), Reverse(b));
        static string StartWith(string a, string b)
        {
            bool[] buff = HaveSimiliarChars(a, b);
            int i = 0;
            bool IsEgual = false;
            do
                if (buff[i] == true)
                {
                    IsEgual = true;
                    i++;
                }
                else IsEgual = false;
            while (IsEgual == true || i <= buff.Count() - 1);
            return i > 0 ? (a.Length <= b.Length ? a.Substring(0, i).Trim() : b.Substring(0, i).Trim()) : null;
        }

        static string[] Steamming(string[] words)
        {
            string[] steams = new string[] { };
            words = new string[] { "" };
            for (int i = 0; i <= words.Count() - 2; i++)
            {
                int j = i + 1;
                string steam = words[i];
                bool UntilSteammable = false;
                do
                {
                    string IfTheyStart = StartWith(steam, words[j]);
                    if (IfTheyStart != null)
                    {
                        steam = IfTheyStart;
                        steams = new string[] { steam };
                        UntilSteammable = true;
                        j++;
                    }
                    else
                    {
                        steams = new string[] { steam };
                        UntilSteammable = false;
                    }
                } while (j <= words.Count() - 1 || UntilSteammable == true);
            }
            return steams;
        }
        static string[] SteamWords(string[] words)
        {
            string[] steams = new string[] { };
            for (int i = 0; i <= words.Count() - 2; i++)
            {
                string a = words[i];
                int j = i + 1;
                do
                {
                    string b = words[j];
                    string maxst = a.Length >= b.Length ? a : b;
                    string minst = a.Length <= b.Length ? a : b;
                    int min = a.Length <= b.Length ? a.Length : b.Length;

                    string aa = minst;
                    string bb = maxst.Substring(0, min).Trim();
                    float distlev = InformationRetrival.Metrics.Distance.Levenshtein.GetDistance(aa, bb);

                    string stam = IfRecurrents(aa, bb, distlev);

                    string IfRecurrents(string aaa, string bbb, float dis)
                    {

                        string steam = null;

                        aaa = aa.Substring(0, (int)dis).Trim();
                        bbb = bb.Substring(0, (int)dis).Trim();
                        if (aaa == bbb)
                            return steam = aaa;
                        else
                        {
                            dis -= 1;
                            return steam = IfRecurrents(aaa, bbb, dis);
                        }
                    }
                    j++;
                } while (j <= words.Count() - 1);
            }
            return steams;
        }

        public static string[] UniqueDesinence() => GetAllDesinence(GetAllRelativeDesinence());

    }    
}
