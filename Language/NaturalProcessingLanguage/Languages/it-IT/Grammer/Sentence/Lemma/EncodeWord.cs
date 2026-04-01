using Language.NaturalProcessingLanguage.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class EncodeWord
    {
        public const string sets = "1°pers.2°pers.3°pers.pers.tr.intr.rifl.indic.congtv.condiz.imperat.gerund.part.inf.pres.pass.imperf.trapass.rem.fut.sempl.comp.prep.art.determ.indeterm.avv.agg.poss.numer.ordin.card.dimostr.esclam.impers.indef.inter.interrog.recipr.relat.loc.pron.atono.cong.pref.suff.s.primoelemento.secondoelemento.m.f.inv.sing.pl.";
        public static string[] sets_array = sets.Replace(".", ". ").Split(' ');

        public static Dictionary<string, string> Dictionary = new Dictionary<string, string>();
        public List<string> cluster = new List<string>();
        public EncodeWord()
        {
            string file = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramword.txt";

            string[] words = File.ReadAllLines(file).Distinct().OrderBy(x => x).ToArray();
            string sum = "";
            for (int i = 0; i <= words.Count() - 1; i++)
            {
                int indspc = words[i].IndexOf(' ');
                string lemm = words[i].Substring(0, indspc + 1).TrimStart();
                string morp = words[i].Substring(indspc + 1).TrimEnd();
                if (Dictionary.ContainsKey(lemm) == true)
                {
                    string morpp = Dictionary[lemm];
                    Dictionary.Remove(lemm);
                    Dictionary.Add(lemm, SumStringEncoded(morp, morpp));
                }
                else
                {
                    Dictionary.Add(lemm, morp);
                    Console.WriteLine("{0} {1}", lemm, morp);
                    //Console.WriteLine("{0} {1}", lemm, DecodeString(sets.Replace(".",". ").Split(' '), morp.Substring(1).Trim()) );
                }
            }
            Getcluster();
        }
        public static void Get()
        {
            string afile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramlemmaEncode.txt";
            string bfile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\gramverbEncode.txt";

            List<string> abfile = new List<string>();
            abfile.AddRange(File.ReadAllLines(afile).ToList());
            abfile.AddRange(File.ReadAllLines(bfile).ToList());
            string[] words = abfile.Distinct().OrderBy(x=>x).ToArray();
            string sum = "";

            for (int i =0;i<=words.Count()-1;i++)
            {
                int indspc = words[i].IndexOf(' ');
                string lemm= words[i].Substring(0, indspc+1).TrimStart();
                string morp = words[i].Substring(indspc+1).TrimEnd();
                if (Dictionary.ContainsKey(lemm) == true)
                {
                    string morpp = Dictionary[lemm];
                    Dictionary.Remove(lemm);
                    Dictionary.Add(lemm, SumStringEncoded(morp, morpp));                    
                }
                else Dictionary.Add(lemm, morp);
            }            
        }
        
        public void ShowDictionaryOrderByValue(bool value)
        {
            if (value == true)
                foreach (KeyValuePair<string, string> kk in Dictionary.OrderBy(x => x.Value))
                    Console.WriteLine("{0} {1}", kk.Key, kk.Value);
            else
                foreach (KeyValuePair<string, string> kk in Dictionary.OrderBy(x => x.Key))
                    Console.WriteLine("{0} {1}", kk.Key, kk.Value);
        }
        public void ShowCluster()
        { 
            foreach (string cluste in cluster)
                Console.WriteLine(cluste);
        }

        void Getcluster()
        {
            foreach (KeyValuePair<string, string> kk in Dictionary.OrderBy(x => x.Value))
                if (cluster.Contains(kk.Value) == true) { }
                else {
                    cluster.Add(kk.Value);
                    Console.WriteLine(kk.Value);
                }
        }
        string[] GetClusterMorfo()
        {
            string path = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\ClusterGram.txt";
            string[] rows = File.ReadAllLines(path);
            string[] outputs = new string[] { };
            foreach (string s in rows)
                outputs = new string[] { DecodeString(sets_array, s) };
            return rows;
        }
        public Dictionary<string, string> GetUniqueDict(Dictionary<string, string> Dictionary)
        {
            Dictionary<string, string> unique = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> s in Dictionary)
            {
                string[] items = new string[] { };
                foreach(KeyValuePair<string, string> ss in Dictionary)
                    if (s.Key==ss.Key)                    
                        items = new string[] { ss.Value};

                string sum = items[0];
                for (int i = 1; i <=items.Count()-1; i++)                
                    sum = SumStringEncoded(sum, items[i]);
                
                unique.Add(s.Key, sum);    
            }
            return unique;
        }
        public static string SumStringEncoded(string a, string b)
        {
            string sum ="";
            if (a.Count() == b.Count()){
                for (int i=0;i<=a.Count()-1;i++)
                {
                    if (a[i] == '1' && b[i] == '1')
                        sum += '1';
                    else if (a[i] == '0' && b[i] == '0')
                        sum += '0';
                    else if (a[i] == '1' && b[i] == '0')
                        sum += '1';
                    else if (a[i] == '0' && b[i] == '1')
                        sum += '1';
                }
            }
            return sum;
        }
        public static string DecodeString(string[] sets, string encoded)
        {
            string sum = "";            
                for (int i = 0; i <= encoded.Count() - 1; i++)                
                    if (encoded[i] == '1')
                        sum += sets[i];                
            
            return sum;
        }
    }

    public class Syllabus: EncodeWord
    {

        Dictionary<string, int> syllabuscounting;
        public static Dictionary<string, float> syllabusfrequency;

        public Syllabus()
        {
            EncodeWord encwo = new EncodeWord();
            syllabuscounting = new Dictionary<string, int>();
            syllabusfrequency = new Dictionary<string, float>();
            string[] buf = new string[] { };
            foreach (string word in EncodeWord.Dictionary.Keys)
            buf = new string[]{ word };
            syllabuscounting = GetSyllabusCountin(buf);

            ShowSyllabusPriority();
        }

        public static void ShowSyllabusPriority()
        {
            foreach (KeyValuePair<string, float> s in syllabusfrequency.OrderBy(x=>x.Value))
                Console.WriteLine(s.Key);            
        }

        public static Dictionary<string, int> GetSyllabusCountin(string[] wdoc)
        {
            Dictionary<string, int> wordcounting = new Dictionary<string, int>();
            foreach (string word in wdoc)           
                foreach (string s in Cleaning.Syllabus(word))               
                    if (wordcounting.ContainsKey(s) == false)                    
                        wordcounting.Add(s, 1);                    
                    else
                    {
                        try
                        {
                            wordcounting[s] = wordcounting[s] + 1;
                        }
                        catch (KeyNotFoundException ex)
                        {
                            System.Console.WriteLine("X" + s + "X");
                            wordcounting.Add(s, 1);
                        }
                    }              
            return wordcounting;
        }
    }
}
