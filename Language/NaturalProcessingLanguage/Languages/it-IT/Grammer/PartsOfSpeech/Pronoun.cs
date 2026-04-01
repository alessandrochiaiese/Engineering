using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Pronoun
    {
        public List<string> before = new List<string>() { "prep", "simpl", "art" };
        public List<string> after = new List<string>() { "cong", "pron" };
        string _Pronoun { get; set; }
        public Pronoun() { _Pronoun = null; }
        public Pronoun(string word) { } 

        Dictionary<int, List<string>> _Personal = new Dictionary<int, List<string>>()
        {
            { 1, new List<string> { "io"} },
            { 2, new List<string> { "tu"} },
            { 3, new List<string> { "esso", "essa", "egli","lui", "lei", "ella", "ello" } },
            { 4, new List<string> { "noi","noialtri"} },
            { 5, new List<string> { "voi","voialtri"} },
            { 6, new List<string> { "essi", "esse","eglino","loro", "elle", "elleno", "elli" } },
        };
        List<string> _Relative = new List<string>() { "checché", "checchessia", "chente", "chicchefosse", "chicchessia", "chissisia", "ciò", "ciocché", "cui", "che", "si", "relativi", "relativo", "relativa", "relative" };
        public Dictionary<int, string[]> _Possessive = new Dictionary<int, string[]>()
        {
            { 0, new string[] { "proprio","propri","propria", "proprie"} },
            { 1, new string[] { "mio","miei","mia", "mie"} },
            { 2, new string[] { "tuo","suoi","tua","tue"} },
            { 3, new string[] { "suo", "suoi","sua", "sue"  } },
            { 4, new string[] { "nostro", "nostri","nostra","nostre"} },
            { 5, new string[] { "vostro", "vostri","vostra","vostre"} },
            { 6, new string[] { "loro" , "loro" , "loro" , "loro", } },
        };
        List<string> _Dimostrative = new List<string>() { "altrui", "codesti", "codesto", "codestui", "colei", "coloro", "colui", "costei", "costoro", "costui", "cotale", "cotestei", "cotestoro", "cotestui", "esto", "quegli", "quello", "questi", "questo", "stesso" };
        List<string> _Indefined = new List<string>() { "alcunché", "alcuno", "alquanto", "altrettale", "altrettanto", "altri", "altro", "ambedue", "amendue", "cadauno", "certuno", "chiunque", "ciascheduno", "ciascuno", "cotanto", "dimolto", "entrambi", "medesimo", "niente", "nessuno", "niuno", "nimo", "nulla", "nullo", "ognuno", "parecchio", "po'", "poco", "qualche", "qualcosa", "qualcuno", "qualchessia", "qualunque", "quantunque", "talaltro", "tale", "taluno", "tantino", "tanto", "tot", "tramendue", "troppo", "tutto", "vario" };

        List<string> _Question_Answer = new List<string>() { "chi", "cosa", "che", "quanto", "dove", "quando", "certo", "sì", "no", "forse", "probabilmente" };
        Dictionary<int, List<string>> _Particle = new Dictionary<int, List<string>>()
        {
            { 1, new List<string> { "mi","me"} },
            { 2, new List<string> { "ti","te"} },
            { 3, new List<string> { "si","se","ne", "gliela", "gliele", "glielo","glieli","gliene"} },
            { 4, new List<string> { "ci","ce"} },
            { 5, new List<string> { "vi","ve"} },
            { 6, new List<string> { "si","se","ne"} },
        };
    }

}
