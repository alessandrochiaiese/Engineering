using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Language.NaturalProcessingLanguage.Languages.it_IT
{
    partial class Vocabulary
    {
        private static string connString
            = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_ConsoleApp\Vocabulary.mdf";

        public static string SelectViewStringMorphology(string word)
               => string.Format("SELECT Lemma, Morpho FROM [dbo].[Word] WHERE '@Lemma'='{0}'", word);
        public string CreateViewStringMorfology(string morfo)
               => string.Format("CREATE VIEW [dbo].[Word] AS SELECT * FROM [Word] WHERE([Morpho] LIKE '%{0}%')", morfo);
        public string CreateViewStringAlphabetic(string word)
               => string.Format("CREATE VIEW [dbo].[Word] AS SELECT * FROM [Word] WHERE([Morpho[0]] LIKE '%{0}%')", word[0]);
        /*
        public static string GetMorpho(string lemma)
        {
            string morfo = null;
            string dbProvider = ConfigurationManager.AppSettings["dbProvider"];
            string connectionString = ConfigurationManager.ConnectionStrings["SqlConnStringPubs"].ConnectionString;

            DbProviderFactory dbProviderFactory = DbProviderFactories.GetFactory(dbProvider);

            DbConnection dbConnection = dbProviderFactory.CreateConnection();

            dbConnection.ConnectionString = connectionString;
            dbConnection.Open();

            DbCommand cmd = dbProviderFactory.CreateCommand();
            cmd.Connection = dbConnection;
            cmd.CommandText = "Select * From Parola Where Lemma='" + lemma + "'";

            DbDataReader dbDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            while (dbDataReader.Read())
            {
                if (Convert.ToString(dbDataReader["Morfologia"]) == null)
                    morfo = null;
                else
                    morfo = Convert.ToString(dbDataReader["Morfologia"]);
            }
            dbDataReader.Close();
            return morfo;
        }*/
        public List<string> GetInfoWord(string query)
        {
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
                        result.Add(row["Morfologia"].ToString());
                    }
                }
                catch (SqlException se)
                { }
            }
            return result;
        }


        #region With AppSetting
        public static void ShowDB_Vocabulary(String query)
        {
            Dictionary<string, string> dictionary = GetDB_Vocabulary(query);
            foreach (KeyValuePair<string, string> v in dictionary)
                Console.WriteLine("{0} -> {1}", dictionary.Keys, dictionary.Values);
        }
        /*public static Dictionary<string, string> GetDB_Vocabulary(String Query)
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
            return list;
        }*/
        #endregion
    

        public static void InsertWordinDBDictionary(string lemma, string morpho)
        {
            string _connString = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\Vocabulary.mdf";

            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + _connString + ";Integrated Security=True";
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
        public static void InsertWordVerbinDBDictionary(string lemma, string morpho)
        {
            string _connString = Util.GetPathFile("Vocabulary","mdf");

            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + _connString + ";Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                //SqlCommand identChange = connection.CreateCommand();
                //identChange.CommandText = "SET IDENTITY_INSERT dbo.Word ON";

                connection.Open();

                String query = "INSERT INTO dbo.WordVerb (LemmaV,MorphoV) VALUES (@lemma, @morpho) SELECT SCOPE_IDENTITY()";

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
        public void InsertWordinDBDictionaryIfNotExist(string lemma, string morpho)
        {
            int lastid = 0;
            //lastid = GetDB_Vocabulary("Select * From dbo.Word Where Lemma='" + lemma + "'").Count();
            if (lastid == 0)
            {
                InsertWordinDBDictionary(lemma, morpho);
            }
            else { }
        }
        public void InsertSomeDictionaryDatabase()
        {
            string _connString = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\Vocabulary.mdf";

            int i = 0;
            //string[] words = File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\Dizionario.txt");
            string[] words = File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\Dictio.txt");
            foreach (string word in words)
                using (SqlConnection connection = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename =" + _connString + "; Integrated Security = True;"))
                {
                    SqlCommand identChange = connection.CreateCommand();
                    //identChange.CommandText = "SET IDENTITY_INSERT dbo.Parola ON";

                    connection.Open();
                    //String query = "INSERT INTO dbo.Parola (Lemma) VALUES (@lemma) SELECT SCOPE_IDENTITY()";
                    if (word.IndexOf("=") > 0)
                    {
                        String query = "INSERT INTO dbo.Parola (Lemma,Morfologia) VALUES (@lemma, @morfo) SELECT SCOPE_IDENTITY()";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", i++);
                            command.Parameters.AddWithValue("@lemma", word.Substring(0, word.IndexOf("=") - 1).Trim());
                            command.Parameters.AddWithValue("@morfo", word.Substring(word.IndexOf("=") + 1).Trim());
                            //identChange.ExecuteNonQuery();
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        String query = "INSERT INTO dbo.Parola (Lemma) VALUES (@lemma) SELECT SCOPE_IDENTITY()";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", i++);
                            command.Parameters.AddWithValue("@lemma", word);
                            command.ExecuteNonQuery();
                        }
                    }
                    connection.Close();



                }
        }

        public void deletedb()
        {
            string _connString = Util.GetPathFile("Vocabulary", "mdf");
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + _connString + ";Integrated Security=True";

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM [dbo].[Word]", con))
                    {
                        command.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (SystemException ex)
            {
            }
        }


        public static List<string> GetLemmaWord(string query)=>GetInfoDQ_Vocabulary("Lemma", query);

        public static List<string> GetMorphoWord(string query)=> GetInfoDQ_Vocabulary("Morpho", query);
        public static List<string> GetInfoDQ_Vocabulary(string column, string query)
        {
            string _connString = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\Vocabulary.mdf";

            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + _connString + ";Integrated Security=True";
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

        public static Dictionary<string, string> GetDB_Vocabulary(string Query)
        {
            string path_connString = Util.GetPathFile("Vocabulary","mdf");

            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + path_connString + ";Integrated Security=True";
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand command = new SqlCommand(Query, conn))
                    {
                        DataTable dt = new DataTable();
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
                                    dictionary.Add(row["Lemma"].ToString(), row["Morpho"].ToString());
                                }
                            }
                            catch (SqlException se)
                            { }
                        }
                    }
                }
                /*
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, conn))
                        {
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                                while (reader.Read())
                                {
                                    Console.WriteLine("Lemma: ", reader["Lemma"]);
                                    Console.Write("Morpho: ", reader["Morpho"]);
                                    dictionary.Add(reader["Lemma"].ToString(), reader["Morpho"].ToString());
                                }
                            reader.Close();
                        }
                    }
                */
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: {0}", ex);
            }
            return dictionary;
        }
        public static Dictionary<string, string> SortDictionary(Dictionary<string, string> whichDictionary)
        {
            Dictionary<string, string> sortedDictionary = new Dictionary<string, string>();
            List<string> tempList = new List<string>();
            string outValue;

            if (whichDictionary.Count > 0)
            {
                foreach (var entry in whichDictionary)
                {
                    tempList.Add(entry.Key);
                }

                tempList.Sort();

                foreach (string entry in tempList)
                {
                    if (whichDictionary.TryGetValue(entry, out outValue))
                    {
                        sortedDictionary.Add(entry, outValue);
                    }
                }
            }
            return sortedDictionary;
        }
        public static Dictionary<string, string> SortDB_Vocabulary()
        {
            Dictionary<string, string> sortedDictionary = SortDictionary(GetDB_Vocabulary("select Lemma, Morpho from Word"));

            string path = @"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\DB\dbo.Word.data.sql.txt";
            // This text is added only once to the file.
            if (!File.Exists(path))
            {

                string a = "SET IDENTITY_INSERT [dbo].[Word] ON\n";
                // Create a file to write to.
                using (StreamWriter sw = File.CreateText(path))
                    sw.WriteLine(a);
                int i = 0;
                foreach (KeyValuePair<string, string> k in sortedDictionary)
                {
                    string b = "INSERT INTO[dbo].[Word] ([Id], [Lemma], [Morpho], [Description])"
                      + "VALUES(" + i + ", N'" + k.Key + "', N'" + k.Value + "', NULL)\n";
                    using (StreamWriter sw = File.AppendText(path))
                        sw.WriteLine(b);
                    i = i + 1;
                }
                string c = "SET IDENTITY_INSERT[dbo].[Word] OFF";
                using (StreamWriter sw = File.AppendText(path))
                    sw.WriteLine(c);
            }
            return sortedDictionary;
        }

        private static void CreateTable(string connString, string sqcreate)
        {
            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = " + connString + "; Integrated Security = True;");
            SqlCommand cmd = new SqlCommand(sqcreate, con);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("Table Created Successfully");
            }
            catch (SqlException e)
            {
                Console.WriteLine("Error Generated. Details: " + e.ToString());
            }
            finally
            {
                con.Close();
                Console.ReadKey();
            }
        }
        private static void DeleteTable(string connString, string table)
        {
            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = " + connString + "; Integrated Security = True;");
            string sqlStatement = "DELETE FROM " + table;

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sqlStatement, con);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();
            }
            catch (SqlException e)
            {
                Console.WriteLine("Error Generated. Details: " + e.ToString());
            }
            finally
            {
                con.Close();
            }
        }

        public static string GetMorphoByLemma(string lemma)
        {
            Dictionary<string, string> values = GetDB_Vocabulary("Select * From Word Where Lemma like '%" + lemma + "%'");
            // Use TryGetValue.
            string test;
            if (values.TryGetValue(lemma, out test))
            {
                Console.WriteLine(test);
            }
            return test;
        }
        public void Show(string query)
        {
            Dictionary<string, string> data = GetDB_Vocabulary(query);

            // Loop over pairs with foreach.
            foreach (KeyValuePair<string, string> pair in data)
            {
                Console.WriteLine("FOREACH KEYVALUEPAIR: {0}, {1}", pair.Key, pair.Value);
            }/*
            // Use var keyword to enumerate Dictionary.
            foreach (var pair in data)
            {
                Console.WriteLine("FOREACH VAR: {0}, {1}", pair.Key, pair.Value);
            }*/
        }



    }
}
