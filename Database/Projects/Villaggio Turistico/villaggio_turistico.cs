using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.DataScience.Database.Covid.example
{
    class villaggio_turistico
    {
        void InsertData()
        {
            string insert_clienti = "INSERT INTO [dbo].[clienti] ([codice_fiscale], [come], [cognome], [data_nascita], [indirizzo]) " +
                            "VALUES (N'AAAAAAAAAAAAAAAA', N'Alessandro', N'Chiaiese  ', N'1994-11-25', N'Via Agnano')";

            string insert_appartamenti = "INSERT INTO [dbo].[appartamenti] ([codice_appartamento], [tipo], [numero_stanze]) " +
                                        "VALUES (123, N'extra               ', 3)";

            string insert_allocazioni = "INSERT INTO [dbo].[allocazione] ([codice_cliente], [codice_appartamento], [durata]) " +
                "VALUES (N'AAAAAAAAAAAAAAAA', 123, NULL)";
        }
    }
}
