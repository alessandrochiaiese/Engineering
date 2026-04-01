using System.Collections.Generic;
namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Article
    {
        public List<string> before = new List<string>() { "prep", "semplice", "cong", "pron", "avv" };
        public List<string> after = new List<string>() { "agg", "s", "inf" };
        public Article() { }
        public Article(string word) { }

        public Dictionary<int, string[]> _Article_Determinated = new Dictionary<int, string[]>()
        {
            { 1, new string[] { "il","lo" ,"i","gli"} },
            { 2, new string[] { "la","le"} }
        };
        public string[] _Article_Indeterminated = new string[] { "un", "uno", "una" };

    }

}
