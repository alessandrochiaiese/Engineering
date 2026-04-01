using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using DataTable = System.Data.DataTable;
using Excel = Microsoft.Office.Interop.Excel;

namespace DatabaseManagementSystem.Covid
{
    partial class Covid
    {
        #region Static_Variable_Function

        static string path_case = @"C:\Users\Studio\source\repos\TISDatabase\TIS\Case\";
        string ext = ".mdf";

        public class Datas : IEnumerable
        {
            // Holds list of Sentence

            private List<Data> datas = new List<Data>();

            public Datas() { }
            public Datas(List<Data> data)
            {
                this.datas = data;
            }

            // Indexer for SentenceArray created with this[]
            public Data this[int index]
            {
                get
                {
                    try
                    {
                        return (Data)datas[index];
                    }
                    catch (ArgumentOutOfRangeException e)  // CS0168
                    {
                        return null;
                    }
                }
                set { datas.Insert(index, value); }
            }

            // Returns the number of values in the collection
            public int Count => datas.Count;
            //AddWord in new instance
            public void Add(Data data)
            {
                datas.Add(data);
            }


            // Returns an enumerator that is used to iterate through the collection
            IEnumerator IEnumerable.GetEnumerator()
            {
                return datas.GetEnumerator();
            }

        }
        public class Data
        {
            public string name { get; set; }
            public string path { get; set; }

            public Data()
            {
                name = null;
                path = null;
            }
            public Data(string name, string path)
            {
                this.name = name;
                this.path = path;
            }

        }
        Datas GetDataExercise()
        {
            string aereoporto = "aereoporto";
            string albergo = "albergo";
            string campionato_calcio = "campionato_calcio";
            string carriera_studente = "carriera_studente";
            string casa_editrice = "casa_editrice";
            string circolo_tennis = "circolo_tennis";
            string ospedale = "ospedale";
            string ristorante = "ristorante";
            string social_network = "social_network";
            string societa_consulenza = "societa_consulenza";
            string ufficio = "ufficio";
            string villaggio_turistico = "villaggio_turistico";
            string villaggio_turistico_avanzato = "villaggio_turistico_avanzato";

            string path_database = path_case + "Exercise\\";
            Datas datas = new Datas();
            datas.Add(new Data(aereoporto, path_database + trasform_name_folder(aereoporto) + "\\" + aereoporto + ext));
            datas.Add(new Data(albergo, path_database + trasform_name_folder(albergo) + "\\" + albergo + ext));
            datas.Add(new Data(campionato_calcio, path_database + trasform_name_folder(campionato_calcio) + "\\" + campionato_calcio + ext));
            datas.Add(new Data(carriera_studente, path_database + trasform_name_folder(carriera_studente) + "\\" + carriera_studente + ext));
            datas.Add(new Data(casa_editrice, path_database + trasform_name_folder(casa_editrice) + "\\" + casa_editrice + ext));
            datas.Add(new Data(circolo_tennis, path_database + trasform_name_folder(circolo_tennis) + "\\" + circolo_tennis + ext));
            datas.Add(new Data(ospedale, path_database + trasform_name_folder(ospedale) + "\\" + ospedale + ext));
            datas.Add(new Data(ristorante, path_database + trasform_name_folder(ristorante) + "\\" + ristorante + ext));
            datas.Add(new Data(social_network, path_database + trasform_name_folder(social_network) + "\\" + social_network + ext));
            datas.Add(new Data(societa_consulenza, path_database + trasform_name_folder(societa_consulenza) + "\\" + societa_consulenza + ext));
            datas.Add(new Data(ufficio, path_database + trasform_name_folder(ufficio) + "\\" + ufficio + ext));
            datas.Add(new Data(villaggio_turistico, path_database + trasform_name_folder(villaggio_turistico) + "\\" + villaggio_turistico + ext));
            datas.Add(new Data(villaggio_turistico_avanzato, path_database + trasform_name_folder(villaggio_turistico) + "\\" + villaggio_turistico_avanzato + ext));
            return datas;
        }
        static void TestProject()
        {

        }

        static string trasform_name_folder(string text)
        {
            if (text.Contains("_") == true)
                text = text.Replace("_", " ");
            if (text.Contains(",") == true)
                text = text.Replace(",", " ");

            string[] words = text.Split(' ');
            string[] owords = new string[] { };

            if (words.Length == 0)
                return null;
            else if (words.Length == 1)
                return FirstCharToUpper(text);
            else if (words.Length > 1)
            {
                foreach (string s in words)
                    owords = new string[] { FirstCharToUpper(text) };
                text = string.Join(" ", owords);
            }
            return text;
        }
        static string FirstCharToUpper(string str)
        {
            if (str.Length == 0)
                return null;
            else if (str.Length == 1)
                System.Console.WriteLine(char.ToUpper(str[0]));
            else
                System.Console.WriteLine(char.ToUpper(str[0]) + str.Substring(1));

            return str;
        }
        /*static string GetConnectionString(string path) =>
            //tring.Format(@"Data Source=(LocalDB)\MSSQLLocalDB;" +
            //"AttachDbFilename=" + name + ";" +
            //"Integrated Security = True");
            string.Format(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + path + ";Integrated Security=True");*/
        #endregion
        //void CreateTables() => GEN(Paths_Master_Create());
        //void InsertTables() => GEN(Paths_Master_Insert());

        /*  List<string> Paths_Master_Create()
          {
              List<string> list = new List<string>();
              list.Add(path + @"Aree\dati_demografici_provincia_create.sql");
              list.Add(path + @"Aree\dati_demografici_regione_create.sql");
              //list.Add(path+@"Aree\elenco_comuni_italiani_create.sql");
              list.Add(path + @"Aree\nr_banche_scuole_regione_create.sql");
              list.Add(path + @"Direttrici\aereoporti_create.sql");
              list.Add(path + @"Direttrici\autostrade_create.sql");
              list.Add(path + @"Direttrici\ferrovie_create.sql");
              list.Add(path + @"Direttrici\opere_infrastrutture_portuali_2018_create.sql");
              list.Add(path + @"Direttrici\porti_create.sql");
              list.Add(path + @"Direttrici\raccordi_autostradali_1_create.sql");
              list.Add(path + @"Direttrici\raccordi_autostradali_2_create.sql");
              list.Add(path + @"Direttrici\tangenziale_create.sql");
              list.Add(path + @"Direttrici\traffico_aereo_2017_create.sql");
              list.Add(path + @"Direttrici\traffico_aereo_2018_create.sql");
              list.Add(path + @"Direttrici\trafori_create.sql");
              list.Add(path + @"Direttrici\tratte_autostradali_in_concessione_create.sql");
              list.Add(path + @"Macroeconomia\FTSE_Italy_Small_Cap_create.sql");
              list.Add(path + @"Macroeconomia\FTSE_MIB_create.sql");
              list.Add(path + @"Macroeconomia\Italy_40_create.sql");
              list.Add(path + @"Macroeconomia\macroeconomia_create.sql");
              //list.Add(@"Ospedali\medici_piemontesi_create.sql");
              //list.Add(@"Ospedali\ospedali_italiani_create.sql");
              list.Add(@"Ristori\ristorante_create.sql");
              return list;
          }
          List<string> Paths_Master_Insert()
          {
              List<string> list = new List<string>();
              list.Add(path + @"Aree\dati_demografici_provincia_insert.sql");
              list.Add(path + @"Aree\dati_demografici_regione_insert.sql");
              //list.Add(path +@"Aree\elenco_comuni_italiani_insert.sql");
              list.Add(path + @"Aree\nr_banche_scuole_regione_insert.sql");
              list.Add(path + @"Direttrici\aereoporti_insert.sql");
              list.Add(path + @"Direttrici\autostrade_insert.sql");
              list.Add(path + @"Direttrici\ferrovie_insert.sql");
              list.Add(path + @"Direttrici\opere_infrastrutture_portuali_201_insert.sql");
              list.Add(path + @"Direttrici\porti_insert.sql");
              list.Add(path + @"Direttrici\raccordi_autostradali_1_insert.sql");
              list.Add(path + @"Direttrici\raccordi_autostradali_2_insert.sql");
              list.Add(path + @"Direttrici\tangenziale_insert.sql");
              list.Add(path + @"Direttrici\traffico_aereo_2017_insert.sql");
              list.Add(path + @"Direttrici\traffico_aereo_2018_insert.sql");
              list.Add(path + @"Direttrici\trafori_insert.sql");
              list.Add(path + @"Direttrici\tratte_autostradali_in_concessione_insert.sql");
              list.Add(path + @"Macroeconomia\FTSE_Italy_Small_Cap_insert.sql");
              list.Add(path + @"Macroeconomia\FTSE_MIB_insert.sql");
              list.Add(path + @"Macroeconomia\Italy_40_insert.sql");
              list.Add(path + @"Macroeconomia\macroeconomia_insert.sql");
              //list.Add(path +@"Ospedali\medici_piemontesi_insert.sql");
              //list.Add(path +@"Ospedali\ospedali_italiani_insert.sql");
              list.Add(path + @"Ristori\ristorante_insert.sql");
              return list;
          }
         */
        /*static void ExportDBToExcel(string connectionString, string query, string namefile)
        {
            string path = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\Excel\";
            SqlConnection cnn;

            object misValue = System.Reflection.Missing.Value;

            cnn = new SqlConnection(connectionString);
            cnn.Open();

            SqlDataAdapter dscmd = new SqlDataAdapter(query, cnn);
            System.Data.DataTable dt = new System.Data.DataTable();
            try
            {
                dscmd.Fill(dt);
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
            }
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;

            oXL = new Excel.Application();
            oXL.Visible = true;

            oWB = (Excel._Workbook)(oXL.Workbooks.Add(misValue));
            oSheet = (Excel._Worksheet)oWB.ActiveSheet;

            try
            {
                System.Data.DataTable dtAppCode =
                        dt.DefaultView.ToTable(true, "Appeal");

                foreach (DataRow appcode in dtAppCode.Rows)
                {
                    oSheet = (Excel._Worksheet)oXL.Worksheets.Add();
                    oSheet.Name = appcode[0].ToString().Replace(" ", "").
                        Replace("  ", "").Replace("/", "").
                            Replace("\\", "").Replace("*", ""); ;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                GC.Collect();
            }

            oXL.Visible = true;
            oXL.UserControl = true;

            oWB.SaveAs(path + namefile + ".xlsx", AccessMode: Excel.XlSaveAsAccessMode.xlShared);
        }
        */
        Covid(string[] args)
        {
            string pathDB = "";
            string constring = GetConnectionString(pathDB);
            List<string> list = new List<string>() {
                "GetAllBadIntoHospitalByRegion",
                "GetAllDeadByRegion",
                "GetAllDeadByRegionWithWithout",
                "GetAllSupplier",
                "GetAllSupplierArticles",
                "GetBollettinoGeographicRipartition",
                "GetBollettinoNational",
                "GetMaxRevenueSupplier",
                "GetNewPositivesIn",
                "GetRegionWithMoreNewPositiveByDensityPop",
                "GetRegionWithMoreNewPositives",
                "GetSupplierThatSellMoreArticleIn",
                "GetSupplierThatSellMoreArticlesIn"
            };
            string path = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\Query\";
            foreach (string l in list)
            {
                string path_sql = path + l + ".sql";
                //ExportDataGridViewToExcelFile(
                //    ImportQueryDatabaseToDataGridView(constring, File.ReadAllText(path_sql)),
                //    l);

                ExportDBToExcel(constring, File.ReadAllText(path_sql), l);
            }
            /*
             int number = 1;
             while (number == 1)
             {
                 Console.WriteLine("What is the database that you want to use? Type the NUMBER firstly indicated or 0 (zero) if you want to exit");
                 Console.WriteLine("1. Exercise");
                 Console.WriteLine("2. Project");

                 string typed = Console.ReadLine();
                 number = Convert.ToInt32(typed);

                 string connection_string = null;
                 switch (number)
                 {
                     case 0:
                         break;
                     case 1:
                         fun(1);
                         break;
                     case 2:
                         fun(2);
                         break;
                     default: break;
                 }
                 if (number != 0)
                 {
                     Console.WriteLine("If you want continue with another database type 1 else 0");
                     typed = Console.ReadLine();
                     number = Convert.ToInt32(typed);
                 }
             };*/
        }
        void fun(int pre_choice)
        {
            Datas files = new Datas();
            if (pre_choice == 1)
                files = GetDataExercise();
            else if (pre_choice == 2)
                //files = GetDataProject();
                TestProject();

            int choice = 1;
            while (choice == 1)
            {
                Console.WriteLine("What is the database that you want to use? Type the NUMBER firstly indicated or 0 (zero) if you want to exit");
                for (int i = 0; i <= files.Count; i++)
                {
                    Console.WriteLine((i + 1).ToString() + ". " + files[i].name);

                }

                string typed = Console.ReadLine();
                choice = Convert.ToInt32(typed);

                string connection_string = null;

                if (choice < 5 && choice > 0)
                {
                    connection_string = GetConnectionString(files[choice].path);
                }
                else if (choice != 0)
                {
                    Console.WriteLine("If you want continue with another database type 1 else 0");
                    typed = Console.ReadLine();
                    choice = Convert.ToInt32(typed);
                }

            }
        }
        static void ChoiceOperation(string connection_string)
        {
            Console.WriteLine("Connection string is: " + connection_string);
            int number = 1;
            while (number == 1)
            {
                Console.WriteLine("What is the operation that you want to do? Type the NUMBER firstly indicated or 0 (zero) if you want to exit");
                Console.WriteLine("1. CREATE");
                Console.WriteLine("2. INSERT");
                Console.WriteLine("3. SELECT");
                Console.WriteLine("4. UPDATE");
                Console.WriteLine("5. DELETE");

                string typed = Console.ReadLine();
                number = Convert.ToInt32(typed);

                switch (number)
                {
                    case 0:
                        break;
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    default: break;
                }
                if (number != 0)
                {
                    Console.WriteLine("If you want continue with another database type 1 else 0");
                    typed = Console.ReadLine();
                    number = Convert.ToInt32(typed);
                }
            };
        }

    }
    partial class Covid
    {
        static string pathDB = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\covid19.mdf";
        static string connectionString = GetConnectionString(pathDB);
        Covid()
        {
            //RunAllCreateTable();
            //ExportAllQuery();
            //GetCorrelationFTSEMIBvsTotalCase(connectionString);

            string query = "SELECT * FROM BollettinoFromData('03/03/2020')";

            DataTable dt = GetDataTableFromQuery(query, connectionString);
            double[] Xs = dt.AsEnumerable()
               .Select(row => Convert.ToDouble(row.Field<int>("_totale_ospedalizzati"), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            double[] Ys = dt.AsEnumerable()
               .Select(row => Convert.ToDouble(row.Field<int>("_totale_positivi"), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            double[] Zs = dt.AsEnumerable()
               .Select(row => Convert.ToDouble(row.Field<int>("_deceduti"), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            double[] Ws = dt.AsEnumerable()
               .Select(row => Convert.ToDouble(row.Field<int>("_tamponi"), System.Globalization.CultureInfo.InvariantCulture)).ToArray();

            double xy = Correlation(Xs, Ys);
            double xz = Correlation(Xs, Zs);
            double yz = Correlation(Ys, Zs);
            double xw = Correlation(Xs, Ws);
            double yw = Correlation(Ys, Ws);
            double zw = Correlation(Zs, Ws);


            Console.WriteLine("Correlation x,y: " + Correlation(Xs, Ys));
            Console.WriteLine("Correlation x,z: " + Correlation(Xs, Zs));
            Console.WriteLine("Correlation y,z: " + Correlation(Ys, Zs));
            Console.WriteLine("Correlation x,w: " + Correlation(Xs, Ws));
            Console.WriteLine("Correlation y,w: " + Correlation(Ys, Ws));
            Console.WriteLine("Correlation z,w: " + Correlation(Zs, Ws));

            Console.WriteLine("Correlation y,x: " + Correlation(Ys, Xs));
            Console.WriteLine("Correlation z,x: " + Correlation(Zs, Xs));
            Console.WriteLine("Correlation z,y: " + Correlation(Zs, Ys));
            Console.WriteLine("Correlation w,x: " + Correlation(Ws, Xs));
            Console.WriteLine("Correlation w,y: " + Correlation(Ws, Ys));
            Console.WriteLine("Correlation w,z: " + Correlation(Ws, Zs));

            //ViewShemaConnectionString();
            Console.ReadKey();
        }
        static void ViewShemaConnectionString(string connStr)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Get the Meta Data for Supported Schema Collections
                DataTable metaDataTable = conn.GetSchema("MetaDataCollections");

                Console.WriteLine("Meta Data for Supported Schema Collections:");
                ShowDataTable(metaDataTable, 25);
                Console.WriteLine();

                // Get the schema information of Databases in your instance
                DataTable databasesSchemaTable = conn.GetSchema("Databases");

                Console.WriteLine("Schema Information of Databases:");
                ShowDataTable(databasesSchemaTable, 25);
                Console.WriteLine();

                // First, get schema information of all the tables in current database;
                DataTable allTablesSchemaTable = conn.GetSchema("Tables");

                Console.WriteLine("Schema Information of All Tables:");
                ShowDataTable(allTablesSchemaTable, 20);
                Console.WriteLine();

                // You can specify the Catalog, Schema, Table Name, Table Type to get
                // the specified table(s).
                // You can use four restrictions for Table, so you should create a 4 members array.
                String[] tableRestrictions = new String[4];


                // First, get schema information of all the columns in current database.
                DataTable allColumnsSchemaTable = conn.GetSchema("Columns");

                Console.WriteLine("Schema Information of All Columns:");
                ShowColumns(allColumnsSchemaTable);
                Console.WriteLine();

                // You can specify the Catalog, Schema, Table Name, Column Name to get the specified column(s).
                // You can use four restrictions for Column, so you should create a 4 members array.
                String[] columnRestrictions = new String[4];

                DataTable departmentIDSchemaTable = conn.GetSchema("Columns", columnRestrictions);

                // First, get schema information of all the IndexColumns in current database
                DataTable allIndexColumnsSchemaTable = conn.GetSchema("IndexColumns");

                Console.WriteLine("Schema Information of All IndexColumns:");
                ShowIndexColumns(allIndexColumnsSchemaTable);
                Console.WriteLine();

                // You can specify the Catalog, Schema, Table Name, Constraint Name, Column Name to
                // get the specified column(s).
                // You can use five restrictions for Column, so you should create a 5 members array.
                String[] indexColumnsRestrictions = new String[5];


                DataTable courseIdIndexSchemaTable = conn.GetSchema("IndexColumns", indexColumnsRestrictions);

                ShowIndexColumns(courseIdIndexSchemaTable);
                Console.WriteLine();
            }

            Console.WriteLine("Please press any key to exit...");
            Console.ReadKey();
        }
        private static void ShowDataTable(DataTable table, Int32 length)
        {
            foreach (DataColumn col in table.Columns)
            {
                Console.Write("{0,-" + length + "}", col.ColumnName);
            }
            Console.WriteLine();

            foreach (DataRow row in table.Rows)
            {
                foreach (DataColumn col in table.Columns)
                {
                    if (col.DataType.Equals(typeof(DateTime)))
                        Console.Write("{0,-" + length + ":d}", row[col]);
                    else if (col.DataType.Equals(typeof(Decimal)))
                        Console.Write("{0,-" + length + ":C}", row[col]);
                    else
                        Console.Write("{0,-" + length + "}", row[col]);
                }
                Console.WriteLine();
            }
        }
        private static void ShowDataTable(DataTable table)
        {
            ShowDataTable(table, 14);
        }
        private static void ShowColumns(DataTable columnsTable)
        {
            var selectedRows = from info in columnsTable.AsEnumerable()
                               select new
                               {
                                   TableCatalog = info["TABLE_CATALOG"],
                                   TableSchema = info["TABLE_SCHEMA"],
                                   TableName = info["TABLE_NAME"],
                                   ColumnName = info["COLUMN_NAME"],
                                   DataType = info["DATA_TYPE"]
                               };

            Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}", "TableCatalog", "TABLE_SCHEMA",
                "TABLE_NAME", "COLUMN_NAME", "DATA_TYPE");
            foreach (var row in selectedRows)
            {
                Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}", row.TableCatalog,
                    row.TableSchema, row.TableName, row.ColumnName, row.DataType);
            }
        }
        private static void ShowIndexColumns(DataTable indexColumnsTable)
        {
            var selectedRows = from info in indexColumnsTable.AsEnumerable()
                               select new
                               {
                                   TableSchema = info["table_schema"],
                                   TableName = info["table_name"],
                                   ColumnName = info["column_name"],
                                   ConstraintSchema = info["constraint_schema"],
                                   ConstraintName = info["constraint_name"],
                                   KeyType = info["KeyType"]
                               };

            Console.WriteLine("{0,-14}{1,-11}{2,-14}{3,-18}{4,-16}{5,-8}", "table_schema", "table_name", "column_name", "constraint_schema", "constraint_name", "KeyType");
            foreach (var row in selectedRows)
            {
                Console.WriteLine("{0,-14}{1,-11}{2,-14}{3,-18}{4,-16}{5,-8}", row.TableSchema,
                    row.TableName, row.ColumnName, row.ConstraintSchema, row.ConstraintName, row.KeyType);
            }
        }

        public static Double Correlation(Double[] Xs, Double[] Ys)
        {
            Double sumX = 0;
            Double sumX2 = 0;
            Double sumY = 0;
            Double sumY2 = 0;
            Double sumXY = 0;

            int n = Xs.Length < Ys.Length ? Xs.Length : Ys.Length;

            for (int i = 0; i < n; ++i)
            {
                Double x = Xs[i];
                Double y = Ys[i];

                sumX += x;
                sumX2 += x * x;
                sumY += y;
                sumY2 += y * y;
                sumXY += x * y;
            }

            Double stdX = Math.Sqrt(sumX2 / n - sumX * sumX / n / n);
            Double stdY = Math.Sqrt(sumY2 / n - sumY * sumY / n / n);
            Double covariance = (sumXY / n - sumX * sumY / n / n);

            return covariance / stdX / stdY;
        }
        static void GetCorrelationFTSEMIBvsTotalCase(string connectionString)
        {
            Double[] Xs = new double[] { };
            Double[] Ys = new double[] { };

            string query;
            QueryingFromPaths(connectionString, new List<string>() { });

            string xquery = "";
            string yquery = "";
            DataTable xT = GetDataTableFromQuery(xquery, connectionString);
            DataTable yT = GetDataTableFromQuery(yquery, connectionString);

            Correlation(Xs, Ys);
        }
        static void ExportAllQuery()
        {
            string pathroot = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\";
            string DB = @"covid19.mdf";
            string constring = GetConnectionString(pathroot + DB);

            List<string> queryfiles = new List<string>() {
                "GetAllBadIntoHospitalByRegion",
                "GetAllDeadByRegion",
                "GetAllDeadByRegionWithWithout",
                "GetAllSupplier",
                "GetAllSupplierArticles",
                "GetBollettinoGeographicRipartition",
                "GetBollettinoNational",
                "GetMaxRevenueSupplier",
                "GetNewPositivesIn",
                "GetRegionWithMoreNewPositiveByDensityPop",
                "GetRegionWithMoreNewPositives",
                "GetSupplierThatSellMoreArticleIn",
                "GetSupplierThatSellMoreArticlesIn"
            };

            string pathquery = pathroot + @"Query\";
            string pathxls = pathroot + @"Excel\";
            foreach (string queryfile in queryfiles)
            {
                string path_sql = pathquery + queryfile + ".sql";

                ExportDataTableToExcel(GetDataTableFromQuery(File.ReadAllText(path_sql), constring), pathxls, queryfile);
                //ExportDataGridViewToExcelFile(ImportQueryDatabaseToDataGridView(constring, File.ReadAllText(path_sql)),l);
                //ExportDBToExcel(constring, File.ReadAllText(path_sql), l);
            }
        }

        static DataTable GetDataTableFromQuery(string query, string connectionString)
        {
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(query, cnn);
            DataTable myDataTable = new DataTable();
            System.Data.DataRow myRow = null;

            try
            {
                myDataAdapter.Fill(myDataTable);
                myRow = myDataTable.Rows[0];
            }
            catch { }
            finally
            {
                //cleanup
                query = null;
                myDataAdapter.Dispose();
                myDataTable.Dispose();
                myRow = null;
            }

            return myDataTable;
        }
        static void ExportDataTableToExcel(DataTable dt, string ofolder, string filename)
        {
            Microsoft.Office.Interop.Excel.Application excel;
            Microsoft.Office.Interop.Excel.Workbook worKbooK;
            Microsoft.Office.Interop.Excel.Worksheet worKsheeT;
            Microsoft.Office.Interop.Excel.Range celLrangE;

            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.Visible = true;
                excel.DisplayAlerts = false;
                worKbooK = excel.Workbooks.Add(Type.Missing);

                worKsheeT = (Microsoft.Office.Interop.Excel.Worksheet)worKbooK.ActiveSheet;
                worKsheeT.Name = filename;

                worKsheeT.Range[worKsheeT.Cells[1, 1], worKsheeT.Cells[1, dt.Columns.Count]].Merge();
                worKsheeT.Cells[1, 1] = filename;
                worKsheeT.Cells.Font.Size = 15;

                int rowcount = 2;
                foreach (DataRow datarow in dt.Rows)
                {
                    rowcount += 1;
                    for (int i = 1; i <= dt.Columns.Count; i++)
                    {
                        if (rowcount == 3)
                        {
                            worKsheeT.Cells[2, i] = dt.Columns[i - 1].ColumnName;
                            //worKsheeT.Cells.Font.Color = System.Drawing.Color.Black;
                        }

                        worKsheeT.Cells[rowcount, i] = datarow[i - 1].ToString();

                        if (rowcount > 3)
                        {
                            if (i == dt.Columns.Count)
                            {
                                if (rowcount % 2 == 0)
                                {
                                    celLrangE = worKsheeT.Range[worKsheeT.Cells[rowcount, 1], worKsheeT.Cells[rowcount, dt.Columns.Count]];
                                }
                            }
                        }
                    }
                }
                celLrangE = worKsheeT.Range[worKsheeT.Cells[1, 1], worKsheeT.Cells[rowcount, dt.Columns.Count]];
                celLrangE.EntireColumn.AutoFit();
                Microsoft.Office.Interop.Excel.Borders border = celLrangE.Borders;
                border.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                border.Weight = 2d;

                celLrangE = worKsheeT.Range[worKsheeT.Cells[1, 1], worKsheeT.Cells[2, dt.Columns.Count]];


                //Excel.ChartObjects xlCharts = (Excel.ChartObjects)worKsheeT.ChartObjects(Type.Missing);
                //Excel.ChartObject myChart = (Excel.ChartObject)xlCharts.Add(10, 80, 300, 250);
                //Excel.Chart chartPage = myChart.Chart;

                ////celLrangE = worKsheeT.get_Range("A1", "d5");
                //celLrangE = worKsheeT.get_Range("A2", GetPositionCell(rowcount, dt.Columns.Count)!=""? GetPositionCell(rowcount, dt.Columns.Count):"A2");
                //chartPage.SetSourceData(celLrangE, Type.Missing);
                //chartPage.ChartType = Excel.XlChartType.xlColumnClustered;
                ////chartPage.ChartType = Excel.XlChartType.xlPie;
                ////chartPage.ChartType = Excel.XlChartType.xlLine;
                Excel.Chart chartPage1 = CreateGraphicXls(worKsheeT, dt, 1, 10, 80);
                Excel.Chart chartPage2 = CreateGraphicXls(worKsheeT, dt, 2, 90, 150);
                Excel.Chart chartPage3 = CreateGraphicXls(worKsheeT, dt, 3, 160, 240);
                Excel.Chart chartPage4 = CreateGraphicXls(worKsheeT, dt, 4, 310, 380);
                Excel.Chart chartPage5 = CreateGraphicXls(worKsheeT, dt, 5, 450, 520);
                Excel.Chart chartPage6 = CreateGraphicXls(worKsheeT, dt, 6, 590, 660);

                worKbooK.SaveAs(filename);
                // Save the excel file at specified location
                worKbooK.SaveCopyAs(ofolder + filename + ".xlsx");

                worKbooK.Saved = true;
                worKbooK.Close();
                excel.Quit();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                worKsheeT = null;
                celLrangE = null;
                worKbooK = null;
            }
        }
        static Excel.Chart CreateGraphicXls(Excel.Worksheet worKsheeT, DataTable dt, int type, int left, int top)
        {

            Microsoft.Office.Interop.Excel.Range celLrangE;

            Excel.ChartObjects xlCharts = (Excel.ChartObjects)worKsheeT.ChartObjects(Type.Missing);
            Excel.ChartObject myChart = (Excel.ChartObject)xlCharts.Add(left, top, 500, 3250);
            Excel.Chart chartPage = myChart.Chart;

            //celLrangE = worKsheeT.get_Range("A1", "d5");
            celLrangE = worKsheeT.get_Range("A2", GetPositionCell(dt.Rows.Count, dt.Columns.Count) != "" ? GetPositionCell(dt.Rows.Count, dt.Columns.Count) : "A2");
            chartPage.SetSourceData(celLrangE, Type.Missing);

            switch (type)
            {
                case 1:
                    chartPage.ChartType = Excel.XlChartType.xlColumnClustered;
                    break;
                case 2:
                    chartPage.ChartType = Excel.XlChartType.xlPie;
                    break;
                case 3:
                    chartPage.ChartType = Excel.XlChartType.xlLine;
                    break;
                case 4:
                    chartPage.ChartType = Excel.XlChartType.xl3DBarClustered;
                    break;
                case 5:
                    chartPage.ChartType = Excel.XlChartType.xlConeBarClustered;
                    break;
                case 6:
                    chartPage.ChartType = Excel.XlChartType.xlCylinderCol;
                    break;
                default:
                    break;
            }

            return chartPage;
        }
        static string GetPositionCell(int nrows, int ncolumns)
        {
            string cellname = "";
            string combos = "abcdefghijklmnopqrstuvwxyz";
            if (ncolumns < combos.Length && ncolumns > 0)
            {
                cellname = combos[ncolumns - 1].ToString() + (nrows + 2).ToString();
            }
            return cellname;

        }
        private static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }

        #region ExcelDontWork
        private void SQLToCSV(string connection, string query, string Filename)
        {

            SqlConnection conn = new SqlConnection(connection);
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            using (System.IO.StreamWriter fs = new System.IO.StreamWriter(Filename))
            {
                // Loop through the fields and add headers
                for (int i = 0; i < dr.FieldCount; i++)
                {
                    string name = dr.GetName(i);
                    if (name.Contains(","))
                        name = "\"" + name + "\"";

                    fs.Write(name + ",");
                }
                fs.WriteLine();

                // Loop through the rows and output the data
                while (dr.Read())
                {
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        string value = dr[i].ToString();
                        if (value.Contains(","))
                            value = "\"" + value + "\"";

                        fs.Write(value + ",");
                    }
                    fs.WriteLine();
                }

                fs.Close();
            }
        }
        static DataGridView ImportQueryDatabaseToDataGridView(string connectionString, string query)
        {
            DataGridView dataGridView = new DataGridView();
            SqlConnection cnn;

            cnn = new SqlConnection(connectionString);
            cnn.Open();
            SqlDataAdapter dscmd = new SqlDataAdapter(query, cnn);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);

            dataGridView.DataSource = ds.Tables[0];
            return dataGridView;
        }
        static void ExportDataGridViewToExcelFile(DataGridView dataGridView, string namefile)
        {
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            int i = 0;
            int j = 0;

            for (i = 0; i <= dataGridView.RowCount - 1; i++)
            {
                for (j = 0; j <= dataGridView.ColumnCount - 1; j++)
                {
                    DataGridViewCell cell = dataGridView[j, i];
                    xlWorkSheet.Cells[i + 1, j + 1] = cell.Value;
                }
            }

            xlWorkBook.SaveAs(namefile + ".xls", Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            xlWorkBook.Close(true, misValue, misValue);
            xlApp.Quit();

            releaseObject(xlWorkSheet);
            releaseObject(xlWorkBook);
            releaseObject(xlApp);

            Console.WriteLine("Excel file created , you can find the file c:\\csharp.net-informations.xls");
        }
        static void ExportDBToExcel(string connectionString, string query, string namefile)
        {
            string path = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\Excel\";
            SqlConnection cnn;

            object misValue = System.Reflection.Missing.Value;

            cnn = new SqlConnection(connectionString);
            cnn.Open();

            SqlDataAdapter dscmd = new SqlDataAdapter(query, cnn);
            System.Data.DataTable dt = new System.Data.DataTable();
            try
            {
                dscmd.Fill(dt);
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
            }
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;

            oXL = new Excel.Application();
            oXL.Visible = true;

            oWB = (Excel._Workbook)(oXL.Workbooks.Add(misValue));
            oSheet = (Excel._Worksheet)oWB.ActiveSheet;

            try
            {
                System.Data.DataTable dtAppCode =
                        dt.DefaultView.ToTable(true, "Appeal");

                foreach (DataRow appcode in dtAppCode.Rows)
                {
                    oSheet = (Excel._Worksheet)oXL.Worksheets.Add();
                    oSheet.Name = appcode[0].ToString().Replace(" ", "").
                        Replace("  ", "").Replace("/", "").
                            Replace("\\", "").Replace("*", ""); ;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                GC.Collect();
            }

            oXL.Visible = true;
            oXL.UserControl = true;

            oWB.SaveAs(namefile + ".xlsx", AccessMode: Excel.XlSaveAsAccessMode.xlShared);
        }
        protected System.Data.DataTable ExportDataFromSQLServer()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection("Server=moon;Database=VipDB;Uid=vip;Pwd=DFkodj3dn"))
            {
                connection.Open();

                // Define the query to be performed to export desired data
                SqlCommand command = new SqlCommand("select * from Partners", connection);

                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

                dataAdapter.Fill(dataTable);

                var excelApplication = new Excel.Application();

                var excelWorkBook = excelApplication.Application.Workbooks.Add(Type.Missing);

                DataColumnCollection dataColumnCollection = dataTable.Columns;

                for (int i = 1; i <= dataTable.Rows.Count + 1; i++)
                {
                    for (int j = 1; j <= dataTable.Columns.Count; j++)
                    {
                        if (i == 1)
                            excelApplication.Cells[i, j] = dataColumnCollection[j - 1].ToString();
                        else
                            excelApplication.Cells[i, j] = dataTable.Rows[i - 2][j - 1].ToString();
                    }
                }

                // Save the excel file at specified location
                excelApplication.ActiveWorkbook.SaveCopyAs(@"C:\Users\Vip\Desktop\test.xlsx");

                excelApplication.ActiveWorkbook.Saved = true;

                // Close the Excel Application
                excelApplication.Quit();

                connection.Close();

                //Release or clear the COM object
                releaseObject(excelWorkBook);
                releaseObject(excelApplication);

                Console.WriteLine("Your data is exported Successfully into Excel File.");
            }
            return dataTable;
        }
        static void ExportDBToExcelFile(string connectionString, string sql, string namefile)
        {
            SqlConnection cnn;
            string data = null;
            int i = 0;
            int j = 0;

            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            cnn = new SqlConnection(connectionString);
            cnn.Open();
            SqlDataAdapter dscmd = new SqlDataAdapter(sql, cnn);
            DataSet ds = new DataSet();
            try
            {
                dscmd.Fill(ds);
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
            }
            try
            {
                for (i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    for (j = 0; j <= ds.Tables[0].Columns.Count - 1; j++)
                    {
                        data = ds.Tables[0].Rows[i].ItemArray[j].ToString();
                        xlWorkSheet.Cells[i + 1, j + 1] = data;
                    }
                }
            }
            catch (IndexOutOfRangeException iore)
            {
                Console.WriteLine(iore);
            }
            xlWorkBook.SaveAs(namefile, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            xlWorkBook.Close(true, misValue, misValue);
            xlApp.Quit();

            releaseObject(xlWorkSheet);
            releaseObject(xlWorkBook);
            releaseObject(xlApp);

            Console.WriteLine("Excel file created , you can find the file c:\\csharp.net-informations.xls");
        }
        static void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                Console.WriteLine("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        System.Data.DataTable ExportToExcel()
        {
            System.Data.DataTable table = new System.Data.DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Sex", typeof(string));
            table.Columns.Add("Subject1", typeof(int));
            table.Columns.Add("Subject2", typeof(int));
            table.Columns.Add("Subject3", typeof(int));
            table.Columns.Add("Subject4", typeof(int));
            table.Columns.Add("Subject5", typeof(int));
            table.Columns.Add("Subject6", typeof(int));
            table.Rows.Add(1, "Amar", "M", 78, 59, 72, 95, 83, 77);
            table.Rows.Add(2, "Mohit", "M", 76, 65, 85, 87, 72, 90);
            table.Rows.Add(3, "Garima", "F", 77, 73, 83, 64, 86, 63);
            table.Rows.Add(4, "jyoti", "F", 55, 77, 85, 69, 70, 86);
            table.Rows.Add(5, "Avinash", "M", 87, 73, 69, 75, 67, 81);
            table.Rows.Add(6, "Devesh", "M", 92, 87, 78, 73, 75, 72);
            return table;
        }
        #endregion


        static void RunAllCreateTable()
        {

            string path_covid = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\";
            string path_data_model = path_covid + @"DataModel\";
            string path_data_source = path_covid + @"DataSource\";

            string db_name = path_covid + @"covid19.mdf";
            string connectionString = GetConnectionString(db_name);

            List<string> list_path_data_source = new List<string> {
                "aereoporti",
                "andamento_nazionale",
                "andamento_regioni",
                "andamento_province",
                "autostrade",
                "dati_demografici_provincia",
                "dati_demografici_regione",
                "elenco_comuni_italiani",//error
                "ferrovie",
                "FTSE_Italy_Small_Cap",
                "FTSE_MIB",
                "Italy_40",
                "macroeconomia",
                "medici_piemontesi",//error
                "nr_banche_scuole_regione",
                "ospedali_italiani",
                "opere_infrastrutture_portuali",
                "porti",
                "raccordi_autostradali_1",
                "raccordi_autostradali_2",
                "ristoranti",
                "tangenziali",
                "traffico_aereo_2017",
                "traffico_aereo_2018",
                "trafori",
                "tratte_autostradali_in_concessione"
            };
            list_path_data_source = AddFirstOfAll(list_path_data_source, path_data_source);
            list_path_data_source = AddEndOfAll(list_path_data_source, ".sql");
            QueryingFromPaths(connectionString, list_path_data_source);


            List<string> list_path_data_model = new List<string> {
                "trafori",
                "telefoni",
                "tangenziali",
                "ristoranti",
                "regioni",
                "province",
                "porti",
                "ospedali",
                "nazioni",
                "medici",
                "indirizzi",
                "indiciborsa",
                "macroeconomici",
                "ferrovie",
                "email",
                "data",
                "comuni",
                "bollettini",
                "autostrade",
                "bollettino",
                "bollettino",
                "attivita",
                "aree",
                "aereoporti",

                "recapiti_email",
                "recapiti_telefoni",
                "direttrici_aereoporti",
                "direttrici_autostrade",
                "direttrici_ferrovie",
                "direttrici_porti",
                "direttrici_raccordiautostradali",
                "direttrici_tangenziali",
                "direttrici_trafori",
                "attivita_ristoranti",
                "attivita_ospedali_medici",
                "attivita_ospedali",
                "aree_regioni",
                "aree_province",
                "aree_nazioni",
                "aree_macroeconomici",
                "aree_indiciborsa",
                "aree_direttrici",
                "aree_comuni",
                "aree_bollettini",
                "aree_attivita",

            };
            list_path_data_source = AddFirstOfAll(list_path_data_model, path_data_model);
            list_path_data_source = AddEndOfAll(list_path_data_model, ".sql");
            QueryingFromPaths(connectionString, list_path_data_model);


        }
        static string GetConnectionString(string path) =>
            string.Format(@"Data Source=(LocalDB)\MSSQLLocalDB;" +
            "AttachDbFilename=" + path + ";" +
            "Integrated Security = True");
        static void QueryingFromPaths(string conStr, List<string> list)
        {
            foreach (string s in list)
            {
                //Console.WriteLine(s+ "\n"); 
                Querying(conStr, s);
            }
        }
        static void Querying(string conStr, string query)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    // Open the SqlConnection.                    
                    con.Open();
                    // The following code uses an SqlCommand based on the SqlConnection. 
                    //Console.WriteLine(query + "\n");
                    using (SqlCommand command = new SqlCommand(query, con))
                        command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.Message);//Console.ReadLine();
                }
                catch (FileNotFoundException fex)
                {
                    Console.WriteLine(fex.Message);//Console.ReadLine();
                }
            }
        }

        static void CleanOspedali()
        {
            string path = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\ospedali_letti_wrong.csv";


            string numb = "2018,200,SARDEGNA,906,2,200906,A.O.U.Cagliari,via Ospeale, 46";
            int numbcomma = getnumboccourence(numb, ',');
            Console.WriteLine(numbcomma);

            string right = "2018,200,SARDEGNA,905,2,200905,AZIENDA OSPEDALIERO UNIVERSITARIA SS,VIA COPPINO N° 26,90064,SASSARI,SS,2.1,Azienda Ospedaliera universitaria integrata con il Servizio Sanitario Nazionale,LUNGODEGENZA,26,0,0,0,26";
            int numbcommainright = getnumboccourence(right, ',');
            Console.WriteLine(numbcommainright);

            string wrong = "2018,200,SARDEGNA,906,2,200906,A.O.U.Cagliari,via Ospeale, 46,92009,CAGLIARI,CA,2.1,Azienda Ospedaliera universitaria integrata con il Servizio Sanitario Nazionale,ACUTI,415,2,48,23,488";
            int numbcommainwrong = getnumboccourence(wrong, ',');
            Console.WriteLine(numbcommainwrong);

            string[] lines = File.ReadAllLines(path);
            string text = "";
            string opath = @"C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\ospedali_letti_right.csv";
            Console.WriteLine(lines[0]);
            text = text + lines[0] + "\n";
            for (int i = 1; i <= lines.Length - 1; i++)
            {
                lines[i] = lines[i].Replace("\"", "");
                lines[i] = lines[i].Replace("'", "");
                int[] indexs = getindexs(lines[i], ',');
                int index = indexs[numbcomma - 1];

                if (getnumboccourence(lines[i], ',') == numbcommainwrong)
                {
                    StringBuilder sb = new StringBuilder(lines[i]);
                    sb[index] = ' '; // index starts at 0!
                    string buff = sb.ToString().Replace("  ", " ");
                    Console.WriteLine(buff);

                    text = text + buff + "\n";
                    //Console.WriteLine("char: " + lines[i][index] +"\n index: "+index);
                }
                else
                {
                    text = text + lines[i] + "\n";
                    Console.WriteLine(lines[i]);
                }

            }
            using (StreamWriter sw = new StreamWriter(opath))
            {
                sw.Write(text);
            }
            Console.ReadLine();
        }

        static int getnumboccourence(string work, char chara)
        {
            int contegg = 0;
            for (int i = 0; i <= work.Length - 1; i++)
                if (work[i] == chara) contegg = contegg + 1;
            return contegg;
        }
        static int[] getindexs(string work, char chara)
        {
            int[] indexs = new int[getnumboccourence(work, chara)]; int j = 0;
            for (int i = 0; i <= work.Length - 1; i++)
                if (work[i] == chara)
                {
                    indexs[j] = i;
                    j++;
                }
            return indexs;
        }
        static List<string> AddFirstOfAll(List<string> list, string str)
        {
            List<string> output = new List<string>() { };
            foreach (string l in list)
                output.Add(str + l);
            return output;
        }
        static List<string> AddEndOfAll(List<string> list, string str)
        {
            List<string> output = new List<string>() { };
            foreach (string l in list)
                output.Add(l + str);
            return output;
        }
    }
}
