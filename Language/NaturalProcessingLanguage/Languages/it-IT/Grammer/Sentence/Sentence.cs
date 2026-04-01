using Statistical.Metrics.Distance;
using Language.MarkupLanguage;
using Language.NaturalProcessingLanguage.Languages;
using Language.NaturalProcessingLanguage.Languages.it_IT;
using Language.NaturalProcessingLanguage.Processing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    /// <summary>
    /// Sentence            S
    /// Noun Phrase         NP      O
    /// Determinier         DET     *
    /// Adjective           ADJ     *
    /// Adjectivies         ADJS    
    /// Noun                NOUN    *
    /// Verb Phrase         VP      O
    /// Verb                VERB    *
    /// Preposition         PREP    *
    /// Preposition phrase  PP      O
    /// Preposition phrases PPS
    /// </summary>

    public class Cost
    {
        public string _Type { get; set; }
        public string _Sentence{ get; set; }

        public Cost()
        {
            _Type = null;
            _Sentence = null;
        }
        public Cost(string type, string sentence)
        {
            _Type = type;
            _Sentence = sentence;
        }
    }
    public class CostituentArray : IEnumerable
    {
        // Holds list of Sentence

        private List<Cost> costituentList = new List<Cost>();
        
        public CostituentArray() { }
        public CostituentArray(List<Cost> cost)
        {
           this.costituentList = cost;
        }

        // Indexer for SentenceArray created with this[]
        public Cost this[int index]
        {
            get
            {
                try
                {
                    return (Cost)costituentList[index];
                }
                catch (ArgumentOutOfRangeException e)  // CS0168
                {
                    return null;
                }
            }
            set { costituentList.Insert(index, value); }
        }

        // Returns the number of values in the collection
        public int Count => costituentList.Count;
        //AddWord in new instance
        public void Add(Cost cost)
        {
            costituentList.Add(cost);
        }
        public static CostituentArray OrderBySimilar(CostituentArray list)
        {
            CostituentArray outputlist = new CostituentArray();
            int i = 0;
            do {
                int j = i;
                outputlist.Add(list.costituentList[j]);
                if (list.costituentList != null)
                do {
                    if (list.costituentList[j]._Type == list.costituentList[j + 1]._Type)
                    {
                        outputlist.Add(list.costituentList[j + 1]);
                    }
                    j++;
                } while (list.costituentList[j]._Type != list.costituentList[j + 1]._Type);
                i++;
            } while (i<=outputlist.Count);
            return outputlist;
        }
        // Returns an enumerator that is used to iterate through the collection
        IEnumerator IEnumerable.GetEnumerator()
        {
            return costituentList.GetEnumerator();
        }
        
    }
    
    public class Sentence
    {
        #region LoadVocabulary
        public List<string> _Art = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Art");
        public List<string> _Prep_Art = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Prep_Art");
        public List<string> _Prep_Simpl = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Prep_Sempl");
        public List<string> _Pron = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Pronoun");
        public List<string> _Pron_Pers = new List<string>() { "io", "tu", "egli", "lui", "lei", "ella", "noi", "voi", "essi", "loro" };
        public List<string> _Pron_Part = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Pronoun_Particle");
        public List<string> _Adverb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Adverb");
        public List<string> _Verb_Inf = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf");
        public string[] Verb_Inf = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\InfiniteVerb.txt");
        public List<string> _Verb_Part = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part");
        public List<string> _Conj = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Conj");
        public List<string> _Adj = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Adj");
        public List<string> _Noun = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Noun");
        public string essere = "essere/sono,sei,è,siamo,siete,sono;ero,eri,era,eravamo,eravate,erano;fui,fosti,fù,fummo,foste,furono;sarò,sarai,sarà,saremo,sarete,saranno/sia,sia,sia,siamo,siate,siano;fossi,fossi,fosse,fossimo,foste,fossero/sarei,saresti,sarebbe,saremmo,sareste,sarebbero/sii,sia,siamo,siate,siano/essendo/essente;stato/";
        public string avere = "avere/ho,hai,ha,abbiamo,avete,hanno;avevo,avevi,aveva,avevamo,avevate,avevano;ebbi,avesti,ebbe,avemmo,aveste,ebbero;avrò,avrai,avrà,avremo,avrete,avranno/abbia,abbia,abbia,abbiamo,abbiate,abbiano; avessi,avessi,avesse,avessimo,aveste,avessero/avrei,avresti,avrebbe,avremmo,avreste,avrebbero/abbi,abbia,abbiamo,abbiate,abbiano/avendo/avente;avuto/";
        #endregion

        public double Score { get; set; }
        public bool Selected { get; set; }
        public int WordCount { get; set; }
        public string OriginalSentence { get; set; }
        
        public string _Sentence { get; set; }
        public WordArray _WordArray { get; set; }
        public CostituentArray _CostituentArray { get;  }
        public string _Kind { get; }
        public List<Word> Words { get; set; }

        public WordArray _WordFarm { get; set; }
        public NounPhrase _NounPhrase { get; set; }
        public VerbPhrase_PrepositionalPhrases[] _VerbPhrase_PrepositionalPhrases { get; set; }

        public Sentence()
        {
            _Verb_Inf.AddRange(Verb_Inf);
            _Verb_Inf = _Verb_Inf.Distinct().ToList();

            _Kind = null;
            _Sentence = null;
            _CostituentArray = new CostituentArray();
            Words = new List<Word>();
            Selected = false;
            _NounPhrase = new NounPhrase();
            _VerbPhrase_PrepositionalPhrases = new VerbPhrase_PrepositionalPhrases[] { };
        }
        public Sentence(string phrase) {
            if (phrase.Contains("'") == true) phrase = phrase.Replace("'", "' ");
            if (phrase.Contains("(") == true) phrase = phrase.Replace("(", ",");
            if (phrase.Contains(")") == true) phrase = phrase.Replace(")", ",");
            if (phrase.Contains("-") == true) phrase = phrase.Replace("-", ", ");
            if (phrase.Contains(" , ") == true) { }
            else if (phrase.Contains(", ") == true) phrase = phrase.Replace(", ", " , ");
            else if (phrase.Contains(",") == true) phrase = phrase.Replace(",", " , ");
            if (phrase.EndsWith(".") == false || phrase.EndsWith("?") == false || phrase.EndsWith("!") == false) { phrase.Insert(phrase.Count()+1,"."); }
            _Sentence = phrase;
            string patPh = @"(?<phrase>[A-Za-zàèéìòù', ]*?)(?<del>[;:.?!])";                //= @"(?<conj>\s([Ee]|Ed|E|o|O)[\s:,.]|("+conj+@")|((\.|,|:)[ ]?))";
            Regex rxphr1 = new Regex(patPh, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection mtcphrs1 = rxphr1.Matches(phrase);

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
            }
        }
        public Sentence(WordArray wds)
        {
            _WordArray = wds;
            int i = 0;
            CostituentArray costituentArray = new CostituentArray();
            do
            {
                int indexcostituent = 0;
                try
                {

                    string typecostituent = null;
                    List<string> _Costituent = null;
                    _Costituent = new List<string>();

                    #region IFIs?
                    if (_Noun.Contains(wds[i]._Lemma) == true || _Art.Contains(wds[i]._Lemma) == true
                         || _Adj.Contains(wds[i]._Lemma) == true && _Prep_Simpl.Contains(wds[i]._Lemma) == false && _Adverb.Contains(wds[i + 1]._Lemma) == false)
                    {
                        // Console.WriteLine("NOUN PHRASE: ");
                        List<string> builder = new List<string>();
                        typecostituent = "NOUN_PHRASE";
                        builder.AddRange(IsNounPhrase());
                        _Costituent.AddRange(builder);
                    }

                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true || _Prep_Art.Contains(wds[i]._Lemma) == true)
                    {
                        //Console.WriteLine("PREPOSITIONAL PHRASE: ");
                        List<string> builder = new List<string>();
                        typecostituent = "PREPOSITIONAL_PHRASE";
                        builder.AddRange(IsPropositionalPhrase());
                        _Costituent.AddRange(builder);
                    }

                    else if (wds[i]._Lemma.Contains(",") == true)
                    {
                        //Console.WriteLine("COMMA: ");
                        typecostituent = "COMMA";
                        _Costituent.Add(",");
                    }

                    else if (_Conj.Contains(wds[i]._Lemma) == true ||
                        (_Adverb.Contains(wds[i]._Lemma) == true && (_Conj.Contains(wds[i + 1]._Lemma) == true || _Pron.Contains(wds[i + 1]._Lemma) == true)))
                    {
                        //Console.WriteLine("CONJUCTION PHRASE: ");
                        List<string> builder = new List<string>();
                        typecostituent = "CONJUCTION_PHRASE";
                        builder.AddRange(IsConjuctionPhrase());
                        _Costituent.AddRange(builder);
                    }

                    else if (_Adverb.Contains(wds[i]._Lemma) == true)
                    {
                        //Console.WriteLine("ADVERB PHRASE: ");
                        List<string> builder = new List<string>();
                        typecostituent = "ADVERB_PHRASE";
                        builder.AddRange(IsAdverbPhrase());
                        _Costituent.AddRange(builder);
                    }

                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true)
                    {
                        string pron_part = wds[i]._Lemma;
                        List<string> builder = new List<string>();
                        builder.Add(wds[i]._Lemma);
                        i = i + 1;
                        if (wds[i]._Lemma != null || wds[i]._FullMorpho == null || wds[i]._Lemma != "" || wds[i]._FullMorpho == "")
                        {
                            Verb verb = new Verb(wds[i]._Lemma);
                            AddMissedWord();
                            if (essere.Contains(wds[i]._Lemma) == true || avere.Contains(wds[i]._Lemma) == true)
                            {
                                //Console.WriteLine("VERB PHRASE: ");
                                typecostituent = "VERB_PHRASE";
                                //Console.Write(pron_part);
                                builder.AddRange(IsAusiliarVerb());
                            }
                            else if ( verb != null)
                            {
                                // Console.Write("VERB PHRASE: ");
                                typecostituent = "VERB_PHRASE";
                                // Console.Write(pron_part);
                                //Console.Write(wds[i]._Lemma);//coniugato
                                builder.Add(wds[i]._Lemma);

                                i = i + 1;
                                if (verb != null)
                                {
                                    typecostituent = "VERB_PHRASE";
                                    builder.Add(wds[i]._Lemma);

                                }
                                else i = i - 1;


                            }
                        }
                        else
                        {
                        }
                        _Costituent.AddRange(builder);
                    }

                    else if (_Pron.Contains(wds[i]._Lemma) == true)
                    {
                        //Console.WriteLine("PRONOUN PHRASE: ");
                        List<string> builder = new List<string>();
                        typecostituent = "PRONOUN_PHRASE";
                        builder.AddRange(IsPronounPhrase());
                        _Costituent.AddRange(builder);
                    }

                    else if (wds[i]._Lemma != null || wds[i]._FullMorpho == null || wds[i]._Lemma != "" || wds[i]._FullMorpho == "")
                    {
                        List<string> builder = new List<string>();
                        AddMissedWord();
                        Verb verb = new Verb(wds[i]._Lemma);
                        if (essere.Contains(wds[i]._Lemma) == true || avere.Contains(wds[i]._Lemma) == true)
                        {
                            //Console.WriteLine("\nVERB PHRASE: ");
                            typecostituent = "VERB_PHRASE";
                            builder.AddRange(IsAusiliarVerb());
                            _Costituent.AddRange(builder);
                        }
                        else if ( verb != null)
                        {
                            //Console.WriteLine("\nVERB PHRASE: ");
                            typecostituent = "VERB_PHRASE";
                            //Console.Write(wds[i]._Lemma);//coniugato
                            builder.Add(wds[i]._Lemma);
                            _Costituent.AddRange(builder);
                        }
                    }

                    else if (wds[i]._Lemma == null || wds[i]._FullMorpho == null || wds[i]._Lemma == "" || wds[i]._FullMorpho == "") { }

                    else { }
                    #endregion

                    var result = String.Join(" ", _Costituent.ToArray());
                    //Console.WriteLine("{0}: {1}",typecostituent, result);
                    Cost cost = new Cost();
                    cost = new Cost(typecostituent, result);
                    costituentArray.Add(cost);

                    i = i + 1;
                }
                catch (NullReferenceException nre) { }

                //Console.WriteLine();
            } while (i <= wds.Count - 1);
            _CostituentArray = costituentArray;
            _Kind = KindOfProposition();

            void AddMissedWord()
            {

                string pathmissingword = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\MissingWord.txt";
                string[] lines = System.IO.File.ReadAllLines(pathmissingword);
                if (lines.Contains(wds[i]._Lemma) == true)
                { }
                else
                {
                    using (System.IO.StreamWriter sw = System.IO.File.AppendText(pathmissingword))
                    {
                        sw.WriteLine(wds[i]._Lemma);
                    }
                }
            }

            List<string> IsAdverbPhrase()
            {
                WordArray _WordArray = null;
                List<string> builder = new List<string>();
                //  Console.Write(wds[i]._Lemma);
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                try
                {

                    if (_Conj.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsConjuctionPhrase());

                    else if (_Pron.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsPronounPhrase());

                    else if (_Adverb.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsAdverbPhrase());
                    else { i = i - 1; }
                }
                catch (NullReferenceException nre) { }
                return builder;
            }
            List<string> IsPronounPhrase()
            {
                List<string> builder = new List<string>();
                // Console.Write(wds[i]._Lemma);
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                try
                {
                    if (_Pron.Contains(wds[i]._Lemma) == true)
                        builder.AddRange(IsPronounPhrase());

                    else if (_Adverb.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsAdverbPhrase());

                    else { i = i - 1; }

                }
                catch (NullReferenceException nre) { }
                return builder;
            }
            List<string> IsConjuctionPhrase()
            {
                List<string> builder = new List<string>();
                //  Console.Write( wds[i]._Lemma);
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                try
                {

                    if (_Conj.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsConjuctionPhrase());

                    else if (_Pron.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i]._Lemma) == false)
                        builder.AddRange(IsPronounPhrase());
                    else { i = i - 1; }
                }
                catch (NullReferenceException nre) { }
                return builder;
            }

            List<string> IsPropositionalPhrase()
            {
                List<string> Vocab = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Word");
                List<string> builder = new List<string>();
                // Console.Write(wds[i]._Lemma);
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                if (_Noun.Contains(wds[i]._Lemma) == true)
                    builder.AddRange(IsNounPhrase());
                else if (_Adj.Contains(wds[i]._Lemma) == true)
                    builder.AddRange(IsAdjNoun());
                else if (_Verb_Inf.Contains(wds[i]._Lemma) == true)
                {
                    //Console.Write(wds[i]._Lemma);
                    builder.Add(wds[i]._Lemma);
                    i = i + 1;
                }
                else if (Vocab.Contains(wds[i]._Lemma) != true)//**********ATTENCTION
                {
                    //Console.Write(wds[i]._Lemma);
                    builder.Add(wds[i]._Lemma);
                    i = i + 1;
                }
                return builder;
            }
            List<string> IsNounPhrase()
            {
                List<string> builder = new List<string>();
                if (_Art.Contains(wds[i]._Lemma) == true && _Prep_Simpl.Contains(wds[i]._Lemma) == false)
                    builder.AddRange(IsAdjNoun());

                else builder.AddRange(IsAdjNoun());
                return builder;
            }
            List<string> IsAdjNoun()
            {
                List<string> builder = new List<string>();
                // Console.Write(wds[i]._Lemma);
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                try
                {
                    if (_Noun.Contains(wds[i]._Lemma) == true && wds[i]._FullMorpho.Contains(" art.") == false && wds[i]._FullMorpho.Contains(" prep.") == false)
                        builder.AddRange(IsAdjNoun());

                    else if (wds[i]._FullMorpho.Contains(" part.") == true)
                        builder.AddRange(IsAdjNoun());

                    else if (_Adj.Contains(wds[i]._Lemma) == true)
                        builder.AddRange(IsAdjNoun());
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true)
                        i = i - 1;

                    else { i = i - 1; }
                }
                catch (NullReferenceException nre) { }
                return builder;
            }


            List<string> IsAusiliarVerb()
            {
                List<string> builder = new List<string>();
                // Console.Write(wds[i]._Lemma);//sono
                builder.Add(wds[i]._Lemma);
                i = i + 1;
                if (essere.Contains(wds[i]._Lemma) == true || avere.Contains(wds[i]._Lemma) == true)
                    builder.AddRange(IsAusiliarVerb());//stato

                else if ((wds[i]._FullMorpho == null || wds[i]._FullMorpho == "") && IsAVerb() == true)
                {
                    // Console.Write(wds[i]._Lemma);//participio passato
                    builder.Add(wds[i]._Lemma);
                }
                else if (_Verb_Part.Contains(wds[i]._Lemma) == true)
                {
                    //Console.Write(wds[i]._Lemma);//participio passato
                    builder.Add(wds[i]._Lemma);
                }
                else if (_Adj.Contains(wds[i]._Lemma) == true)
                    builder.AddRange(IsAdjNoun());

                else { i = i - 1; }
                return builder;
            }
            bool IsAVerb()//verb is infinite
            {
                //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
                //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
                // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
                //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

                bool isA = false;
                List<string> simiList = new List<string>();
                foreach (string s in System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\ConjugationVerbsDesin.txt"))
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

                            if (wds[i]._Lemma.EndsWith(part) == true)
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

                string radix = wds[i]._Lemma.Substring(0, wds[i]._Lemma.Count() - maxsim.Count()).Trim();

                string[] VerbInfinite = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\InfiniteVerb.txt");
                foreach (string s in VerbInfinite)
                    if (s.Contains(radix) == true)
                    {
                        isA = true;
                    }
                if (isA == true)
                {
                    string fullverb = radix + maxsim;
                    if ((fullverb == wds[i]._Lemma) || (Cleaning.RemoveAccents(fullverb) == Cleaning.RemoveAccents(wds[i]._Lemma)))
                    { }
                    else isA = false;
                }
                return isA;

            }


            #region IsAVerb

            bool IsAVerb1()//verb is infinite
            {
                //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
                //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
                // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
                //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

                bool isA = false;
                List<string> simiList = new List<string>();
                foreach (string s in File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\ConjugationVerbsDesin.txt"))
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
                                splitcomm(splitted[l]);//desinenza infinito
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
                            if (wds[i]._Lemma.EndsWith(part) == true)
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
                        l = l + 1;
                    }
                    while (l <= splitted.Count() || isA == true);
                    /*
                    string[] splitted = s.Split('/');
                    if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                        simiList.Add(splitted[0]);//desinenza infinito
                    else if (wds[i]._Lemma.EndsWith(splitted[6]) == true)
                        simiList.Add(splitted[6]);//desinenza gerundio
                    else
                    {
                        string[] splitted1 = splitted[1].Split(';');//INDICATIVO
                        foreach (string s1 in splitted1)
                        {
                            string[] splitted4 = s1.Split(',');
                            foreach (string s2 in splitted4)
                                if (wds[i]._Lemma.EndsWith(s2) == true)
                                    simiList.Add(s2);//desinenza indicativo
                        }
                        string[] splitted2 = splitted[2].Split(';');//CONGIUNTIVO
                        foreach (string s1 in splitted2)
                        {
                            string[] splitted4 = s1.Split(',');
                            foreach (string s2 in splitted4)
                                if (wds[i]._Lemma.EndsWith(s2) == true)
                                    simiList.Add(s2);//desinenza congiuntivo
                        }
                        string[] splitted3 = splitted[7].Split(';');//PARTICIPIO
                        if (wds[i]._Lemma.EndsWith(splitted3[0]) == true)
                            simiList.Add(splitted3[0]);//desinenza part presente
                        else if (splitted3[1].Contains("-") == true)
                        {
                            string[] splitted4 = splitted3[1].Split('-');
                            foreach (string s2 in splitted4)
                                if (wds[i]._Lemma.EndsWith(s2) == true)
                                    simiList.Add(s2);//desinenza part passato
                        }
                        else if (wds[i]._Lemma.EndsWith(splitted3[1]) == true)
                            simiList.Add(splitted3[1]);//desinenza part passato

                    }*/



                    /*if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                            simiList.Add(splitted[0]);
                        else
                            foreach (string s1 in splitted)
                            {
                                if (s1.Contains(";") == true)
                                {
                                    string[] splitted1 = s1.Split(';');
                                    foreach (string s2 in splitted1)
                                    {
                                        if (s2.Contains("-") == true)
                                        {
                                            string[] splitted2 = s2.Split('-');
                                            foreach (string s3 in splitted2)
                                                if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                    simiList.Add(s3);
                                        }
                                        else
                                        if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                            simiList.Add(s2);
                                    }
                                }
                                else if (s1.Contains(",") == true)
                                {
                                    string[] splitted1 = s1.Split(',');
                                    foreach (string s2 in splitted1)
                                    {
                                        if (s2.Contains("-") == true)
                                        {
                                            string[] splitted2 = s2.Split('-');
                                            foreach (string s3 in splitted2)
                                                if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                    simiList.Add(s3);
                                        }
                                        else
                                            if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                            simiList.Add(s2);
                                    }
                                }
                                else
                                if (wds[i]._Lemma.EndsWith(s1) == true)//infinito,gerundio
                                    simiList.Add(s1);
                            }*/
                }
                string maxsim = "";
                foreach (string s in simiList)
                    if (s.Count() > maxsim.Count()) maxsim = s;

                string radix = wds[i]._Lemma.Substring(0, wds[i]._Lemma.Count() - maxsim.Count()).Trim();

                string[] VerbInfinite = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\InfiniteVerb.txt");
                foreach (string s in VerbInfinite)
                    if (s.Contains(radix) == true)
                    {
                        isA = true;
                    }
                if (isA == true)
                {
                    string fullverb = radix + maxsim;
                    if ((fullverb == wds[i]._Lemma) || (Cleaning.RemoveAccents(fullverb) == Cleaning.RemoveAccents(wds[i]._Lemma)))
                    { }
                    else isA = false;
                }
                return isA;
                /*
                string[] l = new string[] { "are", "ere", "ire", "rre" };
                string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
                string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
                string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

                string verb = wds[i]._Lemma;

                int y = 6;

                do
                {
                    if (VerbInfinite[k].Length > y)
                    {
                        string radix = verb.Substring(VerbInfinite[k].Length - y).Trim();
                        string desin = verb.Substring(radix.Length).Trim();

                        if (l3.Contains(radix) == true)
                        { }
                        else if (l2.Contains(radix) == true)
                        { }
                        else if (l1.Contains(radix) == true)
                        { }
                        else if (l.Contains(radix) == true)
                        { }
                        else { }
                    }

                    y = y - 1;
                }
                while (y <= 3);*/

            }

            void IsVerbPhrase1()
            {
                //Il Verbo:
                // XmlNode Conjugition Verb
                // Ausiliare, Regolare o Irregolare?
                // Coniugazione, Modo, Tempo, Persona ?
                // Transitivo, Intransitivo o Riflessivo?
                // Parole invariabili e monosillabe "mi", "ti", "si", "ci", "vi", seguite dalle forme atone "lo", "la", "li", "le", "ne"


                List<string> Ausiliars = new List<string> { "essere", "avere" };

                List<string> Serviles = new List<string> { "volere", "dovere", "potere", "sapere", "preferire", };

                List<string> Regulars = new List<string>() { "are", "ere", "ire" };
                List<string> Irregulars = new List<string>()
                {
                    "andare", "avere",
                    "bere",
                    "cercare", "cuocere",
                    "dare", "dimenticare", "dire", "dovere",
                    "essere",
                    "fare", "finire",
                    "giocare",
                    "morire",
                    "nevicare",
                    "pagare", "piacere", "piovere", "potere", "preferire",
                    "rimanere",
                    "salire", "sapere", "spegnere", "stare",
                    "uscire",
                    "venire", "volere"
                };
                List<string> IrregularsMod = Irregulars.Except(Ausiliars).ToList();
                IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

                List<string> AllInfiniteVerb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Except(Irregulars).ToList();
                List<string> AllInfiniteVerbMod = AllInfiniteVerb.Where(x => x.EndsWith("re") == true).ToList();
                IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

                while (wds[i]._FullMorpho == null)
                {
                    if (AllInfiniteVerbMod.Where(x => Levenshtein.Measure(x, wds[i]._Lemma) == 0).First() != null)
                    {
                        if (IsRegular() == true)
                        {
                            Console.Write(" " + wds[i]._Lemma);
                        }
                    }
                    else if (Serviles.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
                    {//dovevo
                        if (IsServil() == true)
                        {
                            Console.Write(" " + wds[i]._Lemma);
                            i = i + 1;
                            if (Serviles.Contains(wds[i]._Lemma) == true)
                            {// saper
                                Console.Write(" " + wds[i]._Lemma);
                                i = i + 1;
                                if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Contains(wds[i]._Lemma) == true)
                                {// mangiare
                                    Console.Write(" " + wds[i]._Lemma);
                                    i = i + 1;
                                }
                            }
                        }
                    }
                    else if (Ausiliars.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
                    {//sono ho
                        if (IsAusiliar() == true)
                        {
                            Console.Write(" " + wds[i]._Lemma);
                            i = i + 1;
                            if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(wds[i]._Lemma) == true)
                            {//stato avuto mangiato
                                Console.Write(" " + wds[i]._Lemma);
                                i = i + 1;
                                if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(wds[i]._Lemma) == true)
                                {//mangiato
                                    Console.Write(" " + wds[i]._Lemma);
                                    i = i + 1;
                                }

                            }
                            else { }
                        }
                    }
                    else { }

                };

                bool IsRegular()
                {
                    string verbradix = AllInfiniteVerbMod.Where(x => Levenshtein.Measure(x, wds[i]._Lemma) == 0).First();
                    string verbdesin = verbradix.Substring(verbradix.Count()).Trim();
                    string verbinf = AllInfiniteVerb.Where(x => Levenshtein.Measure(x, verbradix) == 0).First();
                    string conj = verbinf.Substring(verbinf.Count() - 3).Trim();

                    if (Conjugation(conj, verbdesin) != null) return true;
                    else return false;

                }
                bool IsAusiliar()
                {
                    if (Conjugation("essere", wds[i]._Lemma) != null) return true;
                    else if (Conjugation("avere", wds[i]._Lemma) != null) return true;
                    else return false;
                }
                bool IsServil()
                {
                    bool found = false;
                    foreach (string servile in Serviles)
                        if (Conjugation(servile, wds[i]._Lemma) != null) found = true;
                    return found;
                }
                // necessary get path about value attribute  

                XmlNode Conjugation(string vinf, string v)
                {
                    var parent = System.IO.Directory.GetParent(Environment.CurrentDirectory);
                    var cpath = parent.Parent.FullName + "\\ConjugationVerb.xml";
                    eXtensibleMarkupLanguage xtensible = new eXtensibleMarkupLanguage(cpath);

                    XmlNode result = null;
                    var node = eXtensibleMarkupLanguage.FindNodeOfBy(xtensible._XmlDocument, "coniug", "type", vinf);
                    var elem = node.SelectNodes("//vc");
                    foreach (XmlNode x in elem)
                        if (x.InnerText == v) result = x.Clone();

                    return result;
                }
            }
            void IsVerbPhrase2()
            {
                Console.Write(" " + wds[i]._Lemma);
                i = i + 1;
                if (wds[i]._FullMorpho.Contains(" v.") == true)
                    IsVerbPhrase2();

                else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true)
                    IsVerbPhrase2();

                else IsAdjNoun();
            }
            #endregion
        }
        /*
        public Sentence(WordArray far)
        {
            _WordFarm = far;
            GetSentence(_WordFarm);
        }*/

        

        #region Kind_Proposition
        public string KindOfProposition()
        {
            string kind = null;
            if (IsSimple() == 1) kind = string.Format("SIMPLE_PROPOSITION");
            else if (IsSimple() > 1)
            {
                if (IsComplex() == true) kind = string.Format("COMPLEX_PROPOSITION");
                else if (IsComposed() == true) kind = string.Format("COMPOST_PROPOSITION");

            }
            else { }
            return kind;
        }
        public int IsSimple()
        {
            int h = 0;
            foreach (Cost c in _CostituentArray)
            {
                //function find verbprase on sentences ? suppose
                if (c._Type=="VERB_PHRASE")
                {
                    h++;
                }
            }
            return h;
        }
        public bool IsComplex()
        {
            bool found = false;
            foreach (Cost c in _CostituentArray)
            {
                //function find numb 1 principale piu subodinate on sentences ? suppose
                if (c._Type == "PRONOUN_PHRASE")
                {
                    found = true;
                }
            }
            return found;
        }
        public bool IsComposed()
        {
            bool found = false;
            if (IsComplex() == true)
                foreach (Cost c in _CostituentArray)
                {
                    //function find numb 1 principale&coordinate piu subodinate  on sentences ? suppose
                    if (c._Type == "CONJUCTION_PHRASE")
                    {
                        found = true;
                    }
                }
            return found;
        }
        #endregion

      
        //it could work fine also for all word all list where is in and only after verify logic structure 
        public void GetSentence1(WordArray wds)
        {
            int i = 0;
            do
            {
                //Verb_Prepositional_Noun_Phrase _VerbPrepositionalPhrase = new Verb_Prepositional_Noun_Phrase();
                Prepositional_Phrase _PrepositionalPhrase = new Prepositional_Phrase();
                Verb_Phrase _VerbPhrase = new Verb_Phrase();
                Noun_Phrase _NounPhrase = new Noun_Phrase();
                Conjuction_Phrase _ConjuctionPhrase = new Conjuction_Phrase();
                Pronoun_Phrase _PronounPhrase = new Pronoun_Phrase();
                try
                {
                    #region NOUNPHRASE
                    /*NOUN*/
                    if (_Noun.Contains(wds[i]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma);
                        _NounPhrase = new Noun_Phrase(null, wds[i], null, null);
                    }
                    /*PERSONAL PRONOUN*/
                    else if (_Pron_Pers.Contains(wds[i]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma);
                        _NounPhrase = new Noun_Phrase(null, wds[i], null, null);
                    }
                    /*ART + NOUN*/
                    else if (_Art.Contains(wds[i]._Lemma) == true && _Noun.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _NounPhrase = new Noun_Phrase(wds[i], wds[i + 1], null, null);
                        i = i + 1;
                    }
                    /*ADJ + NOUN*/
                    else if (_Adj.Contains(wds[i]._Lemma) == true && _Noun.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _NounPhrase = new Noun_Phrase(null, wds[i + 1], null);
                        _NounPhrase.AddAdjective(wds[i]);
                        i = i + 1;
                    }
                    /*ART + ADJ + NOUN*/
                    else if (_Art.Contains(wds[i]._Lemma) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && _Noun.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _NounPhrase = new Noun_Phrase(wds[i], wds[i + 2], null);
                        _NounPhrase.AddAdjective(wds[i + 1]);
                        i = i + 2;
                    }
                    /*ART + ADJ + ADJ + NOUN*/
                    else if (_Art.Contains(wds[i]._Lemma) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && _Adj.Contains(wds[i + 2]._Lemma) == true && _Noun.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _NounPhrase = new Noun_Phrase(wds[i], wds[i + 3], null);
                        _NounPhrase.AddAdjective(wds[i + 1]);
                        _NounPhrase.AddAdjective(wds[i + 2]);
                        i = i + 3;
                    }
                    /*ART + ADJ + VERB + NOUN*/
                    else if (_Art.Contains(wds[i]._Lemma) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && IsAVerb(wds[i + 2]) == true && _Noun.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _NounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _NounPhrase = new Noun_Phrase(wds[i], wds[i + 3], null);
                        _NounPhrase.AddAdjective(wds[i + 1]);
                        _NounPhrase.AddAdjective(wds[i + 2]);
                        i = i + 3;
                    }
                    #endregion

                    #region VERBPHRASE
                    /*VERB + VERB + VERB + ADVERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && _Adj.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 2], wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*VERB + VERB + VERB + ADVERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && IsAVerb(wds[i + 4]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 2], wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*VERB + VERB + VERB + ADVERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 2], wds[i + 3]);
                        i = i + 3;
                    }
                    /*VERB + VERB + VERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adj.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 2], null);
                        _VerbPhrase.AddAdjective(wds[i + 3]);
                        i = i + 3;
                    }
                    /*VERB + VERB + ADVERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adverb.Contains(wds[i + 2]._Lemma) == true && IsAVerb(wds[i + 3]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 3], wds[i + 2]);
                        i = i + 3;
                    }
                    /*VERB + VERB + ADVERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adverb.Contains(wds[i + 2]._Lemma) == true && _Adj.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], null, wds[i + 2]);
                        _VerbPhrase.AddAdjective(wds[i + 3]);
                        i = i + 3;
                    }

                    /*VERB + ADVERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && _Adverb.Contains(wds[i + 1]._Lemma) == true && _Adj.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, null, wds[i + 1]);
                        _VerbPhrase.AddAdjective(wds[i + 2]);
                        i = i + 2;
                    }
                    /*VERB + ADVERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && _Adverb.Contains(wds[i + 1]._Lemma) == true && IsAVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, wds[i + 2], wds[i + 1]);
                        i = i + 2;
                    }
                    /*VERB + ADVERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && _Adverb.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 2], null, wds[i + 1]);
                        i = i + 2;
                    }
                    /*VERB + VERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], wds[i + 2], null);
                        i = i + 2;
                    }
                    /*VERB + VERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adj.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], null, null);
                        _VerbPhrase.AddAdjective(wds[i + 2]);
                        i = i + 2;
                    }
                    /*VERB + ADJ + ADVERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && _Adverb.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, null, wds[i + 2]);
                        _VerbPhrase.AddAdjective(wds[i + 1]);
                        i = i + 2;
                    }
                    /*VERB + ADJ*/
                    else if (IsAusiliarVerb(wds[i]) == true && _Adj.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, null, null);
                        _VerbPhrase.AddAdjective(wds[i + 1]);
                        i = i + 1;
                    }
                    /*VERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAVerb(wds[i + 1]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, wds[i + 1], null);
                        i = i + 1;
                    }
                    /*VERB + VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true && IsAusiliarVerb(wds[i + 1]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], wds[i + 1], null, null);
                        i = i + 1;
                    }
                    /*VERB*/
                    else if (IsAVerb(wds[i]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, null, null, wds[i], null);
                    }
                    /*VERB*/
                    else if (IsAusiliarVerb(wds[i]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(null, null, wds[i], null, null, null);
                    }
                    #endregion

                    #region RIFL.VERBPHRASE
                    /*P.P. + VERB + VERB + VERB + ADVERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true && _Adj.Contains(wds[i + 5]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4]);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + VERB + VERB + VERB + ADVERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true && IsAVerb(wds[i + 5]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4]);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + VERB + VERB + VERB + ADVERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + VERB + VERB + VERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adj.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 3], null);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + VERB + VERB + ADVERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && IsAVerb(wds[i + 4]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 4], wds[i + 3]);
                        i = i + 4;
                    }
                    /*P.P. + VERB + VERB + ADVERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && _Adj.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], null, wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + VERB + VERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adj.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], null, null);
                        _VerbPhrase.AddAdjective(wds[i + 3]);
                        i = i + 3;
                    }
                    /*P.P. + VERB + ADVERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adverb.Contains(wds[i + 2]._Lemma) == true && _Adj.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], null, wds[i + 3], null);
                        _VerbPhrase.AddAdjective(wds[i + 2]);
                        i = i + 3;
                    }
                    /*P.P. + VERB + ADVERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adverb.Contains(wds[i + 2]._Lemma) == true && IsAVerb(wds[i + 3]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], null, wds[i + 3], wds[i + 2]);
                        i = i + 3;
                    }
                    /*P.P. + VERB + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], wds[i + 3], null);
                        i = i + 3;
                    }
                    /*P.P. + VERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && _Adj.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], null, null, null);
                        _VerbPhrase.AddAdjective(wds[i + 2]);
                        i = i + 2;
                    }
                    /*P.P. + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], null, wds[i + 2], null);
                        i = i + 2;
                    }
                    /*P.P. + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true && IsAusiliarVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], wds[i + 2], null, null);
                        i = i + 2;
                    }
                    /*P.P. + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAusiliarVerb(wds[i + 1]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, wds[i + 1], null, null, null);
                        i = i + 1;
                    }
                    /*P.P. + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && IsAVerb(wds[i + 1]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], null, null, null, wds[i + 1], null);
                        i = i + 1;
                    }



                    /*P.P. + ART + VERB + VERB + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && IsAVerb(wds[i + 4]) == true && IsAVerb(wds[i + 5]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4], null);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + ART + VERB + VERB + VERB + ADVERRB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && IsAVerb(wds[i + 4]) == true && _Adverb.Contains(wds[i + 5]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4], wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + ART + VERB + VERB + ADVERRB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true && IsAVerb(wds[i + 5]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], null, wds[i + 4]);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + ART + VERB + VERB + ADVERRB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true && _Adj.Contains(wds[i + 5]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], null, wds[i + 4]);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + ART + VERB + ADVERB + VERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && IsAVerb(wds[i + 4]) == true && _Adj.Contains(wds[i + 5]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma + " " + wds[i + 5]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], null, null, wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        _VerbPhrase.AddAdjective(wds[i + 5]);
                        i = i + 5;
                    }
                    /*P.P. + ART + VERB + ADVERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && IsAVerb(wds[i + 4]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], null, null, wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + ART + VERB + ADVERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && _Adverb.Contains(wds[i + 3]._Lemma) == true && _Adj.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], null, null, wds[i + 3]);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + ART + VERB + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && IsAVerb(wds[i + 4]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], wds[i + 4], null);
                        i = i + 4;
                    }
                    /*P.P. + ART + VERB + VERB + ADVERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adverb.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], null, wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + ART + VERB + VERB + ADJ*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAusiliarVerb(wds[i + 3]) == true && _Adj.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], null, null);
                        _VerbPhrase.AddAdjective(wds[i + 4]);
                        i = i + 4;
                    }
                    /*P.P. + ART + VERB + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true && IsAVerb(wds[i + 3]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], wds[i + 3], null, null);
                        i = i + 3;
                    }
                    /*P.P. + ART + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], wds[i + 2], null, null, null);
                        i = i + 2;
                    }
                    /*P.P. + ART + VERB*/
                    else if (_Pron_Part.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && IsAusiliarVerb(wds[i + 2]) == true)
                    {
                        _VerbPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _VerbPhrase = new Verb_Phrase(wds[i], wds[i + 1], null, null, wds[i + 2], null);
                        i = i + 2;
                    }

                    #endregion

                    #region PREPOSITIONALPHRASE
                    /*PREP.SEMPL. + NOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Noun.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        _PrepositionalPhrase.AddNounPhrase(new Noun_Phrase(null, wds[i + 1], null));
                        i = i + 1;
                    }
                    /*PREP.SEMPL. + PERSONAL PRONOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Pron_Pers.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        _PrepositionalPhrase.AddNounPhrase(new Noun_Phrase(null, wds[i + 1], null));
                        i = i + 1;
                    }
                    /*PREP.SEMPL. + VERB*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Verb_Inf.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        _PrepositionalPhrase.AddNounPhrase(new Noun_Phrase(null, wds[i + 1], null));
                        //_PrepositionalPhrase.AddVerbPhrase(new VerbPhrase(null, null,  null, null, wds[i + 1],null));
                        i = i + 1;
                    }
                    /*PREP.SEMPL. + ADJ + NOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && _Noun.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        Noun_Phrase buf = new Noun_Phrase(null, wds[i + 2], null);
                        buf.AddAdjective(wds[i + 1]);
                        _PrepositionalPhrase.AddNounPhrase(buf);
                        i = i + 2;
                    }
                    /*PREP.SEMPL. + ART + NOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && _Noun.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        _PrepositionalPhrase.AddNounPhrase(new Noun_Phrase(wds[i + 1], wds[i + 2], null));
                        i = i + 2;
                    }
                    /*PREP.SEMPL. + ART + ADJ + NOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && _Adj.Contains(wds[i + 2]._Lemma) == true && _Noun.Contains(wds[i + 3]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        Noun_Phrase buf = new Noun_Phrase(wds[i + 1], wds[i + 3], null);
                        buf.AddAdjective(wds[i + 2]);
                        _PrepositionalPhrase.AddNounPhrase(buf);
                        i = i + 3;
                    }
                    /*PREP.SEMPL. + ART + ADJ + ADJ + NOUN*/
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && _Adj.Contains(wds[i + 2]._Lemma) == true && _Adj.Contains(wds[i + 3]._Lemma) == true && _Noun.Contains(wds[i + 4]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma + " " + wds[i + 3]._Lemma + " " + wds[i + 4]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        Noun_Phrase buf = new Noun_Phrase(wds[i + 1], wds[i + 4], null);
                        buf.AddAdjective(wds[i + 2]);
                        buf.AddAdjective(wds[i + 3]);
                        _PrepositionalPhrase.AddNounPhrase(buf);
                        i = i + 4;
                    }


                    /*PREP.ART. + NOUN*/
                    else if (_Prep_Art.Contains(wds[i]._Lemma) == true && _Noun.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        Noun_Phrase buf = new Noun_Phrase(null, wds[i + 1], null);
                        _PrepositionalPhrase.AddNounPhrase(buf);
                        i = i + 1;
                    }
                    /*PREP.ART. + ADJ + NOUN*/
                    else if (_Prep_Art.Contains(wds[i]._Lemma) == true && _Adj.Contains(wds[i + 1]._Lemma) == true && _Noun.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _PrepositionalPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PrepositionalPhrase = new Prepositional_Phrase(wds[i]);
                        Noun_Phrase buf = new Noun_Phrase(null, wds[i + 1], null);
                        buf.AddAdjective(wds[i + 2]);
                        _PrepositionalPhrase.AddNounPhrase(buf);
                        i = i + 2;
                    }
                    #endregion

                    #region CONJUCTION
                    /*CONG + CONG*/
                    else if (_Conj.Contains(wds[i]._Lemma) == true && _Conj.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _ConjuctionPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _ConjuctionPhrase = new Conjuction_Phrase(wds[i]);
                        _ConjuctionPhrase.AddConj(wds[i + 1]);
                        i = i + 1;
                    }
                    /*CONG*/
                    else if (_Conj.Contains(wds[i]._Lemma) == true)
                    {
                        _ConjuctionPhrase._Costituent = string.Format(wds[i]._Lemma);
                        _ConjuctionPhrase = new Conjuction_Phrase(wds[i]);
                    }
                    #endregion

                    #region PRNOUN
                    //PREP SEMPL + PRON
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Pron.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PronounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _PronounPhrase = new Pronoun_Phrase(wds[i], null, wds[i + 1]);
                        i = i + 1;
                    }
                    //PREP SEMPL + ART + PRON
                    else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true && _Art.Contains(wds[i + 1]._Lemma) == true && _Pron.Contains(wds[i + 2]._Lemma) == true)
                    {
                        _PronounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PronounPhrase = new Pronoun_Phrase(wds[i], wds[i + 1], wds[i + 2]);
                        i = i + 1;
                    }
                    //PREP ART + PRON
                    else if (_Prep_Art.Contains(wds[i]._Lemma) == true && _Pron.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PronounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma + " " + wds[i + 2]._Lemma);
                        _PronounPhrase = new Pronoun_Phrase(wds[i], null, wds[i + 1]);
                        i = i + 1;
                    }
                    //ART + PRON
                    else if (_Art.Contains(wds[i]._Lemma) == true && _Pron.Contains(wds[i + 1]._Lemma) == true)
                    {
                        _PronounPhrase._Costituent = string.Format(wds[i]._Lemma + " " + wds[i + 1]._Lemma);
                        _PronounPhrase = new Pronoun_Phrase(null, wds[i], wds[i + 1]);
                        i = i + 1;
                    }
                    //PRON
                    else if (_Pron.Contains(wds[i]._Lemma) == true)
                    {
                        _PronounPhrase._Costituent = string.Format(wds[i]._Lemma);
                        _PronounPhrase = new Pronoun_Phrase(null, null, wds[i]);
                    }
                    #endregion


                    bool IsAusiliarVerb(Word word)
                    {
                        bool found = false;
                        if (word._FullMorpho == null || word._FullMorpho == "")
                        {
                            if (essere.Contains(word._Lemma) == true || avere.Contains(word._Lemma) == true)
                                found = true;
                        }
                        return found;
                    }
                    bool IsAVerb(Word word)//verb is infinite
                    {
                        //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
                        //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
                        // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
                        //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

                        bool isA = false;
                        List<string> simiList = new List<string>();
                        foreach (string s in System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\ConjugationVerbsDesin.txt"))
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
                                        splitcomm(splitted[l]);//desinenza infinito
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
                                    if (word._Lemma.EndsWith(part) == true)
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
                                l = l + 1;
                            }
                            while (l <= splitted.Count() || isA == true);
                            /*
                            string[] splitted = s.Split('/');
                            if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                                simiList.Add(splitted[0]);//desinenza infinito
                            else if (wds[i]._Lemma.EndsWith(splitted[6]) == true)
                                simiList.Add(splitted[6]);//desinenza gerundio
                            else
                            {
                                string[] splitted1 = splitted[1].Split(';');//INDICATIVO
                                foreach (string s1 in splitted1)
                                {
                                    string[] splitted4 = s1.Split(',');
                                    foreach (string s2 in splitted4)
                                        if (wds[i]._Lemma.EndsWith(s2) == true)
                                            simiList.Add(s2);//desinenza indicativo
                                }
                                string[] splitted2 = splitted[2].Split(';');//CONGIUNTIVO
                                foreach (string s1 in splitted2)
                                {
                                    string[] splitted4 = s1.Split(',');
                                    foreach (string s2 in splitted4)
                                        if (wds[i]._Lemma.EndsWith(s2) == true)
                                            simiList.Add(s2);//desinenza congiuntivo
                                }
                                string[] splitted3 = splitted[7].Split(';');//PARTICIPIO
                                if (wds[i]._Lemma.EndsWith(splitted3[0]) == true)
                                    simiList.Add(splitted3[0]);//desinenza part presente
                                else if (splitted3[1].Contains("-") == true)
                                {
                                    string[] splitted4 = splitted3[1].Split('-');
                                    foreach (string s2 in splitted4)
                                        if (wds[i]._Lemma.EndsWith(s2) == true)
                                            simiList.Add(s2);//desinenza part passato
                                }
                                else if (wds[i]._Lemma.EndsWith(splitted3[1]) == true)
                                    simiList.Add(splitted3[1]);//desinenza part passato

                            }*/



                            /*if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                                    simiList.Add(splitted[0]);
                                else
                                    foreach (string s1 in splitted)
                                    {
                                        if (s1.Contains(";") == true)
                                        {
                                            string[] splitted1 = s1.Split(';');
                                            foreach (string s2 in splitted1)
                                            {
                                                if (s2.Contains("-") == true)
                                                {
                                                    string[] splitted2 = s2.Split('-');
                                                    foreach (string s3 in splitted2)
                                                        if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                            simiList.Add(s3);
                                                }
                                                else
                                                if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                                    simiList.Add(s2);
                                            }
                                        }
                                        else if (s1.Contains(",") == true)
                                        {
                                            string[] splitted1 = s1.Split(',');
                                            foreach (string s2 in splitted1)
                                            {
                                                if (s2.Contains("-") == true)
                                                {
                                                    string[] splitted2 = s2.Split('-');
                                                    foreach (string s3 in splitted2)
                                                        if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                            simiList.Add(s3);
                                                }
                                                else
                                                    if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                                    simiList.Add(s2);
                                            }
                                        }
                                        else
                                        if (wds[i]._Lemma.EndsWith(s1) == true)//infinito,gerundio
                                            simiList.Add(s1);
                                    }*/
                        }
                        string maxsim = "";

                        if (word._FullMorpho == null || word._FullMorpho == "")
                        {
                            //if rifl. infinito, gerundio, imperativo 
                            //if tr.
                            //if intr.
                            foreach (string s in simiList)
                                if (s.Count() > maxsim.Count()) maxsim = s;

                            string radix = wds[i]._Lemma.Substring(0, wds[i]._Lemma.Count() - maxsim.Count()).Trim();

                            string[] VerbInfinite = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\InfiniteVerb.txt");
                            foreach (string s in VerbInfinite)
                                if (s.Contains(radix) == true)
                                {
                                    isA = true;
                                }
                            if (isA == true)
                            {
                                if (radix + maxsim == wds[i]._Lemma)
                                { }
                                else isA = false;
                            }
                        }
                        return isA;
                        /*
                        string[] l = new string[] { "are", "ere", "ire", "rre" };
                        string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
                        string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
                        string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

                        string verb = wds[i]._Lemma;

                        int y = 6;

                        do
                        {
                            if (VerbInfinite[k].Length > y)
                            {
                                string radix = verb.Substring(VerbInfinite[k].Length - y).Trim();
                                string desin = verb.Substring(radix.Length).Trim();

                                if (l3.Contains(radix) == true)
                                { }
                                else if (l2.Contains(radix) == true)
                                { }
                                else if (l1.Contains(radix) == true)
                                { }
                                else if (l.Contains(radix) == true)
                                { }
                                else { }
                            }

                            y = y - 1;
                        }
                        while (y <= 3);*/

                    }

                }
                catch (NullReferenceException nre) { }

                i = i + 1;

                if (_NounPhrase != null) { Console.WriteLine("NOUNPHRASE: " + _NounPhrase._Costituent); }
                else if (_VerbPhrase != null) { Console.WriteLine("VERBPHRASE: " + _VerbPhrase._Costituent); }
                else if (_PrepositionalPhrase != null) { Console.WriteLine("PREPOSTIONIOPHRASE: " + _PrepositionalPhrase._Costituent); }
               // else if (_VerbPrepositionalPhrase != null) { Console.WriteLine(); }
                else if (_ConjuctionPhrase != null) { Console.WriteLine("CONJUCTION: " + _ConjuctionPhrase._Costituent); }
                else if (_PronounPhrase != null) { Console.WriteLine("PRONOUN: " + _PronounPhrase._Costituent); }
            }
            while (i <= wds.Count);
        }
        public static void GetSentence2(WordArray wds)
        {
            int i = 0;
            do
            {

                try
                {
                    if ((wds[i]._FullMorpho.Contains(" atono") == true && wds[i + 1]._FullMorpho.Contains(" v.") == true) || wds[i]._FullMorpho.Contains(" v.") == true)
                    {
                        Console.Write("VERB PHRASE: ");
                        if (wds[i]._FullMorpho.Contains(" atono") == true)
                            IsVerbPhrase();

                        else if (wds[i]._FullMorpho.Contains(" v.") == true)
                            IsVerbPhrase();
                    }
                    else if ((wds[i]._FullMorpho.Contains(" art.") == true && wds[i]._FullMorpho.Contains(" prep.") == false) || wds[i]._FullMorpho.Contains(" agg.") == true || wds[i]._FullMorpho.Contains(" s.") == true)
                    {
                        Console.Write("NOUN PHRASE: ");
                        IsNounPhrase();
                    }
                    else if (wds[i]._FullMorpho.Contains(" prep.") == true || wds[i]._FullMorpho.Contains(" pref.") == true)
                    {
                        Console.Write("PREPOSITIONAL PHRASE: ");
                        if (wds[i]._FullMorpho.Contains(" art.") == false)
                            IsNounPhrase();

                        else if (wds[i]._FullMorpho.Contains(" art.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" pref.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" v.") == true && wds[i]._FullMorpho.Contains(" inf.") == true)
                            IsVerbPhrase();

                    }
                    else
                    { /*i = i - 1;*/ }
                    i = i + 1;
                }
                catch (NullReferenceException nre) { }

                void IsNounPhrase()
                {
                    if (wds[i]._FullMorpho.Contains(" art.") == true && wds[i]._FullMorpho.Contains(" prep.") == false)
                        IsAdjNoun();
                    else
                        IsAdjNoun();
                }
                void IsVerbPhrase()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    if (wds[i]._FullMorpho.Contains(" v.") == true)
                        IsVerbPhrase();

                    else if ((wds[i]._FullMorpho.Contains(" prep.") == true) && (wds[i]._FullMorpho.Contains(" semplice") == true))
                        IsVerbPhrase();
                    else IsAdjNoun();
                }
                void IsAdjNoun()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (wds[i]._FullMorpho.Contains(" s.") == true && wds[i]._FullMorpho.Contains(" art.") == false && wds[i]._FullMorpho.Contains(" prep.") == false)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" part.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" agg.") == true)
                            IsAdjNoun();

                        else { i = i - 1; }
                    }
                    catch (NullReferenceException nre) { }
                }
                Console.WriteLine();
            } while (i <= wds.Count - 1);

        }
        public static void GetSentence3(WordArray wds)
        {
            int i = 0;
            do
            {

                try
                {
                    if ((wds[i]._FullMorpho.Contains(" atono") == true && wds[i + 1]._FullMorpho.Contains(" v.") == true) || wds[i]._FullMorpho.Contains(" v.") == true)
                    {
                        Console.Write("VERB PHRASE: ");
                        if (wds[i]._FullMorpho.Contains(" atono") == true)
                            IsVerbPhrase();

                        else if (wds[i]._FullMorpho.Contains(" v.") == true)
                            IsVerbPhrase();
                    }
                    else if ((wds[i]._FullMorpho.Contains(" art.") == true && wds[i]._FullMorpho.Contains(" prep.") == false) || wds[i]._FullMorpho.Contains(" agg.") == true || wds[i]._FullMorpho.Contains(" s.") == true)
                    {
                        Console.Write("NOUN PHRASE: ");
                        IsNounPhrase();
                    }
                    else if (wds[i]._FullMorpho.Contains(" prep.") == true || wds[i]._FullMorpho.Contains(" pref.") == true)
                    {
                        Console.Write("PREPOSITIONAL PHRASE: ");
                        if (wds[i]._FullMorpho.Contains(" art.") == false)
                            IsNounPhrase();

                        else if (wds[i]._FullMorpho.Contains(" art.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" pref.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" v.") == true && wds[i]._FullMorpho.Contains(" inf.") == true)
                            IsVerbPhrase();

                    }
                    else if (wds[i]._FullMorpho.Contains("cong.") == true)
                    {
                        Console.Write("CONJUCTION PHRASE: ");
                        IsConjuctionPhrase();
                    }
                    else if (wds[i]._FullMorpho.Contains("pron.") == true)
                    {
                        Console.Write("PRONOUN PHRASE: ");
                        IsPronounPhrase();
                    }
                    else
                    { /*i = i - 1;*/ }
                    i = i + 1;
                }
                catch (NullReferenceException nre) { }

                void IsPronounPhrase()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (wds[i]._FullMorpho.Contains(" pron.") == true)
                            IsPronounPhrase();
                        else { i = i - 1; }

                    }
                    catch (NullReferenceException nre) { }
                }
                void IsConjuctionPhrase()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (wds[i]._FullMorpho.Contains(" cong.") == false)
                            IsConjuctionPhrase();

                        else if (wds[i]._FullMorpho.Contains(" pron.") == true)
                            IsConjuctionPhrase();
                        else { i = i - 1; }
                    }
                    catch (NullReferenceException nre) { }
                }
                void IsNounPhrase()
                {
                    if (wds[i]._FullMorpho.Contains(" art.") == true && wds[i]._FullMorpho.Contains(" prep.") == false)
                        IsAdjNoun();
                    else
                        IsAdjNoun();
                }
                void IsVerbPhrase()
                {
                    //Il Verbo:
                    // XmlNode Conjugition Verb
                    // Ausiliare, Regolare o Irregolare?
                    // Coniugazione, Modo, Tempo, Persona ?
                    // Transitivo, Intransitivo o Riflessivo?
                    // Parole invariabili e monosillabe "mi", "ti", "si", "ci", "vi", seguite dalle forme atone "lo", "la", "li", "le", "ne"


                    List<string> Ausiliars = new List<string> { "essere", "avere" };

                    List<string> Serviles = new List<string> { "volere", "dovere", "potere", "sapere", "preferire", };

                    List<string> Regulars = new List<string>() { "are", "ere", "ire" };
                    List<string> Irregulars = new List<string>()
            {
                "andare", "avere",
                "bere",
                "cercare", "cuocere",
                "dare", "dimenticare", "dire", "dovere",
                "essere",
                "fare", "finire",
                "giocare",
                "morire",
                "nevicare",
                "pagare", "piacere", "piovere", "potere", "preferire",
                "rimanere",
                "salire", "sapere", "spegnere", "stare",
                "uscire",
                "venire", "volere"
            };
                    List<string> IrregularsMod = Irregulars.Except(Ausiliars).ToList();
                    IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

                    List<string> AllInfiniteVerb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Except(Irregulars).ToList();
                    List<string> AllInfiniteVerbMod = AllInfiniteVerb.Where(x => x.EndsWith("re") == true).ToList();
                    IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

                    do
                    {
                        if (wds[i]._FullMorpho == null)
                            if (AllInfiniteVerbMod.Where(x => Levenshtein.Measure(x, wds[i]._Lemma) == 0).First() != null)
                                goto Regular;
                            else if (Serviles.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
                                goto Servile;
                            else if (Ausiliars.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
                                goto Ausiliar;
                            else { }
                        else if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(wds[i]._Lemma) == true)
                        { }
                        Console.Write(" " + wds[i]._Lemma);
                        i = i + 1;
                    }
                    while (i <= wds.Count);

                    Regular:
                    string verbradix = AllInfiniteVerbMod.Where(x => Levenshtein.Measure(x, wds[i]._Lemma) == 0).First();
                    string verbdesin = verbradix.Substring(verbradix.Count()).Trim();
                    string verbinf = AllInfiniteVerb.Where(x => Levenshtein.Measure(x, verbradix) == 0).First();
                    string conj = verbinf.Substring(verbinf.Count() - 3).Trim();

                    if (Conjugation(conj, verbdesin) != null) { }

                    Irregular:;

                    Ausiliar:
                    foreach (string ausiliar in Ausiliars)
                    {
                        if (Conjugation(ausiliar, wds[i]._Lemma) != null) { }
                    };

                    Servile:
                    foreach (string servile in Serviles)
                    {
                        if (Conjugation(servile, wds[i]._Lemma) != null) { }
                    };
                    // necessary get path about value attribute  

                    XmlNode Conjugation(string vinf, string v)
                    {
                        var parent = System.IO.Directory.GetParent(Environment.CurrentDirectory);
                        var cpath = parent.Parent.FullName + "\\ConjugationVerb.xml";
                        eXtensibleMarkupLanguage xtensible = new eXtensibleMarkupLanguage(cpath);

                        XmlNode result = null;
                        var node = eXtensibleMarkupLanguage.FindNodeOfBy(xtensible._XmlDocument, "coniug", "type", vinf);
                        var elem = node.SelectNodes("//vc");
                        foreach (XmlNode x in elem)
                            if (x.InnerText == v) result = x.Clone();

                        return result;
                    }
                }

                void IsVerbPhrase1()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    if (wds[i]._FullMorpho.Contains(" v.") == true)
                        IsVerbPhrase();

                    else if ((wds[i]._FullMorpho.Contains(" prep.") == true) && (wds[i]._FullMorpho.Contains(" semplice") == true))
                        IsVerbPhrase();
                    else IsAdjNoun();
                }
                void IsAdjNoun()
                {
                    Console.Write(" " + wds[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (wds[i]._FullMorpho.Contains(" s.") == true && wds[i]._FullMorpho.Contains(" art.") == false && wds[i]._FullMorpho.Contains(" prep.") == false)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" part.") == true)
                            IsAdjNoun();

                        else if (wds[i]._FullMorpho.Contains(" agg.") == true)
                            IsAdjNoun();

                        else { i = i - 1; }
                    }
                    catch (NullReferenceException nre) { }
                }
                Console.WriteLine();
            } while (i <= wds.Count - 1);

        }
        public static void GetSentence4(WordArray far)
        {
            List<string> _Art = new List<string> { "il", "lo", "la", "i", "gli", "le", "uno", "una", "un" };
            List<string> _Adj = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% agg.%'");
            List<string> _Prep_Art = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% prep.%' and Morpho like '% art.%'");
            List<string> _Prep_Simpl = new List<string> { "di", "a", "da", "in", "con", "su", "per", "tra", "fra" };

            List<string> _Pron = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% art.%'");
            List<string> _Part_Pron = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% atono%'");

            List<string> _Verb = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%'");
            List<string> _Verb_Inf = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%' and Lemma like '%_re%'");

            int i = 0;
            do
            {

                try
                {
                    if ((_Part_Pron.Contains(far[i]._Lemma) == true && _Verb.Contains(far[i + 1]._Lemma) == true) ||
                        _Verb.Contains(far[i]._Lemma) == true)
                    {
                        Console.Write("VERB PHRASE: ");
                        if (_Part_Pron.Contains(far[i]._Lemma) == true)
                            IsVerbPhrase();

                        else if (_Verb.Contains(far[i]._Lemma) == true)
                            IsVerbPhrase();
                    }
                    else if ((_Art.Contains(far[i]._Lemma) == true && _Prep_Simpl.Contains(far[i]._Lemma) == false && _Prep_Art.Contains(far[i]._Lemma) == false) ||
                       _Adj.Contains(far[i]._Lemma) == true ||
                        far[i]._Morpho.Contains(" s.") == true)
                    {
                        Console.Write("NOUN PHRASE: ");
                        IsNounPhrase();
                    }
                    else if (_Prep_Simpl.Contains(far[i]._Lemma) == true && _Prep_Art.Contains(far[i]._Lemma) == true)
                    {
                        Console.Write("PREPOSITIONAL PHRASE: ");
                        if (_Art.Contains(far[i]._Lemma) == false)
                            IsNounPhrase();

                        else if (_Art.Contains(far[i]._Lemma) == true)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" pref.") == true)
                            IsAdjNoun();

                        else if (_Verb_Inf.Contains(far[i]._Lemma) == true)
                            IsVerbPhrase();

                    }
                    else
                    { /*i = i - 1;*/ }
                    i = i + 1;
                }
                catch (NullReferenceException nre) { }


                void IsNounPhrase()
                {
                    if (far[i]._Morpho.Contains(" art.") == true && far[i]._Morpho.Contains(" prep.") == false)
                        IsAdjNoun();
                    else
                        IsAdjNoun();
                }
                void IsVerbPhrase()
                {
                    Console.Write(" " + far[i]._Lemma);
                    i = i + 1;
                    if (far[i]._Morpho.Contains(" v.") == true)
                        IsVerbPhrase();

                    else if ((far[i]._Morpho.Contains(" prep.") == true) && (far[i]._Morpho.Contains(" semplice") == true))
                        IsVerbPhrase();
                    else IsAdjNoun();
                }
                void IsAdjNoun()
                {
                    Console.Write(" " + far[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (far[i]._Morpho.Contains(" s.") == true && far[i]._Morpho.Contains(" art.") == false && far[i]._Morpho.Contains(" prep.") == false)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" part.") == true)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" agg.") == true)
                            IsAdjNoun();

                        else { i = i - 1; }
                    }
                    catch (NullReferenceException nre) { }
                }
                Console.WriteLine();
            } while (i <= far.Count - 1);

        }
        public static void GetSentence(WordArray far)
        {
            int i = 0;
            do
            {

                try
                {
                    if ((far[i]._Morpho.Contains(" atono") == true && far[i + 1]._Morpho.Contains(" v.") == true) || far[i]._Morpho.Contains(" v.") == true)
                    {
                        Console.Write("VERB PHRASE: ");
                        if (far[i]._Morpho.Contains(" atono") == true)
                            IsVerbPhrase();

                        else if (far[i]._Morpho.Contains(" v.") == true)
                            IsVerbPhrase();
                    }
                    else if ((far[i]._Morpho.Contains(" art.") == true && far[i]._Morpho.Contains(" prep.") == false) || far[i]._Morpho.Contains(" agg.") == true || far[i]._Morpho.Contains(" s.") == true)
                    {
                        Console.Write("NOUN PHRASE: ");
                        IsNounPhrase();
                    }
                    else if (far[i]._Morpho.Contains(" prep.") == true || far[i]._Morpho.Contains(" pref.") == true)
                    {
                        Console.Write("PREPOSITIONAL PHRASE: ");
                        if (far[i]._Morpho.Contains(" art.") == false)
                            IsNounPhrase();

                        else if (far[i]._Morpho.Contains(" art.") == true)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" pref.") == true)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" v.") == true && far[i]._Morpho.Contains(" inf.") == true)
                            IsVerbPhrase();

                    }
                    else
                    { /*i = i - 1;*/ }
                    i = i + 1;
                }
                catch (NullReferenceException nre) { }


                void IsNounPhrase()
                {
                    if (far[i]._Morpho.Contains(" art.") == true && far[i]._Morpho.Contains(" prep.") == false)
                        IsAdjNoun();
                    else
                        IsAdjNoun();
                }
                void IsVerbPhrase()
                {
                    Console.Write(" " + far[i]._Lemma);
                    i = i + 1;
                    if (far[i]._Morpho.Contains(" v.") == true)
                        IsVerbPhrase();

                    else if ((far[i]._Morpho.Contains(" prep.") == true) && (far[i]._Morpho.Contains(" semplice") == true))
                        IsVerbPhrase();
                    else IsAdjNoun();
                }
                void IsAdjNoun()
                {
                    Console.Write(" " + far[i]._Lemma);
                    i = i + 1;
                    try
                    {
                        if (far[i]._Morpho.Contains(" s.") == true && far[i]._Morpho.Contains(" art.") == false && far[i]._Morpho.Contains(" prep.") == false)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" part.") == true)
                            IsAdjNoun();

                        else if (far[i]._Morpho.Contains(" agg.") == true)
                            IsAdjNoun();

                        else { i = i - 1; }
                    }
                    catch (NullReferenceException nre) { }
                }
                Console.WriteLine();
            } while (i <= far.Count - 1);

        }

        public string GetInfoVerb(Word word)
        {
            string result = null;
            bool DerivedByVerb = false;
            List<string> InfinteVerb = Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%' and Lemma like '%_re%'");
            if (InfinteVerb.Contains(word._Lemma) == true)
            {
                //InfinteVerb.ForEach(x => x.Remove(x.Length - 3));
                List<string> RadixInfiniteVerb = new List<string>();
                foreach (string verb in InfinteVerb)
                {
                    RadixInfiniteVerb.Add(verb.Remove(verb.Length - 3));
                }
                foreach (string s in RadixInfiniteVerb)
                    if (Levenshtein.Measure(s, word._Lemma) == 0)
                    {
                        DerivedByVerb = true;
                        result = s;
                    }
            }
            if (DerivedByVerb == true)
            {
                //Find Corrispondence in Xml 
            }
            return result;
        }
        
        /*public bool Getetrhtrs(Word word)
        {
            bool found = false;
            if (word._Morpho.Contains(" s.") == true)
            {
                string lemma = word._Lemma;
                string vocals = "aeiou";
                int lastvocal = 0;
                lastvocal = lemma.LastIndexOfAny(vocals.ToCharArray());
                if (lastvocal > 0) lemma = lemma.Remove(lastvocal);
                if (Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%' and Lemma like '%_re%'").Contains(lemma) == true)
                {
                    //sostantive is verb
                    return found = true;
                }
            }
            else if (word._Morpho.Contains(" v.") == true)
            {
                string radice = word._Lemma;
                string consonant = "bcdfghjklmnpqrstvwxyz";
                while (consonant.Contains(radice.Last()) == true) radice = radice.Remove(radice.Count() - 1);
                while (consonant.Contains(radice.Last()) == true) radice = radice.Remove(radice.Count() - 1);
                string desinenza = word._Lemma.Substring(radice.Count()).Trim();
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(@"C:\Users\Studio\source\repos\GrammarText\GrammarText\Analysis\ConjugationVerb.xml");
                foreach (XmlNode xn in xmlDocument.ChildNodes)
                {
                    if (xn.InnerText == desinenza)
                    {

                    }
                    else
                    {
                        recursiveDown(xn);
                    }
                }
                void recursiveUp(XmlNode node)
                {
                    if (node.ParentNode != null)
                    {
                    }
                    else
                    {
                        recursiveDown(node.ParentNode);
                    }
                }
                void recursiveDown(XmlNode node)
                {
                    foreach (XmlNode xn in node.ChildNodes)
                    {
                        if (xn.InnerText == desinenza)
                        {
                            found = true;
                            recursiveUp(xn);
                        }
                        else
                        {
                            recursiveDown(xn);
                        }
                    }

                }
            }
            return found;
        }*/


        #region ClassGrammar
        public class VerbPhrase_PrepositionalPhrases
        {
            //introducer
            public VerbPhrase VerbPhrase;
            public List<PrepositionalPhrase> prepositionalPhrase;


        }
        public class PrepositionalPhrase
        {
            public WordArray Prep;
            public NounPhrase NounPhrase;

        }
        public class VerbPhrase
        {
            public WordArray Verb;
            public NounPhrase nounPhrase;

        }
        public class NounPhrase
        {
            public WordArray Det;
            public List<AdjectiveNoun> adjectiveNouns;


            public class AdjectiveNoun
            {
                public WordArray Adjective;
                public AdjectiveNoun adjectiveNoun;
            }
        }
        #endregion
    }


    public class SentenceCostituent
       {
           public struct NP
           {
               public WordArray _NounPhrase;
               public override string ToString()
               {
                   StringBuilder builder = new StringBuilder();
                   foreach (Word aom in _NounPhrase)
                       builder.Append(aom.ToString());
                   return builder.ToString();
               }
           }
           public struct VP_PPS
           {
               public WordArray _VerbPhrase;
               public WordArray _NounPhrase;
               public WordArray _PrepositionPhrase;
               public override string ToString()
               {
                   StringBuilder builder = new StringBuilder();
                   if (_VerbPhrase != null)
                       foreach (Word aom in _NounPhrase)
                           builder.Append(" " + aom.ToString());
                   if (_NounPhrase != null)
                       foreach (Word aom in _NounPhrase)
                           builder.Append(" " + aom.ToString());
                   if (_PrepositionPhrase != null)
                       foreach (Word aom in _NounPhrase)
                           builder.Append(" " + aom.ToString());
                   return builder.ToString();
               }
           }

           public NP Subject { get; set; }
           public VP_PPS VerbalPhrase { get; set; }
           public WordArray _Words { get; set; }
        public SentenceCostituent()
        {
            Subject = new NP
            {
                _NounPhrase = null
            };
            VerbalPhrase = new VP_PPS()
            {
                _NounPhrase = null,
                _VerbPhrase = null,
                _PrepositionPhrase = null
            };
            _Words = new WordArray();
        }
        public SentenceCostituent(string phrase)
        {
            string[] words = phrase.Split(' ');
            foreach (string word in words) _Words.Add(word);
            for (int j = 0; j <= _Words.Count; j++)
            {
                if (IsNounPhrase(_Words))
                    Subject = new NP() { _NounPhrase = new WordArray { _Words[j] } };

                if (IsVerbPhrase(_Words))
                    VerbalPhrase = new VP_PPS() { _VerbPhrase = new WordArray { _Words[j] } };

                if (IsPrepositionPhrase(_Words))
                    VerbalPhrase = new VP_PPS() { _PrepositionPhrase = new WordArray { _Words[j] } };

                if (IsNounPhrase(_Words))
                    VerbalPhrase = new VP_PPS() { _NounPhrase = new WordArray { _Words[j] } };
            }
        }

           public bool IsNounPhrase(WordArray words)
           {
               bool Answer = false;
               for (int i = 0; i <= words.Count; i++)
                   if (((words[i]._Morpho.Contains("art.")) && (words[i + 1]._Morpho.Contains("agg.")) && (words[i + 2]._Morpho.Contains("s."))) ||
                       ((words[i]._Morpho.Contains("art.")) && (words[i + 1]._Morpho.Contains("s."))) ||
                        (words[i]._Morpho.Contains("s.")))
                       Answer = true;
               return Answer;
           }
           public bool IsVerbPhrase(WordArray words)
           {
               bool Answer = false;
               for (int i = 0; i <= words.Count; i++)
                   if ((words[i]._Morpho.Contains("v.")) ||
                        (words[i]._Morpho.Contains("pron.") && (words[i]._Morpho.Contains("v."))))
                       Answer = true;
               return Answer;
           }
           public bool IsPrepositionPhrase(WordArray phrase)
           {
               bool Answer = false;
               for (int i = 0; i <= phrase.Count; i++)
                   if (((phrase[i]._Morpho.Contains("prep.")) && (phrase[i]._Morpho.Contains("art.")) && (phrase[i]._Morpho.Contains("s."))) ||
                       ((phrase[i]._Morpho.Contains("prep.")) && (phrase[i]._Morpho.Contains("art.")) && (phrase[i]._Morpho.Contains("agg.")) && (phrase[i]._Morpho.Contains("s."))) ||
                       ((phrase[i]._Morpho.Contains("prep.")) && (phrase[i]._Morpho.Contains("agg.")) && (phrase[i]._Morpho.Contains("s."))) ||
                       ((phrase[i]._Morpho.Contains("prep.")) && (phrase[i]._Morpho.Contains("s."))))
                       Answer = true;
               return Answer;
           }
       }
}
