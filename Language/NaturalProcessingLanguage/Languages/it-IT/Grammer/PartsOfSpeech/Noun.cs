using System.Collections.Generic;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Noun
    {
        public List<string> before = new List<string>() { "art", "agg", "pron" };
        public List<string> after = new List<string>() { "atono", "v", "agg" };
        public Noun() { }
        public Noun(string word) { } 
    }
}
