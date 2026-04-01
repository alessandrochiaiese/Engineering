using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Language.NaturalProcessingLanguage.Processing
{
    class Cleaning
    {
        string input;
        string output;
        Cleaning(string input)
        {
            this.input = input;
            output = RemoveAccents(IgnoreComma(ReplaceApostropheItalian(input)));
        }
        public static List<string> Syllabus(string word)
        {
            List<string> sillabs = new List<string> { };
            char[] vocals = new char[] { 'a', 'à', 'e', 'è', 'é', 'i', 'ì', 'o', 'ò', 'u', 'ù' };
            int start = 0;
            int end = 0;
            for (int i = 0; i <= word.Length; i = i + 1)
            {
                foreach (char s in vocals)
                    if (word[i] == s)
                        end = s;
                sillabs.Add(word.Substring(start, end - start).Trim());
                start = end + 1;
            }


            string[] sillist = new string[] { };
            string consonant = "bcdfglmnprstvz";
            for (int i = 0; i <= sillabs.Count() - 2; i++)
            {
                char fc = sillabs[i + i][0];
                char sc = sillabs[i + i][1];
                if (fc == sc && consonant.Contains(fc) == true)
                {
                    sillist[i] = sillabs[i] + fc;
                    sillist[i + 1] = sillabs[i + 1].Substring(1).TrimEnd();
                }
            }
            return sillist.ToList();
        }

        public static string RemoveAccents(string input)
        {
            string normalized = input.Normalize(NormalizationForm.FormKD);
            Encoding removal = Encoding.GetEncoding(Encoding.ASCII.CodePage,
                                                    new EncoderReplacementFallback(string.Empty),
                                                    new DecoderReplacementFallback(string.Empty));
            byte[] bytes = removal.GetBytes(normalized);
            return Encoding.ASCII.GetString(bytes);
        }
        static public string[] DeleteWhiteSpace(string[] List)
        {
            string[] RightList = new string[] { };
            foreach (string s in List)
                if (s != " ")
                    RightList = new string[] { s };
            return RightList;
        }
        public static string IgnoreComma(string input)
        {
            string decomposed = input.Normalize(NormalizationForm.FormD);
            char[] filtered = decomposed
                .Where(c => char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray();
            string newString = new String(filtered);
            return newString;
        }
        public static string ReplaceApostropheItalian(string input)
        {
            string text = File.ReadAllText(input, Encoding.GetEncoding(28591)).ToLower();
            if (text.Contains("n'")) text = text.Replace("n'", "na ");
            if (text.Contains("l'")) text = text.Replace("l'", "la ");
            if (text.Contains("d'")) text = text.Replace("d'", "di ");
            if (text.Contains("m'")) text = text.Replace("m'", "mi ");
            if (text.Contains("t'")) text = text.Replace("t'", "ti ");
            if (text.Contains("s'")) text = text.Replace("s'", "si ");
            if (text.Contains("c'")) text = text.Replace("c'", "ci ");
            if (text.Contains("v'")) text = text.Replace("v'", "vi ");
            if (text.Contains("L'")) text = text.Replace("L'", "la ");
            if (text.Contains("D'")) text = text.Replace("D'", "Di ");
            if (text.Contains("M'")) text = text.Replace("M'", "Mi ");
            if (text.Contains("T'")) text = text.Replace("T'", "Ti ");
            if (text.Contains("S'")) text = text.Replace("S'", "Si ");
            if (text.Contains("C'")) text = text.Replace("C'", "Ci ");
            if (text.Contains("V'")) text = text.Replace("V'", "Mi ");
            return text;
        }
    }
}
