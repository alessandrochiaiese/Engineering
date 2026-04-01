using Language.NaturalProcessinglanguage.Languages.it_IT.Grammer;
using System;
using System.Collections.Generic;
using System.IO;

namespace Language.NaturalProcessingLanguage.Languages.it_IT
{

    partial class Italian
    {
        public Italian()
        {
            Dictionary<string, string> words_italian_bin = new Dictionary<string, string>();
            Dictionary<string, string> words_italian_str= new Dictionary<string, string>();
            string[] words_pre_trained = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramword.txt");
            foreach (string word in words_pre_trained)
            {
                int indsp = word.IndexOf(' ');
                string a = null, b = null;
                a = word.Substring(0, indsp).Trim();
                b = word.Substring(indsp+3).Trim();
                b = EncodeWord.DecodeString(EncodeWord.sets_array, b);
                try {
                    words_italian_bin.Add(a, b);
                    Console.WriteLine("{0} {1}", a, b);
                } catch (ArgumentException ae) { }
            }
            //foreach (KeyValuePair<string, string> word in words_italian_bin)
            //{
            //    words_italian_str.Add(word.Key, EncodeWord.DecodeString(EncodeWord.sets_array, word.Value));
            //    Console.WriteLine("{0} {1}", word.Key, word.Value);
            //}
        }

    }
}
