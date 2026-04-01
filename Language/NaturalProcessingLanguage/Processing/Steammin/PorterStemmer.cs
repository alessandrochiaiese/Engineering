using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Language.InformationRetrival.Metrics.Distance;

namespace Language.NaturalProcessingLanguage.Processing.Steammin
{
    /// <summary>
    /// The Stemmer class transforms a word into its root form. Implementing the Porter Stemming Algorithm
    /// Modified from: http://tartarus.org/martin/PorterStemmer/csharp2.txt
    /// var stemmer = new PorterStemmer();
    /// var stem = stemmer.StemWord(word);
    /// </summary>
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

    partial class Stemmer
    {
        public string Stem { get; internal set; }
        public string[] steams;

        public void EnglishStemmer()
        {
            //All Stop Words
            string[] list = File.ReadAllLines(Util.GetPathFile("StopWord","txt"));
            list.ToList().ForEach(f => Console.Write("{0} ", f));

            //Stemmer
            var stemmer = new PorterStemmer();
            string stem = PorterStemmer.StemWord("running");
            Console.WriteLine(stem);
        }
       
        public void ItalianStemmer()
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();

            string[] allwords = File.ReadAllLines(Util.GetPathFile("gramword","txt"));
            List<string> words = new List<string>() { };
            foreach (string ss in allwords)
                words.Add(ss.Substring(0, ss.IndexOf("  1")));

            string[] infinities = File.ReadAllLines(Util.GetPathFile("VerbiInfinito", "txt")).Distinct().OrderBy(x => x).ToArray();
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
                    //using (StreamWriter file = new StreamWriter(Util.GetPathFile("StemmingInfiniti", "txt"), true))
                    //{

                    Console.Write("{0}: {1}\n\n", radix, list);
                    //  file.WriteLine(string.Format("{0}: {1}", radix, list));
                    //}
                }
                catch (IOException ie) { }
                //if (dic.ContainsKey(list)==false)
                //        dic.Add(list, 0);
                //using (StreamWriter file = new StreamWriter(Util.GetPathFile("StemmingInfiniti", "txt"), true))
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
        public void ItalianStemmer(string word)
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

            string[] file = File.ReadAllLines(Util.GetPathFile("StemmingInfiniti", "txt"));
            string[] outputs = new string[] { };
            foreach (string s in file)
            {
                outputs = new string[] { s.Split(':')[0] };
            }
            return outputs;
        }

        public static string[] UniqueDesinence() => GetAllDesinence(GetAllRelativeDesinence());
        public static List<List<string>> GetAllRelativeDesinence()
        {
            string[] file = File.ReadAllLines(Util.GetPathFile("StemmingInfiniti", "txt"));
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
             for (int i=0; i<=words.Count()-2;i++)
             {
                 string a = words[i];
                 int j = i + 1;
                 do{
                     string b = words[j];
                     string maxst = a.Length >= b.Length ? a : b;
                     string minst = a.Length <= b.Length ? a : b;
                     int min = a.Length <= b.Length ? a.Length : b.Length;

                     string aa = minst;
                     string bb = maxst.Substring(0, min).Trim();
                     int distlev = (int)Levenshtein.Measure(aa, bb);

                     string stam = IfRecurrents(aa, bb, distlev);

                     string IfRecurrents(string aaa, string bbb, int dis) {

                         string steam = null;

                         aaa = aa.Substring(0, dis).Trim();
                         bbb = bb.Substring(0, dis).Trim();
                         if (aaa == bbb)                        
                             return steam = aaa;                        
                         else{
                             dis -= 1;
                            return steam = IfRecurrents(aaa, bbb, dis);
                         }
                     }
                     j++;
                 } while (j<=words.Count()-1 );
             }
             return steams;
         }


        public class Verb
        {
            public string coniug;
            public string modo;
            public string tempo;
            public int persona;
            public string quantita;
            public string founddesin;
            public Verb()
            {
                coniug = null;
                modo = null;
                tempo = null;
                persona = 0;
                quantita = null;
                founddesin = null;
            }
            public Verb(string verb)//verb is infinite
            {
                //INFINITO__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
                //___________/ PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
                //_________/ 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
                ///////////,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/
                int row = 0;
                int splittedslash = 0;
                int splittedpoincomma = 0;
                int splittedcomma = 0;
                int splittedtratt = 0;

                List<string> simiList = new List<string>();
                string[] rows = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\ConjugationVerbs.txt");
                for (int i = 0; i <= rows.Count() - 1; i++)
                {
                    if (rows[i].Contains('/') == true)
                    {
                        string[] splitslash = rows[i].Split('/');
                        for (int j = 0; j <= splitslash.Count() - 1; j++)
                        {
                            if (rows[i].Contains(';') == true)
                            {
                                string[] splitpoincomma = splitslash[j].Split(';');
                                for (int k = 0; k <= splitpoincomma.Count() - 1; k++)
                                {
                                    if (rows[i].Contains(',') == true)
                                    {
                                        string[] splitcomma = splitslash[j].Split(',');
                                        for (int m = 0; m <= splitpoincomma.Count() - 1; m++)
                                        {
                                            if (rows[i].Contains('-') == true)
                                            {
                                                string[] splittrat = splitslash[j].Split('-');
                                                for (int n = 0; n <= splittrat.Count() - 1; n++)
                                                {
                                                    AddIfEndsWith(splittrat[n]);

                                                }
                                            }
                                            else AddIfEndsWith(splitcomma[m]);
                                        }
                                    }
                                    else AddIfEndsWith(splitpoincomma[k]);
                                }
                            }
                            else AddIfEndsWith(splitslash[j]);
                        }
                    }
                    else { }

                }

                void AddIfEndsWith(string desin)
                {
                    if (verb.EndsWith(desin) == true)
                        simiList.Add(desin);
                }

                string maxsim = "";
                foreach (string s in simiList)
                    if (s.Count() > maxsim.Count()) maxsim = s;
                bool IsVerb = false;
                int ii = 0;
                do
                {
                    if (rows[ii].Contains('/') == true)
                    {
                        string[] splitslash = rows[ii].Split('/');
                        int jj = 0;
                        do
                        {
                            if (splitslash[jj].Contains(';') == true)
                            {
                                string[] splitpoincomma = splitslash[jj].Split(';');
                                int kk = 0;
                                do
                                {
                                    if (splitpoincomma[kk].Contains(',') == true)
                                    {
                                        string[] splitcomma = splitslash[kk].Split(',');
                                        int mm = 0;
                                        do
                                        {
                                            if (splitcomma[mm].Contains('-') == true)
                                            {
                                                string[] splittrat = splitslash[mm].Split('-');
                                                int nn = 0;
                                                do
                                                {
                                                    if (verb.Contains(splittrat[nn]) == true)
                                                        IsVerb = IsThisDesin(splittrat[nn], ii, jj, kk, mm, nn);
                                                    else
                                                        IsVerb = IsThisDesin(splittrat[nn], ii, jj, kk, mm, 0);
                                                    nn++;
                                                } while (nn <= splittrat[nn].Count() - 1 || IsVerb == true);
                                            }
                                            else IsVerb = IsThisDesin(splitcomma[mm], ii, jj, kk, 0, 0);
                                            mm++;
                                        } while (mm <= splitcomma[mm].Count() - 1 || IsVerb == true);
                                    }
                                    else IsVerb = IsThisDesin(splitpoincomma[kk], ii, jj, 0, 0, 0);
                                    kk++;
                                } while (kk <= splitpoincomma[kk].Count() - 1 || IsVerb == true);
                            }
                            else IsVerb = IsThisDesin(splitslash[jj], ii, 0, 0, 0, 0);
                            jj++;
                        } while (jj <= splitslash[jj].Count() - 1 || IsVerb == true);
                    }
                    else IsVerb = IsThisDesin(null, 0, 0, 0, 0, 0);
                    ii++;
                } while (ii <= rows[ii].Count() - 1 || IsVerb == true);

                bool IsThisDesin(string desin, int a, int b, int c, int d, int e)
                {
                    bool found = false;
                    if (verb.Contains(desin) == true)
                    {
                        found = true;
                        row = a;
                        splittedslash = b;
                        splittedpoincomma = c;
                        splittedcomma = d;
                        splittedtratt = e;
                        this.founddesin = desin;
                    }
                    return found;
                }

                if (founddesin != null)
                {
                    this.coniug = rows[row].Substring(0, rows[row].IndexOf('/')).Trim();
                    splittedcomma++;
                    if (splittedslash == 0) modo = "infinito";
                    if (splittedslash == 1) modo = "indicativo";
                    if (splittedslash == 2) modo = "congiuntivo";
                    if (splittedslash == 3) modo = "condizionale";
                    if (splittedslash == 4)
                    {
                        modo = "imperativo";
                        splittedcomma++;
                    }
                    if (splittedslash == 5) modo = "gerundio";
                    if (splittedslash == 6) modo = "participio";

                    if (splittedpoincomma == 0) tempo = "presente";
                    if (splittedpoincomma == 1) tempo = "imperfetto";
                    if (splittedpoincomma == 2) tempo = "remoto";
                    if (splittedpoincomma == 4) tempo = "futuro";

                    if (splittedcomma == 1) { persona = 1; quantita = "singolare"; }
                    if (splittedcomma == 2) { persona = 2; quantita = "singolare"; }
                    if (splittedcomma == 3) { persona = 3; quantita = "singolare"; }
                    if (splittedcomma == 4) { persona = 1; quantita = "plurale"; }
                    if (splittedcomma == 5) { persona = 2; quantita = "plurale"; }
                    if (splittedcomma == 6) { persona = 3; quantita = "plurale"; }
                }

            }
            bool IsAVerb(string verb)//verb is infinite
            {
                //INFINITO__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
                //___________/ PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
                //_________/ 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
                //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

                bool isA = false;
                List<string> simiList = new List<string>();
                foreach (string s in System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\ConjugationVerbs.txt"))
                {

                    string[] splitted = s.Split('/');
                    int l = 0;

                    do
                    {

                        switch (l)
                        {
                            case 0:
                                direct(splitted[l]);//desinenza infinito
                                break;
                            case 1:
                                splitcommpoint(splitted[l]);//desinenza indicativo
                                break;
                            case 2:
                                splitcommpoint(splitted[l]);//desinenza congiuntivo
                                break;
                            case 3:
                                splitcommpoint(splitted[l]);//desinenza condizionale
                                break;
                            case 4:
                                splitcomm(splitted[l]);//desinenza imperativo
                                break;
                            case 5:
                                direct(splitted[l]);//desinenza gerundio
                                break;
                            case 6:
                                splitcommpoint(splitted[l]);//desinenza participio
                                break;

                            default: break;
                        }

                        void direct(string part)
                        {

                            if (verb.EndsWith(part) == true)
                                simiList.Add(part);

                        }
                        void splitcommpoint(string part)
                        {
                            string[] splitted1 = part.Split(';');
                            foreach (string s1 in splitted1)
                            {
                                if (s1.Contains(",") == true)
                                    splitcomm(s1);
                                else if (s1.Contains("-") == true)
                                    splittratt(s1);
                                else
                                    direct(s1);
                            }
                        }
                        void splitcomm(string part)
                        {
                            string[] splitted2 = part.Split(',');
                            foreach (string s1 in splitted2)
                            {
                                if (s1.Contains("-") == true)
                                    splittratt(s1);
                                else
                                    direct(s1);
                            }
                        }
                        void splittratt(string part)
                        {
                            string[] splitted3 = part.Split('-');
                            foreach (string s1 in splitted3)
                                direct(s1);
                        }
                        l++;
                    }
                    while (l <= splitted.Count() || isA == true);

                }
                string maxsim = "";
                foreach (string s in simiList)
                    if (s.Count() > maxsim.Count()) maxsim = s;

                string radix = verb.Substring(0, verb.Count() - maxsim.Count()).Trim();

                string[] VerbInfinite = System.IO.File.ReadAllLines(@"\Dictionary\InfiniteVerb.txt");
                foreach (string s in VerbInfinite)
                    if (s.Contains(radix) == true)
                    {
                        isA = true;
                    }
                if (isA == true)
                {
                    string fullverb = radix + maxsim;
                    if ((fullverb == verb) || (Cleaning.RemoveAccents(fullverb) == Cleaning.RemoveAccents(verb)))
                    { }
                    else isA = false;
                }
                return isA;

            }

        }    
        public class Prefix
        {

            //I prefissi sono elementi prima delle radici delle parole per formare parole derivate.
            //prefissoide = una parola a sé, dotato di un significatoidentificabile.
            //Possono essere, secondo la tipologia del derivato:
            //– nominali, se un nome (sconforto, preallarme)
            //– aggettivali, se un aggettivo (intrattabile, sgarbata)
            //– verbali, se un verbo (disarmare, controbattere)
            string[] prefissi_latini = new string[] { "a", "ante", "con", "circum", "circon", "contra", "contro", "per" };
            string[] prefissi_greci = new string[] { "anti", "iper", "ipo", "sin", "meta" };
            string[] prefissi_verbali = new string[] { "inter", " tra", "fra", "contra", "contro", "de", "dis", "re", "ri", "stra" };
            string[] prefissi_nominali_aggettivali_valutazione = new string[] { "ipo", "sotto", "semi", "emi", "ben", "bene", "mal", "male", "dis", "s", "bis", "in", "a" };
            string[] prefissi_nominali_aggettivali_spazio_temporale = new string[] { "ante", "anti", "post", "retro", "pro", "co", "com", "contro", "contra", "inter", "sopra", "sovra", "sotto", "sub", "infra", "vice" };
            Dictionary<string, string> prefissi = new Dictionary<string, string>()
            {
                { "a","privazione, negazione, avvicinamento verso qualcuno o qualcosa" },
                { "an","privazione, negazione" },
                { "ad","avvicinamento, aggiunta" },
                { "ana","di nuovo, contro, inversamente, su, sopra, privaizone" },
                { "ante"," precedenza, anteriorità" },
                { "anti"," precedenza, anteriorità, che si oppne a" },
                { "anto","che si oppne a" },
                { "arci","superlativo" },
                { "avan","che anticipa" },
                { "bis"," negazione" },
                { "circom","intorno" },
                { "circon","intorno" },
                { "circum","intorno" },
                { "cis","al di qua" },
                { "con","insime" },
                { "co(a|s)","insime" },
                { "com(b|m|p)","insime" },
                { "col(l)","insime" },
                { "cor(r)","insime" },
                { "contra","opposto" },
                { "contro","opposto, sostituzione, due" },
                { "de","sottrarre, allontanamento, funzione intensiva" },
                { "di","due, privazione, separazione" },
                { "dis","negazione, separazione, processo inverso" },
                { "epi","sopra"},
                { "eu","buono"},
                { "extra","fuori, molto"},
                { "fra","tra diverse cose, in mezzo"},
                { "in","negaizone"},
                { "im(b|m|p)","negaizone"},
                { "il(l)","negaizone"},
                { "ir(r)","negaizone"},
                { "infra","sotto"},
                { "inter","fra, tra"},
                { "intra","dentro"},
                { "iper","accrescitivo"},
                { "ipo","al di sotto"},
                { "iuxta","vicino, prossimo"},
                { "meta","oltre, al di là"},
                { "ob","contro, verso"},
                { "oltre","oltre, al di là"},
                { "ultra","oltre, al di là"},
                { "post","dopo"},
                { "pre","prima, preminenza, preferenza"},
                { "pro","a favore di, chi fa le veci, estensione, parentela indiretta, anteriorità, prima di"},
                { "proto","prima di"},
                { "quadri","quattro"},
                { "quadru","quattro"},
                { "quinqu","cinque"},
                { "quinque","cinque"},
                { "quint","cinque"},
                { "re","valore ripetuto"},
                { "ri","valore ripetuto"},
                { "ra","valore ripetuto"},
                { "ria","valore ripetuto"},
                { "red","valore ripetuto"},
                { "rin","valore ripetuto"},
                { "retro","dietro"},
                { "s","contratio"},
                { "sin","unione, comunanza, contemporaneità"},
                { "sil(l)","insieme"},
                { "sim(b|m|p)","insieme"},
                { "sis(s)","insieme"},
                { "sopra","sopra, eccessivo"},
                { "sor","sopra"},
                { "sovra","sopra, eccessivo"},
                { "sotto","sotto, non abbastanza"},
                { "so","sotto"},
                { "stra","fuori"},
                { "sub","sotto"},
                { "super","al di sopra"},
                { "sur","al di sopra, di più"},
                { "tra","passare, tra diverse cose, in mezzo, attraverso, al di là"},
                { "trans","oltre, al di là, attraverso"},
                { "tras","oltre, al di là, attraverso"},
                { "tri","tre"}

            };
            Dictionary<string, string> prefissoidi = new Dictionary<string, string>()
            {
                { "acanto","spina" },
                { "acro","alto, all'estremità" },
                { "aden","ghiandola" },
                { "adeno","ghiandola" },
                { "aero","aereonautica" },
                { "agi","santo" },
                { "agio","santo" },
                { "agri","agricoltura" },
                { "alg","dolore" },
                { "algo","dolore" },
                { "alges","dolore" },
                { "all","altro" },
                { "allo","altro" },
                { "al","sale" },
                { "alo","sale" },
                { "ambi","entrambi" },
                { "ampelo","uva" },
                { "andro","uomo" },
                { "anemo","vento" },
                { "angi","vaso, vena" },
                { "angio","vaso, vena" },
                { "anglo","inglese" },
                { "ant","fiore" },
                { "anto","fiore" },
                { "antrac","carbone" },
                { "antraco","carbone" },
                { "antropo","uomo" },
                { "aplo","semplice" },
                { "apo","allontanamento, separazione" },
                { "aracno","ragno" },
                { "archeo","antico" },
                { "archi","primo, capo" },
                { "arci","primo, capo" },
                { "aristo","migliore" },
                { "artr","articolazione" },
                { "artro","articolazione" },
                { "aster","astro, stella" },
                { "astero","astro, stella" },
                { "astro","astro, stella" },
                { "attino","raggio" },
                { "auto","automobile, sè stesso" },
                { "balan","glande" },
                { "balano","glande" },
                { "baro","pressione" },
                { "bati","profondo" },
                { "bi","due, doppio, due volte" },
                { "bis","due, doppio, due volte" },
                { "biblio","libro" },
                { "bio","vita" },
                { "blast","germe, embrione, cellula" },
                { "blasto","germe, embrione, cellula" },
                { "blefar","palpebra" },
                { "blefaro","palpebra" },
                { "botrio","grappolo" },
                { "brachi","corto, breve" },
                { "bradi","lento" },
                { "brio","muschio" },
                { "bronto","tuono" },
                { "caco","cattivo" },
                { "cach","cattivo" },
                { "calco","rame" },
                { "calli","bello" },
                { "callo","bello" },
                { "calo","bello" },
                { "cardio","cuore" },
                { "cario","nucleo, seme" },
                { "carp","frutto" },
                { "carpo","frutto" },
                { "cefal","testa, capo" },
                { "cefalo","testa, capo" },
                { "ceno","vuoto" },
                { "cerat","corneo" },
                { "cerato","corneo" },
                { "cherat","corneo" },
                { "cherato","corneo" },
                { "cerco","coda" },
                { "cerebro","cervello" },
                { "cheilo","labbro" },
                { "chilo","mille" },
                { "chet","avente peli" },
                { "kilo","mille" },
                { "chir","mano" },
                { "chiro","mano" },
                { "cheiro","mano" },
                { "cian","mano" },
                { "ciano","azzurro" },
                { "cicl","cerchio, circolo" },
                { "ciclo","cerchio, circolo" },
                { "cinesi","movimento" },
                { "cinemat","movimento" },
                { "cinemato","movimento" },
                { "cinet","movimento" },
                { "cineto","movimento" },
                { "cine","cinematografo" },
                { "cino","cane" },
                { "cist","vescica" },
                { "cisto","vescica" },
                { "cit","cellula" },
                { "cito","cellula" },
                { "clor","cloro" },
                { "cloro","cloro" },
                { "col","bile" },
                { "cole","bile" },
                { "colp","vagina" },
                { "colpo","vagina" },
                { "condr","cartilagine" },
                { "condro","cartilagine" },
                { "condrio","cartilagine" },
                { "copro","osceno" },
                { "cosmo","universo" },
                { "crio","freddo" },
                { "cripto","nascosto, segreto" },
                { "critto","nascosto, segreto" },
                { "criso","oro" },
                { "cris","oro" },
                { "cromo","colore" },
                { "cromo","tempo" },
                { "dattilo","dito" },
                { "demo","popolo" },
                { "dermato","pelle" },
                { "dermo","pelle" },
                { "dinamo","forza" },
                { "eco","casa, ambiente, suono, eco" },
                { "eli","elicottero" },
                { "elio","sole" },
                { "emato","sangue" },
                { "emo","sangue" },
                { "embrio","embrione, feto" },
                { "emero","giorno" },
                { "emi","mezzo" },
                { "endo","interno" },
                { "eno","vino" },
                { "epat","fegato" },
                { "epato","fegato" },
                { "equi","uguale" },
                { "erio","lana" },
                { "eritro","rosso, blobulo rosso" },
                { "eso","esterno" },
                { "etero","diverso" },
                { "ex","vecchio, non più attuale" },
                { "ezio","causa" },
                { "fil","amico" },
                { "filo","amico, discendenza" },
                { "fito","pianta" },
                { "fluvio","fiume" },
                { "fono","suono, voce" },
                { "foto","luce, fotografia" },
                { "gastr","stomaco, ventre" },
                { "gastro","stomaco, ventre" },
                { "geo","terra, mondo, geografia" },
                { "gino","donna" },
                { "ginec","donna" },
                { "gineco","donna" },
                { "glico","dolce" },
                { "glitto","intaglio, incisione" },
                { "glotto","lingua" },
                { "ideo","idea" },
                { "idr","acqua" },
                { "idro","acqua" },
                { "igro","umidità" },
                { "ipno","sonno" },
                { "ippo","cavallo" },
                { "iso","uguale" },
                { "lito","roccia" },
                { "logo","discorso" },
                { "macro","grande" },
                { "maxi","grande" },
                { "mega","grande" },
                { "megalo","grande" },
                { "melan","scuro, nero" },
                { "melano","scuro, nero" },
                { "melo","canto" },
                { "metro","misura, utero, metropoli" },
                { "micro","piccolo" },
                { "mini","piccolo" },
                { "mono","uno solo" },
                { "morfo","forma" },
                { "multi","di molti" },
                { "necro","nervo, nervoso" },
                { "negro","morte, defunti" },
                { "nefr","rene" },
                { "nefro","rene" },
                { "neo","nuovo, recente" },
                { "neuro","nervo, nervoso" },
                { "nevro","nervo, nervoso" },
                { "noso","malattia" },
                { "oligo","poco, pochi, scarsità" },
                { "omeo","simile" },
                { "omo","stesso" },
                { "onico","unghia" },
                { "onnio","tutto" },
                { "ornito","uccello" },
                { "oro","montagna" },
                { "orto","dritto" },
                { "osteo","osso" },
                { "paleo","antico" },
                { "para","vicino, affine, alternato" },
                { "pato","sofferenza" },
                { "peri","intorno" },
                { "piro","fuoco" },
                { "pluri","molteplici" },
                { "pluto","ricchezza" },
                { "pluvio","pioggia" },
                { "pneumato","aria, respiro" },
                { "pneumo","aria, respiro, polmone" },
                { "poli","di molte cose" },
                { "pseudo","falso, simile" },
                { "psic","mente, anima, inconscio" },
                { "psico","mente, anima, inconscio" },
                { "radio","radiofonia" },
                { "semi","parzialmente" },
                { "xilo","legno" },
                { "silo","legno" },
                { "sismo","terremoto" },
                { "socio","società" },
                { "splancno","viscere" },
                { "spiro","soffio, spirale" },
                { "spleno","milza" },
                { "stereo","solido, spaziale, tridimensionale" },
                { "stom","bocca" },
                { "stomo","bocca" },
                { "stomato","bocca" },
                { "tachi","veloce" },
                { "talasso","mare" },
                { "tecno","tecnica" },
                { "tele","televisionione" },
                { "telo","fine, termine" },
                { "teo","Dio" },
                { "terato","mostro" },
                { "tetrio","animale" },
                { "termo","calore" },
                { "tipo","stampo, modello" },
                { "topo","luogo" },
                { "trico","pelo, capello" },
                { "tropo","che assume una determinata direzione" },
                { "ultra","molto" },
                { "vermi","verme" },
                { "vice","al posto di" },
                { "santo","giallo" },
                { "xanto","giallo" },
                { "xeno","straniero" },
                { "xero","secco" },
                { "zoo","animale" },
                };
            public string[] allprefix = new string[] { };
            public Prefix()
            {
                allprefix = SetPrefix().ToArray();
            }
            public List<string> SetPrefix()
            {
                List<string> prefissi = new List<string> { };
                prefissi.AddRange(prefissi_latini);
                prefissi.AddRange(prefissi_greci);
                prefissi.AddRange(prefissi_verbali);
                prefissi.AddRange(prefissi_nominali_aggettivali_valutazione);
                prefissi.AddRange(prefissi_nominali_aggettivali_spazio_temporale);
                prefissi.AddRange(this.prefissi.Keys);
                prefissi.AddRange(this.prefissoidi.Keys);
                prefissi = prefissi.ToArray().Distinct().ToList();
                return prefissi;
            }
        }
        public class Suffix
        {
            //suffissi agentivi e suffissi strumentali, che formano nuovi sostantivi da un precedente sostantivo
            //agentivi: giornalaio, giornalista, colonizzatore, postino
            //strumentali: contatore, colino
            //suffissi_valutativi(peggiorativi, vezzeggiativi ecc.)
            string[] suffissi_agentivi_strumentali = new string[] { "aio", "aia", "ai", "ista", "tore", "trice", "ino", "otto" };
            string[] suffissi_valutativi = new string[] { "ino", "ini", "ina", "ine", "one", "accio", "accia", "acci", "acce", "otto", "ucolo", "astro" };
            string[] suffissoide = new string[] { "archia", "cero", "cida", "cinesi", "comio", "crazia", "crono", "derma", "dromo", "elio", "fagia", "fago", "filia", "fobia", "fono", "fonia", "geno", "genia", "gene", "gonia", "grafia", "grafie", "gramma", "iatra", "lito", "lita", "lite", "logia", "machia", "mania", "manie", "manzia", "metro", "morfo", "opoli", "potamo", "scopia", "teca", "teche", "tomia", "tropo", "ttero", "urgia", "urgo", "voro" };

            string[] suffissi_avverbali = new string[] { "mente", "oni" };
            string[] suffissi_verbali = new string[] { "are", "arre", "arsi", "ere", "ersi", "orre", "orsi", "urre", "ursi", "ire", "irsi" };
            string[] suffissi_nominali = new string[] { "accio", "aggine", "aggio", "aglia", "aio", "ame", "ano", "anza", "asco", "astro", "ata", "ato", "azzo", "enza", "eria", "esco", "ese", "età", "etto", "ezza", "fero", "icciolo", "iere", "ino", "iolo", "ismo", "ista", "legio", "oide", "one", "osi", "ota", "oto", "otto", "tore", "tura", "uccio", "ucolo", "ume", "uto", "uzzo", "zione" };
            string[] suffissi_aggittivali = new string[] { "ale", "ambulo", "ario", "bile", "ese", "evole", "frago", "fraga", "fugo", "ico", "ica", "iche", "ici", "issimo", "issima", "issimi", "issime", "oso", "osa", "ose", "osi", "ota", "oto", "vago", "tivo", "torio", "mente", "abilmente" };
            public string[] allsuffix = new string[] { };
            public Suffix()
            {
                allsuffix = SetSuffix().ToArray();
            }
            List<string> SetSuffix()
            {
                List<string> suffissi = new List<string>();
                suffissi.AddRange(suffissi_agentivi_strumentali);
                suffissi.AddRange(suffissi_valutativi);
                suffissi.AddRange(suffissoide);
                suffissi.AddRange(suffissi_nominali);
                suffissi.AddRange(suffissi_verbali);
                suffissi.AddRange(suffissi_avverbali);
                suffissi.AddRange(suffissi_aggittivali);
                suffissi = suffissi.ToArray().Distinct().ToList();
                return suffissi;
            }
        }
        
    }

}
