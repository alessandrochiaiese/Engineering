using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessingLanguage.Languages
{

    class ItalianDictionary
    {
        private List<Word> dizionario;
        private Word parola;
        public List<Word> DIZIONARIO { get { return dizionario; } set => dizionario = value; }
        public Word PAROLA { get { return parola; } set => parola = value; }
        public ItalianDictionary()
        {
            DIZIONARIO = new List<Word>();
            SetWords();
        }
        public void SetWords()
        {
            foreach (string _parola in File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\Dizionario.txt"))
            {
                PAROLA = new Word();
                PAROLA.SetWord(_parola);
                DIZIONARIO.Add(PAROLA);
            }
        }
        public class Word
        {
            private string word;
            private string[] kinds;
            private string description;
            public string WORD { get { return word; } set => word = value; }
            public string[] KINDS { get { return kinds; } set => kinds = value; }
            public string DESCRIPTION { get { return description; } set => description = value; }

            public Word()
            {
                WORD = null;
                KINDS = new string[] { };
                DESCRIPTION = null;
            }
            public Word(string _word, string[] _kinds, string _description)
            {
                WORD = _word;
                KINDS = _kinds;
                DESCRIPTION = _description;
            }

            public void SetWord(string _word)
            {
                word = _word;
            }
            public void SetKinds(string[] _kinds)
            {
                kinds = _kinds;
            }
            public void AddKinds(string _kind)
            {
                kinds = new string[] { _kind };
            }
            public void SetDescription(string _description)
            {
                description = _description;
            }
            public override string ToString()
            {
                StringBuilder @string = new StringBuilder();
                foreach (string kind in kinds)
                {
                    @string.AppendFormat(kind + "/");
                }
                return string.Format("{0}{1}{2}", word, @string, description);
            }
        }
        public static Dictionary<string, string> GetdBDictionaryIT()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string[] rows = File.ReadAllLines(@"C:\Users\Studio\source\repos\GrammarText\GrammarText\Grammar\dBDictionaryIT.txt");
            foreach (string row in rows)
            {
                string patternPeriod = @"<word.lemma=""(?<lemma>.*?)"".kind=""(?<morpho>.*?)""./>";
                Regex rx = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);
                MatchCollection matches = rx.Matches(row);

                foreach (Match match in matches)
                {
                    try
                    {
                        GroupCollection groups = match.Groups;
                        Console.WriteLine("Lemma:\t'{0}'\tMorfo: {1}", groups["lemma"].Value, groups["morpho"].Value);
                        //dictionary.Add(groups["lemma"].Value, groups["morfo"].Value);
                    }
                    catch (ArgumentException ae)
                    {

                    }
                }
            }
            return dictionary;
        }
        static public string ReadModifyit_IT()
        {
            string text = System.IO.File.ReadAllText(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\word.txt");
            string replacement = text.Replace("/YW", "=part. pass. agg.\n");
            replacement = replacement.Replace("/YSTUqrs", "=agg.\n");
            replacement = replacement.Replace("/YTqr", "=agg. m.\n");
            replacement = replacement.Replace("/VT", "=v. tr.\n");
            replacement = replacement.Replace("/VjI", "=v. tr.\n");
            replacement = replacement.Replace("/V", "=v. tr.\n");
            replacement = replacement.Replace("/X", "=v. fut.\n");
            replacement = replacement.Replace("/Utqs", "=v. tr.\n");
            replacement = replacement.Replace("/Us", "=agg. v. part. pass.\n");
            replacement = replacement.Replace("/UT", "=s. v. part. pass.\n");
            replacement = replacement.Replace("/U", "=s. v. part. pass.\n");
            replacement = replacement.Replace("/TXqr", "=v. coniug.\n");
            replacement = replacement.Replace("/TX", "=s.\n");
            replacement = replacement.Replace("/TUqrs", "=v. impers.\n");
            replacement = replacement.Replace("/TUq", "=s. comp.\n");
            replacement = replacement.Replace("/TU", "=agg.\n");
            replacement = replacement.Replace("/tvTXqrI", "=v. tr. intr.\n");
            replacement = replacement.Replace("/tvTXI", "=v. tr.\n");
            replacement = replacement.Replace("/Tqr", "=s.\n");
            replacement = replacement.Replace("/TYqr", "=s.\n");
            replacement = replacement.Replace("/Tq", "=\n");
            replacement = replacement.Replace("/T^", "=n. prop.\n");
            replacement = replacement.Replace("/tTX", "=v. 3° coniug.\n");
            replacement = replacement.Replace("/T", "=s. m.\n");
            replacement = replacement.Replace("/t", "=v. 3° coniug.\n");
            replacement = replacement.Replace("/SYW", "=agg.\n");
            replacement = replacement.Replace("/SY", "=agg.\n");
            replacement = replacement.Replace("/STUYqrs", "=agg.\n");
            replacement = replacement.Replace("/STUYWqrs", "=agg.\n");
            replacement = replacement.Replace("/STUYWq", "=agg.\n");
            replacement = replacement.Replace("/STUqrs", "=s. f.\n");
            replacement = replacement.Replace("/STqr", "=s.\n");
            replacement = replacement.Replace("/STq", "=s. m.\n");
            replacement = replacement.Replace("/STUq", "=agg.\n");
            replacement = replacement.Replace("/STUYq", "=agg.\n");
            replacement = replacement.Replace("/STU", "=s.\n");
            replacement = replacement.Replace("/ST", "=s.\n");
            replacement = replacement.Replace("/SBI", "\n");
            replacement = replacement.Replace("/S", "=s.\n");
            replacement = replacement.Replace("/RT", "\n");
            replacement = replacement.Replace("/R", "=s. dim.\n");
            replacement = replacement.Replace("/QTUqs", "=s.\n");
            replacement = replacement.Replace("/QTUqrs", "=s.\n");
            replacement = replacement.Replace("/QtUq", "=s.\n");
            replacement = replacement.Replace("/QTUR", "=agg.\n");
            replacement = replacement.Replace("/QRTUqrs", "=s.\n");
            replacement = replacement.Replace("/QTU", "=s.\n");
            replacement = replacement.Replace("/QRTU", "=s. f.\n");
            replacement = replacement.Replace("/QR", "=s.\n");
            replacement = replacement.Replace("/QN", "=s.\n");
            replacement = replacement.Replace("/Q", "=s.\n");
            replacement = replacement.Replace("/pY", "=agg. s.\n");
            replacement = replacement.Replace("/p", "=agg.\n");
            replacement = replacement.Replace("/oYW", "=agg.\n");
            replacement = replacement.Replace("/OY", "=agg. s.\n");
            replacement = replacement.Replace("/oY", "=agg. s.\n");
            replacement = replacement.Replace("/OTYWqr", "=s.\n");
            replacement = replacement.Replace("/OTWYqr", "=agg. v. part. pass.\n");
            replacement = replacement.Replace("/OTqr", "=s.\n");
            replacement = replacement.Replace("/OtqY", "=s. m.\n");
            replacement = replacement.Replace("/OtqJ", "=s. m.\n");
            replacement = replacement.Replace("/Otq", "=s.\n");
            replacement = replacement.Replace("/OT", "=s. m.\n");
            replacement = replacement.Replace("/on", "=\n");
            replacement = replacement.Replace("/o", "=s. speg.\n");
            replacement = replacement.Replace("/O", "=s.\n");
            replacement = replacement.Replace("/nYT", "=agg.\n");
            replacement = replacement.Replace("/ntq", "=s.m.\n");
            replacement = replacement.Replace("/n", "\n");
            replacement = replacement.Replace("/MTqr", "= v. rifl. 3° coniug.\n");
            replacement = replacement.Replace("/MT", "= v. rifl. 3° coniug.\n");
            replacement = replacement.Replace("/M", "= v. rifl. 3° coniug.\n");
            replacement = replacement.Replace("/mJ", "= v. part. pass.\n");
            replacement = replacement.Replace("/m", "= v. rifl. 3° coniug.\n");
            replacement = replacement.Replace("/LTqr", "=v. rifl. 2° coniug.\n");
            replacement = replacement.Replace("/LTJ", "=v. rifl. 2° coniug.\n");
            replacement = replacement.Replace("/L", "=v. rifl. 2° coniug.\n");
            replacement = replacement.Replace("/JIT", "=\n");
            replacement = replacement.Replace("/JD", "=\n");
            replacement = replacement.Replace("/I", "=v. rifl.\n");
            replacement = replacement.Replace("/HTUqrs", "=v. part. pass. 2° coniug.\n");
            replacement = replacement.Replace("/H", "=v. part. pass. 3° coniug.\n");
            replacement = replacement.Replace("/GTUqrs", "=v. part. pass. 2° coniug.\n");
            replacement = replacement.Replace("/GTU", "=v. part. pass. 2° coniug.\n");
            replacement = replacement.Replace("/FTUYqrs", "=v. part. pass. 1° coniug.\n");
            replacement = replacement.Replace("/FTUqrs", "=v. part. pass. 1° coniug.\n");
            replacement = replacement.Replace("/FYTUqrs", "=v. part. pass. 1° coniug.\n");
            replacement = replacement.Replace("/FTUqJ", "=v. part. pass. 1° coniug.\n");
            replacement = replacement.Replace("/FTUJ", "=v. part. pass.\n");
            replacement = replacement.Replace("/FTJ", "=v. part. pass.\n");
            replacement = replacement.Replace("/FT", "=v. part. pass.\n");
            replacement = replacement.Replace("/F", "=agg. v. part. pass.\n");
            replacement = replacement.Replace("/EyYJ", "=v. part. pass.\n");
            replacement = replacement.Replace("/EyY", "=v. part. pass.\n");
            replacement = replacement.Replace("/EyTUqrs", "=v. part. pass.\n");
            replacement = replacement.Replace("/EyT", "=v. part. pass.\n");
            replacement = replacement.Replace("/EyJ", "=v. part. pass.\n");
            replacement = replacement.Replace("/Ey", "=v. part. pass.\n");
            replacement = replacement.Replace("/E", "=v. gerund. 2° coniug.\n");
            replacement = replacement.Replace("/edJ", "=\n");
            replacement = replacement.Replace("/DJ", "=v. gerund.\n");
            replacement = replacement.Replace("/D", "=v. gerund. 1° coniug\n");
            replacement = replacement.Replace("/CTXqr", "=v. inf. 3° coniug.\n");
            replacement = replacement.Replace("/CTX", "=v. inf. 3° coniug.\n");
            replacement = replacement.Replace("/C", "=v. inf. 3° coniug.\n");
            replacement = replacement.Replace("/BTXqrI", "=v. inf. 2° coniug\n");
            replacement = replacement.Replace("/BTXqr", "=v. inf. 2° coniug\n");
            replacement = replacement.Replace("/BTXJ", "=v. inf. 2° coniug\n");
            replacement = replacement.Replace("/BI", "=v. inf. 2° coniug.\n");
            replacement = replacement.Replace("/B", "=v. inf. 2° coniug.\n");
            replacement = replacement.Replace("/bJ", "=v. coniug.\n");
            replacement = replacement.Replace("/ALKhlTXqrI", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ALKhlTXI", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ALKhlSI", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ALKhlJI", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ALKhlI", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ATXqr", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ATXqJ", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ATXJ", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/ATX", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/A", "=v. inf. 1° coniug.\n");
            replacement = replacement.Replace("/|!", "=num.\n");

            //Console.WriteLine($"The source string is <{text}>");
            Console.WriteLine($"The updated string is <{replacement}>");
            System.IO.File.WriteAllText(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\Dictio.txt", replacement);

            return replacement.ToString();
        }



        public string[] ReturnFullNameAbbreviation(string abbrevation)
        {
            string[] abbrevations = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\GrammarText\GrammarText\Grammar\abbreviazioni.txt");
            List<Dictionary<string, string[]>> _abbrevations = new List<Dictionary<string, string[]>>() { };

            string[] abbrpossibile = null;
            int i = 0;
            foreach (string s in abbrevations)
            {
                if (IndexPoint(s, ',').Count() > 0)
                    abbrpossibile = s.Substring(s.IndexOf('=')).Split(',');
                else
                    abbrpossibile[0] = s.Substring(s.IndexOf('='));

                _abbrevations[i].Add(s.Substring(0, s.IndexOf('=') - 1), abbrpossibile);
                i++;
            }

            string[] Kinds = new string[] { };
            foreach (Dictionary<string, string[]> a in _abbrevations)
            {
                if (a.Keys.Contains(abbrevation))
                    Kinds = new string[] { a.Values.AsParallel().ToString() };
            }
            return Kinds;
        }
        static int[] IndexPoint(string text, char character)
        {
            int[] Index = new int[] { 0 };
            for (int c = 0; c < text.Count(); c++)
                if (text[c] == character)
                    Index = new int[] { c };
            return Index;
        }
        public static string ToAbbrevations(string abbrevation)
        {
            bool found = false;
            string[] abbrevations = System.IO.File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\abbreviazioni.txt");
            int i = 0;
            do
            {
                if (abbrevations[i].StartsWith(abbrevation))
                {
                    found = true;
                }
                i++;
            } while ((found == true) || (i == abbrevations.Length));
            if (found == true)
            {
                int j = abbrevations[i].LastIndexOf('=');
                return abbrevations[i].Substring(j);
            }
            else return null;
        }


    }

}
