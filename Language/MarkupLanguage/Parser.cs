using System;
using System.Collections;
using System.Xml;

namespace Language.MarkupLanguage
{
    /// FindLinks is a class that will test the HTML parser. This short example will prompt for a URL and then scan that URL for links.
    /// The main entry point for the application
    class ParserMarkupLanguage
    {

        public ParserMarkupLanguage()
        {
            System.Console.Write("Enter a URL address:");
            string url = System.Console.ReadLine();
            System.Console.WriteLine("Scanning hyperlinks at: " + url);
            string page = ApplicationProgrammingLanguage.Requering(url);
            if (page == null)
            {
                System.Console.WriteLine("Can't process that type of file," +
                                          "please specify an HTML file URL.");
                return;
            }
            XmlDocument xdoc = new XmlDocument();
            xdoc.Load(page);
            ParseHTML parse = new ParseHTML();
            parse.Source = page;
            AttributeList tag2 = parse.GetTag();

            while (!parse.Eof())
            {
                char ch = parse.Parse();
                if (ch == 0)
                {
                    int j = 0;
                    AttributeList tag = parse.GetTag();
                    foreach (XmlNode jk in xdoc.ChildNodes)
                    {
                        if (tag[jk.ToString()] != null)
                        {

                            Console.WriteLine("Il Valore è:" + tag[jk.ToString()]);
                        }
                        j++;
                    }
                    if (tag["href"] != null)
                        System.Console.WriteLine("Found link: " + tag["href"].Value);
                }
            }
        }


        // Attribute holds one attribute, as is normally stored in an HTML or XML file. This includes a name, value and delimiter.
        public class Attribute : ICloneable
        {
            private string m_name;            // The name of this attribute
            private string m_value;           // The value of this attribute
            private char m_delim;             // The delimiter for the value of this attribute(i.e. " or ').

            // Construct a new Attribute.  The name, delim, and value properties can be specified here.
            public Attribute(string name, string value, char delim)
            {
                m_name = name;          /// <param name="name">The name of this attribute.</param>
                m_value = value;        /// <param name="value">The value of this attribute.</param>
                m_delim = delim;        /// <param name="delim">The delimiter character for the value.</param>
            }

            /// The default constructor.  Construct a blank attribute.
            public Attribute() : this("", "", (char)0) { }

            // Construct an attribute without a delimiter.
            /// <param name="name">The name of this attribute.</param>
            /// <param name="value">The value of this attribute.</param>
            public Attribute(String name, String value) : this(name, value, (char)0) { }

            // The delimiter for this attribute.
            public char Delim { get { return m_delim; } set { m_delim = value; } }
            // The name for this attribute.
            public string Name { get { return m_name; } set { m_name = value; } }
            // The value for this attribute.
            public string Value { get { return m_value; } set { m_value = value; } }

            #region ICloneable Members
            public virtual object Clone()
            {
                return new Attribute(m_name, m_value, m_delim);
            }
            #endregion
        }

        // The AttributeList class is used to store list of Attribute classes.
        public class AttributeList : Attribute
        {
            // An internally used Vector.  This vector contains the entire list of attributes.

            protected ArrayList m_list;
            // Make an exact copy of this object using the cloneable interface.
            /// <returns>A new object that is a clone of the specified
            /// object.</returns>
            public override Object Clone()
            {
                AttributeList rtn = new AttributeList();

                for (int i = 0; i < m_list.Count; i++)
                    rtn.Add((Attribute)this[i].Clone());

                return rtn;
            }

            // Create a new, empty, attribute list.
            public AttributeList() : base("", "")
            {
                m_list = new ArrayList();
            }

            // Add the specified attribute to the list of attributes.
            /// <param name="a">An attribute to add to this AttributeList.</param>
            public void Add(Attribute a)
            {
                m_list.Add(a);
            }

            // Clear all attributes from this AttributeList and return it to a empty state.
            public void Clear()
            {
                m_list.Clear();
            }

            // Returns true of this AttributeList is empty, with no attributes.
            /// <returns>True if this AttributeList is empty, false otherwise.</returns>
            public bool IsEmpty()
            {
                return (m_list.Count <= 0);
            }

            // If there is already an attribute with the specified name, it will have its value changed to match the specified
            // value. If there is no Attribute with the specified name, one will be created. This method is case-insensitive.
            /// <param name="name">The name of the Attribute to edit or create.  Case-insensitive.</param>
            /// <param name="value">The value to be held in this attribute.</param>
            public void Set(string name, string value)
            {
                if (name == null)
                    return;
                if (value == null)
                    value = "";

                Attribute a = this[name];

                if (a == null)
                {
                    a = new Attribute(name, value);
                    Add(a);
                }
                else a.Value = value;
            }

            // How many attributes are in this AttributeList?
            public int Count
            {
                get { return m_list.Count; }
            }

            // A list of the attributes in this AttributeList
            public ArrayList List
            {
                get { return m_list; }
            }

            // Access the individual attributes
            public Attribute this[int index]
            {
                get
                {
                    if (index < m_list.Count)
                        return (Attribute)m_list[index];
                    else
                        return null;
                }
            }

            // Access the individual attributes by name.
            public Attribute this[string index]
            {
                get
                {
                    int i = 0;

                    while (this[i] != null)
                    {
                        if (this[i].Name.ToLower().Equals((index.ToLower())))
                            return this[i];
                        i++;
                    }

                    return null;

                }
            }
        }

        // Base class for parsing tag based files, such as HTML, HTTP headers, or XML.
        public class Parse : AttributeList
        {
            // The source text that is being parsed.
            private string m_source;
            // The current position inside of the text that is being parsed.
            private int m_idx;
            // The most recently parsed attribute delimiter.
            private char m_parseDelim;
            // This most recently parsed attribute name.
            private string m_parseName;
            // The most recently parsed attribute value.
            private string m_parseValue;
            // The most recently parsed tag.
            public string m_tag;

            // Determine if the specified character is whitespace or not.

            /// <param name="ch">A character to check</param>
            /// <returns>true if the character is whitespace</returns>
            public static bool IsWhiteSpace(char ch)
            {
                return ("\t\n\r ".IndexOf(ch) != -1);
            }

            // Advance the index until past any whitespace.
            public void EatWhiteSpace()
            {
                while (!Eof())
                {
                    if (!IsWhiteSpace(GetCurrentChar()))
                        return;
                    m_idx++;
                }
            }

            // Determine if the end of the source text has been reached.
            /// <returns>True if the end of the source text has been reached.</returns>
            public bool Eof()
            {
                return (m_idx >= m_source.Length);
            }

            // Parse the attribute name.
            public void ParseAttributeName()
            {
                EatWhiteSpace();
                // get attribute name
                while (!Eof())
                {
                    if (IsWhiteSpace(GetCurrentChar()) ||
                      (GetCurrentChar() == '=') ||
                      (GetCurrentChar() == '>'))
                        break;
                    m_parseName += GetCurrentChar();
                    m_idx++;
                }
                EatWhiteSpace();
            }

            // Parse the attribute value
            public void ParseAttributeValue()
            {
                if (m_parseDelim != 0)
                    return;

                if (GetCurrentChar() == '=')
                {
                    m_idx++;
                    EatWhiteSpace();
                    if ((GetCurrentChar() == '\'') || (GetCurrentChar() == '\"'))
                    {
                        m_parseDelim = GetCurrentChar();
                        m_idx++;
                        while (GetCurrentChar() != m_parseDelim)
                        {
                            m_parseValue += GetCurrentChar();
                            m_idx++;
                        }
                        m_idx++;
                    }
                    else
                    {
                        while (!Eof() && !IsWhiteSpace(GetCurrentChar()) && (GetCurrentChar() != '>'))
                        {
                            m_parseValue += GetCurrentChar();
                            m_idx++;
                        }
                    }
                    EatWhiteSpace();
                }
            }

            /// Add a parsed attribute to the collection.
            public void AddAttribute()
            {
                Attribute a = new Attribute(m_parseName, m_parseValue, m_parseDelim);
                Add(a);
            }

            // Get the current character that is being parsed.
            /// <returns></returns>
            public char GetCurrentChar()
            {
                return GetCurrentChar(0);
            }

            // Get a few characters ahead of the current character.
            /// <param name="peek">How many characters to peek ahead for.</param>
            /// <returns>The character that was retrieved.</returns>
            public char GetCurrentChar(int peek)
            {
                if ((m_idx + peek) < m_source.Length)
                    return m_source[m_idx + peek];
                else
                    return (char)0;
            }

            // Obtain the next character and advance the index by one.
            /// <returns>The next character</returns>
            public char AdvanceCurrentChar()
            {
                return m_source[m_idx++];
            }

            // Move the index forward by one.
            public void Advance()
            {
                m_idx++;
            }

            /// The last attribute name that was encountered.
            public string ParseName
            {
                get { return m_parseName; }
                set { m_parseName = value; }
            }

            // The last attribute value that was encountered.
            public string ParseValue
            {
                get { return m_parseValue; }
                set { m_parseValue = value; }
            }

            // The last attribute delimeter that was encountered.
            public char ParseDelim
            {
                get { return m_parseDelim; }
                set { m_parseDelim = value; }
            }

            // The text that is to be parsed.
            public string Source
            {
                get { return m_source; }
                set { m_source = value; }
            }
        }

        // Summary description for ParseHTML.
        public class ParseHTML : Parse
        {
            public AttributeList GetTag()
            {
                AttributeList tag = new AttributeList();
                tag.Name = m_tag;

                foreach (Attribute x in List)
                {
                    tag.Add((Attribute)x.Clone());
                }

                return tag;
            }

            public String BuildTag()
            {
                String buffer = "<";
                buffer += m_tag;
                int i = 0;
                while (this[i] != null)

                {// has attributes
                    buffer += " ";
                    if (this[i].Value == null)
                    {
                        if (this[i].Delim != 0)
                            buffer += this[i].Delim;
                        buffer += this[i].Name;
                        if (this[i].Delim != 0)
                            buffer += this[i].Delim;
                    }
                    else
                    {
                        buffer += this[i].Name;
                        if (this[i].Value != null)
                        {
                            buffer += "=";
                            if (this[i].Delim != 0)
                                buffer += this[i].Delim;
                            buffer += this[i].Value;
                            if (this[i].Delim != 0)
                                buffer += this[i].Delim;
                        }
                    }
                    i++;
                }
                buffer += ">";
                return buffer;
            }

            protected void ParseTag()
            {
                m_tag = "";
                Clear();

                // Is it a comment?
                if ((GetCurrentChar() == '!') && (GetCurrentChar(1) == '-') && (GetCurrentChar(2) == '-'))
                {
                    while (!Eof())
                    {
                        if ((GetCurrentChar() == '-') && (GetCurrentChar(1) == '-') && (GetCurrentChar(2) == '>'))
                            break;
                        if (GetCurrentChar() != '\r')
                            m_tag += GetCurrentChar();
                        Advance();
                    }
                    m_tag += "--";
                    Advance();
                    Advance();
                    Advance();
                    ParseDelim = (char)0;
                    return;
                }

                // Find the tag name
                while (!Eof())
                {
                    if (IsWhiteSpace(GetCurrentChar()) || (GetCurrentChar() == '>'))
                        break;
                    m_tag += GetCurrentChar();
                    Advance();
                }

                EatWhiteSpace();

                // Get the attributes
                while (GetCurrentChar() != '>')
                {
                    ParseName = "";
                    ParseValue = "";
                    ParseDelim = (char)0;

                    ParseAttributeName();

                    if (GetCurrentChar() == '>')

                    {
                        AddAttribute();
                        break;
                    }

                    // Get the value(if any)
                    ParseAttributeValue();
                    AddAttribute();
                }
                Advance();
            }

            public char Parse()
            {
                if (GetCurrentChar() == '<')
                {
                    Advance();

                    char ch = char.ToUpper(GetCurrentChar());
                    if ((ch >= 'A') && (ch <= 'Z') || (ch == '!') || (ch == '/'))
                    {
                        ParseTag();
                        return (char)0;
                    }
                    else return (AdvanceCurrentChar());
                }
                else return (AdvanceCurrentChar());
            }
        }
    }

}
