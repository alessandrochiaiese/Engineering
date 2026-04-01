using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class GetVerbConjugationOnWeb
    {
        string path = @"C:\Users\Studio\Desktop\Verbs - Copia (2).txt";
        string pathsq = @"C:\Users\Studio\Desktop\VerbsInfinite1.txt";
        private HtmlDocument GetHtmlDoc(string url)
        {

            HtmlDocument doc = new HtmlDocument();
            using (WebClient client = new WebClient())
                try
                {
                    using (var read = client.OpenRead(url))
                    {
                        if (read != null)
                        {
                            doc.Load(read);
                        }
                    }
                }
                catch (WebException we) { }
            return doc;
        }
        public void GetVerbConjugationOnWeb2()
        {
            foreach (string s in File.ReadAllLines(@"C:\Users\Studio\Desktop\Verbsinfinite.txt").Distinct())
            {
                Console.WriteLine(s);
                using (StreamWriter sw = File.AppendText(pathsq))
                {
                    sw.WriteLine(s);
                }
            }
        }
        public void GetVerbConjugationOnWeb1()
        {
            int i = 0;
            string[] lines = File.ReadAllLines(path);
            //var sort = from s in lines orderby s select s;
            foreach (string line in lines)
            {

                //INSERT INTO[dbo].[Word]([Id], [Lemma], [Morpho], [Description]) VALUES(17, N'abavo', N's.m. ', NULL)
                //< word lemma = "abavo" kind = "s.m. " />
                   string patPh = @"lemma = ""(?<lemma>[a-zàèéìò]*?)"" kind = ""(?<kind>[a-z0-9°àèéìò. ()]*?)""";
                Regex rxphr1 = new Regex(patPh, RegexOptions.Compiled | RegexOptions.IgnoreCase);
                MatchCollection mtcphrs1 = rxphr1.Matches(line);
                foreach (Match mtcphr1 in mtcphrs1)
                {
                    GroupCollection gphr1 = mtcphr1.Groups;
                    string lemma = gphr1["lemma"].Value;
                    string kind = gphr1["kind"].Value;
                    if (kind.Contains("inf.pres.")==true)
                    {
                        Console.WriteLine("LEMMA:{0,5}\tKIND:{1,15}\n", lemma, kind);
                        using (StreamWriter sw = File.AppendText(pathsq))
                        {
                            sw.WriteLine(lemma);
                        }
                        //Vocabulary.InsertWordinDBDictionary(lemma, kind);
                    }
                            
                }
                i = i + 1;
            }
        }
        public void GetVerbConjugationOnbabla()
        {
            ///salvare anche il passato
            ///Non salvare il passato=> quale ausiliare richiede nel tempo composto 
            string BaseUrl = "http://it.bab.la/coniugazione/italiano/";

            Dictionary<string, string> moodtemp = new Dictionary<string, string>()
            {
                {"Indicativo presente","indic.pres."},
                {"Indicativo passato prossimo","indic.pass."},
                {"Indicativo imperfetto","indic.imperf."},
                {"Indicativo trapassato prossimo","indic.trapass."},
                {"Indicativo passato remoto","indic.pass.rem."},
                {"Indicativo trapassato remoto","indic.trapass.rem."},
                {"Indicativo futuro semplice","indic.fut.sempl."},
                {"Indicativo futuro anteriore","indic.fut.comp."},
                {"Congiuntivo presente","congtv.pres."},
                {"Congiuntivo passato","congtv.pass."},
                {"Congiuntivo imperfetto","congtv.imperf."},
                {"Congiuntivo trapassato","congtv.trapass."},
                {"Condizionale presente","condiz.pres."},
                {"Condizionale passato","condiz.pass."},
                {"Gerundio","gerund.pres."},
                {"Gerundio passato","gerund.pass."},
                {"Participio presente","part.pres."},
                {"Participio passato","part.pass."},
                {"Infinito","inf.pres."},
                {"Infinito passato","inf.pass."},
                {"Imperativo","imperat."},
            };

            Dictionary<char, int> numbrelativepage = new Dictionary<char, int>()
            {
                {'a', 30},
                {'b', 14},
                {'c', 24},
                {'d', 22},
                {'e', 14},
                {'f', 14},
                {'g', 12},
                {'h', 1 },
                {'i', 32},
                {'j', 0 },
                {'k', 0 },
                {'l', 10},
                {'m', 14},
                {'n', 6 },
                {'o', 10},
                {'p', 22},
                {'q', 4 },
                {'r', 32},
                {'s', 34},
                {'t', 16},
                {'u', 6 },
                {'v', 10},
                {'w', 0 },
                {'x', 1 },
                {'y',  0},
                {'z',  4}
            };
            foreach (KeyValuePair<char, int> d in numbrelativepage)
            {
                if (d.Value>0)
                {
                    string url = BaseUrl + d.Key + "/";
                    for (int i = 0; i <= d.Value; i++)
                    {
                        string url1 = url + i;
                        HtmlDocument doc = GetHtmlDoc(url1);
                        HtmlNode a = doc.DocumentNode.SelectSingleNode("//nav[@class='dict-select-wrapper']");
                        foreach (HtmlNode h in a.SelectNodes("//div[@class='dict-select-column']"))
                        {
                            if (h.InnerText != null)
                            {
                                foreach (HtmlNode g in h.SelectNodes("//a[@href]"))
                                {
                                    if (g.Attributes["href"].Value.EndsWith("re") == true && g.Attributes["href"].Value.Contains("/coniugazione/italiano/") == true)
                                    {
                                        string infiniteverb= g.InnerText;
                                        string url2 = BaseUrl + infiniteverb;
                                        //Console.WriteLine("\n\nCONJUGATION OF: {0}", infiniteverb);
                                        HtmlDocument doc1 = GetHtmlDoc(url2);
                                        try
                                        {
                                            foreach (HtmlNode l in doc1.DocumentNode.SelectNodes("//div[@class='conj-tense-block']"))
                                            {
                                                string temp = null;
                                                string abbtemp = null;
                                                foreach (HtmlNode l1 in l.ChildNodes)
                                                {
                                                    Dictionary<string, string> conjs = new Dictionary<string, string>();

                                                    if (l1.Name == "h3" && l1.Attributes["class"].Value == "conj-tense-block-header")
                                                    {
                                                        temp = l1.InnerText;
                                                        //Console.WriteLine("\nTEMP:{0}", temp);
                                                        foreach (KeyValuePair<string, string> mt in moodtemp)
                                                            if (mt.Key == temp)
                                                                abbtemp = mt.Value;
                                                        //Console.WriteLine("\nTEMP:{0}", abbtemp);
                                                    }
                                                    else if (l1.Name == "div" && l1.Attributes["class"].Value == "conj-item")
                                                    {
                                                        HtmlNode pron = l1.SelectSingleNode("div[@class='conj-person']");
                                                        HtmlNode ver = l1.SelectSingleNode("div[@class='conj-result']");
                                                        conjs.Add(pron.InnerText, ver.InnerText);
                                                    }
                                                    string abbperson = null;
                                                    foreach (KeyValuePair<string, string> s in conjs)
                                                    {
                                                        if (s.Key == "io")
                                                            abbperson = "1°pers.sing.";

                                                        else if (s.Key == "tu")
                                                            abbperson = "2°pers.sing.";

                                                        else if (s.Key == "lui/lei")
                                                            abbperson = "3°pers.sing.";

                                                        else if (s.Key == "noi")
                                                            abbperson = "1°pers.pl.";

                                                        else if (s.Key == "voi")
                                                            abbperson = "2°pers.pl.";

                                                        else if (s.Key == "loro")
                                                            abbperson = "3°pers.pl.";
                                                        //< word lemma = "" kind = "" />
                                                        string fullkind = "v.(" + infiniteverb + ") " + abbtemp + abbperson;
                                                        if (s.Value.Contains(";") == true)
                                                        {
                                                            string[] bff = s.Value.Split(';');
                                                            string avere = bff[0];
                                                            string essere = bff[1];
                                                            //Console.WriteLine("Verb: {0} [{1};{2}] ( {3} )", s.Key, avere, essere, kindperson);
                                                            using (StreamWriter sw = File.AppendText(path))
                                                            {
                                                                sw.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                                    avere, fullkind);
                                                                sw.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                                    essere, fullkind);
                                                            }
                                                           Console.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                                    avere, fullkind);
                                                            Console.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                                essere, fullkind);
                                                        }
                                                        else
                                                        {
                                                            //Console.WriteLine("Verb: {0} {1} ( {2} )", s.Key, s.Value, kindperson);
                                                            using (StreamWriter sw = File.AppendText(path))
                                                            {
                                                                sw.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                                s.Value, fullkind);
                                                            }
                                                            Console.WriteLine("< word lemma = \"{0}\" kind = \"{1}\" />",
                                                            s.Value, fullkind);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        catch (NullReferenceException nre) { }
                                    }
                                }
                            }
                        }
                    }
                }
            }

        }
        public void GetVerbConjugation1()
        {
            string Baseurl = "http://coniugazione.reverso.net/";

            string[] verbs = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_ConsoleApp\ConjugableVerb.txt");
            foreach (string verb in verbs)
            {
                string Fullurl = Baseurl + "coniugazione-italiano-verbo-" + verb + ".html";
                HtmlDocument doc = GetHtmlDoc(Fullurl);
                HtmlNode a = doc.DocumentNode.SelectSingleNode("//div[@class='word-wrap']");

                foreach (HtmlNode div in a.SelectNodes("//div[@class='word-wrap-row']"))
                {
                    foreach (HtmlNode div1 in a.SelectNodes("//div[@class]"))
                    {
                        if (div1.Attributes["class"].Value == "word-wrap-title")
                        {
                            string h4 = div1.SelectSingleNode("//h4").InnerText;
                            Console.WriteLine(h4);
                        }
                        else if (div1.Attributes["class"].Value == "wrap-three-col")
                        {
                            string h4 = div1.SelectSingleNode("//h4").InnerText;
                            Console.WriteLine(h4);
                            foreach (HtmlNode div2 in div1.SelectNodes("//div[@class='blue-box-wrap']"))
                            {

                                Console.WriteLine(div2.InnerText);
                                /*string p = div1.SelectSingleNode("//p").InnerText;
                                Console.WriteLine(p);
                                foreach (HtmlNode li in div1.SelectNodes("//li"))
                                {
                                    string i = li.InnerText;
                                    Console.WriteLine(i);

                                }*/
                            }
                        }
                    }
                }
                string regole = "http://coniugazione.reverso.net/coniugazione-regole-modello-italiano-sort1.html";
                
            }
        }
        // 56=A - 90=Z || 97=a - 122=z
        public void SearchITDictionaryWeb()
        {
            Markup_Language.HyperText hyperText = new Markup_Language.HyperText("http://dizionari.repubblica.it/Italiano/a.php");

            string[] abbrs = File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\abbreviazioni.txt");
            string[] words = File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\Dizionario.txt");


            string[] kinds;
            string[] abbrevations;
            string[] descriptions;

            foreach (string word in words)
            {
                Markup_Language.HyperText searchword = new Markup_Language.HyperText("http://dizionari.repubblica.it/Italiano/a.php" + (word[0] - 32) + "/" + word + ".php");
                var lgram = searchword._HtmlDocument.DocumentNode.SelectNodes("//span[@class]");//class="gram"
                foreach (HtmlAgilityPack.HtmlNode d in lgram)
                {
                    foreach (HtmlAgilityPack.HtmlAttribute a in d.Attributes)
                    {
                        if (a.Value == "gram")
                        {
                            kinds = new string[] { d.InnerHtml };
                        }
                        else if (a.Value == "spec")
                        {
                            descriptions = new string[] { d.InnerHtml };
                        }
                        else if (a.Value == "gram") { }
                    }
                }

                /*
                 * 
                    foreach (string abbr in abbrs)
                    {
                        foreach (Match mu in Regex.Matches(kinds.Last(), @"(?'abbr'(.*?).)", RegexOptions.Singleline))
                        {
                            mu.Groups["abbr"].Value;
                        }
                        foreach (Match mu in Regex.Matches(abbr, @"(?'abbr'(.*?).)=(?'abbrevation'(.*?))", RegexOptions.Singleline))
                        {

                            mu.Groups["abbr"].Value;
                            mu.Groups["abbrevation"].Value;
                        }
                    }
                */
            }
        }

    }
}
