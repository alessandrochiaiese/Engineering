using Language.NaturalProcessingLanguage.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Period
    {
        public string _Period { get; set; }
        public char _Point { get; set; }
        public string _Kind;

        public WordArray _Words_Per = new WordArray();
        public Period()
        {
            _Period = null;
            _Point = new char();
            _Kind = null;

        }
        public Period(string period, char point)
        {
            if (period.Contains("'") == true) period = period.Replace("'", "' ");
            if (period.Contains("(") == true) period = period.Replace("(", ",");
            if (period.Contains(")") == true) period = period.Replace(")", ",");
            if (period.Contains("-") == true) period = period.Replace("-", ", ");
            if (period.Contains(" , ") == true) { }
            else if (period.Contains(", ") == true) period = period.Replace(", ", " , ");
            else if (period.Contains(",") == true) period = period.Replace(",", " , ");
            _Period = period;
            _Point = point;

            string patPh = @"(?<phrase>[A-Za-zàèéìòù', ]*?)(?<del>[;:.?!])";                //= @"(?<conj>\s([Ee]|Ed|E|o|O)[\s:,.]|("+conj+@")|((\.|,|:)[ ]?))";
            Regex rxphr1 = new Regex(patPh, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection mtcphrs1 = rxphr1.Matches(_Period + _Point);

            foreach (Match mtcphr1 in mtcphrs1)
            {
                GroupCollection gphr1 = mtcphr1.Groups;
                string text = gphr1["phrase"].Value;
                string del = gphr1["del"].Value;
                int indel = gphr1["del"].Index;
                Console.WriteLine("\nPHRASE:{0}", text);
                Console.WriteLine("\nDEL:{0}", del);
                //Console.WriteLine("\nPHRASE:{0}\nDEL:{1}\nPOSITION:{2}", text, del, indel);

                if (text.StartsWith(" ") == true) text = text.Substring(1).Trim();
                if (text.EndsWith(" ") == true) text = text.Substring(0, text.Count() - 1).Trim();
                string[] splitword = text.Split(new char[] { ' ' });

                WordArray _Words_Phrase = new WordArray();
                foreach (string s in splitword)
                {
                    if (s != " " || s != null)
                    {
                        Word _Word = new Word(s);
                        _Words_Phrase.Add(_Word);
                    }
                }
                Sentence.Sentence sentence = new Sentence.Sentence();
                sentence = new Sentence.Sentence(_Words_Phrase);
                List<string> PresentConjuction = new List<string>();
                //Get1(sentence._CostituentArray, 0);
                Get(sentence._CostituentArray);

                foreach (Cost s in sentence._CostituentArray)
                {
                    if (s._Type == "CONJUCTION" && PresentConjuction.Contains(s._Sentence) == false) PresentConjuction.Add(s._Sentence);
                    Console.WriteLine("{0}: {1}", s._Type, s._Sentence);
                }
                PresentConjuction.Sort();
                int i = 0;

                //CostituentArray costituentArray = new CostituentArray();

                string typecostituent = null;
                do
                {

                    //var result = String.Join(" ", AnalyzeCostituent().ToArray());

                    //Console.WriteLine("{0}: {1}",typecostituent, result);
                    //Cost cost = new Cost();
                    //cost = new Cost(typecostituent, result);
                    //costituentArray.Add(cost);
                    i = i + 1;
                } while (i <= sentence._CostituentArray.Count);

                List<string> AnalyzeCostituent()
                {
                    List<string> _Costituent = null;
                    _Costituent = new List<string>();
                    try {
                        if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE") IsNounsCostituent();
                        else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE") IsPrepositionalsCostituent();
                        else if (sentence._CostituentArray[i]._Type == "VERB_PHRASE") IsVerbsCostituent();

                    } catch (NullReferenceException nre) { }

                    void IsNounsCostituent()
                    {
                        Console.WriteLine(sentence._CostituentArray[i]._Sentence);
                        i = i + 1;
                        if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE") IsNounsCostituent();
                    }
                    void IsPrepositionalsCostituent()
                    {
                        Console.WriteLine(sentence._CostituentArray[i]._Sentence);
                        i = i + 1;
                        if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE") IsPrepositionalsCostituent();
                        else if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE") IsNounsCostituent();
                    }
                    void IsVerbsCostituent()
                    {
                        Console.WriteLine(sentence._CostituentArray[i]._Sentence);
                        i = i + 1;
                        if (sentence._CostituentArray[i]._Type == "VERB_PHRASE") IsVerbsCostituent();
                    }
                    return _Costituent;
                }
                List<string> AnalyzeCostituent1()
                {
                    List<string> _Costituent = null;
                    _Costituent = new List<string>();
                    //Noun f = new Noun();
                    try
                    {
                        if ((sentence._CostituentArray[i]._Type == "NOUN_PHRASE") || (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE") ||
                           (sentence._CostituentArray[i]._Type == "ADVERB_PHRASE") || (sentence._CostituentArray[i]._Type == "VERB_PHRASE"))
                        {
                            if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE")
                            {
                                typecostituent = "SUBJECT";
                                //Console.WriteLine("\nSUBJECT");
                                List<string> builder = new List<string>();
                                builder.AddRange(IsNounPhrase());
                                _Costituent.AddRange(builder);
                            }
                            else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE")
                            {
                                typecostituent = "SUBJECT";
                                //Console.WriteLine("\nSUBJECT");
                                List<string> builder = new List<string>();
                                builder.AddRange(IsPrepositionalPhrase());
                                _Costituent.AddRange(builder);
                            }
                            else if (sentence._CostituentArray[i]._Type == "VERB_PHRASE")
                            {
                                typecostituent = "VERB_PREPOSITIONAL_PHRASE";
                                //Console.WriteLine("\nVERB_PREPOSITIONAL_PHRASE");
                                List<string> builder = new List<string>();
                                builder.AddRange(IsVerbPhrase());
                                _Costituent.AddRange(builder);
                            }
                            /*  else if (sentence._CostituentArray[i]._Type == "ADVERB_PHRASE")
                                  IsAdverbPhrase();*/
                            else { }
                        }
                        else i = i - 1;

                        i = i + 1;
                        if ((sentence._CostituentArray[i]._Type == "PRONOUN_PHRASE") || (sentence._CostituentArray[i]._Type == "CONJUCTION_PHRASE") ||
                           (sentence._CostituentArray[i]._Type == "COMMA"))
                        {
                            if (sentence._CostituentArray[i]._Type == "PRONOUN_PHRASE")
                            {
                                typecostituent = "SUBORDINANT";
                                //Console.WriteLine("\nSUBORDINANT");
                                List<string> builder = new List<string>();
                                //Console.Write(sentence._CostituentArray[i]._Sentence);
                                builder.Add(sentence._CostituentArray[i]._Sentence);
                                i = i + 1;
                                builder.AddRange(AnalyzeCostituent());
                                _Costituent.AddRange(builder);
                            }
                            else if (sentence._CostituentArray[i]._Type == "CONJUCTION_PHRASE")
                            {
                                typecostituent = "COORDINANT";
                                //Console.WriteLine("\nCOORDINANT");
                                List<string> builder = new List<string>();
                                //Console.Write(sentence._CostituentArray[i]._Sentence);
                                builder.Add(sentence._CostituentArray[i]._Sentence);
                                i = i + 1;
                                builder.AddRange(AnalyzeCostituent());
                                _Costituent.AddRange(builder);
                            }
                            else if (sentence._CostituentArray[i]._Type == "COMMA")
                            {
                                typecostituent = "COORDINANT";
                                //Console.WriteLine("\nCOORDINANT");
                                List<string> builder = new List<string>();
                                //Console.Write(sentence._CostituentArray[i]._Sentence);
                                builder.Add(sentence._CostituentArray[i]._Sentence);
                                i = i + 1;
                                builder.AddRange(AnalyzeCostituent());
                                _Costituent.AddRange(builder);
                            }
                            else { }
                        }
                        else i = i - 1;

                    }
                    catch (NullReferenceException nre) { }
                    return _Costituent;
                }

                #region WhatKindOfProposition
                List<string> IsNounPhrase()
                {
                    List<string> builder = new List<string>();
                    //Console.Write(" " + sentence._CostituentArray[i]._Sentence);
                    builder.Add(sentence._CostituentArray[i]._Sentence);
                    i = i + 1;
                    if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE")
                        builder.AddRange(IsNounPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE")
                        builder.AddRange(IsPrepositionalPhrase());

                    else if (sentence._CostituentArray[i]._Type == "ADVERB_PHRASE")
                        builder.AddRange(IsAdverbPhrase());

                    else if (sentence._CostituentArray[i]._Type == "CONJUCTION_PHRASE")
                        builder.AddRange(IsNounPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PRONOUN_PHRASE")
                        builder.AddRange(AnalyzeCostituent());

                    else if (sentence._CostituentArray[i]._Type == "COMMA")
                        builder.AddRange(IsNounPhrase());

                    else { i = i - 1; }
                    return builder;
                }
                List<string> IsPrepositionalPhrase()
                {
                    List<string> builder = new List<string>();
                    //Console.Write(" " + sentence._CostituentArray[i]._Sentence);
                    builder.Add(sentence._CostituentArray[i]._Sentence);
                    i = i + 1;
                    if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE")
                        builder.AddRange(IsNounPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE")
                        builder.AddRange(IsPrepositionalPhrase());

                    else if (sentence._CostituentArray[i]._Type == "ADVERB_PHRASE")
                        builder.AddRange(IsAdverbPhrase());

                    else if (sentence._CostituentArray[i]._Type == "CONJUCTION_PHRASE")
                        builder.AddRange(IsPrepositionalPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PRONOUN_PHRASE")
                        builder.AddRange(AnalyzeCostituent());

                    else if (sentence._CostituentArray[i]._Type == "COMMA")
                        builder.AddRange(IsPrepositionalPhrase());

                    else { i = i - 1; }

                    return builder;
                }
                List<string> IsAdverbPhrase()
                {
                    List<string> builder = new List<string>();
                    //Console.Write(" " + sentence._CostituentArray[i]._Sentence);
                    builder.Add(sentence._CostituentArray[i]._Sentence);
                    i = i + 1;
                    if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE")
                        builder.AddRange(IsNounPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE")
                        builder.AddRange(IsPrepositionalPhrase());

                    else { i = i - 1; }

                    return builder;
                }
                List<string> IsVerbPhrase()
                {
                    List<string> builder = new List<string>();
                    //Console.Write(" " + sentence._CostituentArray[i]._Sentence);
                    builder.Add(sentence._CostituentArray[i]._Sentence);
                    i = i + 1;
                    if (sentence._CostituentArray[i]._Type == "VERB_PHRASE")
                        builder.AddRange(IsVerbPhrase());

                    else if (sentence._CostituentArray[i]._Type == "NOUN_PHRASE")
                        builder.AddRange(IsNounPhrase());

                    else if (sentence._CostituentArray[i]._Type == "PREPOSITIONAL_PHRASE")
                        builder.AddRange(IsPrepositionalPhrase());

                    else { i = i - 1; }

                    return builder;
                }
                #endregion

                Console.WriteLine();
            }
            
            //_Kind = KindOfProposition();
            //Console.WriteLine("**********************"+_Kind);
            //WordFarm farm = new WordFarm(); int k = 0;
            //foreach (Word w in Period._Words)
            //{  farm[k] = w;
            //    k = k + 1;  }
        }
        public static List<Phrase> Get(CostituentArray csa)
        {
            List<Phrase> TreePhrase = new List<Phrase>();
            int numbverbs = 0;
            int v = 0;
            do
            {
                if (csa[v]._Type == "VERB_PHRASE")
                    numbverbs++;
                v++;
            } while (v <= csa.Count - 1);
            Console.WriteLine("Number of Verbs: " + numbverbs);
            int[] posverbs = new int[numbverbs];
            v = 0;
            int vv = 0;
            do
            {
                if (csa[v]._Type == "VERB_PHRASE")
                {
                    posverbs[vv] = v;
                    vv++;
                }
                v++;
            } while (v <= csa.Count - 1);
            foreach(int y in posverbs)
                Console.WriteLine("Position of Verbs: " + y);

            if (numbverbs == 1)
            {
                List<string> text = new List<string>();
                for (int y = 0; y <= csa.Count - 1; y++)
                    text.Add(csa[y]._Sentence);
                Console.WriteLine("The unique phrase is:" + text.Aggregate((a, b) => a + ' ' + b));
                TreePhrase.Add(new Phrase(csa));

            }
            else if (numbverbs > 1)
            {
                CostituentArray array = new CostituentArray();
                CostituentArray buffer = null;
                buffer = new CostituentArray();
                int indarr = 0;
                int start = 0;
                int position = -1;
                for (int i = 0; i <= posverbs.Length - 2; i++)
                {
                    //Console.WriteLine("v." + i);
                    for (int j = posverbs[i]; j <= posverbs[i + 1]; j++)
                    {
                        Verb verb = new Verb();

                        int pospronoun = -1;
                        int numbconj = 0;
                        int numbcomma = 0;
                        int startverb = posverbs[i];
                        int endverb = posverbs[i + 1];
                        if (j < posverbs[i + 1])
                        {
                            if (csa[j]._Type == "PRONOUN_PHRASE")
                            {
                                position = j;
                            }
                            else
                            {
                                int p = startverb;
                                do
                                {
                                    if (csa[p]._Type == "CONJUCTION_PHRASE")
                                        numbconj = numbconj + 1;
                                    else if (csa[p]._Type == "COMMA")
                                        numbcomma = numbcomma + 1;
                                    p++;
                                } while (p <= endverb);

                                if (numbcomma == 0 && numbconj == 0)
                                    while (csa[p]._Type == "PREPOSITIONAL_PHRASE" || csa[p]._Type == "NOUN_PHRASE") p++;

                                //__,__||__e__
                                else if ((numbcomma == 1 && numbconj == 0) || (numbcomma == 0 && numbconj == 1))
                                    while (csa[p]._Type == "COMMA" || csa[p]._Type == "CONJUCTION_PHRASE") p++;
                                //__,__,__e__,__
                                else if (numbcomma > 1 && numbconj == 1)
                                {
                                    while (csa[p]._Type == "CONJUCTION_PHRASE") p++;
                                    while (csa[p]._Type == "NOUN_PHRASE" || csa[p]._Type == "PREPOSITION_PHRASE") p++;
                                    if (csa[p + 1]._Type == "COMMA") p++;
                                }//__,__,__e__e__
                                else if (numbcomma > 1 && numbconj == 2)
                                {
                                    while (csa[p]._Type == "CONJUCTION_PHRASE") p++;
                                    while (csa[p]._Type == "NOUN_PHRASE" || csa[p]._Type == "PREPOSITION_PHRASE") p++;
                                    if (csa[p]._Type == "CONJUCTION_PHRASE") p++;
                                }
                                position = p - 2;

                            }
                        }
                        else if (j == posverbs[i + 1])
                        {
                            position = csa.Count - 1 + 2;
                        }

                        if (position != -1)
                        {
                            List<string> text = new List<string>();
                            bool IsDipendent = false;
                            Verb verbanalysy = new Verb();
                            for (int k = start; k <= position - 2; k++)
                            {
                                if (csa[k]._Type == "PRONOUN_PHRASE") IsDipendent = true;
                                else if(csa[k]._Type == "VERB_PHRASE")
                                {
                                    if (csa[k]._Sentence.Contains(" ") == true)
                                        foreach (string vc in csa[k]._Sentence.Split(' ')) { }
                                    else
                                    {
                                        verbanalysy = new Verb(csa[k]._Sentence);

                                        Console.WriteLine("{0} {1} {2} {3} {4} {5} {6}",
                                            verbanalysy._Verb, verbanalysy._Desinance_Conj, verbanalysy._Radix, verbanalysy._Infiniteverb, verbanalysy._Mood, verbanalysy._Temp, verbanalysy._Person);
                                        if (verbanalysy._Mood == 5)//gerund 5
                                           IsDipendent = true;
                                    }
                                }
                                buffer.Add(csa[k]);
                                text.Add(csa[k]._Sentence);
                            }
                            Cost cost = new Cost();
                            if (IsDipendent == true)
                                cost._Type = "DIPENDENT";
                            else cost._Type = "INDIPENDENT";
                            if (text.Count > 0)
                            {
                                cost._Sentence = text.Aggregate((a, b) => a + ' ' + b);
                                array[indarr] = cost;
                                indarr = indarr + 1;
                            }
                            /* Phrase phrase = new Phrase();
                            if (IsDipendent == true)
                            {
                                phrase = new Phrase(more);
                                TreePhrase.Add(phrase);
                            }
                            else { }*/
                            start = position;
                        }
                        else{ }
                    }
                }

                foreach (Cost c in array)
                {
                    Console.WriteLine("{0}: {1}", c._Type, c._Sentence);
                    if (c._Type == "INDIPENDENT")
                    { new Phrase(buffer); }
                    else if (c._Type == "DIPENDENT")
                    {
                    }
                }

                //for (int i = 0; i <= array.Count - 1; i++) { }

            }
            return TreePhrase;
        }
        public void SplitPhrase(string period, char point)
        {
            if (period.Contains("'") == true) period = period.Replace("'", "' ");
            _Period = period;
            _Point = point;

            string pronom = @"siccome|poichè|perchè|in quanto che|giacchè|dacchè|dal momento che|per via che|visto che|dato che|tanto che|in modo che|dopo che|prima che|intanto che|da che|nel modo che|ora che|ogni volta che|a condizione che|a patto che|che|come|affinchè|acciocchè|cosicchè|così|tanto|quando|finchè|fin quando|fintantoche|da quando|appena|non appena|ogni qual volta|mentre|anche se|anche quando|qualora|nonostante|benche|sebbene|come|se|qualora|purchè|laddove|mentre|quando|come|nel modo che|come|come se|il quale|la quale|i quali| le quali|cui|chi";
            string conjunction = @"anche|neanche|pure|però|pure|inoltre|ancora|perfino|altresì|nè|neppure|oppure|eppure|nemmeno|ovvero|eppure|altrimenti|ossia|invece|mentre|se non che|al contrario|per altro|ma|ma anche|tuttavia|anzì|sì|nonostante|nondimeno|bensì|piuttosto|ciò nonostante|dunque|perciò|quindi|pertanto|allora|per cui|cosicchè|inoltre|eppure|insomma|così|infatti|difatti|invero|cioè|vale a dire|in effetti|in realtà|e|ed|o|sia|ora|sia che|non solo|tanto|quanto|tale|quale|come";
            string patPh = @"(?<conj>\s(" + conjunction + '|' + pronom + @")[^\w]|([,.?!:;]))";                //= @"(?<conj>\s([Ee]|Ed|E|o|O)[\s:,.]|("+conj+@")|((\.|,|:)[ ]?))";
            Regex rxphr1 = new Regex(patPh, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection mtcphrs1 = rxphr1.Matches(_Period + _Point);

            int n = 0;
            WordArray _Words_Period = new WordArray();
            int start = 0;

            foreach (Match mtcphr1 in mtcphrs1)
            {
                GroupCollection gphr1 = mtcphr1.Groups;
                string conj = gphr1["conj"].Value;
                int indconj = gphr1["conj"].Index;
                string phrase = period.Substring(start, indconj - start).TrimEnd();
                Console.WriteLine("\nPHRASE:{0}\nCONJ:{1}\nPOSITION:{2}", phrase, conj, indconj);


                string[] splitword = phrase.Split(new char[] { ' ' });

                int m = 0;
                WordArray _Words_Phrase = new WordArray();
                foreach (string s in splitword)
                {
                    if (s != " " || s != null)
                    {
                        Word _Word = new Word(s);
                        _Words_Phrase[m] = _Word;
                        //_Words_Period[n] = _Word;
                        n = n + 1;
                        m = m + 1;
                    }
                }
                Sentence.Sentence sentence = new Sentence.Sentence();
                sentence = new Sentence.Sentence(_Words_Phrase);
                /*CostituentArray ccc = CostituentArray.OrderBySimilar(sentence._CostituentArray);
                for (int jk=0;jk<=ccc.Count;jk++)
                {
                    Console.WriteLine("*"+ccc[jk]._Type+": "+ccc[jk]._Sentence );
                }*/
                start = indconj + conj.Count();
            }


            //_Kind = KindOfProposition();
            //Console.WriteLine("**********************"+_Kind);
            //WordFarm farm = new WordFarm(); int k = 0;

            //foreach (Word w in Period._Words)
            //{
            //    farm[k] = w;
            //    k = k + 1;
            //}

        }

        public override string ToString()
        {
            return _Period + _Point;
        }
        

        // take first conjuction and add in list
        // for any element in list add secondary (subordinata)
        // Congiunzioni Coordinanti
        public Dictionary<string, string[]> Linker = new Dictionary<string, string[]>
        {
            {"copulativa_postiva", new string[]{"a","anche", "pure","inoltre","ancora", "perfino", "altresì"} },
            {"copulativa_negativa", new string[]{"nè","neanche", "neppure", "nemmeno"} },
            {"disgiuntive", new string[]{ "o", "oppure", "altrimenti", "ovvero", "ossia" } },
            {"avversative", new string[]{ "invece", "mentre", "se non che", "al contrario", "per altro", "ma", "tuttavia", "però", "pure", "eppure", "anzì", "sì", "nonostante", "nondimeno", "bensì", "piuttosto", "ciò nonostante" } },
            {"conclusive", new string[]{"dunque","perciò", "quindi", "pertanto", "allora", "per cui", "cosicchè", "inoltre", "eppure", "insomma", "così" } },
            {"dichiarative", new string[]{"infatti","difatti", "invero","cioè","ossia","ovvero","vale a dire", "in effetti", "in realtà"} },
            {"correlative_iterate", new string[]{"e","o","nè","sia","ora", "sia che"} },
            {"correllativa_variabile", new string[]{"non solo ... ma anche","tanto ... quanto", "tale ... quale", "così ... come", "come ... così"} }
        };
        public static List<string> GetAllConjunction(Dictionary<string, string[]> linker)
        {

            List<string> result = new List<string>() { };

            foreach (KeyValuePair<string, string[]> t in linker)
            {
                foreach (string e in t.Value)
                {
                    result.Add(e);
                }
            }
            return result;
        }
        public static string GetKey(Dictionary<string, string[]> linker, string cong)
        {
            string result = null;
            foreach (string[] value in linker.Values)
                if (value.Contains(cong) == true)
                { }
            return result;
        }


        public string KindOfProposition()
        {
            if (IsSimple() == true) return string.Format("Proposizione Semplice");
            else if (IsComplex() == true) return string.Format("Proposizione Complessa");
            else if (IsComposed() == true) return string.Format("Proposizione Composta");
            else return null;
        }
        public bool IsSimple()
        {
            int nub_verb = 0;
            foreach (Word w in _Words_Per)
            {
                //function find verbprase on sentences ? suppose
                if (w._Morpho.Contains(" v.") == true)
                {
                    nub_verb = nub_verb + 1;
                }
            }
            if (nub_verb == 1)
                return true;
            else return false;
        }
        public bool IsComplex()
        {
            int nub_pron = 0;
            foreach (Word w in _Words_Per)
            {
                //function find numb 1 principale piu subodinate on sentences ? suppose
                if (w._Morpho.Contains(" pron.") == true && w._Morpho.Contains(" cong.") == false)
                {
                    nub_pron = nub_pron + 1;
                }
            }
            if (nub_pron > 1)
                return true;
            else return false;
        }
        public bool IsComposed()
        {
            int nub_conj = 0;
            if (this.IsComplex() == true)
                foreach (Word w in _Words_Per)
                {
                    //function find numb 1 principale&coordinate piu subodinate  on sentences ? suppose
                    if (w._Morpho.Contains(" cong.") == true)
                    {
                        nub_conj = nub_conj + 1;
                    }
                }
            if (nub_conj > 1)
                return true;
            else return false;
        }


    }
}
