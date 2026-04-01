using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PatternRecognition
{

    public class Token : Attribute
    {
        public string Name;
        public Dictionary<string, string> Attributes;
        public string Content;

        public Token(string tok)
        {
            string pattern = @"<(?<tag>(.+?)\s(?<attributes>(.+?)))>(?<content>(.*?))<\/(\k<tag>)>";
            List<string> List = new List<string>();
            Match m;
            try
            {
                m = Regex.Match(tok, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                while (m.Success)
                {
                    Name = m.Groups["tag"].Value;
                    Attributes = StringToAttributes(m.Groups["attribute"].Value);
                    Content = m.Groups["content"].Value;
                    //Console.WriteLine("Found href " + m.Groups[1] + " at " + m.Groups[1].Index);
                    m = m.NextMatch();
                }
            }
            catch (RegexMatchTimeoutException)
            {
                Console.WriteLine("The matching operation timed out.");
            }
        }
        public Dictionary<string, string> StringToAttributes(string attributes)
        {
            string pattern = @"<(?<name>(.*?))=(?<value>""(.+?)"")>";
            Dictionary<string, string> att = new Dictionary<string, string>();
            Match m;
            try
            {
                m = Regex.Match(attributes, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                while (m.Success)
                {
                    att.Add(m.Groups["name"].Value, m.Groups["value"].Value);
                    m = m.NextMatch();
                }
            }
            catch (RegexMatchTimeoutException)
            {
                Console.WriteLine("The matching operation timed out.");
            }
            return att;
        }
        public string AttributesToString()
        {
            List<string> outp = new List<string>();
            foreach (KeyValuePair<string, string> attribute in Attributes)
            {
                outp.Add(string.Format("{0}={1}", attribute.Key, attribute.Value));
            }
            return String.Join(" ", outp);
        }
        public override string ToString()
        {
            return string.Format(Content != null ? "<{0} {1}>{2}</{0}>" : "<{0} {1}/>", Name, AttributesToString(), Content);
        } 
        public void AddAttribute(Attribute _attribute)
        {
            Attributes.Add(_attribute.NAME,_attribute.VALUE);
        }
        public string AttributesToString(List<Attribute> _list)
        {
            string s = null;
            foreach (Attribute a in _list)
            {
                s.Insert(s.Count(), a.ToString() + " ");
            }
            return string.Format(s);
        }
        public bool Contains(string _target)
        {
            bool found = false;
            if (this.Contains(_target) == true)
                found = true;
            return found;
        }
    }
    public class Attribute
    {
        public string NAME;
        public string VALUE;
        public Attribute()
        {
            NAME = null;
            VALUE = null;
        }
        public Attribute(Attribute _attribute)
        {
            new Attribute(_attribute);
        }
        public Attribute(string _name, string _value)
        {
            NAME = _name;
            VALUE = _value;
        }
        public override string ToString() => string.Format(NAME + "=\"" + VALUE + "\"");
        public static bool operator ==(Attribute attr1, Attribute attr2)
        {
            return EqualityComparer<Attribute>.Default.Equals(attr1, attr2);
        }
        public static bool operator !=(Attribute attr1, Attribute attr2)
        {
            return !(attr1 == attr2);
        }
        public bool Contains(string _name, string _value)
        {
            bool found = false;
            if ((NAME.Contains(_name) == true) || (VALUE.Contains(_value) == true))
            {
                found = true;
            }
            return found;
        }
        public bool Contains(string target)
        {
            bool found = false;
            if ((Contains(target, null)) || (Contains(null, target)))
            {
                found = true;
            }
            return found;
        }


    }


}
