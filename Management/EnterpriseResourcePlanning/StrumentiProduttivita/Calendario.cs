using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    enum giorni
    {
        lunedi,
        martedi,
        mercoledi,
        giovedi,
        venerdi,
        sabato,
        domenica
    }
    enum mesi
    {
        gennaio,
        febbraio,
        marzo,
        aprile,
        maggio,
        giugno,
        luglio,
        agosto,
        settembre,
        ottobre,
        novembre,
        dicembre
    }
    class data {
        giorni gg;
        mesi mm;
        int aaaa;
        string[] giorni = new string[] {
        "lunedi",
        "martedi",
        "mercoledi",
        "giovedi",
        "venerdi",
        "sabato",
        "domenica"};
        string[] mesi = new string[] {
        "gennaio",
        "febbraio",
        "marzo",
        "aprile",
        "maggio",
        "giugno",
        "luglio",
        "agosto",
        "settembre",
        "ottobre",
        "novembre",
        "dicembre"};
        int[] gg_mm = new int[] { 31, 28, 31, 30, 31, 30, 31, 30, 31, 30, 31, 30};
        data()
        {

        }
        data(string giorno, string mese, int anno)
        {
            if (giorno == "lunedi") gg = EnterpriseResourcePlanning.giorni.lunedi;
            else if (giorno == "martedi") gg = EnterpriseResourcePlanning.giorni.martedi;
            else if (giorno == "mercoledi") gg = EnterpriseResourcePlanning.giorni.mercoledi;
            else if (giorno == "giovedi") gg = EnterpriseResourcePlanning.giorni.giovedi;
            else if (giorno == "venerdi") gg = EnterpriseResourcePlanning.giorni.venerdi;
            else if (giorno == "sabato") gg = EnterpriseResourcePlanning.giorni.sabato;
            else if (giorno == "domenica") gg = EnterpriseResourcePlanning.giorni.domenica;

            if (giorno == "gennaio") mm = EnterpriseResourcePlanning.mesi.gennaio;
            else if (giorno == "febbraio") mm = EnterpriseResourcePlanning.mesi.febbraio;
            else if (giorno == "marzo") mm = EnterpriseResourcePlanning.mesi.marzo;
            else if (giorno == "aprile") mm = EnterpriseResourcePlanning.mesi.aprile;
            else if (giorno == "maggio") mm = EnterpriseResourcePlanning.mesi.maggio;
            else if (giorno == "giugno") mm = EnterpriseResourcePlanning.mesi.giugno;
            else if (giorno == "luglio") mm = EnterpriseResourcePlanning.mesi.luglio;
            else if (giorno == "agosto") mm = EnterpriseResourcePlanning.mesi.agosto;
            else if (giorno == "settembre") mm = EnterpriseResourcePlanning.mesi.settembre;
            else if (giorno == "ottobre") mm = EnterpriseResourcePlanning.mesi.ottobre;
            else if (giorno == "novembre") mm = EnterpriseResourcePlanning.mesi.novembre;
            else if (giorno == "dicembre") mm = EnterpriseResourcePlanning.mesi.dicembre;

            aaaa = anno;
        }
        public override string ToString()
        {
            return string.Format(gg + "/" + mm +"/"+aaaa.ToString());
        }
    }
    class Calendario
    {
        struct Impegno {
            public string data;
            public string todo;
        }
        List<Impegno> impegni;
        Calendario()
        {
            this.impegni = new List<Impegno>();
        }
        Calendario(List<Impegno> impegni)
        {
            this.impegni = impegni;
        }
        void Add(string data, string todo)
        {
            Impegno impegno = new Impegno();
            impegno.data = data;
            impegno.todo = todo;
            this.impegni.Add(impegno);
        }
    }
}
