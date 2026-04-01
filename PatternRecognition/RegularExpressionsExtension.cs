using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading;

namespace PatternRecognition
{
    public class RegularExpressionsExtension
    {
        const int MaxTimeoutInSeconds = 3;
        public static Match Dump(string input, string pattern)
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
        public static string[] Partition(string input)
        {
            Regex r = new Regex("([ \\t{}():;. \n])");
            input = input.ToLower();
            String[] tokens = r.Split(input);

            return tokens;
        }


        #region Show
        private static void ShowMatch(string input, string pattern)
        {
            ShowMatch(input, pattern, true, true);
        }
        private static void ShowMatch(string input, string pattern, bool showGroups, bool showCaptures)
        {
            foreach (Match match in Regex.Matches(input, pattern))
            {
                Console.WriteLine("Match: '{0}' at index {1}.",
                                  match.Value, match.Index);
                if (showGroups)
                {
                    int grpCtr = 0;
                    foreach (Group grp in match.Groups)
                    {
                        Console.WriteLine("   Group {0}: '{1}' at index {2}.",
                                          grpCtr, grp.Value, grp.Index);
                        if (showCaptures)
                        {
                            int capCtr = 0;
                            foreach (Capture cap in grp.Captures)
                            {
                                Console.WriteLine("      Capture {0}: '{1}' at {2}.",
                                                  capCtr, cap.Value, cap.Index);
                                capCtr++;
                            }
                            grpCtr++;
                        }
                    }
                }
                Console.WriteLine();
            }
        }
        /*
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
        }*/
        #endregion

        #region Pattern

        #region Type
        string pattern_float = @"^([+-]?)((([1-9]{1})([0-9]{1,}))|([0-9]{1}))(([.]{1})([0-9]{1,}))?$";

        string pattern_num = @"^[0-9]+$";
        string pattern_num_en_ch = @"^[A-Za-z0-9]+$";
        string pattern_num_phone = @"(\d{11})|^((\d{7,8})|(\d{4}|\d{3})-(\d{7,8})|(\d{4}|\d{3})-(\d{7,8})-(\d{4}|\d{3}|\d{2}|\d{1})|(\d{7,8})-(\d{4}|\d{3}|\d{2}|\d{1}))$";

        string pattern_idcard = @"^(^\d{15}$|^\d{18}$|^\d{17}(\d|X|x))$";


        #region cluster_string
        //crea le funzioni che definiscono i criteri di ricerca di una stringa di tipo html attraverso le classi. Aiutandoti magari con on_web 
        //<(?<tags>(.+?))>(?<content>(.*?))<.(?<tagc>(.*?))>               name can be launch arraylist[name]
        //<token attribute[]>content</token>    IsContainer="False"     IsClosed="True"             <tag(.*?)>(.*?)<.tag>  must count count 
        //<token sttribute[]>                   IsContainer="False"     IsClosed="False" 
        //content--->IBIDEM                     IsContainer="True"      IsClosed="False|True"
        //  <tag attributes>context</tag>       <tag>context</tag> 
        //  <tag attributes />                  <tag />
        //  <tag attributes> a|b </tag>         <tag> a|b </tag> 

        string pattern_ml = "?<(.+?)>";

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
        #endregion

        #region Protocol
        string pattern_IP = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?))$";
        string pattern_path = @"^(?:[a-zA-Z]\:|\\\\[\w\.]+\\[\w.$]+)\\(?:[\w]+\\)*\w([\w.])+$";
        string pattern_url = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
        string paturl1 = @"^(ht|f)tp(s?)\:\/\/[0-9a-zA-Z] ([-.\w]*[0-9a-zA-Z])*(:(0-9)*)*(\/?)([a-zA-Z0-9\-\.\?\,\'\/\\\+&%\$#_]*)?$";
        string parturl2 = @"^(http:\/\/www\.|https:\/\/www\.|http:\/\/|https:\/\/)?[a-z0-9]+([\-\.]{1}[a-z0-9]+)*\.[a-z]{2,5}(:[0-9]{1,5})?(\/.*)?$";
        #endregion

        #region ML
        public static string pattfull = @"<(?<tag>\s(?<attributes>(.+?)))>(?<content>(.*?))<\/(\k<tag>)>";

        static string patToken3 = @"<(?'tag'[a-z]?*)\s(?'attributes'(.*?))>";
        static string patToken2 = @"<(?'tag'[a-z]?*)\s/>";
        static string patToken1 = @"<(?'tag'[a-z]?*)>";

        public string patterntitle = @"<title>\s*(.+?)\s*</title>";
        public string patternparagraph = @"<p>\s*(.+?)\s*</p>";

        static string patttag1 = @"<(?<tags>(.+?))>";
        static string patttag2 = @"<\s*\w.*?>";
        static string patttag3 = @"\<[^\>]*\>";

        static string pattern_href = "href\\s*=\\s*(?:[\"'](?<1>[^\"']*)[\"']|(?<1>\\S+))";

        #endregion

        string points = "\t:;.!?\n ";

        #endregion

        #region Check
        public bool IsMatch(string input, string pattern) => new Regex(pattern).IsMatch(input);
        public bool IsMatch(string input, string pattern, TimeSpan timeout)
        {
            int MaxTimeoutInSeconds = 2;
            // Increase the timeout interval and retry.
            try
            {
                return Regex.IsMatch(input, pattern,
                                     RegexOptions.IgnoreCase, timeout);
            }
            catch (RegexMatchTimeoutException e)
            {
                Console.WriteLine("Changing the timeout interval to {0}",
                                  timeout);
                if (timeout.TotalSeconds <= MaxTimeoutInSeconds)
                {
                    // Pause for a short period.
                    Thread.Sleep(250);
                    return IsMatch(input, pattern, timeout);
                }
                else
                {
                    Console.WriteLine("Timeout interval of {0} exceeded.",
                                      timeout);
                    // Write to event log named RegexTimeouts
                    try
                    {
                        if (!EventLog.SourceExists("RegexTimeouts"))
                            EventLog.CreateEventSource("RegexTimeouts", "RegexTimeouts");

                        EventLog log = new EventLog("RegexTimeouts");
                        log.Source = "RegexTimeouts";
                        string msg = String.Format("Timeout after {0} matching '{1}' with '{2}.",
                                                   e.MatchTimeout, e.Input, e.Pattern);
                        log.WriteEntry(msg, EventLogEntryType.Error);
                    }
                    // Do nothing to handle the exceptions.
                    catch (SecurityException) { }
                    catch (InvalidOperationException) { }
                    //catch (Win32Exception) { }
                    return false;
                }
            }
        }
        public bool IsFloat(string input) => IsMatch(input, pattern_float);
        public bool IsNumAndEnCh(string input) => IsMatch(input, pattern_num_en_ch);
        public bool IsNum(string input) => IsMatch(input, pattern_num);
        public bool IsPhoneNum(string input) => IsMatch(input, pattern_num_phone);
        public bool IsIdCard(string input) => IsMatch(input, pattern_idcard);
        public bool Ismarkuplanguage(string input) => IsMatch(input, pattern_ml);
        #endregion

        #region Tokenization
        public void FindSentences(string input)
        {
            //string input = "This is one sentence. This is another.";
            string pattern = @"\b(\w+[;,]?\s?)+[.?!]";
            ShowMatch(input, pattern);
        }

        public string[] GetUntilPoints(string input) => GetUntilDelimiters(input, this.points);
        public static string[] GetUntilDelimiters(string input, string delimiters)
        {
            string[] outputs = new string[] { };
            string patternPeriod = "(?<period>.*?)(?<point>[" + delimiters + "])";
            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Find matches.
            MatchCollection mtcpers = rxper.Matches(input);

            // Report on each match.
            foreach (Match mtcper in mtcpers)
            {
                GroupCollection grper = mtcper.Groups;
                string period = grper["period"].Value;
                char delimiter = grper["point"].Value[0];
                outputs = new string[] { period + delimiter };
                //Console.WriteLine("\n**PERIOD:\t'{0}'\n**POINT: {1}", period, point
            }
            return outputs;
        }
        public static string[] GetWords(string input) => GetOnlyWord(input).ToArray();
        public static List<string> GetOnlyWord(string input)
        {
            string pattern = @"(?<word>[a-zA-Zàèéìòù]*)";
            List<string> list = new List<string>();
            foreach (Match match in Regex.Matches(input, pattern))
                if (match.Value != "")
                    list.Add(match.Value);

            return list;
        }
        void GetWordThatStart1(string input)
        {
            string pattern = @"\b[at]\w+";
            //string input = "The threaded application ate up the thread pool as it executed.";
            MatchCollection matches;

            Regex defaultRegex = new Regex(pattern);
            // Get matches of pattern in text
            matches = defaultRegex.Matches(input);
            Console.WriteLine("Parsing '{0}'", input);
            // Iterate matches
            for (int ctr = 0; ctr < matches.Count; ctr++)
                Console.WriteLine("{0}. {1}", ctr, matches[ctr].Value);

            // The example displays the following output:
            //       Parsing 'The threaded application ate up the thread pool as it executed.'
            //       0. threaded
            //       1. application
            //       2. ate
            //       3. the
            //       4. thread
            //       5. as
        }
        void GetWordThatStart2(string input)
        {
            string pattern = @"\b[at]\w+";
            RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.Compiled;
            //string input = "The threaded application ate up the thread pool as it executed.";
            MatchCollection matches;

            Regex optionRegex = new Regex(pattern, options);
            Console.WriteLine("Parsing '{0}' with options {1}:", input, options.ToString());
            // Get matches of pattern in text
            matches = optionRegex.Matches(input);
            // Iterate matches
            for (int ctr = 0; ctr < matches.Count; ctr++)
                Console.WriteLine("{0}. {1}", ctr, matches[ctr].Value);
            // The example displays the following output:
            //    Parsing 'The threaded application ate up the thread pool as it executed.'
            //        with options IgnoreCase, Compiled:
            //    0. The
            //    1. threaded
            //    2. application
            //    3. ate
            //    4. the
            //    5. thread
            //    6. as
        }
        void GetWord1(string input)
        {
            string pattern;
            //string input = "The young, hairy, and tall dog slowly walked across the yard.";
            Match match;

            // Match a word with a pattern that has no capturing groups.
            pattern = @"\b\w+\W{1,2}";
            match = Regex.Match(input, pattern);
            Console.WriteLine("Pattern: " + pattern);
            Console.WriteLine("Match: " + match.Value);
            Console.WriteLine("  Match.Captures: {0}", match.Captures.Count);
            for (int ctr = 0; ctr < match.Captures.Count; ctr++)
                Console.WriteLine("    {0}: '{1}'", ctr, match.Captures[ctr].Value);
            Console.WriteLine("  Match.Groups: {0}", match.Groups.Count);
            for (int groupCtr = 0; groupCtr < match.Groups.Count; groupCtr++)
            {
                Console.WriteLine("    Group {0}: '{1}'",
                                  groupCtr, match.Groups[groupCtr].Value);
                Console.WriteLine("    Group({0}).Captures: {1}",
                                  groupCtr, match.Groups[groupCtr].Captures.Count);
                for (int captureCtr = 0; captureCtr < match.Groups[groupCtr].Captures.Count; captureCtr++)
                    Console.WriteLine("      Capture {0}: '{1}'",
                                      captureCtr,
                                      match.Groups[groupCtr].Captures[captureCtr].Value);
            }
            Console.WriteLine("-----\n");

            // Match a sentence with a pattern that has a quantifier that 
            // applies to the entire group.
            pattern = @"(\b\w+\W{1,2})+";
            match = Regex.Match(input, pattern);
            Console.WriteLine("Pattern: " + pattern);
            Console.WriteLine("Match: " + match.Value);
            Console.WriteLine("  Match.Captures: {0}", match.Captures.Count);
            for (int ctr = 0; ctr < match.Captures.Count; ctr++)
                Console.WriteLine("    {0}: '{1}'", ctr, match.Captures[ctr].Value);

            Console.WriteLine("  Match.Groups: {0}", match.Groups.Count);
            for (int groupCtr = 0; groupCtr < match.Groups.Count; groupCtr++)
            {
                Console.WriteLine("    Group {0}: '{1}'", groupCtr, match.Groups[groupCtr].Value);
                Console.WriteLine("    Group({0}).Captures: {1}",
                                  groupCtr, match.Groups[groupCtr].Captures.Count);
                for (int captureCtr = 0; captureCtr < match.Groups[groupCtr].Captures.Count; captureCtr++)
                    Console.WriteLine("      Capture {0}: '{1}'", captureCtr, match.Groups[groupCtr].Captures[captureCtr].Value);
            }
        }
        void GetWord2(string input)
        {
            //string input = "Yes. This dog is very friendly.";
            string pattern = @"((\w+)[\s.])+";
            foreach (Match match in Regex.Matches(input, pattern))
            {
                Console.WriteLine("Match: {0}", match.Value);
                for (int groupCtr = 0; groupCtr < match.Groups.Count; groupCtr++)
                {
                    Group group = match.Groups[groupCtr];
                    Console.WriteLine("   Group {0}: {1}", groupCtr, group.Value);
                    for (int captureCtr = 0; captureCtr < group.Captures.Count; captureCtr++)
                        Console.WriteLine("      Capture {0}: {1}", captureCtr,
                                          group.Captures[captureCtr].Value);
                }
            }

        }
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


        public static string[] GetOneGram(string input)
        {
            string pattern = @"(?<word>[a-zA-Zàèéìòù]*)";
            List<string> list = new List<string>();
            foreach (Match match in Regex.Matches(input, pattern))
            {
                if (match.Value != "")
                    list.Add(match.Value);
            }
            return list.ToArray();
        }
        public static string[] GetBiGrams(string input)
        {
            string letters = ascii_letters;
            string numbers = ascii_digits;
            string puntuaction = ascii_puntuaction;
            //string patt = "([" + letters + "]*).([" + letters + "]*)";
            string patt = "([" + letters + "]*)|([" + puntuaction + "])";
            return GetSetRegex(input, patt + "." + patt);
        }
        public static List<string> Get2SequenceWord(string input)
        {
            string pattern = @"([a-zA-Zàèéìòù]*)\s([a-zA-Zàèéìòù]*)";
            List<string> list = new List<string>();
            foreach (Match match in Regex.Matches(input, pattern))
            {
                if (match.Value != "")
                    list.Add(match.Value);
            }
            return list;
        }
        public static string[] ContextFreeGrammar(string text)
        {
            string first = "[ a-zA-Zàèéìòù]*";
            string second = " .,;:!?\"\\";
            return GetCombitionsRegex(text, first, second);
        }

        public static string[] GetSetRegex(string text, string pat)
        {
            //GetCombinationsRegex returns a list of pair variable: x,y
            //for get information foreach split , [0][1]

            string patternPeriod = "(?<first>" + pat + ")";
            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);
            // Report the number of matches found.
            Console.WriteLine("****TEXT:\n{0}", text);
            // Report on each match.
            string[] first = new string[mtcpers.Count];
            for (int i = 0; i <= mtcpers.Count; i++)
            {
                GroupCollection grper = mtcpers[i].Groups;
                first[i] = grper["first"].Value;
            }
            return first;
        }
        public static string[] GetCombitionsRegex(string text, string pat_first, string pat_second)
        {
            //GetCombinationsRegex returns a list of pair variable: x,y
            //for get information foreach split , [0][1]

            string patternPair = "(?<first>" + pat_first + ")(?<second>" + pat_second + ")";
            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternPair, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);
            // Report the number of matches found.
            Console.WriteLine("****TEXT:\n{0}", text);
            // Report on each match.
            string[] first = new string[mtcpers.Count];
            string[] second = new string[mtcpers.Count];
            string[] outputs = new string[mtcpers.Count];
            for (int i = 0; i <= mtcpers.Count; i++)
            {
                GroupCollection grper = mtcpers[i].Groups;
                first[i] = grper["first"].Value;
                second[i] = grper["second"].Value;
                outputs[i] = string.Format(first + "," + second);
            }
            return outputs;
        }
        public static string[] GetCombitionsRegex(string text, string pat_first, string pat_second, string pat_third)
        {
            //GetCombinationsRegex returns a list of pair variable: x,y
            //for get information foreach split , [0][1]

            string patternTriple = "(?<first>" + pat_first + ")(?<second>" + pat_second + ")(?<second>" + pat_third + ")";
            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternTriple, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);
            // Report the number of matches found.
            Console.WriteLine("****TEXT:\n{0}", text);
            // Report on each match.
            string[] first = new string[mtcpers.Count];
            string[] second = new string[mtcpers.Count];
            string[] third = new string[mtcpers.Count];
            string[] outputs = new string[mtcpers.Count];
            for (int i = 0; i <= mtcpers.Count; i++)
            {
                GroupCollection grper = mtcpers[i].Groups;
                first[i] = grper["first"].Value;
                second[i] = grper["second"].Value;
                third[i] = grper["third"].Value;
                outputs[i] = string.Format(first + "," + second + "," + third);
            }
            return outputs;
        }
        public static string[] GetCombitionsRegex(string text, string[] pat_array)
        {
            //GetCombinationsRegex returns a list of pair variable: x,y
            //for get information foreach split , [0][1]
            string patt = null;
            for (int i = 0; i <= pat_array.Count() - 1; i++)
                patt += "(?<" + i + ">" + pat_array[i] + ")";

            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patt, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);
            // Report the number of matches found.
            Console.WriteLine("****TEXT:\n{0}", text);
            // Report on each match.
            //List<string[]> matrix= new List<string[]>();
            string[] outputs = new string[] { };
            for (int i = 0; i <= mtcpers.Count; i++)
            {
                GroupCollection grper = mtcpers[i].Groups;
                string[] bugg = new string[] { };
                for (int j = 0; j <= pat_array.Count() - 1; j++)
                    bugg[j] = grper["" + j + ""].Value;
                //matrix.Add( bugg );
                outputs[i] = bugg.Count() == 1 ? bugg.First() : String.Join(",", bugg);
            }
            return outputs;
        }


        public static void GetWordThatStart1()
        {
            string pattern = @"\b[at]\w+";
            string text = "The threaded application ate up the thread pool as it executed.";
            MatchCollection matches;

            Regex defaultRegex = new Regex(pattern);
            // Get matches of pattern in text
            matches = defaultRegex.Matches(text);
            Console.WriteLine("Parsing '{0}'", text);
            // Iterate matches
            for (int ctr = 0; ctr < matches.Count; ctr++)
                Console.WriteLine("{0}. {1}", ctr, matches[ctr].Value);

            // The example displays the following output:
            //       Parsing 'The threaded application ate up the thread pool as it executed.'
            //       0. threaded
            //       1. application
            //       2. ate
            //       3. the
            //       4. thread
            //       5. as
        }
        public static void GetWordThatStart2()
        {
            string pattern = @"\b[at]\w+";
            RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.Compiled;
            string text = "The threaded application ate up the thread pool as it executed.";
            MatchCollection matches;

            Regex optionRegex = new Regex(pattern, options);
            Console.WriteLine("Parsing '{0}' with options {1}:", text, options.ToString());
            // Get matches of pattern in text
            matches = optionRegex.Matches(text);
            // Iterate matches
            for (int ctr = 0; ctr < matches.Count; ctr++)
                Console.WriteLine("{0}. {1}", ctr, matches[ctr].Value);
            // The example displays the following output:
            //    Parsing 'The threaded application ate up the thread pool as it executed.'
            //        with options IgnoreCase, Compiled:
            //    0. The
            //    1. threaded
            //    2. application
            //    3. ate
            //    4. the
            //    5. thread
            //    6. as
        }
        #endregion

        #region Getting
        void GetOccorrence()
        {
            // Define a regular expression for repeated words.
            Regex rx = new Regex(@"\b(?<word>\w+)\s+(\k<word>)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Define a test string.        
            string text = "The the quick brown fox  fox jumps over the lazy dog dog.";

            // Find matches.
            MatchCollection matches = rx.Matches(text);

            // Report the number of matches found.
            Console.WriteLine("{0} matches found in:\n   {1}",
                              matches.Count,
                              text);

            // Report on each match.
            foreach (Match match in matches)
            {
                GroupCollection groups = match.Groups;
                Console.WriteLine("'{0}' repeated at positions {1} and {2}",
                                  groups["word"].Value,
                                  groups[0].Index,
                                  groups[1].Index);
            }
        }
        public static void GetOccorrence(string text)
        {
            // Define a regular expression for repeated words.
            Regex rx = new Regex(@"\b(?<word>\w+)\s+(\k<word>)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Find matches.
            MatchCollection matches = rx.Matches(text);

            // Report the number of matches found.
            Console.WriteLine("{0} matches found in:\n   {1}",
                                matches.Count,
                                text);

            // Report on each match.
            foreach (Match match in matches)
            {
                GroupCollection groups = match.Groups;
                Console.WriteLine("'{0}' repeated at positions {1} and {2}",
                                    groups["word"].Value,
                                    groups[0].Index,
                                    groups[1].Index);
            }
        }
        void GetNumber()
        {   // Get the current NumberFormatInfo object to build the regular 
            // expression pattern dynamically.
            NumberFormatInfo nfi = NumberFormatInfo.CurrentInfo;

            // Define the regular expression pattern.
            string pattern;
            pattern = @"^\s*[";
            // Get the positive and negative sign symbols.
            pattern += Regex.Escape(nfi.PositiveSign + nfi.NegativeSign) + @"]?\s?";
            // Get the currency symbol.
            pattern += Regex.Escape(nfi.CurrencySymbol) + @"?\s?";
            // Add integral digits to the pattern.
            pattern += @"(\d*";
            // Add the decimal separator.
            pattern += Regex.Escape(nfi.CurrencyDecimalSeparator) + "?";
            // Add the fractional digits.
            pattern += @"\d{";
            // Determine the number of fractional digits in currency values.
            pattern += nfi.CurrencyDecimalDigits.ToString() + "}?){1}$";

            Regex rgx = new Regex(pattern);

            // Define some test strings.
            string[] tests = { "-42", "19.99", "0.001", "100 USD",
                         ".34", "0.34", "1,052.21", "$10.62",
                         "+1.43", "-$0.23" };

            // Check each test string against the regular expression.
            foreach (string test in tests)
            {
                if (rgx.IsMatch(test))
                    Console.WriteLine("{0} is a currency value.", test);
                else
                    Console.WriteLine("{0} is not a currency value.", test);
            }
        }
        public static double[] GetNumbers(string[] numbs)
        {
            //// Define some test strings.
            //numbs = new string[] { "-42", "19.99", "0.001", "100 USD",
            //     ".34", "0.34", "1,052.21", "$10.62",
            //     "+1.43", "-$0.23" };
            double[] outputs = new double[] { };

            // Get the current NumberFormatInfo object to build the regular 
            // expression pattern dynamically.
            NumberFormatInfo nfi = NumberFormatInfo.CurrentInfo;

            // Define the regular expression pattern.
            string pattern;
            pattern = @"^\s*[";
            // Get the positive and negative sign symbols.
            pattern += Regex.Escape(nfi.PositiveSign + nfi.NegativeSign) + @"]?\s?";
            // Get the currency symbol.
            pattern += Regex.Escape(nfi.CurrencySymbol) + @"?\s?";
            // Add integral digits to the pattern.
            pattern += @"(\d*";
            // Add the decimal separator.
            pattern += Regex.Escape(nfi.CurrencyDecimalSeparator) + "?";
            // Add the fractional digits.
            pattern += @"\d{";
            // Determine the number of fractional digits in currency values.
            pattern += nfi.CurrencyDecimalDigits.ToString() + "}?){1}$";

            Regex rgx = new Regex(pattern);
            //test();
            // Check each test string against the regular expression.
            foreach (string numb in numbs)
            {
                double buff = 0;
                double.TryParse(numb, out buff);
                if (rgx.IsMatch(numb))
                {
                    Console.WriteLine("{0} is a currency value.", numb);
                    outputs = new double[] { buff };
                }
                else
                {
                    Console.WriteLine("{0} is not a currency value.", numb);
                    outputs = new double[] { buff };
                }
            }
            return outputs;
        }
        void GetInTime()
        {
            string pattern = @"(a+)+$";    // DO NOT REUSE THIS PATTERN.
            Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
            Stopwatch sw = null;

            string[] inputs = { "aa", "aaaa>",
                         "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
                         "aaaaaaaaaaaaaaaaaaaaaa>",
                         "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa>" };

            foreach (var inputValue in inputs)
            {
                Console.WriteLine("Processing {0}", inputValue);
                bool timedOut = false;
                do
                {
                    try
                    {
                        sw = Stopwatch.StartNew();
                        // Display the result.
                        if (rgx.IsMatch(inputValue))
                        {
                            sw.Stop();
                            Console.WriteLine(@"Valid: '{0}' ({1:ss\.fffffff} seconds)",
                                              inputValue, sw.Elapsed);
                        }
                        else
                        {
                            sw.Stop();
                            Console.WriteLine(@"'{0}' is not a valid string. ({1:ss\.fffff} seconds)",
                                              inputValue, sw.Elapsed);
                        }
                    }
                    catch (RegexMatchTimeoutException e)
                    {
                        sw.Stop();
                        // Display the elapsed time until the exception.
                        Console.WriteLine(@"Timeout with '{0}' after {1:ss\.fffff}",
                                          inputValue, sw.Elapsed);
                        Thread.Sleep(1500);       // Pause for 1.5 seconds.

                        // Increase the timeout interval and retry.
                        TimeSpan timeout = e.MatchTimeout.Add(TimeSpan.FromSeconds(1));
                        if (timeout.TotalSeconds > MaxTimeoutInSeconds)
                        {
                            Console.WriteLine("Maximum timeout interval of {0} seconds exceeded.",
                                              MaxTimeoutInSeconds);
                            timedOut = false;
                        }
                        else
                        {
                            Console.WriteLine("Changing the timeout interval to {0}",
                                              timeout);
                            rgx = new Regex(pattern, RegexOptions.IgnoreCase, timeout);
                            timedOut = true;
                        }
                    }
                } while (timedOut);
                Console.WriteLine();
            }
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
        #endregion

        #region Finding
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
        }

        #endregion

        #region Protocol

        public string RecognizeUrl(string file)
        {
            Console.WriteLine("Type in the web site that you want to scrape.");

            if (IsHere(file, pattern_url) == true)
            {
                var client = new System.Net.WebClient();
                return client.DownloadString(file);
            }
            else if (IsHere(file, pattern_path) == true)
            {
                return File.ReadAllText(file);
            }
            else if (IsValidDoc(file) == true)
            {
                return null;
            }
            return null;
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

        public static bool ValidHttpUrl(string url)
        {

            string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);
        }
        public static bool ValidHttpUrl(string url, out Uri resultURI)
        {
            if (!Regex.IsMatch(url, @"^https?:\/\/", RegexOptions.IgnoreCase))
                url = "http://" + url;

            if (Uri.TryCreate(url, UriKind.Absolute, out resultURI))
                return (resultURI.Scheme == Uri.UriSchemeHttp ||
                        resultURI.Scheme == Uri.UriSchemeHttps);

            return false;
        }
         
        #endregion

        #region ML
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
        public static string[] DumpHrefs(string inputString) => GetSetRegex(inputString, pattern_href);
      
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
        //public static List<string> DumpHrefs(string inputString) => DumpPattern("href\\s*=\\s*(?:[\"'](?<1>[^\"']*)[\"']|(?<1>\\S+))", inputString);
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

        //void GetAllToken()
        //{
        //    var input = @"<div><strong> hello world </strong><p>hello </p> <i /><i class='fab fa-stack-overflow' /></div>";
        //    var regex = new Regex("(</?([^>/]*)/?>)");
        //    var matches = regex.Matches(input);
        //    var tags = matches.OfType<Match>().Select(m => m.Groups[2].Value);
        //    tags.Dump();

        //    List<string> whitelistTags = new List<string>() { "strong", "p", "i" };
        //    tags.All(t => whitelistTags.Contains(t.Trim())).Dump();

        //}
        public void RecognizeMarkupLanguage(string text)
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

                List<string> tokens = new List<string>();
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

        #endregion

    }

}
