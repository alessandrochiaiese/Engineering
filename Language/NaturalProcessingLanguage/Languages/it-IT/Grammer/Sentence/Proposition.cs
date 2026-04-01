using Language.NaturalProcessingLanguage.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    #region Logic-Class
    public class Verb_Prepositional_Noun_Phrase
    {
        public Verb_Phrase verbPhrase { get; set; }
        public List<Prepositional_Phrase> prepositionalPhrase { get; set; }
        public CostituentArray _VerbPhrase { get; set; }
        public CostituentArray _PrepositionalPhrase { get; set; }
        public Verb_Prepositional_Noun_Phrase(string vpn)
        {
        }
        public Verb_Prepositional_Noun_Phrase(Verb_Phrase vp, List<Prepositional_Phrase> pp)
        {
        }


    }

    public class Prepositional_Phrase
    {
        public Word _Prep { get; set; }
        public List<Noun_Phrase> _NounPhrases { get; set; }
        public List<Verb_Phrase> _VerbPhrases { get; set; }
        public string _Costituent { get; set; }
        public Prepositional_Phrase() { }
        public Prepositional_Phrase(string phrase) { }
        public Prepositional_Phrase(WordArray costituent)
        {
            _Costituent = costituent.JoinToString(' ');
        }
        public Prepositional_Phrase(Word prep, List<Noun_Phrase> nounPhrases, List<Verb_Phrase> verbPhrases) { }
        public Prepositional_Phrase(Word prep) { }
        internal void AddNounPhrase(Noun_Phrase nounPhrase)
        {
            throw new NotImplementedException();
        }
        internal void AddVerbPhrase(Verb_Phrase verbPhrase)
        {
            throw new NotImplementedException();
        }
        public string[] KindsPrepositionPhrase(string preposition)
        {
            if (string.IsNullOrEmpty(preposition))
            {
                throw new ArgumentException($"{nameof(preposition)} is null or empty.", nameof(preposition));
            }

            string[] Kinds = new string[] { };
            string[] Prepos = { "di", "a", "da", "in", "con", "su", "per", "tra", "fra", "verso", "sotto" };
            Dictionary<string, string[]> KindIndirect = new Dictionary<string, string[]>
                    {
                        { "Abbondanza o Privazione", new string[] { "1", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Agente", new string[] { "0", "0", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Argomento", new string[] { "1", "0", "0", "0", "0", "1", "0", "0", "0", "0", "0" } },
                        { "Apposizione", new string[] { "0", "0", "1", "0", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Causa", new string[] { "1", "1", "0", "0", "0", "1", "1", "1", "1", "0", "1" } },
                        { "Causa Efficiente", new string[] { "0", "0", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Colpa", new string[] { "1", "0", "0", "0", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Compagnia", new string[] { "0", "0", "0", "0", "1", "0", "0", "0", "0", "0", "0" } },
                        { "Concessivo", new string[] { "0", "0", "0", "0", "1", "0", "0", "0", "0", "0", "0" } },
                        { "Denominazione", new string[] { "1", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Distributivo", new string[] { "0", "0", "0", "1", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Eta", new string[] { "1", "1", "0", "0", "0", "1", "0", "0", "0", "1", "0" } },
                        { "Fine o scopo", new string[] { "0", "0", "1", "0", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Limitazione", new string[] { "1", "1", "1", "1", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Mezzo", new string[] { "1", "1", "0", "1", "1", "1", "1", "1", "1", "0", "0" } },
                        { "Modo o Maniera", new string[] { "1", "1", "0", "1", "1", "1", "1", "1", "1", "1", "0" } },
                        { "Moto a Luogo", new string[] { "0", "1", "0", "1", "0", "1", "1", "1", "1", "1", "0" } },
                        { "Moto da Luogo", new string[] { "1", "0", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Moto per Luogo", new string[] { "0", "0", "0", "1", "0", "0", "1", "1", "1", "1", "1" } },
                        { "Materia", new string[] { "1", "0", "0", "1", "1", "0", "0", "0", "0", "0", "0" } },
                        { "Origine o Provenienza", new string[] { "1", "0", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Pena", new string[] { "1", "1", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Prezzo", new string[] { "0", "1", "0", "0", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Predicativo del Soggetto", new string[] { "0", "1", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Predicativo del Oggetto", new string[] { "0", "0", "1", "1", "0", "0", "1", "0", "0", "0", "0" } },
                        { "Partitivo", new string[] { "1", "0", "0", "0", "0", "0", "0", "1", "1", "0", "0" } },
                        { "Paragone", new string[] { "1", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Qualità", new string[] { "1", "0", "1", "0", "1", "0", "0", "0", "0", "0", "0" } },
                        { "Stato in luogo", new string[] { "0", "1", "0", "1", "0", "0", "0", "1", "1", "0", "0" } },
                        { "Separazione", new string[] { "0", "0", "1", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Specificazione", new string[] { "0", "0", "0", "1", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Stima", new string[] { "1", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Termine", new string[] { "0", "1", "0", "0", "0", "0", "0", "0", "0", "0", "0" } },
                        { "Tempo Determinato", new string[] { "1", "1", "0", "1", "1", "0", "0", "1", "1", "0", "0" } },
                        { "Tempo Continuo", new string[] { "0", "0", "1", "1", "0", "0", "1", "1", "1", "0", "0" } },
                        { "Unione", new string[] { "0", "0", "0", "0", "1", "0", "0", "0", "0", "0", "0" } },
                        { "Vantaggio o Svantaggio", new string[] { "0", "1", "0", "0", "1", "0", "0", "0", "0", "0", "0" } }
                    };

            int i = 0;
            bool found = false;
            do
            {
                i++;
                if (preposition.Contains(Prepos[i]))
                    found = true;
            } while ((i <= preposition.Count()) && (found));

            return Kinds;
        }
    }
    public class Verb_Phrase
    {
        public Word _Pron_Part { get; set; }
        public Word _Art { get; set; }
        public Word _AusiliarVerb1 { get; set; }
        public Word _AusiliarVerb2 { get; set; }
        public Word _Verb { get; set; }
        public Word _Adverb { get; set; }
        public List<Word> _Adjectives { get; set; }
        public string _Costituent { get; set; }
        public Verb_Phrase() { }
        public Verb_Phrase(string phrase) { }
        public Verb_Phrase(WordArray wds)
        {
            _Costituent = wds.JoinToString(' ');
        }
        public Verb_Phrase(Word pronpart, Word art, Word ausverb1, Word ausverb2, Word verb, Word adverb) { }
        internal void AddAdjective(Word word)
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            return base.ToString();
        }
    }
    public class Noun_Phrase
    {
        public Word _Det { get; set; }
        public List<Word> _Adjectives { get; set; }
        public Word _Noun { get; set; }
        public Word _Pronoun { get; set; }
        public string _Costituent { get; set; }
        public Noun_Phrase()
        {
            _Det = null;
            _Adjectives = null;
            _Noun = null;
            _Pronoun = null;
            _Costituent = null;
        }
        public Noun_Phrase(string phrase) { }
        public Noun_Phrase(WordArray costituent)
        {
            _Costituent = costituent.JoinToString(' ');
        }
        public Noun_Phrase(Word det, Word noun, Word pronoun)
        {
            _Det = det;
            _Noun = noun;
            _Pronoun = pronoun;
        }
        public Noun_Phrase(Word det, Word noun, Word pronoun, List<Word> adjs)
        {
            _Det = det;
            _Noun = noun;
            _Pronoun = pronoun;
            _Adjectives = adjs;
        }
        internal void AddAdjective(Word word)
        {
            _Adjectives.Add(word);
        }
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            if (_Det != null) builder.Append(" " + _Det);
            if (_Adjectives != null) { }
            if (_Noun != null) builder.Append(" " + _Noun);
            if (_Pronoun != null) { }
            return builder.ToString();
        }
    }

    public class Conjuction_Phrase
    {
        public Word _Conjuction1 { get; set; }
        public Word _Conjuction2 { get; set; }
        public string _Costituent { get; set; }
        public Conjuction_Phrase() { }
        public Conjuction_Phrase(string phrase) { }
        public Conjuction_Phrase(WordArray costituent)
        {
            _Costituent = costituent.JoinToString(' ');
        }
        public Conjuction_Phrase(Word conj) { }
        internal void AddConj(Word conj)
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            return base.ToString();
        }
    }
    public class Pronoun_Phrase
    {
        public Word _Prep { get; set; }
        public Word _Art { get; set; }
        public Word _Pronoun { get; set; }
        public string _Costituent { get; set; }
        public Pronoun_Phrase() { }
        public Pronoun_Phrase(string phrase) { }
        public Pronoun_Phrase(WordArray costituent)
        {
            _Costituent = costituent.JoinToString(' ');
        }
        public Pronoun_Phrase(Word prep, Word art, Word pronoun) { }
        public override string ToString()
        {
            return base.ToString();
        }
    }
    public class Adverb_Phrase
    {
        public List<Word> _Adverb { get; set; }
        public Word _Conj { get; set; }
        public Word _Pronoun { get; set; }
        public string _Costituent { get; set; }
        public Adverb_Phrase() { }
        public Adverb_Phrase(string phrase) { }
        public Adverb_Phrase(WordArray costituent)
        {
            _Costituent = costituent.JoinToString(' ');
        }
    }
    #endregion


    public class Phrase
    {
        //forma attiva
        //forma passiva if verbo essere composto=>subject=noun & object=prep

        public string _Text { get; set; }
        public CostituentArray _TextinArray { get; set; }
        List<Noun_Phrase> _Actor { get; set; }
        public List<Verb_Prepositional_Noun_Phrase> _Action { get; set; }//Verbs with its Propositions and/or Nouns
        public List<Phrase> _Dipendent { get; set; }
        public Phrase()
        {
            _Text = null;
            _Actor = new List<Noun_Phrase>();
            _Action = new List<Verb_Prepositional_Noun_Phrase>();
            _Dipendent = new List<Phrase>();
            _TextinArray = new CostituentArray();
        }

        public Phrase(string phrase)
        {
            _Text = phrase;
            string[] splitword = phrase.Split(new char[] { ' ' });

            WordArray _Words_Phrase = new WordArray();
            foreach (string s in splitword)
            {
                if (s != " " || s != null)
                {
                    Word _Word = new Word(s);
                    _Words_Phrase.Add(_Word);
                }
            }
            Sentence sentence = new Sentence();
            sentence = new Sentence(_Words_Phrase);
            _TextinArray = sentence._CostituentArray;
            new Phrase(sentence._CostituentArray);

        }
        public Phrase(CostituentArray phrase)
        {
            int posVerb = -1;
            bool ThereIsVerb = false;
            int i = 0;
            string subj = null;
            string pred = null;
            string obj = null;
            List<string> text = new List<string>();

            do { i++; } while (phrase[i]._Type == "VERB_PHRASE");
            posVerb = i - 1;
            if (posVerb != 0)
            {
                for (int y = 0; y <= posVerb - 1; y++)
                    text.Add(phrase[y]._Sentence);
                if (text != null)
                {
                    Console.WriteLine("_Subject: " + text.Aggregate((a, b) => a + ' ' + b));
                    subj = text.Aggregate((a, b) => a + ' ' + b);
                }
            }

            Console.WriteLine("_Predicate: " + phrase[posVerb]._Sentence);
            pred = phrase[posVerb]._Sentence;

            text = null;
            text = new List<string>();
            for (int y = posVerb + 1; y <= phrase.Count - 1; y++)
                text.Add(phrase[y]._Sentence);
            Console.WriteLine("_Object: " + text.Aggregate((a, b) => a + ' ' + b));
            obj = text.Aggregate((a, b) => a + ' ' + b);

        }
    }

    class cnojuction
    {
        public WordArray[] _Conjunctions { get; set; } // congiunzioni e avverbi
                                                       // COnmgiunzioni Subordinanti
        public Dictionary<string, string[]> Introducers = new Dictionary<string, string[]>
        {
            {"casuali", new string[]{"siccome","poichè", "perchè", "in quanto che", "giacchè", "dacchè", "dal momento che", "per via che", "visto che", "dato che", "come"} },
            {"finali", new string[]{"affinchè", "perchè", "acciocchè"} },
            {"consecutive", new string[]{"cosicchè","tanto che", "in modo che", "così ... che", "tanto ... che"} },
            {"temporali", new string[]{"quando","finchè", "fin quando", "fintantoche", "da che", "da quando", "dopo che", "prima che", "intanto che", "(non) appena", "ogni qual volta", "ogni volta che", "ora che", "mentre" } },
            {"dichiarative", new string[]{"anche se", "anche quando", "qualora","nonostante","benche", "sebbene", "quantunque"} },
            {"condizionali", new string[]{"che","come" } },
            {"modali", new string[]{"se","qualora", "purchè", "a condizione che", "a patto che", "laddove" } },
            {"avversative", new string[]{"mentre","quando"} },
            {"eccettuative", new string[]{"come","come se", "nel modo che"} },
            {"interrogative_dirette", new string[]{"come","come se", "nel modo che"} },
            {"comparative", new string[]{"come","come se", "nel modo che"} },
            {"relative", new string[]{"il quale","la quale", "i quali", " le quali", "cui", "che", "chi"} }
        };
    }
    public class Proposition
    {
        public string Closer { get; set; }
        public Proposition[] Subordinata { get; set; }

        public WordArray[] _Words;
        public Sentence sentence;
          
        public WordArray[] _Conjunctions { get; set; } // congiunzioni e avverbi

        public Proposition() { }
        public Proposition(string phrase)
        {

        }

        /*
        //KIND PROPOSITION
        private string KindOfProposition()
        {
            if (IsIndipendent()) return string.Format("Proposizione Principale");
            if (IsDipendent()) return string.Format("Proposizione Secondaria");
            if (IsCoordinant()) return string.Format("Proposizione Coordinante");
            else return null;
        }
        public bool IsIndipendent()
        {
            if ((_AOL._Composition.Subject._NounPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._VerbPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._PrepositionPhrase == null) &&
                (_AOL._Composition.VerbalPhrase._NounPhrase != null)) return true;
            else return false;
        }
        public bool IsDipendent()
        {
            if ((_AOL._Composition.Subject._NounPhrase == null) &&
                (_AOL._Composition.VerbalPhrase._VerbPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._PrepositionPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._NounPhrase == null)) return true;
            else return false;
        }
        public bool IsCoordinant()
        {
            if ((_AOL._Composition.Subject._NounPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._VerbPhrase != null) &&
                (_AOL._Composition.VerbalPhrase._PrepositionPhrase != null) ||
                (_AOL._Composition.VerbalPhrase._NounPhrase != null)) return true;
            else return false;
        }*/
        


        public class Phrase
        {
            public string[] SUBJECT { get; set; }
            public string[] VERB { get; set; }
            public string[] NOUNPHRASE { get; set; }
            public Phrase()
            {
                SUBJECT = null;
                VERB = null;
                NOUNPHRASE = null;
            }
            internal bool IsSubject(Dictionary<string, string>.ValueCollection values)
            {
                bool found = false;
                foreach (string value in values)
                    if ((value.Contains("art.")) && (value.Contains("s.")) && (value.Contains("agg.")))
                        found = true;
                return found;
            }
            internal bool IsVerb(Dictionary<string, string>.ValueCollection values)
            {
                bool found = false;
                foreach (string value in values)
                    if ((value.Contains("v."))
                       || (value.Contains("verb."))
                       || (value.Contains("intr."))
                       || (value.Contains("tr."))
                       || (value.Contains("pron.")))
                        found = true;
                return found;
            }
            public bool IsDirectPhrase(Dictionary<string, string>.ValueCollection values)
            {
                bool found = false;
                foreach (string value in values)
                    if ((value.Contains("art."))
                      || (value.Contains("s."))
                      || (value.Contains("agg.")))
                        found = true;
                return found;
            }
            public bool IsIndirectPhrase(Dictionary<string, string>.ValueCollection values)
            {
                bool found = false;
                foreach (string value in values)
                    if ((value.Contains("art."))
                       || (value.Contains("s."))
                       || (value.Contains("agg."))
                       || (value.Contains("pron."))
                       || (value.Contains("prep."))
                       || (value.Contains("loc."))
                       || (value.Contains("cong.")))
                        found = true;
                return found;
            }
        }
        bool HasIndipendens(Phrase phrase)
        {   // must contains Sobject + verb + complement

            if ((phrase.SUBJECT != null)
              && (phrase.VERB != null)
              && (phrase.NOUNPHRASE == null))
                return true;
            else return false;
        }
        bool HasDipendens(Phrase phrase)
        {   // must contains more complemtes that's referred to Subject
            if ((phrase.SUBJECT == null)
             && (phrase.VERB != null)
             && (phrase.NOUNPHRASE == null))
                return true;
            else return false;
        }
        bool HasCoordinant(Phrase phrase)
        {   // must contains conclusion introducted by avverbs
            if ((phrase.SUBJECT == null)
             && (phrase.VERB != null)
             && (phrase.NOUNPHRASE == null))
                return true;
            else return false;
        }
        bool IsSimple(Phrase phrase)
        {
            if (HasIndipendens(phrase)) return true;
            else return false;
        }
        bool IsComposed(Phrase phrase)
        {
            if (IsSimple(phrase) && HasDipendens(phrase)) return true;
            else return false;
        }
        bool IsComplex(Phrase phrase)
        {
            if (IsComposed(phrase) && HasCoordinant(phrase)) return true;
            else return false;
        }
    }
}
