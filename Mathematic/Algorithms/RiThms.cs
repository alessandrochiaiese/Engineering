using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mathematic.Algorithms
{
    class RiThms<T>
    {
        // define an Array of Generic type with length 5  
        T[] obj = new T[5];
        int count = 0;

        // adding items mechanism into generic type  
        public void Add(T item)
        {
            //checking length  
            if (count + 1 < 6)
            {
                obj[count] = item;

            }
            count++;
        }
       
        ////indexer for foreach statement iteration  
        //public T this[int index]
        //{
        //    get { return obj[index]; }
        //    set { obj[index] = value; }
        //}


        ///<summary>
        /// Manages Frequency Distributions for items of type T
        /// </summary>
        /// 
        #region Frequency Distributions
        
        SortedList<T, Item> itemFreq = new SortedList<T, Item>();

        ///<summary>
        /// Getter for the Item Frequency list
        /// </summary>
        public SortedList<T, Item> ItemFreq { get { return itemFreq; } }
        
        ///<summary>
        /// Construct Frequency Distribution for the given list of items
        /// </summary>

        /// <param name="li">List of items to calculate for</param>
        public RiThms(List<T> li)
        {
            CalcFreqDist(li);
        }
        ///<summary>
        /// Construct Frequency Distribution for the given list of items, across all keys in itemValues
        /// </summary>

        /// <param name="li">List of items to calculate for</param>
        /// <param name="itemValues">Entire list of itemValues to include in the frequency distribution</param>
        public RiThms(List<T> li, List<T> itemValues)
        {
            CalcFreqDist(li);
            // add items to frequency distribution that are in itemValues but missing from the frequency distribution
            foreach (var v in itemValues)
            {
                if (!ItemFreq.Keys.Contains(v))
                {
                    ItemFreq.Add(v, new Item { value = v, count = 0 });
                }
            }
            // check that all values in li are in the itemValues list
            foreach (var v in li)
            {
                if (!itemValues.Contains(v))
                    throw new Exception(string.Format("FrequencyDist: Value in list for frequency distribution not in supplied list of values: '{0}'.", v));
            }
        }

        ///<summary>
        /// Calculate the frequency distribution for the values in list
        /// </summary>

        /// <param name="li">List of items to calculate for</param>
        void CalcFreqDist(List<T> li)
        {
            itemFreq = new SortedList<T, Item>((from item in li
                                                group item by item into theGroup
                                                select new Item { value = theGroup.FirstOrDefault(), count = theGroup.Count() }).ToDictionary(q => q.value, q => q));
        }

        public int Freq(T value)
        {
            if (itemFreq.Keys.Contains(value))
            {
                return itemFreq[value].count;
            }
            else
            {
                return 0;
            }
        }

        ///<summary>
        /// Returns the list of distinct values between two lists
        /// </summary>

        /// <param name="l1"></param>
        /// <param name="l2"></param>
        /// <returns></returns>
        public static List<T> GetDistinctValues(List<T> l1, List<T> l2)
        {
            return l1.Concat(l2).ToList().Distinct().ToList();
        }

        ///<summary>
        /// Manages a count of items (int, string etc) for frequency counts
        /// </summary>

        /// <typeparam name="T">The type for item</typeparam>
        public class Item
        {
            ///<summary>
            /// The value of the item, e.g. int or string
            /// </summary>
            public T value { get; set; }

            ///<summary>
            /// The count of the item
            /// </summary>
            public int count { get; set; }
        }
        #endregion
    }

    public class Token
        {
            public int _ID { get; set; }
            public String _PATHNODE { get; set; }
            public string _TAG { get; set; }
            public string _CONTEXT { get; set; }
            public int _NumbAttributes { get; set; }
            public List<Attribute> _LISTATTRIBUTES { get; set; }
            internal Attribute _ATTRIBUTE { get; set; }
            public Token()
            {
                _ID = 0;
                _PATHNODE = null;
                _TAG = null;
                _LISTATTRIBUTES = new List<Attribute>();
                _CONTEXT = null;
            }
            public Token(int id, string path, string tag, List<Token.Attribute> attributes, string context)
            {
                _ID = id;
                _PATHNODE = path;
                _TAG = tag;
                _LISTATTRIBUTES = attributes;
                _CONTEXT = context;
            }
            public override string ToString()
            {
                return string.Format(
                    "\nID: " + _ID +
                    "\tPath: " + _PATHNODE +
                    "\tTag: " + _NumbAttributes +
                    "\t# Attributes: " + _NumbAttributes +
                    "\tList of Attributes: " + _LISTATTRIBUTES.ToString() +
                    "\t Context: " + _CONTEXT);
            }
            public override int GetHashCode()
            {
                return _ID.GetHashCode();
            }
            //function for list attribute
            public bool Contains(string target)
            {
                bool found = false;
                if (_ATTRIBUTE.Name.Contains(target) || _ATTRIBUTE.Value.Contains(target))
                    found = true;
                return found;
            }

            public class Attribute : IEquatable<Attribute>
            {
                private string _name, _value;
                public Attribute()
                {
                    Name = null; Value = null;
                }
                public Attribute(string aname, string avalue)
                {
                    Name = aname; Value = avalue;
                }
                public string Name { get { return _name; } set { _name = value; } }
                public string Value { get { return _value; } set { _value = value; } }
                public override string ToString() => string.Format("{0}={1}", Name, Value);
                public override int GetHashCode()
                {
                    return base.GetHashCode();
                }
                public virtual object Clone => new Attribute(Name, Value);
                public bool Equals(Attribute other)
                {
                    return other != null &&
                           _name == other.Name &&
                           _value == other.Value &&
                           Name == other.Name &&
                           Value == other.Value &&
                           EqualityComparer<object>.Default.Equals(Clone, other.Clone) &&
                           EqualityComparer<object>.Default.Equals(_name, other.Name) &&
                           EqualityComparer<object>.Default.Equals(_value, other.Value);
                }
                public static bool operator ==(Attribute attr1, Attribute attr2)
                {
                    return EqualityComparer<Attribute>.Default.Equals(attr1, attr2);
                }
                public static bool operator !=(Attribute attr1, Attribute attr2)
                {
                    return !(attr1 == attr2);
                }
                public bool Contains(string name, string value)
                {
                    bool found = false;
                    // Equality defined by the Attribute class's implmentation of IEquitable<T>.
                    if ((Name.Contains(name) == true) || (Value.Contains(value) == true))
                    {
                        found = true;
                    }
                    return found;
                }
                public bool Contains(string target)
                {
                    bool found = false;
                    // Equality defined by the Attribute class's implmentation of IEquitable<T>.
                    if ((Contains(target, null)) || (Contains(null, target)))
                    {
                        found = true;
                    }
                    return found;
                }

            }
            public class Attributes : Token, ICollection<Attribute>
            {
                public Attributes()
                {
                    _LISTATTRIBUTES = new List<Attribute>();
                }
                public Attributes(string name, string value)
                {
                    _ATTRIBUTE = new Attribute(name, value);
                    _LISTATTRIBUTES = new List<Attribute>();
                    {
                        _LISTATTRIBUTES.Add(_ATTRIBUTE);
                    }
                }
                public Attributes(Attribute item)
                {
                    _LISTATTRIBUTES = new List<Attribute>();
                    {
                        _LISTATTRIBUTES.Add(item);
                    }
                }
                public Attribute this[int index]
                {
                    get => (Attribute)_LISTATTRIBUTES[index];
                    set { _LISTATTRIBUTES.Insert(index, value); }
                }
                public int Count => _LISTATTRIBUTES.Count;
                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (Attribute a in _LISTATTRIBUTES)
                    {
                        sb.Append(a.ToString());
                        sb.Append(" ");
                    }
                    return sb.ToString();
                }
                public void Add(string name, string value)
                {
                    foreach (Attribute a in _LISTATTRIBUTES)
                    {
                        if (a.Contains(name, value) == true)
                        {
                            _ATTRIBUTE.Name = name;
                            _ATTRIBUTE.Value = value;
                            _LISTATTRIBUTES.Add(_ATTRIBUTE);
                        }
                        else
                        {
                            Console.WriteLine("Attribute was already added to the collection; it is {0}='{1}'",
                             a.Name.ToString(), a.Value.ToString());
                        }
                    }
                }
                public void Add(Attribute item)
                {
                    foreach (Attribute a in _LISTATTRIBUTES)
                    {
                        if (!Contains(item) == true)
                        {
                            _ATTRIBUTE = item;
                            _LISTATTRIBUTES.Add(_ATTRIBUTE);
                        }
                        else
                        {
                            Console.WriteLine("Attribute was already added to the collection; it is: " + a.ToString());
                        }
                    }
                }
                public void Clear()
                {
                    _LISTATTRIBUTES.Clear();
                }
                public void CopyTo(Attribute[] array, int arrayIndex)
                {
                    if (array == null)
                        throw new ArgumentNullException("The array cannot be null.");
                    if (arrayIndex < 0)
                        throw new ArgumentOutOfRangeException("The starting array index cannot be negative.");
                    if (Count > array.Length - arrayIndex + 1)
                        throw new ArgumentException("The destination array has fewer elements than the collection.");

                    for (int i = 0; i < _LISTATTRIBUTES.Count; i++)
                    {
                        array[i + arrayIndex] = _LISTATTRIBUTES[i];
                    }
                }
                public bool Contains(Attribute item)
                {
                    bool found = false;
                    foreach (Attribute a in _LISTATTRIBUTES)
                    {
                        // Equality defined by the Attribute class's implmentation of IEquitable<T>.
                        if (a.Equals(item))
                        {
                            found = true;
                        }
                    }
                    return found;
                }
                public bool Contains(Attribute item, EqualityComparer<Attribute> comp)
                {
                    bool found = false;
                    foreach (Attribute bx in _LISTATTRIBUTES)
                    {
                        if (comp.Equals(bx, item))
                        {
                            found = true;
                        }
                    }

                    return found;
                }
                public bool IsReadOnly => false;
                public bool Remove(Attribute item)
                {
                    bool result = false;
                    // Iterate the inner collection to find the box to be removed.
                    for (int i = 0; i < _LISTATTRIBUTES.Count; i++)
                    {
                        Attribute curAttribute = (Attribute)_LISTATTRIBUTES[i];
                        if (curAttribute == item)
                        {
                            _LISTATTRIBUTES.RemoveAt(i);
                            result = true;
                            break;
                        }
                    }
                    return result;
                }
                public IEnumerator<Attribute> GetEnumerator()
                {
                    return new AttributesEnumerator(this);
                }
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return new AttributesEnumerator(this);
                }
                void ICollection<Attribute>.Add(Attribute item)
                {
                    if (!Contains(item))
                    {
                        _LISTATTRIBUTES.Add(item);
                    }
                    else
                    {
                        Console.WriteLine("Attribute was already added to the collection; it is {0}='{1}'",
                         item.Name.ToString(), item.Value.ToString());
                    }
                }
            }
            public class AttributesEnumerator : IEnumerator<Attribute>
            {
                private Attributes _attributes;
                private int curIndex;
                private Attribute curAttribute;
                public AttributesEnumerator(Attributes collection)
                {
                    _attributes = collection;
                    curIndex = -1;
                    curAttribute = default(Attribute);
                }
                public Attribute Current => curAttribute;
                object IEnumerator.Current => Current;
                bool IEnumerator.MoveNext()
                {
                    if (++curIndex >= _attributes.Count)
                    {
                        return false;
                    }
                    else // Set current box to next item in collection.
                    {
                        curAttribute = _attributes[curIndex];
                    }
                    return true;
                }
                void IEnumerator.Reset()
                {
                    curIndex = -1;
                }
                void IDisposable.Dispose() { }
            }
        }
  
    public class TokensEnumerator : IEnumerator<Token>
        {
            public Tokens _tokens;
            private int curIndex;
            private Token curToken;
            public TokensEnumerator(Tokens collection)
            {
                _tokens = collection;
                curIndex = -1;
                curToken = default(Token);
            }
            public Token Current => curToken;
            object IEnumerator.Current => Current;
            bool IEnumerator.MoveNext()
            {
                if (++curIndex >= _tokens.Count)
                {
                    return false;
                }
                else // Set current box to next item in collection.
                {
                    curToken = _tokens[curIndex];
                }
                return true;
            }
            void IEnumerator.Reset()
            {
                curIndex = -1;
            }
            void IDisposable.Dispose() { }
        }
       
    public class Tokens :ICollection<Token>
    {
        public Token _Token { get; set; }
        public List<Token> _ListTokens { get; set; }
        public Tokens()
        {
            _ListTokens = new List<Token>();
            _Token = new Token();
        }
        public Tokens(Token token)
        {
            _Token = token;
        }
        public Tokens(List<Token> listtoken) => _ListTokens.AddRange(listtoken);
        public void AddRange(List<Token> tokens) => _ListTokens.ForEach(x=> Add(x));
        /*public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(_Token._ID);
            stringBuilder.Append(_Token._PATHNODE);
            stringBuilder.Append(_Token._TAG);
            stringBuilder.Append(_Token._LISTATTRIBUTES.ToString());
            stringBuilder.Append(_Token._CONTEXT);
            return stringBuilder.ToString();
        }
        */
        public Token ReturnTokenTarg(string target)
        {
            Token token = new Token();
            if (_ListTokens.ToString().Contains(target))
            {
                foreach (Token t in _ListTokens)
                {
                    if (t.Contains(target) == true)
                    {
                        token = t;
                    }
                    else
                    {
                        Console.WriteLine("The target isn't present in a List of Tokens");
                    }
                }
            }

            return token;
        }
        public string SelectByTokenTarg(string tag, string a_name, string a_value)
        {
            string kind = null;
            foreach (Token t in _ListTokens)
            {
                if (t._TAG == tag)
                {
                    foreach (Token.Attribute a in t._LISTATTRIBUTES)
                    {
                        if ((a.Name == a_name) || (a.Value.Contains(a_value)))
                        {
                            kind = t._CONTEXT;
                        }
                    }
                }
            }
            return kind;
        }
        public List<Token> SelectAllTokenTargs(string[] targets)
        {
            List<Token> tr = new List<Token>();
            foreach (Token t in _ListTokens)
            {
                foreach (string target in targets)
                {
                    if (t.Contains(target))
                    {
                        tr = new List<Token> { t };
                    }
                }
            }
            return tr;
        }

            public Tokens(int id, String path, string tag, List<Token.Attribute> inattributes, string context)
            {
                _Token = new Token(id, path, tag, inattributes, context);
                _ListTokens = new List<Token>();
                {
                    _ListTokens.Add(_Token);
                }
            }
            public Token this[int index]
            {
                get => (Token)_ListTokens[index];
                set { _ListTokens.Insert(index, value); }
            }
            public int Count => _ListTokens.Count;
            public bool IsReadOnly => false;
            public void Add(Token item)
            {
                if (!Contains(item))
                {
                    _ListTokens.Add(item);
                }
                else
                {
                    Console.WriteLine("Token was already added to the collection; it is: " +
                                      "", item.ToString());
                }
            }
            public void Clear()
            {
                _ListTokens.Clear();
            }
            public bool Contains(Token item)
            {
                bool found = false;
                foreach (Token t in _ListTokens)
                {
                    if (t.Equals(item))
                    {
                        found = true;
                    }
                }
                return found;
            }
            public bool Contains(string target)
            {
                bool found = false;
                foreach (Token t in _ListTokens)
                {
                    if (t.ToString().Contains(target))
                    {
                        found = true;
                    }
                }
                return found;
            }
            public void CopyTo(Token[] array, int arrayIndex)
            {
                if (array == null)
                    throw new ArgumentNullException("The array cannot be null.");
                if (arrayIndex < 0)
                    throw new ArgumentOutOfRangeException("The starting array index cannot be negative.");
                if (Count > array.Length - arrayIndex + 1)
                    throw new ArgumentException("The destination array has fewer elements than the collection.");

                for (int i = 0; i < _ListTokens.Count; i++)
                {
                    array[i + arrayIndex] = _ListTokens[i];
                }
            }
            public IEnumerator<Token> GetEnumerator()
            {
                return new TokensEnumerator(this);
            }
            IEnumerator IEnumerable.GetEnumerator()
            {
                return new TokensEnumerator(this);
            }
            public bool Remove(Token item)
            {
                bool result = false;
                // Iterate the inner collection to find the box to be removed.
                for (int i = 0; i < _ListTokens.Count; i++)
                {
                    Token curToken = (Token)_ListTokens[i];
                    if (curToken == item)
                    {
                        _ListTokens.RemoveAt(i);
                        result = true;
                        break;
                    }
                }
                return result;
            }
        } 
}


