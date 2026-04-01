using System;
using System.Collections.Generic;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Preposition
    {
        public List<string> before = new List<string>() { };
        public List<string> after = new List<string>() { "art", "agg", "s", "v", "avv.", "pron" };
        string _Preposition { get; set; }
        public Preposition() { _Preposition = null; }
        public Preposition(string word) { }

        string[] allprepositionsimple = { "di", "a", "da", "in", "con", "su", "per", "tra", "fra" };
        string[] otherspreposition = { "verso", "attraverso", "sotto", "sopra" };
        List<string> allprepositionarticle = new List<string>()
        {
            "dei","delle","della","dello","delle",
            "ai","alle","alla","allo","alle",
            "dai","dalle","della","dello","dalla",
            "nei","nelle","nella","nello","negli",
            "coi", "col",
            "sui","sulle","sulla","sullo","sugli"
        };
    }

}
