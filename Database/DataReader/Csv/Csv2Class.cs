//using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;

namespace DatabaseManagementSystem.DataReader.Csv
{
    class ReadDataFromCSVFile
    {
        ReadDataFromCSVFile(string csv_file_path)
        {
            //DataTable csvData = GetDataTabletFromCSVFile(csv_file_path);
            //Console.WriteLine("Rows count:" + csvData.Rows.Count);
            Console.ReadLine();
        }

        /* private void GetDataTabletFromCSVFile(string csv_file_path)
        {
            DataTable dt = new DataTable();
            //dt.TableName = fileName;

            try
            {
                using (TextFieldParser csvReader = new TextFieldParser(csv_file_path))
                {
                    csvReader.SetDelimiters(new string[] { "," });
                    csvReader.HasFieldsEnclosedInQuotes = true;
                    string[] colFields = csvReader.ReadFields();
                    //foreach (string column in colFields)
                    //{
                    //    DataColumn datecolumn = new DataColumn(column);
                    //    datecolumn.AllowDBNull = true;
                    //    dt.Columns.Add(datecolumn);
                    //}
                    dt.Columns.AddRange(new DataColumn[8] {
                    new DataColumn("Symbol", typeof(string)),
                new DataColumn("ISIN", typeof(string)),
                new DataColumn("Company", typeof(string)),
                new DataColumn("FirstListingDate", typeof(string)),
                new DataColumn("FaceValue", typeof(string)),
                new DataColumn("PaidUpValue", typeof(string)),
                new DataColumn("MarketLot",typeof(string)),
                new DataColumn("industry",typeof(string))
                });
                    while (!csvReader.EndOfData)
                    {
                        string[] fieldData = csvReader.ReadFields();
                        //Making empty value as null
                        for (int i = 0; i < fieldData.Length; i++)
                        {
                            if (fieldData[i] == "")
                            {
                                fieldData[i] = null;
                            }
                        }
                        dt.Rows.Add(fieldData);
                    }
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location))
                        .AddJsonFile("appsettings.json");

                    var configuration = builder.Build();
                    string DBconnection = configuration.GetSection("ConnectionString").Value;
                    using (SqlConnection dbConnection = new SqlConnection(DBconnection))
                    {
                        dbConnection.Open();
                        using (SqlBulkCopy s = new SqlBulkCopy(dbConnection))
                        {
                            s.DestinationTableName = "Static.dbo.Securitiesinfo";
                            foreach (var column in dt.Columns)
                                s.ColumnMappings.Add(column.ToString(), column.ToString());
                            s.WriteToServer(dt);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                var x = ex;
            }

        }
        private static DataTable GetDataTabletFromCSVFile(string csv_file_path)
        {
            DataTable csvData = new DataTable();
            try
            {
                using (TextFieldParser csvReader = new TextFieldParser(csv_file_path))
                {
                    csvReader.SetDelimiters(new string[] { "," });
                    csvReader.HasFieldsEnclosedInQuotes = true;
                    string[] colFields = csvReader.ReadFields();
                    foreach (string column in colFields)
                    {
                        DataColumn datecolumn = new DataColumn(column);
                        datecolumn.AllowDBNull = true;
                        csvData.Columns.Add(datecolumn);
                    }
                    while (!csvReader.EndOfData)
                    {
                        string[] fieldData = csvReader.ReadFields();
                        //Making empty value as null
                        for (int i = 0; i < fieldData.Length; i++)
                        {
                            if (fieldData[i] == "")
                            {
                                fieldData[i] = null;
                            }
                        }
                        csvData.Rows.Add(fieldData);
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return csvData;
        }
       */
        static void InsertDataIntoSQLServerUsingSQLBulkCopy(DataTable csvFileData)
        {
            using (SqlConnection dbConnection = new SqlConnection("Data Source=ProductHost;Initial Catalog=yourDB;Integrated Security=SSPI;"))
            {
                dbConnection.Open();
                using (SqlBulkCopy s = new SqlBulkCopy(dbConnection))
                {
                    s.DestinationTableName = "Your table name";
                    foreach (var column in csvFileData.Columns)
                        s.ColumnMappings.Add(column.ToString(), column.ToString());
                    s.WriteToServer(csvFileData);
                }
            }
        }

        public void InsertFilesToDatabase()
        {
            //name of database table
            string databaseTableName = "TableToImportTo";

            string[] databaseTableColumns =
            {
                    "DatabaseTableColumn1", "DatabaseTableColumn2", "DatabaseTableColumn3"
               };

            //excel file information
            string excelFile = "c:\temp\testfile.xlsx";
            string excelSheetName = "Sheet1";
            string[] excelColumnNames =
            {
                    "ExcelColumn1", "ExcelColumn2", "ExcelColumn3"
               };

            //Import excel to database
            SaveToDatabaseXlsx(excelFile, excelSheetName, excelColumnNames, databaseTableName, databaseTableColumns);

            //CSV file information
            string csvFile = "c:\temp\testfile.csv";
            string[] csvColumnNames =
          {
                    "CsvColumn1", "CsvColumn2", "CsvColumn3"
               };

            //Import CSV to database
            SaveToDatabaseCsv(csvFile, csvColumnNames, databaseTableName, databaseTableColumns);
        }
        public void SaveToDatabaseXlsx(string excelFilePath, string excelSheet, string[] excelColumns, string databaseTableName, string[] tableColumns)
        {

            string excelConnectionString =
                 $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={excelFilePath};Extended Properties=Excel 8.0";
            string sqlConnectionString = @"Data Source=(LocalDB)\MSSQLLOCALDB;Initial Catalog=DatabaseName;Integrated Security=True";

            OleDbConnection connection = new OleDbConnection(excelConnectionString);

            string query = "Select * FROM [" + excelSheet + "$]";
            connection.Open();
            DataSet ds = new DataSet();
            OleDbDataAdapter oda = new OleDbDataAdapter(query, connection);
            connection.Close();
            oda.Fill(ds);
            DataTable excelDataTable = ds.Tables[0];

            SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConnectionString)
            {
                DestinationTableName = databaseTableName
            };

            int i = 0;
            foreach (string excelColumn in excelColumns)
            {
                SqlBulkCopyColumnMapping mapItem = new SqlBulkCopyColumnMapping(excelColumn, tableColumns[i]);
                bulkCopy.ColumnMappings.Add(mapItem);
                i++;
            }

            SqlConnection sqlConnection = new SqlConnection { ConnectionString = sqlConnectionString };

            sqlConnection.Open();
            bulkCopy.WriteToServer(excelDataTable);
            sqlConnection.Close();
        }
        public void SaveToDatabaseCsv(string strCsvFilePath, string[] csvColumnNames, string strTableName, string[] tableColumns)
        {

            string csvConnectionString = "Driver={Microsoft Text Driver (*.txt; *.csv)};Dbq=" + Path.GetDirectoryName(strCsvFilePath) +
                                        ";Extensions=asc,csv,tab,txt;Persist Security Info=False";

            string sqlConnectionString = @"Data Source=(LocalDB)\MSSQLLOCALDB;Initial Catalog=DatabaseName;Integrated Security=True";

            OdbcConnection conn = new OdbcConnection(csvConnectionString.Trim());

            conn.Open();

            var sqlSelect = "select * from [" + Path.GetFileName(strCsvFilePath) + "]";
            OdbcCommand commandSourceData = new OdbcCommand(sqlSelect, conn);

            OdbcDataReader dataReader = commandSourceData.ExecuteReader();

            using (SqlBulkCopy bulkCopy =
                 new SqlBulkCopy(sqlConnectionString))
            {
                bulkCopy.DestinationTableName = strTableName;

                var intColumnCount = dataReader.FieldCount;

                if (!dataReader.HasRows)
                    return;

                // add the column mappings
                int i = 0;
                foreach (string csvCol in csvColumnNames)
                {
                    SqlBulkCopyColumnMapping mapItem = new SqlBulkCopyColumnMapping(csvCol, tableColumns[i]);
                    bulkCopy.ColumnMappings.Add(mapItem);
                    i++;
                }

                bulkCopy.WriteToServer(dataReader);
                bulkCopy.Close();
                conn.Close();
            }
        }
    }
}
