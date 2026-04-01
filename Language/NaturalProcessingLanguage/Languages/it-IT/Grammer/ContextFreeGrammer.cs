using Language.NaturalProcessinglanguage.Languages.it_IT.Grammer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessingLanguage.Languages.it_IT.Grammer
{
    public class ContextFreeGrammar
    {
        public ContextFreeGrammar(string text)
        {
            string patternPeriod = "(?<period>.*?)(?<point>[.!?])";

            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);

            // Report the number of matches found.
            Console.WriteLine("****TEXT:\n{0}", text);
            Console.WriteLine("\n\n");
            // Report on each match.
            foreach (Match mtcper in mtcpers)
            {
                GroupCollection grper = mtcper.Groups;
                string period = grper["period"].Value;
                char point = grper["point"].Value[0];
                //Console.WriteLine("\n**PERIOD:\t'{0}'\n**POINT: {1}", period, point);

                Period Period = new Period(period.ToLower(), point);
            }
        }
        // take first conjuction and add in list for any element in list add secondary (subordinata)


    }
    public class PorterStemmer
    {
        public string StemWord(string word)
        {
            Verb verb = new Verb(word);
            if (verb.founddesin != null)
            {

                string radix = word.Substring(word.Count() - verb.coniug.Count() - 1).Trim();
                word = radix + verb.founddesin;
            }
            Prefix pref = new Prefix();
            Suffix suff = new Suffix();
            foreach (string s in suff.allsuffix.OrderByDescending(x => x)) if (word.EndsWith(s) == true) word = word.Substring(0, word.Count() - s.Count() - 1).Trim();
            foreach (string s in pref.allprefix.OrderByDescending(x => x)) if (word.StartsWith(s) == true) word = word.Substring(word.Count() - s.Count()).Trim();
            return word;
        }

    }
    class Gammar
    {
        string[] grammarlist = new string[]
        {
        "m.", "f.",
        "sing.", "pl.",
        "determ.", "indeterm.",
        "indef.", "interr.", "num.", "pers.", "poss.", "dimostr.", "rel.", "numer.", "indef.",
        "impers.","inter.", "loc.",
        "comp.", "condiz.", "congtv.", "fut.", "gerund.", "imperat.", "imperf.",
        "cong.",
        "sempl.", "comp.",
        "loc.", "onomat."
        };
        public static Dictionary<string, string[]> Grammar()
        {
            Dictionary<string, string[]> Gram = new Dictionary<string, string[]>()
            {
                { "art.", new string[] { "determ.", "indeterm.", "m.", "f.", "sing.", "pl." } },
                { "s.", new string[] { "m.", "f.", "sing.", "pl." } },
                { "agg.", new string[] { "indef.", "interr.", "num.", "m.", "f.", "sing.", "pl." } },
                { "pron.", new string[] { "pers.", "poss.", "dimostr.", "rel.", "numer.", "indef.", "impers." } },
                { "avv.", new string[] { "inter.", "loc." } },
                { "v.", new string[] { "comp.", "condiz.", "congtv.", "fut.", "gerund.", "imperat.", "imperf." } },
                { "cong.", new string[] { } },
                { "prep.", new string[] { "comp." } },
                { "inter.", new string[] { "loc.", "onomat." }}
            };

            return Gram;
        }
    }
    #region Gramm
    //database due entita: radice e desinenze; e relazioni
    
    #endregion


}
