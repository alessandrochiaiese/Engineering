using System.Collections.Generic;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Suffix
    {
        //suffissi agentivi e suffissi strumentali, che formano nuovi sostantivi da un precedente sostantivo
        //agentivi: giornalaio, giornalista, colonizzatore, postino
        //strumentali: contatore, colino
        //suffissi_valutativi(peggiorativi, vezzeggiativi ecc.)
        string[] suffissi_agentivi_strumentali = new string[] { "aio", "aia", "ai", "ista", "tore", "trice", "ino", "otto" };
        string[] suffissi_valutativi = new string[] { "ino", "ini", "ina", "ine", "one", "accio", "accia", "acci", "acce", "otto", "ucolo", "astro" };
        string[] suffissoide = new string[] { "archia", "cero", "cida", "cinesi", "comio", "crazia", "crono", "derma", "dromo", "elio", "fagia", "fago", "filia", "fobia", "fono", "fonia", "geno", "genia", "gene", "gonia", "grafia", "grafie", "gramma", "iatra", "lito", "lita", "lite", "logia", "machia", "mania", "manie", "manzia", "metro", "morfo", "opoli", "potamo", "scopia", "teca", "teche", "tomia", "tropo", "ttero", "urgia", "urgo", "voro" };

        string[] suffissi_avverbali = new string[] { "mente", "oni" };
        string[] suffissi_verbali = new string[] { "are", "arre", "arsi", "ere", "ersi", "orre", "orsi", "urre", "ursi", "ire", "irsi" };
        string[] suffissi_nominali = new string[] { "accio", "aggine", "aggio", "aglia", "aio", "ame", "ano", "anza", "asco", "astro", "ata", "ato", "azzo", "enza", "eria", "esco", "ese", "età", "etto", "ezza", "fero", "icciolo", "iere", "ino", "iolo", "ismo", "ista", "legio", "oide", "one", "osi", "ota", "oto", "otto", "tore", "tura", "uccio", "ucolo", "ume", "uto", "uzzo", "zione" };
        string[] suffissi_aggittivali = new string[] { "ale", "ambulo", "ario", "bile", "ese", "evole", "frago", "fraga", "fugo", "ico", "ica", "iche", "ici", "issimo", "issima", "issimi", "issime", "oso", "osa", "ose", "osi", "ota", "oto", "vago", "tivo", "torio", "mente", "abilmente" };
        public string[] allsuffix
        {
            get
            {
                return SetSuffix().ToArray();
            }
            set
            {
                value = allsuffix;
            }
        }
        

        List<string> SetSuffix()
        {
            List<string> suffissi = new List<string>();
            suffissi.AddRange(suffissi_agentivi_strumentali);
            suffissi.AddRange(suffissi_valutativi);
            suffissi.AddRange(suffissoide);
            suffissi.AddRange(suffissi_nominali);
            suffissi.AddRange(suffissi_verbali);
            suffissi.AddRange(suffissi_avverbali);
            suffissi.AddRange(suffissi_aggittivali);
            suffissi = suffissi.ToArray().Distinct().ToList();
            return suffissi;
        }
    }
}
