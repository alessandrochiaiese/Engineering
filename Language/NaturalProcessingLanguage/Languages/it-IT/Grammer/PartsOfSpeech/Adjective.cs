using System;
using System.Collections.Generic;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{

    public class Adjective
    {
        public List<string> before = new List<string>() { "art", "s", "v" };
        public List<string> after = new List<string>() { "s", "v", "cong", "pron" };
        

        string _Adjective;
        int _NumberPerson { get; }
        bool _IsSingular { get; }
        bool _IsSingularTo { get; }
        bool _IsMale { get; }
        public Adjective()
        {
        }
        public Adjective(string word)
        {
            bool stop = false;
            int i = 1;
            do
            {
                int j = 1;
                do
                {
                    switch (j)
                    {
                        case 1:
                            //if index i index string[] j
                            if (_Possessive[i].Contains(word) == true)
                            {
                                _IsSingularTo = true;
                                _IsMale = true;
                                stop = true;
                            }
                            break;
                        case 2:
                            if (_Possessive[i].Contains(word) == true)
                            {
                                _IsSingularTo = false;
                                _IsMale = true;
                                stop = true;
                            }
                            break;
                        case 3:
                            if (_Possessive[i].Contains(word) == true)
                            {
                                _IsSingularTo = true;
                                _IsMale = false;
                                stop = true;
                            }
                            break;
                        case 4:
                            if (_Possessive[i].Contains(word) == true)
                            {
                                _IsSingularTo = false;
                                _IsMale = false;
                                stop = true;
                            }
                            break;
                    }
                } while (j <= 4);
                if (stop == true)
                {
                    if (i <= 3)
                        _NumberPerson = i;
                    else if (i >= 3 && i <= 6)
                        _NumberPerson = i - 3;
                    _IsSingular = true;
                }
                i++;
            } while (i <= 6);
        }
        public Dictionary<int, string[]> _Possessive = new Dictionary<int, string[]>()
        {
            { 1, new string[] { "mio","miei","mia", "mie"} },
            { 2, new string[] { "tuo","suoi","tua","tue"} },
            { 3, new string[] { "suo", "suoi","sua", "sue"  } },
            { 4, new string[] { "nostro", "nostri","nostra","nostre"} },
            { 5, new string[] { "vostro", "vostri","vostra","vostre"} },
            { 6, new string[] { "loro" , "loro" , "loro" , "loro" } },
        };

        public bool EndWithabilei(string word)
        {
            bool isaadv = false;
            if (word.EndsWith("abile") == true) isaadv = true;
            else if (word.EndsWith("abili") == true) isaadv = true;
            return isaadv;
        }
    }


}
