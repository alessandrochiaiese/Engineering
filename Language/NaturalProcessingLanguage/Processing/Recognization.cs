using PatternRecognition;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Language.NaturalProcessingLanguage.Processing
{
    public class Recognization
    {
        public class Recognize
        {
            #region cluster_string
            public static string ascii_whitespace = " \t\n\r\v\f";
            public static string ascii_lowercase_vocal = "aeiouàèéìòù";
            public static string ascii_lowercase_consonant = "bcdfghjklmnpqrstvwxyz";
            public static string ascii_lowercase = ascii_lowercase_vocal + ascii_lowercase_consonant;

            public static string ascii_uppercase_vocal = ascii_lowercase_vocal.ToUpperInvariant();
            public static string ascii_uppercase_consonant = ascii_lowercase_consonant.ToUpperInvariant();
            public static string ascii_uppercase = ascii_uppercase_vocal + ascii_uppercase_consonant;


            public static string binary = "01";
            public static string hexdigits = ascii_digits + "abcdef" + "ABCDEF";

            public static string ascii_operation = "%/*+-^";
            public static string ascii_comparation = "<=>";

            public static string ascii_parenthese_open = "(<[{";
            public static string ascii_parenthese_close = ")>]}";
            public static string parenthese = ascii_parenthese_open + ascii_parenthese_close;
            public static string ascii_puntuaction = ",.:;!?\"";

            public static string ascii_digits = binary + "23456789";
            public static string ascii_letters = ascii_lowercase + ascii_uppercase;
            public static string ascii_delimiter = "#$&@\\_`|~" + parenthese + ascii_operation + ascii_comparation + ascii_puntuaction;

            public static string printable = ascii_digits + ascii_letters + ascii_delimiter + ascii_whitespace;
            public static string numerableble = ascii_digits + ascii_operation + ascii_comparation + parenthese + ".,";
            public static string markable = "<>\"=/ " + ascii_letters + ascii_digits;
            #endregion
            public string[] GetSpeechable(string text)
            {
                string[] uniqueword = new string[] { };
                string lowerset = GetOnlyOneTarget(text, 'l');
                string upperset = GetOnlyOneTarget(text, 'u');

                string union = UnionString(lowerset, upperset);
                string allLower = union.ToLower();
                string reduced = allLower;
                while (reduced.Contains("__") == false) reduced = reduced.Replace("__", "_");

                string[] word = reduced.Split('_');
                for (int i = 0; i <= word.Count(); i++)
                    if (uniqueword.Contains(word[i]) == true) { }
                    else uniqueword = new string[] { word[i] };
                return uniqueword;
            }
            //public static Dictionary<char, string> MatchExpress(string input)
            //{
            //    string[] matches = new string[] { };
            //    Match match = Regex.Match(input, "(+|-)([0-9.,]*|[A-Za-z]*|[A-Za-z]*())");
            //    while (match.Success)
            //    {
            //        //Console.WriteLine("'{0}' found in the source code at position {1}.", match.Value, match.Index);
            //        matches.Add(match.Index, match.Value);
            //        match = match.NextMatch();
            //    }
            //    return matches;
            //}

            public static Dictionary<int, string> IndexPattern(string input, string pattern)
            {
                Dictionary<int, string> matches = new Dictionary<int, string>();
                Match match = Regex.Match(input, pattern);
                while (match.Success)
                {
                    //Console.WriteLine("'{0}' found in the source code at position {1}.", match.Value, match.Index);
                    matches.Add(match.Index, match.Value);
                    match = match.NextMatch();
                }
                return matches;
            }
            public static String toFormat(String input)
            {
                char[] inChar = input.ToCharArray();
                String output = "";
                int i;
                for (i = 0; i < input.Length; i++)
                {
                    int count = 1;
                    while (i + 1 < input.Length && inChar[i] == inChar[i + 1])
                    {
                        count += 1;
                        i += 1;
                    }
                    output += inChar[i] + count.ToString();
                }
                return output;
            }
            public static char GetKindFirstLevelChar(char chr)
            {
                if ((ascii_letters).Contains(chr) == true)
                    return 'l';
                else if (ascii_digits.Contains(chr) == true)
                    return 'n';
                else if (ascii_delimiter.Contains(chr) == true)
                    return 'd';
                else if (ascii_whitespace.Contains(chr) == true)
                    return 'w';
                else return '_';
            }
            public static char GetKindSecondLevelChar(char chr)
            {
                if (ascii_lowercase.Contains(chr) == true)
                    return 'l';
                else if (ascii_uppercase.Contains(chr) == true)
                    return 'u';
                else if (ascii_digits.Contains(chr) == true)
                    return 'd';
                else if (ascii_puntuaction.Contains(chr) == true)
                    return 'p';
                else if (ascii_whitespace.Contains(chr) == true)
                    return 'w';
                else return '_';
            }
            public static char GetVowelsConsonants(char chr)
            {
                if (ascii_lowercase_vocal.Contains(chr) == true)
                    return 'v';
                else if (ascii_lowercase_consonant.Contains(chr) == true)
                    return 'c';
                else return '_';
            }


            public static string GetKindChars(string text)
            {
                string outt = null;
                foreach (char c in text)
                    outt += GetKindFirstLevelChar(c);
                return outt;
            }
            public static string GetVowelsConsonants(string word)
            {
                string outt = null;
                foreach (char c in word)
                    outt += GetVowelsConsonants(c);
                return outt;
            }


            public static string GetOnlyOneTarget(string text, char target)
            {
                //5adsfsdf67548904um6+è7+è6m4+è5+6jn44 => _adsfsdf________um__è__è___jn__
                string output = null;
                string kind = null;
                foreach (char chr in text)
                    kind += GetKindSecondLevelChar(chr);

                for (int i = 0; i <= kind.Count(); i++)
                {
                    if (kind[i] != target) output += "_";
                    else output += kind[i];
                }
                return output;
            }
            public string UnionString(string a, string b)
            {
                //g54aA5èh5mkB)UWfaMK
                //g__a__èh_mk_____a__
                //____A______B_UW__MK
                //output:
                //g__aA_èh_mkB_UW_aMK
                string c = null;
                if (a.Length == b.Length)
                    for (int i = 0; i <= a.Count(); i++)
                    {
                        if (a[i] == '_' && b[i] != '_') c += b[i];
                        else if (a[i] != '_' && b[i] == '_') c += a[i];
                        else if (a[i] == '_' && b[i] == '_') c += '_';
                        else if (a[i] != '_' && b[i] != '_') { }
                    }
                return c;
            }
        }

        partial class RecognizeString
        {
            /*
            public RecognizeString()
            {
                //SetStandardSets();
            }*/
            public struct Set
            {
                public string name { get; set; }
                public string acronym { get; set; }
                public string domain { get; set; }
            }
            public List<Set> _Sets = new List<Set>();
            public void SetStandardSets()
            {
                Set N = new Set();
                N.name = "Range_Number";
                N.acronym = "N";
                N.domain = "0123456789";
                _Sets.Add(N);

                Set O = new Set();
                O.name = "Range_Operator";
                O.acronym = "O";
                O.domain = "+-/*^=<>()[]{}";
                _Sets.Add(O);

                Set D = new Set();
                D.name = "Range_Delimiter";
                D.acronym = "D";
                D.domain = ",:;.!? ()'-\"\\//";
                _Sets.Add(D);

                Set U = new Set();
                U.name = "Range_Alpha_Upper";
                U.acronym = "U";
                U.domain = "ABCDEFGHILJKMNOPQRSTUVWXYZ";
                _Sets.Add(U);

                Set L = new Set();
                L.name = "Range_Alpha_Lower";
                L.acronym = "L";
                L.domain = "abcdefghijklmnopqrstuvwxyzàèéìòù";
                _Sets.Add(L);
            }
            public string GetSetChar(char chr)
            {
                string ch = null;
                foreach (Set s in _Sets)
                {
                    if (s.domain.Contains(chr) == true)
                        ch = s.acronym;
                    else { };

                }
                return ch;
            } //GetKindChar

        }
        partial class RecognizeString
        {
            public const string _RangeNumber = "0123456789", _patNumber = "[0-9]";
            public const string _RangeOperator = "+-/*^=<>()[]{}";
            public const string _RangeDelimiter = ",:;.!?()'-\"\\//";
            public const string _RangeAlphaUpper = "ABCDEFGHILJKMNOPQRSTUVWXYZ", _patAlphaUpper = "[A-Z]";
            public const string _RangeAlphaLower = "abcdefghijklmnopqrstuvwxyzàèéìòù", _patAlphaLower = "[a-zàèéìòù]";
            
            public string _String;
            public string _Kind;
            public string _InCryp;
            public string[] _InCryps;
            public string[] _InObject;
            public float[] _Probabilities;

            public RecognizeString()
            {
                _String = null;
                _Kind = null;
                _InCryp = null;
                _InCryps = new string[] { };
                _InObject = new string[] { };
                _Probabilities = new float[] { };
            }
            public RecognizeString(string text)
            {
                _String = text;
                foreach (char chr in _String)
                {
                    _Kind += GetKindChar(chr);
                }
                _InCryp = toFormat(_Kind);
                Console.WriteLine(_InCryp);
                int pos = 0;
                foreach (string d in ToMatch(_InCryp, "[A-Z]" + "([0-9])*").Values)
                {
                    //float buf = _patNumber / text.Count();
                    //_Probabilities = new float[] {  };
                    int buff = 0;
                    int.TryParse(RegularExpressionsExtension.GetSetRegex(d, "[0-9]*").First(), out buff);
                    _InObject = new string[] { _String.Substring(pos, buff).Trim() };
                    _InCryps = new string[] { d };
                    pos += buff;
                    Console.WriteLine(d);
                }
            }
            
            public static string GetKindChar(char chr)
            {
                if (_RangeAlphaLower.Contains(chr) == true)
                    return "L";
                else if (_RangeAlphaUpper.Contains(chr) == true)
                    return "U";
                if ((_RangeAlphaLower + _RangeAlphaUpper).Contains(chr) == true)
                    return "C";
                else if (_RangeDelimiter.Contains(chr) == true)
                    return "D";
                else if (_RangeNumber.Contains(chr) == true)
                    return "N";
                else if (_RangeOperator.Contains(chr) == true)
                    return "O";
                else if (chr == ' ')
                    return "S";
                else return null;
            } 
 
            public string GetOnlyOneTarget(string text, char target) //5adsfsdf67548904um6+è7+è6m4+è5+6jn44 => _adsfsdf________um__è__è___jn__
            {
                string output = null;
                string kind = null;
                foreach (char chr in text)
                    kind += GetKindChar(chr);

                for (int i = 0; i <= kind.Count(); i++)
                {
                    if (kind[i] != target) output += "_";
                    else output += kind[i];
                }
                return output;
            }
            public string UnionString(string a, string b)
            {
                //g54aA5èh5mkB)UWfaMK
                //g__a__èh_mk_____a__
                //____A______B_UW__MK
                //output:
                //g__aA_èh_mkB_UW_aMK
                string c = null;
                if (a.Length == b.Length)
                    for (int i = 0; i <= a.Count(); i++)
                    {
                        if (a[i] == '_' && b[i] != '_') c += b[i];
                        else if (a[i] != '_' && b[i] == '_') c += a[i];
                        else if (a[i] == '_' && b[i] == '_') c += '_';
                        else if (a[i] != '_' && b[i] != '_') { }
                    }
                return c;
            }
            public static Dictionary<int, string> ToMatch(string input, string pattern)
            {
                Dictionary<int, string> matches = new Dictionary<int, string>();
                Match match = Regex.Match(input, pattern);
                while (match.Success)
                {
                    //Console.WriteLine("'{0}' found in the source code at position {1}.", match.Value, match.Index);
                    matches.Add(match.Index, match.Value);
                    match = match.NextMatch();
                }
                return matches;
            }
            public static String toFormat(String input)
            {
                char[] inChar = input.ToCharArray();
                String output = "";
                int i;
                for (i = 0; i < input.Length; i++)
                {
                    int count = 1;
                    while (i + 1 < input.Length && inChar[i] == inChar[i + 1])
                    {
                        count += 1;
                        i += 1;
                    }
                    output += inChar[i] + count.ToString();
                }
                return output;
            }


            public Dictionary<string, string> ContextFreeRegEx(string input)
            {
                Dictionary<string, string> context = new Dictionary<string, string>();

                string patternPeriod = "(?<text>.*?)(?<delimiter>[.!?]*?)";

                // Define a regular expression for repeated words.
                Regex rxper = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);

                // Find matches.
                MatchCollection mtcpers = rxper.Matches(input);

                // Report on each match.
                foreach (Match mtcper in mtcpers)
                {
                    GroupCollection grper = mtcper.Groups;

                    context.Add(grper["text"].Value, grper["delimiter"].Value);
                }
                return context;
            }
        }

        public class HtmlRegex
        {
            //crea le funzioni che definiscono i criteri di ricerca di una stringa di tipo html attraverso le classi. Aiutandoti magari con on_web 
            //<(?<tags>(.+?))>(?<content>(.*?))<.(?<tagc>(.*?))>               name can be launch arraylist[name]
            //<token attribute[]>content</token>    IsContainer="False"     IsClosed="True"             <tag(.*?)>(.*?)<.tag>  must count count 
            //<token sttribute[]>                   IsContainer="False"     IsClosed="False" 
            //content--->IBIDEM                     IsContainer="True"      IsClosed="False|True"
            string pattfull = @"<(?<tags>(.+?))>(?<content>(.*?))<.(?<tagc>(.*?))>";
            string patthalf = @"<(?<tags>(.+?))>";
            string pattcont = @">(.*?)<";
            //  <tag attributes>context</tag>       <tag>context</tag> 
            //  <tag attributes />                  <tag />
            //  <tag attributes> a|b </tag>         <tag> a|b </tag> 
            const string patToken1 = @"<(?'tag'[a-z]?*)>";
            const string patToken2 = @"<(?'tag'[a-z]?*)\s/>";
            const string patToken3 = @"<(?'tag'[a-z]?*)\s(?'attributes'(.*?))>";
            string patterntitle = @"<title>\s*(.+?)\s*</title>";
            string patternparagraph = @"<p>\s*(.+?)\s*</p>";

            static string pattarg = "?<(.+?)>";

            public string _Doc { get; set; }
            public string _Path { get; set; }
            public string _Url { get; set; }
            public HtmlRegex()
            {
                _Doc = null;
                _Path = null;
                _Url = null;
            }
            public HtmlRegex(string path)
            {
                //Is a url -> get page html
                if (path is Uri)
                {
                    Console.WriteLine("Type in the web site that you want to scrape.");
                    var client = new System.Net.WebClient();
                    string doc = client.DownloadString(path);
                }
                //Is a path -> get doc 
                else
                {

                }
            }

            static string GetFirstToken(string file, string pattern)
            {
                Match m = Regex.Match(file, pattern);
                if (m.Success)
                {
                    return m.Groups[1].Value;
                }
                else
                {
                    return "";
                }
            }
            ////void GetAllToken()
            ////{
            ////    var input = @"<div><strong> hello world </strong><p>hello </p> <i /><i class='fab fa-stack-overflow' /></div>";
            ////    var regex = new Regex("(</?([^>/]*)/?>)");
            ////    var matches = regex.Matches(input);
            ////    var tags = matches.OfType<Match>().Select(m => m.Groups[2].Value);
            ////    tags.Dump();

            ////    List<string> whitelistTags = new List<string>() { "strong", "p", "i" };
            ////    tags.All(t => whitelistTags.Contains(t.Trim())).Dump();

            ////}

            enum TagType
            {
                SmallerThan, // <
                GreaterThan  // >
            }

            public static bool IsValid(string html)
            {
                TagType expected = TagType.SmallerThan; // Must start with <
                for (int i = 0; i < html.Length; i++) // Loop
                {
                    bool smallerThan = html[i] == '<';
                    bool greaterThan = html[i] == '>';
                    if (!smallerThan && !greaterThan) // Common case
                    {
                        continue;
                    }
                    if (smallerThan && expected == TagType.SmallerThan) // If < and expected continue
                    {
                        expected = TagType.GreaterThan;
                        continue;
                    }
                    if (greaterThan && expected == TagType.GreaterThan) // If > and expected continue
                    {
                        expected = TagType.SmallerThan;
                        continue;
                    }
                    return false; // Disallow
                }
                return expected == TagType.SmallerThan; // Must expect <
            }

            public static List<string> FindHrefs(string input)
            {
                List<string> List = new List<string>();
                Regex regex = new Regex("href\\s*=\\s*(?:\"(?<1>[^\"]*)\"|(?<1>\\S+))", RegexOptions.IgnoreCase);
                Match match;
                for (match = regex.Match(input); match.Success; match = match.NextMatch())
                {
                    //Console.WriteLine("Found a href. Groups: ");
                    foreach (Group group in match.Groups)
                    {
                        //Console.WriteLine("Group value: {0}", group);
                        List.Add(group.Value);
                    }
                }
                return List.Distinct().ToList();
            } // ==> (<main(.|\n|\r)+main>)
            public static List<string> DumpHrefs(string inputString) => DumpPattern("href\\s*=\\s*(?:[\"'](?<1>[^\"']*)[\"']|(?<1>\\S+))", inputString);
            public static List<string> DumpPattern(string pattern, string inputString)
            {
                List<string> List = new List<string>();
                Match m;
                try
                {
                    m = Regex.Match(inputString, pattern,
                                    RegexOptions.IgnoreCase | RegexOptions.Compiled,
                                    TimeSpan.FromSeconds(1));
                    while (m.Success)
                    {
                        List.Add(m.Groups[1].Value);
                        //Console.WriteLine("Found href " + m.Groups[1] + " at " + m.Groups[1].Index);
                        m = m.NextMatch();
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    Console.WriteLine("The matching operation timed out.");
                }

                return List.Distinct().ToList();
            }

            public string[] ScanAllToken(string _page)
            {
                string[] tokenscrossed = new string[] { };
                Match m;
                string Pattern = @"<\s*\w.*?>";

                try
                {
                    m = Regex.Match(_page, Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                    while (m.Success)
                    {
                        tokenscrossed = new string[] { m.ToString() };
                        m = m.NextMatch();
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    Console.WriteLine("The matching operation timed out.");
                }
                return tokenscrossed;
            }
            private static void ScanHref(string inputString)
            {
                Match m;
                string HRefPattern = "href\\s*=\\s*(?:[\"'](?<1>[^\"']*)[\"']|(?<1>\\S+))";

                try
                {
                    m = Regex.Match(inputString, HRefPattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                    while (m.Success)
                    {
                        Console.WriteLine("Found href " + m.Groups[1] + " at "
                           + m.Groups[1].Index);
                        m = m.NextMatch();
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    Console.WriteLine("The matching operation timed out.");
                }
            }
            public string[] ReverseList(string[] texts)
            {
                string[] reverse = new string[] { String.Empty };

                for (int i = texts.Length - 1; i > -1; i--)
                {

                    reverse = new string[] { texts[i] };
                }
                return reverse;
            }
            public string Reverse(string text)
            {
                char[] cArray = text.ToCharArray();
                string reverse = String.Empty;
                for (int i = cArray.Length - 1; i > -1; i--)
                {
                    reverse += cArray[i];
                }
                return reverse;
            }
            public string httpsTohttp(string httpsurl)
            {
                string httpurl = null;
                foreach (Match mu in Regex.Matches(httpsurl, @"[https](?'www'(.*?))", RegexOptions.Singleline))
                {
                    httpurl = "http" + mu.Groups["www"].Value;
                }
                return httpurl;
            }
            public string[] ShowMatch(string text, string expr)
            {
                string[] vector = new string[] { };
                Console.WriteLine("The Expression: " + expr);
                MatchCollection mc = Regex.Matches(text, expr);

                foreach (Match m in mc)
                {
                    vector = new string[] { m.Value };
                    Console.WriteLine(m);
                }
                return vector;
            }
            public string[] GetMatch(string text, string expr)
            {
                string[] vector = new string[] { };
                Console.WriteLine("The Expression: " + expr);
                MatchCollection mc = Regex.Matches(text, expr);

                foreach (Match m in mc)
                {
                    vector = new string[] { m.Value };
                    Console.WriteLine(m);
                }
                return vector;
            }

            public void MatchesTags(ArrayList listmatches)
            {
                MatchCollection matchestags = Regex.Matches(_Doc, "(<(.*?)>)");
                listmatches = new ArrayList();

                foreach (Match m in matchestags)
                {
                    mat.listmatch.Add(m.Value);
                    mat.Index = m.Index;
                    mat.Lenght = m.Length;
                    listmatches.Add(m.Value);
                    Console.WriteLine("{0,2} {1,6} {2,10}\n", m.Index,
                                                   m.Length, m.Value);


                }
            }
            public void MatchesTextsout(ArrayList listmatches)
            {
                MatchCollection matchestexts = Regex.Matches(_Doc, "(>(.*?)<)");
                listmatches = new ArrayList();
                foreach (Match m in matchestexts)
                {
                    mat.Index = m.Index;
                    mat.Lenght = m.Length;
                    mat.listmatch.Add(m.Value);
                    listmatches.Add(m.Groups[1].Value);
                    Console.WriteLine("{0,2} {1,6} {2,10}\n{3,10}", m.Index + 1,
                                  m.Length, m.Value, m.Groups[1].Value);


                }
            }

            struct Mat
            {
                public ArrayList listmatch;
                public int Index;
                public int Lenght;
            }
            Mat mat = new Mat();
        }

        partial class RecognizeMarkupLanguage
        {
            public static string pattfull = @"<(?<tag>\s(?<attributes>(.+?)))>(?<content>(.*?))<\/(\k<tag>)>";

            static string patToken3 = @"<(?'tag'[a-z]?*)\s(?'attributes'(.*?))>";
            static string patToken2 = @"<(?'tag'[a-z]?*)\s/>";
            static string patToken1 = @"<(?'tag'[a-z]?*)>";

            public string patterntitle = @"<title>\s*(.+?)\s*</title>";
            public string patternparagraph = @"<p>\s*(.+?)\s*</p>";

            static string patttag1 = @"<(?<tags>(.+?))>";
            static string patttag2 = @"<\s*\w.*?>";
            static string patttag3 = @"\<[^\>]*\>";

            static string pathref = "href\\s*=\\s*(?:[\"'](?<1>[^\"']*)[\"']|(?<1>\\S+))";
            
            public RecognizeMarkupLanguage(string text)
            {
                if (IsValidDoc(text) == true)
                {
                    text = @"<div><strong> hello world </strong><p>hello </p> <i /><i class='fab fa-stack-overflow' /></div>";
                    List<string> tags = new List<string>();
                    string pattern = @"(</?([^>/]*)/?>)";
                    foreach (Match match in Regex.Matches(text, pattern))
                    {
                        if (match.Value != "")
                            tags.Add(match.Value);
                    }

                    List<string> tokens= new List<string>();
                    foreach (string tag in tags)
                    {
                        // pattern = @"<(?<tag>\s(?<attributes>(.+?)))>(?<content>(.*?))<\/(\k<tag>)>";
                        pattern = @"<(" + tag + @">(?<content>(.*?))<\/(\k<tag>)>";
                        Match m;
                        try
                        {
                            m = Regex.Match(tag, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                            while (m.Success)
                            {
                                tokens.Add(m.Value);
                                //List.Add(Token.T m.Groups[1].Value);
                                //Console.WriteLine("Found href " + m.Groups[1] + " at " + m.Groups[1].Index);
                                m = m.NextMatch();
                            }
                        }
                        catch (RegexMatchTimeoutException)
                        {
                            Console.WriteLine("The matching operation timed out.");
                        }
                    }


                    foreach (string tok in tokens)
                    {
                        pattern = @"<(?<tag>\s(?<attributes>(.+?)))>(?<content>(.*?))<\/(\k<tag>)>";
                        List<string> List = new List<string>();
                        Match m;
                        try
                        {
                            m = Regex.Match(tok, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                            while (m.Success)
                            {
                                if (IsValidDoc(m.Groups[1].Value) == true)
                                {
                                    Token tk = new Token(m.Groups[1].Value);
                                }
                                //Console.WriteLine("Found href " + m.Groups[1] + " at " + m.Groups[1].Index);
                                m = m.NextMatch();
                            }
                        }
                        catch (RegexMatchTimeoutException)
                        {
                            Console.WriteLine("The matching operation timed out.");
                        }
                    }


                }

            }

            //crea le funzioni che definiscono i criteri di ricerca di una stringa di tipo html attraverso le classi. Aiutandoti magari con on_web 
            //<(?<tags>(.+?))>(?<content>(.*?))<.(?<tagc>(.*?))>               name can be launch arraylist[name]
            //<token attribute[]>content</token>    IsContainer="False"     IsClosed="True"             <tag(.*?)>(.*?)<.tag>  must count count 
            //<token sttribute[]>                   IsContainer="False"     IsClosed="False" 
            //content--->IBIDEM                     IsContainer="True"      IsClosed="False|True"
            //  <tag attributes>context</tag>       <tag>context</tag> 
            //  <tag attributes />                  <tag />
            //  <tag attributes> a|b </tag>         <tag> a|b </tag> 


            /*static string pattarg = "?<(.+?)>";


                static string[] FindNameGroup(string pattern)
                {
                    string[] outputs = new string[] { };

                    foreach (Match match in Regex.Matches(pattern, "[?<|']+(?'name'[a-z]*)[>|']+", RegexOptions.IgnoreCase))
                        outputs = new string[] { match.Groups["name"].Value };

                    return outputs;
                }
                public static List<string[]> FindingAll(string input, string pattern)
                {
                    string[] colgroup = FindNameGroup(pattern);
                    int ngroup = colgroup.Count() - 1;
                    List<string[]> outputs = new List<string[]>() { };
                    outputs.Add(colgroup);

                    Match m;
                    try
                    {

                        m = Regex.Match(input, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                        while (m.Success)
                        {
                            if (ngroup == 0)
                                outputs.Add(new string[] { m.Groups[colgroup.First().ElementAt(0)].Value });
                            else
                            {
                                string[] targs = new string[] { };
                                for (int i = 0; i <= ngroup; i++) targs[i] = m.Groups[colgroup.First().ElementAt(i)].Value;
                                outputs.Add(targs);
                                m = m.NextMatch();
                            }
                        }
                    }
                    catch (RegexMatchTimeoutException)
                    {
                        Console.WriteLine("The matching operation timed out.");
                    }
                    return outputs;

                }


                public static string[] FindingOne(string input, string pattern)
                {
                    int ngroup = 0;
                    ngroup = FindingMore1(input, pattern).Count();
                    string[] outputs = new string[ngroup];

                    Match m;
                    try
                    {

                        m = Regex.Match(input, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                        while (m.Success)
                        {
                            for (int i = 0; i <= ngroup; i++) outputs[i] = m.Groups[1].Value;
                            m = m.NextMatch();
                        }
                    }
                    catch (RegexMatchTimeoutException)
                    {
                        Console.WriteLine("The matching operation timed out.");
                    }
                    return outputs;

                }
                public static List<string> FindingMore1(string input, string pattern)
                {
                    List<string> List = new List<string>();
                    Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                    Match match;
                    for (match = regex.Match(input); match.Success; match = match.NextMatch())
                    {
                        //Console.WriteLine("Found a href. Groups: ");
                        foreach (Group group in match.Groups)
                        {
                            //Console.WriteLine("Group value: {0}", group);
                            List.Add(group.Value);
                        }
                    }
                    return List.Distinct().ToList();
                } // ==> (<main(.|\n|\r)+main>)
                public static List<string> FindingMore2(string input, string pattern)
                {
                    List<string> List = new List<string>();
                    Match m;
                    try
                    {
                        m = Regex.Match(input, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                        while (m.Success)
                        {
                            List.Add(m.Groups[1].Value);
                            //Console.WriteLine("Found href " + m.Groups[1] + " at " + m.Groups[1].Index);
                            m = m.NextMatch();
                        }
                    }
                    catch (RegexMatchTimeoutException)
                    {
                        Console.WriteLine("The matching operation timed out.");
                    }

                    return List.Distinct().ToList();
                }
                public static Match FindingFirst2(string input, string pattern)
                {
                    Match m;
                    try
                    {
                        m = Regex.Match(input, pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
                        while (m.Success)
                        {
                            m = m.NextMatch();
                        }
                    }
                    catch (RegexMatchTimeoutException)
                    {
                        Console.WriteLine("The matching operation timed out");
                        return null;
                    }
                    return m;
                }
                public static string FindingFirst1(string input, string pattern)
                {
                    Match m = Regex.Match(input, pattern);
                    if (m.Success)
                    {
                        return m.Groups[1].Value;
                    }
                    else
                    {
                        return "";
                    }
                }*/

            /*void GetAllToken()
            {
                var input = @"<div><strong> hello world </strong><p>hello </p> <i /><i class='fab fa-stack-overflow' /></div>";
                var regex = new Regex("(</?([^>/]*)/?>)");
                var matches = regex.Matches(input);
                var tags = matches.OfType<Match>().Select(m => m.Groups[2].Value);
                tags.Dump();

                List<string> whitelistTags = new List<string>() { "strong", "p", "i" };
                tags.All(t => whitelistTags.Contains(t.Trim())).Dump();

            }*/

            enum TagType
            {
                SmallerThan, // <
                GreaterThan  // >
            }
            public static bool IsValidDoc(string html)
            {
                TagType expected = TagType.SmallerThan; // Must start with <
                for (int i = 0; i < html.Length; i++) // Loop
                {
                    bool smallerThan = html[i] == '<';
                    bool greaterThan = html[i] == '>';
                    if (!smallerThan && !greaterThan) // Common case
                    {
                        continue;
                    }
                    if (smallerThan && expected == TagType.SmallerThan) // If < and expected continue
                    {
                        expected = TagType.GreaterThan;
                        continue;
                    }
                    if (greaterThan && expected == TagType.GreaterThan) // If > and expected continue
                    {
                        expected = TagType.SmallerThan;
                        continue;
                    }
                    return false; // Disallow
                }
                return expected == TagType.SmallerThan; // Must expect <
            }
            public static bool IsHere(string input, string pattern)
            {
                Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
                return reg.IsMatch(input);
            }
            public static string[] DumpHrefs(string inputString) => RegularExpressionsExtension.GetSetRegex(inputString, pathref);
            public string[] ShowMatch(string text, string expr)
            {
                string[] vector = new string[] { };
                Console.WriteLine("The Expression: " + expr);
                MatchCollection mc = Regex.Matches(text, expr);

                foreach (Match m in mc)
                {
                    vector = new string[] { m.Value };
                    Console.WriteLine(m);
                }
                return vector;
            }
            public string[] GetMatch(string text, string expr)
            {
                string[] vector = new string[] { };
                Console.WriteLine("The Expression: " + expr);
                MatchCollection mc = Regex.Matches(text, expr);

                foreach (Match m in mc)
                {
                    vector = new string[] { m.Value };
                    Console.WriteLine(m);
                }
                return vector;
            }

        }
        public class Token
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
                return string.Format(Content!=null? "<{0} {1}>{2}</{0}>": "<{0} {1}/>", Name, AttributesToString(), Content );
            }
               
        }
        
        partial class RecognizeEquation
        {
            //all symbol in url https://www.rapidtables.com/math/symbols/Basic_Math_Symbols.html#algebra

            public string _String;
            public string _Kind;
            public string _InCryp;
            public string[] _InCryps;

            //Forse il progetto completto già ce l ho
            List<string[]> dictionary = new List<string[]>() { new string[] { "", "", "" } };

            public const string _RangeNumber = "0123456789.,", _patNumber = "[0-9.,]";
            public const string _RangeOperator = "^*/+-";
            public const string _RangeComparator = "=<>";
            public const string _RangeDelimiter = "{}[]()";
            public const string _RangeAlphaUpper = "ABCDEFGHILJKMNOPQRSTUVWXYZ", _patAlphaUpper = "[A-Z]";
            public const string _RangeAlphaLower = "abcdefghijklmnopqrstuvwxyz", _patAlphaLower = "[a-z]";
            //x=c
            //c
            string member1 = null;
            string member2 = null;
            char comparator;
            string[] _equations = new string[] { };

            public static string GetKindChar(char chr)
            {
                if (_RangeAlphaLower.Contains(chr) == true)
                    return "L";
                else if (_RangeAlphaUpper.Contains(chr) == true)
                    return "U";
                else if (_RangeDelimiter.Contains(chr) == true)
                    return "D";
                else if (_RangeComparator.Contains(chr) == true)
                    return "C";
                else if (_RangeNumber.Contains(chr) == true)
                    return "N";
                else if (_RangeOperator.Contains(chr) == true)
                    return "O";
                else if (chr == ' ')
                    return "S";
                else return null;
            }
            public RecognizeEquation()
            {
                _String = null;
                _Kind = null;
                _InCryp = null;
                _InCryps = new string[] { };

            }
            public RecognizeEquation(string equation)
            {
                if (equation.Contains('=') == true || equation.Contains('<') == true || equation.Contains('>') == true)
                {
                    comparator = equation[equation.IndexOfAny(_RangeComparator.ToCharArray())];
                    member1 = equation.Substring(0, equation.IndexOf('=') - 1).TrimStart();
                    member2 = equation.Substring(equation.IndexOf('=') + 1, equation.Count()).Trim();

                    RecognizeString recmemb1 = new RecognizeString(member1);
                    RecognizeString recmemb2 = new RecognizeString(member2);
                }
                else
                {
                    member1 = equation;
                    member2 = 0.ToString();

                    RecognizeString recmemb1 = new RecognizeString(member1);
                }

                void WhenDelimeter(string expr)
                {

                }
                void WhenOperator(string expr)
                {
                    string plus = "a+b";
                    string minus = "a-b";
                    string product = "a*b";
                    string divide = "a/b";
                    string exponent = "(a^(b)|asqrt(b))"; // exponent.Replace("a", "(?<a>)"); exponent.Replace("b", "(?<b>)");
                    string logaritm = "(Log10(b)|logb(b))"; //logaritm.Replace("a", "(?<a>)"); logaritm.Replace("b", "(?<b>)");
                    string logaritm_nat = "ln(b)";
                    string[] euler = new string[] { "e", "1.67", "1,67" };
                    string[] pigreco = new string[] { "pi", "3.14", "3,14" };
                }
                string RecognizeMember(string member)
                {
                    string _Kind = null;
                    string _InCryp;
                    foreach (char chr in member)
                        _Kind += GetKindChar(chr);

                    _InCryp = RecognizeString.toFormat(_Kind);
                    Console.WriteLine(_InCryp);
                    foreach (string d in RecognizeString.ToMatch(_InCryp, _patAlphaUpper + _patNumber).Values)
                    {
                        //float buf = _patNumber / text.Count();
                        //_Probabilities = new float[] {  };
                        Console.WriteLine(d);
                    }
                    return null;
                }


            }

            public RecognizeEquation(string[] equs)
            {
                equs = new string[] {
                    "3+(xxx)",
                    "3+{[x+x]*9 + y}"};
                _equations = ForEachPutEgual(equs);
                //ToInsert//_equations = ReplaceAllinParenthesis(equs);//code to balanced parenthesis type
            }

            public void ShowEquation()
            {
                foreach (string s in _equations) Console.WriteLine(s);
            }

            bool StringIsLong(string numString, out long number)
            {
                numString = "1287543"; //"1287543.0" will return false for a long
                number = 0;
                bool canConvert = long.TryParse(numString, out number);
                if (canConvert == true)
                    Console.WriteLine("number now = {0}", number);
                else
                    Console.WriteLine("numString is not a valid long");
                return canConvert;
            }
            bool StringIsByte(string numString, out byte number)
            {
                number = 0;
                numString = "255"; // A value of 256 will return false
                bool canConvert = byte.TryParse(numString, out number);
                if (canConvert == true)
                    Console.WriteLine("number now = {0}", number);
                else
                    Console.WriteLine("numString is not a valid byte");
                return canConvert;
            }
            bool StringIsDecimal(string numString, out decimal number)
            {
                number = 0;
                numString = "27.3"; //"27" is also a valid decimal
                bool canConvert = decimal.TryParse(numString, out number);
                if (canConvert == true)
                    Console.WriteLine("number now = {0}", number);
                else
                    Console.WriteLine("number is not a valid decimal");
                return canConvert;
            }

            string[] ForEachPutEgual(string[] eqs)
            {
                string[] outs = new string[] { };
                foreach (string eq in eqs)
                    outs = new string[] { PutEgual(eq) };
                return outs;
            }
            private string PutEgual(string eq) => eq.Contains("=") == false ? eq += "=0" : eq;

            private char[] Replace(string[] equs, string oldd, string neww)
            {
                List<string> output = new List<string>();
                foreach (string eq in equs)
                    output.Add(eq.Replace(oldd, neww));
                return neww.ToArray();
            }
         
            public double[][] BagOfWord(string[] uniqueword, string text)
            {
                if (uniqueword == null) uniqueword = new string[] { };
                RecognizeString rect = new RecognizeString(text);
                string lowerset = rect.GetOnlyOneTarget(text, 'L');
                string upperset = rect.GetOnlyOneTarget(text, 'U');

                string union = rect.UnionString(lowerset, upperset);
                string allLower = union.ToLower();
                string reduced = allLower;
                while (reduced.Contains("__") == false) reduced = reduced.Replace("__", "_");

                string[] word = reduced.Split('_');
                for (int i = 0; i <= word.Count(); i++)
                {
                    if (uniqueword.Contains(word[i]) == true)
                    { }
                    else
                    {
                        uniqueword = new string[] { word[i] };
                    }

                }
                return null;
            }

        }

    }

}
