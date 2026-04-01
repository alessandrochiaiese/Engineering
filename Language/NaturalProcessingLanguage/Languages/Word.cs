using IntelligencBook.Language.NaturalProcessingLanguage.Languages.it_IT;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Language.NaturalProcessingLanguage.Languages
{

    // IEnumerable provides for iteration 
    // over a collection
    public class WordArray : IEnumerable
    {
        // Holds list of Animals
        private List<Word> WordList = new List<Word>();

        public WordArray(List<Word> WordList)
        {
            this.WordList = WordList;
        }
        public WordArray()
        {
            
        }

        // Indexer for AnimalFarm created with this[]
        public Word this[int index]
        {
            get
            {
                try
                {
                    return (Word)WordList[index];
                }
                catch (ArgumentOutOfRangeException e)  // CS0168
                {
                    return null;
                }
            }
            set { WordList.Insert(index, value); }
        }

        // Returns the number of values in the 
        // collection
        public int Count
        {
            get
            {
                return WordList.Count;
            }
        }

        // Returns an enumerator that is used to 
        // iterate through the collection
        IEnumerator IEnumerable.GetEnumerator()
        {
            return WordList.GetEnumerator();
        }

        internal void Add(Word word)
        {
            WordList.Add(word);
        }
        internal void Add(string word)
        {
            WordList.Add(new Word(word));
        }

        internal string JoinToString(char v)
        {
           return string.Join(v.ToString(), WordList);
        }
    }

    public class Word
    {
        public string _Lemma;
        public string _Morpho;
        public string _Kind;
        public bool _IsDelimiter;


        public string _FullMorpho;
        public string Value { get; set; }
        public string Stem { get; set; }
        public double TermFrequency { get; set; }

        /*public Word()
        {
            _Lemma = null;
            _Morpho = null;
            _Kind = null;
        }*/
        public Word(string lemma, bool isdelimiter)
        {
            if (isdelimiter == false)
            {
                _Lemma = lemma.ToLower();
                if (lemma.Contains("l'"))             _Lemma = lemma.Replace("l'", "la");
                else if (lemma.Contains("d'"))        _Lemma = lemma.Replace("d'", "di");

                _Morpho = " " + GetMorphoWord("Select * From Word Where Lemma='" + _Lemma + "'").Find(x => x.First() != null);
                if (_Morpho == null || _Morpho == " ")
                    try {
                        _Morpho = " " + GetMorphoWord("Select * From Word Where Lemma like '%" + _Lemma.Remove(_Lemma.Length-1) + "%'").Find(x => x.First() != null);
                        if (_Morpho == null || _Morpho == " ")
                            try
                            {
                                _Morpho = " " + GetMorphoWord("Select * From Word Where Lemma like '%" + _Lemma.Remove(_Lemma.Length - 2) + "%'").Find(x => x.First() != null);
                            }
                            catch (ArgumentOutOfRangeException aor) { }
                    } catch (ArgumentOutOfRangeException aor) { }
                // foreach (string morfo in GetInfoWord("Select * From Word Where Lemma='" + _Lemma + "'")) if (morfo != null)  _Morpho = morfo; else{ SearchOnGoogleWord(_Lemma); Add Word and morfo in dictionary}
                _Kind =GetKind(_Lemma);
                Console.WriteLine("{0,15}|{1,35}|{2,50}", _Lemma, _Morpho, _Kind);
            }
            else
            {
                _Lemma = lemma;
                switch (_Lemma)
                {
                    case ",":
                        _Morpho = "/comma/";
                        break;

                    case ";":
                        _Morpho = "/point_comma/";
                        break;

                    case ":":
                        _Morpho = "/point_point/";
                        break;

                    case "(":
                        _Morpho = "/begin/";
                        break;

                    case ")":
                        _Morpho = "/end/";
                        break;

                    default: break;
                }
            }

            //Console.WriteLine("{0,15}|{1,35}", _Lemma, _Morpho);
        }

        private string GetKind(string lemma)
        {
            if (GetLemmaWord("SELECT Lemma, Morpho FROM Conjuction").Contains(lemma) == true) return "cong";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Article").Contains(lemma) == true) return "art";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Noun").Contains(lemma) == true) return "s";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Pronoun").Contains(lemma) == true) return "pron";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Adjective").Contains(lemma) == true) return "agg";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Verb").Contains(lemma) == true) return "v";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Adverb").Contains(lemma) == true) return "avv";
            else if (GetLemmaWord("SELECT Lemma, Morpho FROM Preposition").Contains(lemma) == true) return "prep";
            
            else return null;
            
        }

        public static List<string> GetLemmaWord(string query)
        {
            string column = "Lemma";
            return GetInfoDQVocabulary(column, query);
        }
        public static List<string> GetMorphoWord( string query)
        {
            string column = "Morpho";
            return GetInfoDQVocabulary(column, query);
        }
        public static List<string> GetInfoDQVocabulary(string column, string query)
        {
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Studio\source\repos\GrammarText\GrammarText\Vocabulary.mdf;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connString);
            string sqlquery = query;
            SqlCommand command = new SqlCommand(sqlquery, conn);
            DataTable dt = new DataTable();
            List<string> result = new List<string>();
            using (conn)
            {
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                    foreach (var row in dt.AsEnumerable())
                    {
                        result.Add(row[column].ToString());
                    }
                }
                catch (SqlException se)
                { }
            }
            return result;
        }


        #region Database
        /*public static Dictionary<string, string> Get_Rows_Like(string pattern) //pattern 
        {
            string query = pattern; 
            Dictionary<string, string> dictionary = Get_DB_Dictionary(query);
            Console.WriteLine("{0}\t{1}", dictionary.Keys, dictionary.Values);
            return dictionary;
        }
        */
        public static string WhatKind(string Lemma)
        {
            string kind = null;

            return kind;
        }
        /*public static Dictionary<string, string> Get_DB_Dictionary(String Query)
        {
            Dictionary<string, string> list = new Dictionary<string, string>() { };
            // Get metadata from App.config file
            string dbProvider = ConfigurationManager.AppSettings["dbProvider"];
            string connectionString = ConfigurationManager.ConnectionStrings["SqlConnStringPubs"].ConnectionString;

            // Create a factory provider
            DbProviderFactory dbProviderFactory = DbProviderFactories.GetFactory(dbProvider);

            // Create a connection object
            DbConnection dbConnection = dbProviderFactory.CreateConnection();
            Console.WriteLine("Connection object: {0}", dbConnection.GetType().FullName);

            dbConnection.ConnectionString = connectionString;
            dbConnection.Open();
            Console.WriteLine("Connection string: {0}", dbConnection.ToString());

            // Create a command object.
            DbCommand cmd = dbProviderFactory.CreateCommand();
            Console.WriteLine("Command object: {0}", cmd.GetType().FullName);
            cmd.Connection = dbConnection;
            cmd.CommandText = Query;

            // Create a data reader.
            try
            {
                DbDataReader dbDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                Console.WriteLine("Data reader object: {0}", dbDataReader.GetType().FullName);

                Console.WriteLine("Command " + cmd.CommandText);

                while (dbDataReader.Read())
                {
                    try
                    {
                        list.Add(dbDataReader["Lemma"].ToString(), dbDataReader["Morpho"].ToString());
                        Console.WriteLine("Row data: {0}, {1}", dbDataReader["Lemma"], dbDataReader["Morpho"]);
                    }
                    catch (ArgumentException ae)
                    {
                        Console.WriteLine(ae.Message);
                    }
                }
                dbDataReader.Close();
            }
            catch (SqlException SqlException) { }
            return list;
        }
        */
        /*public static Dictionary<string, string> GetdBDictionaryIT()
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
                        InsertWordinDBDictionaryIfNotExist(groups["lemma"].Value, groups["morpho"].Value);
                        //dictionary.Add(groups["lemma"].Value, groups["morfo"].Value);
                    }
                    catch (ArgumentException ae)
                    {

                    }
                }
            }
            return dictionary;
        }
        public static void InsertWordinDBDictionaryIfNotExist(string lemma, string morpho)
        {
            int lastid = 0;
            lastid = Get_DB_Dictionary("Select * From dbo.Word Where Lemma='" + lemma + "'").Count();
            if (lastid == 0)
            {
                InsertWordinDBDictionary(lemma, morpho);
            }
            else { }
        }*/
        public static void InsertWordinDBDictionary(string lemma, string morpho)
        {
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Studio\source\repos\GrammarText\GrammarText\Vocabulary.mdf;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                //SqlCommand identChange = connection.CreateCommand();
                //identChange.CommandText = "SET IDENTITY_INSERT dbo.Word ON";

                connection.Open();

                String query = "INSERT INTO dbo.Word (Lemma,Morpho) VALUES (@lemma, @morpho) SELECT SCOPE_IDENTITY()";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    //command.Parameters.AddWithValue("@id", id++);
                    command.Parameters.AddWithValue("@lemma", lemma);
                    command.Parameters.AddWithValue("@morpho", morpho);
                    //identChange.ExecuteNonQuery();
                    try
                    {
                        command.ExecuteNonQuery();
                    }
                    catch (SqlException sql) { }
                }
                connection.Close();
            }

        }
        /*
        public static void CreateDictionaryDatabase()
        {
            int[] card = new int[] { 205, 105, 246, 111, 86, 85, 71, 6, 162, 3, 5, 65, 137, 44, 55, 200, 12, 155, 323, 114, 22, 58, 3, 2, 2, 14 };
            string baseurl = @"http://dizionari.repubblica.it/Italiano/";
            List<Page> Pages = new List<Page>();
            Page page = new Page();
            int IDPAROLA = 0;
            string[] NotFoundUrl = new string[] { };
            for (int i = 97; i < 123; i++)
            {
                //Console.WriteLine("WE ARE IN: " + baseurl + (char)(i) + ".php");
                //Console.WriteLine(page.ReturnTokenBy("span","class","pagination").AsEnumerable().FirstOrDefault());
                for (int j = 1; j < card[i - 97]; j++)
                {
                    if (j < 2) page = new Page(baseurl + (char)(i) + ".php");
                    else page = new Page(baseurl + (char)(i) + "_" + j + ".php");
                    foreach (string h in page.HYPERLINKS)
                    {
                        //if ((h!="A/abbate.php")&&(h!= "A/abbiatico.php")&& (h!= "A/abbiatico.php"))
                        // Console.WriteLine("\tNOW IN: " + h);
                        if (h.StartsWith((char)(i - 32) + "/") == true)
                        {
                            // Console.WriteLine("\tNOW IN: " + string.Format(baseurl + h));
                            page = new Page(baseurl + h);
                            if (page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault() == null)
                            {
                                NotFoundUrl = new string[] { h };
                                // Console.WriteLine("\t\t\t\t\t\t\tNot Found: " + h);
                                foreach (Token t in page.TOKPAGE)
                                    if (t.TAG == "a")
                                        foreach (Token.Attribute a in t.ATTRIBUTES)
                                            try
                                            {
                                                if ((a.PATH.Contains(page.ReturnTokenBy("div", "class", "defin").AsEnumerable().FirstOrDefault().PATH) == true))
                                                {
                                                    page = new Page(baseurl + (char)(i - 32) + a.VALUE.Substring(a.VALUE.LastIndexOf("/")).Trim());
                                                    //Console.WriteLine(baseurl + (char)(i-32) + a.VALUE.Substring(a.VALUE.LastIndexOf("/")).Trim());
                                                }
                                            }
                                            catch (NullReferenceException e) { Console.WriteLine(e.Message); }
                            }
                            Console.Write("\n{0,5} -> ", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT);
                            StringBuilder kindbuilder = new StringBuilder();
                            foreach (Token t in page.ReturnTokenBy("span", "class", "gram"))
                            {
                                kindbuilder.Append(t.CONTEXT + " ");
                                Console.Write(t.CONTEXT + " ");
                            }
                            using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\dBDictionaryIT.txt", true))
                            {
                                file.WriteLine("<word lemma=\"{0}\" kind=\"{1}\" />", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT, kindbuilder);
                            }
                            using (SqlConnection connection = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\Studio\source\repos\ReaderPageWeb\ReaderPageWeb\Dictionary.mdf; Integrated Security = True;"))
                            {
                                SqlCommand identChange = connection.CreateCommand();
                                identChange.CommandText = "SET IDENTITY_INSERT dbo.Parola ON";

                                connection.Open();
                                String query = "INSERT INTO dbo.Parola (Id,Lemma,Morfologia) VALUES (@id,@lemma,@morfo) SELECT SCOPE_IDENTITY()";
                                try
                                {
                                    using (SqlCommand command = new SqlCommand(query, connection))
                                    {
                                        command.Parameters.AddWithValue("@id", IDPAROLA);
                                        command.Parameters.AddWithValue("@lemma", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT);
                                        command.Parameters.AddWithValue("@morfo", page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault().CONTEXT);
                                        identChange.ExecuteNonQuery();
                                        command.ExecuteNonQuery();
                                        connection.Close();
                                    }
                                }
                                catch (NullReferenceException e)
                                {
                                    Console.WriteLine(e.Message);
                                }
                            }
                            IDPAROLA += 1;
                        }
                    }
                }
            }

        }
        */
        #endregion

        public static Dictionary<string, string[]> Grammar()
        {
            Dictionary<string, string[]> Gram = new Dictionary<string, string[]>() { };

            Gram.Add("art.", new string[] { "determ.", "indet.", "m.", "f.", "sing.", "pl." });
            Gram.Add("s.", new string[] { "m.", "f.", "sing.", "pl." });
            Gram.Add("agg.", new string[] { "indef.", "interr.", "num.", "m.", "f.", "sing.", "pl." });
            Gram.Add("pron.", new string[] { "pers.", "poss.", "dimostr.", "rel.", "num.", "indef.", "impers." });
            Gram.Add("avv.", new string[] { "interr.", "loc." });
            Gram.Add("v.", new string[] { "comp.", "condiz.", "congtv.", "fut.", "gerund.", "imperat.", "imperf.",
                                                 "indic.", "inf.", ".part", "pass.", "rem.", "rifl.", "tr.", "intr.", "pres.", "sing.", "pl.", "pers.",  });
            Gram.Add("cong.", new string[] { });
            Gram.Add("prep.", new string[] { "comp." });
            Gram.Add("inter.", new string[] { "loc.", "onomat." });

            return Gram;
        }
        public static Dictionary<string, string[]> ReturnMorphoBy(string Grammatical)
        {
            Dictionary<string, string[]> Grams = Grammar();
            // foreach (Dictionary<string, string[]> d in Grams)
            int i = 0;
            bool found = false;
            do
            {
                if (Grams.Keys.Contains(Grammatical))
                {
                    found = true;
                }
                i++;
            } while ((i <= Grams.Count) || (found));
            return Grams;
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


        public override bool Equals(object obj)
        {
            if (this.GetType() != obj.GetType()) return false;
            Word arg = (Word)obj;
            return this.Value.Equals(arg.Value, StringComparison.CurrentCultureIgnoreCase);
        }

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
        public Word()
        {
            _Lemma = null;
            _FullMorpho = null;
            _Morpho = null;
        }
        public Word(string lemma)
        {
            _Lemma = lemma.ToLower();
            ConversionReflexParticles(lemma);

            _FullMorpho = " " + Vocabulary.GetMorphoWord("Select * From Word Where Lemma='" + _Lemma + "'").Find(x => x.First() != null);
            if (_FullMorpho == null || _FullMorpho == " ")
                try
                {
                }
                catch (ArgumentOutOfRangeException aor) { }
            else if ((_FullMorpho == null || _FullMorpho == " ") && _Lemma.Contains(",") == true) _FullMorpho = "virgola";
            // foreach (string morfo in GetInfoWord("Select * From Word Where Lemma='" + _Lemma + "'")) if (morfo != null)  _Morpho = morfo; else{ SearchOnGoogleWord(_Lemma); Add Word and morfo in dictionary}

            //Console.WriteLine("{0,15}|{1,35}", _Lemma, _FullMorpho);
        }

        private void ConversionReflexParticles(string lemma)
        {
            if (lemma.Contains("n'")) _Lemma = lemma.Replace("n'", "na");

            if (lemma.Contains("l'")) _Lemma = lemma.Replace("l'", "la");
            if (lemma.Contains("d'")) _Lemma = lemma.Replace("d'", "di");

            if (lemma.Contains("L'")) _Lemma = lemma.Replace("L'", "la");
            if (lemma.Contains("D'")) _Lemma = lemma.Replace("D'", "Di");

            if (lemma.Contains("m'")) _Lemma = lemma.Replace("m'", "mi");
            if (lemma.Contains("t'")) _Lemma = lemma.Replace("t'", "ti");
            if (lemma.Contains("s'")) _Lemma = lemma.Replace("s'", "si");
            if (lemma.Contains("c'")) _Lemma = lemma.Replace("c'", "ci");
            if (lemma.Contains("v'")) _Lemma = lemma.Replace("v'", "vi");

            if (lemma.Contains("M'")) _Lemma = lemma.Replace("M'", "Mi");
            if (lemma.Contains("T'")) _Lemma = lemma.Replace("T'", "Ti");
            if (lemma.Contains("S'")) _Lemma = lemma.Replace("S'", "Si");
            if (lemma.Contains("C'")) _Lemma = lemma.Replace("C'", "Ci");
            if (lemma.Contains("V'")) _Lemma = lemma.Replace("V'", "Mi");
        }

        List<string> IsCompost(string word, string[] words)
        {
            List<string> list = new List<string>();
            int i = 0, b = 0;
            words.OrderByDescending(x => x.Length);
            bool IsEmpty = false;
            do
            {
                int j = 0;
                do
                {
                    if (words.Contains(words[j]) == true)
                    {
                        list.Add(words[j]);
                        word.Replace(words[j], "");
                    }
                    else IsEmpty = true;
                } while (j <= words.Count());

            } while (IsEmpty = true);
            return list;
        }


       
    }

}
