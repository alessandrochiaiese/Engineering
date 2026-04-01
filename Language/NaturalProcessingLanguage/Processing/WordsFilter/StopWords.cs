using System;
using System.Collections;
using System.IO;
using System.Linq;

namespace Language.NaturalProcessingLanguage.Processing.WordsFilter
{
    /// <summary>
    /// Stop words are frequently occurring, insignificant words words 
    /// that appear in a database record, article or web page. 
    /// Common stop words include
    /// </summary>
    public class StopWords
    {
        string ENG = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ENG\StopWord.txt";
        string ITA = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt";
        public string[] stopWordsList;

        private static Hashtable _stopwords = null;

        public StopWords(string LANG)
        {
            if (LANG == "ITA")
                stopWordsList = File.ReadAllLines(ITA);
            else if (LANG == "ENG")
                stopWordsList = File.ReadAllLines(ENG);
        }
        bool IsStopWordsIta(string parola)
        {
            string[] stopWords = File.ReadAllLines(ITA);
            if (stopWords.Contains(parola) == true) return true; else return false;
        }
        bool IsStopWordsEng(string parola)
        {
            string[] stopWords = File.ReadAllLines(ENG);
            if (stopWords.Contains(parola) == true) return true; else return false;
        }
        public object AddElement(IDictionary collection, Object key, object newValue)
        {
            object element = collection[key];
            collection[key] = newValue;
            return element;
        }

        public bool IsStopword(string str)
        {
            //int index=Array.BinarySearch(stopWordsList, str)
            return stopWordsList.Contains(str.ToLower());
        }

        public bool IsStopWord(string word)
        {
            if (word.Contains(word) == true) return true;
            else return false;
        }

        string[] RemoveAll(string[] all) => all.Where(x => IsStopWord(x) == false).ToArray();

        public StopWords()
        {
            if (_stopwords == null)
            {
                _stopwords = new Hashtable();
                double dummy = 0;
                foreach (string word in stopWordsList)
                {
                    AddElement(_stopwords, word, dummy);
                }
            }
        }
    }
}
