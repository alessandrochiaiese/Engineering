using Language.MarkupLanguage;
using System;
using System.IO;
using System.Linq;

namespace Language.NaturalProcessingLanguage.Languages.it_IT.Dictionary
{
    //Composity of polarity Analysis of Sentiment
    //NP Composition
    //ADJ NOUN -> NP
    //NEG POS  -> NEG
    //NEG NEG  -> NEG
    //POS POS  -> POS
    //POS NEG  -> NEG
    //POS NEU  -> POS
    //NEG NEU  -> NEG
    //NP PP Composition
    //NP  Prep NP -> PP
    //POS to   NEG
    //POS for  POS
    //NEG of   NEG
    //NEG of   POS
    class RepublicaDictionary
    {
        // static Regex ModelTagPattern = new Regex(@"<div(.*)>(.*)</div>");
        RepublicaDictionary()
        {

            OnWeb onweb = new OnWeb(File.ReadAllText(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\Research\Parola.txt"));
            string doc = onweb.htmlDocument.DocumentNode.OuterHtml;
            foreach (HtmlAgilityPack.HtmlNode d in onweb.htmlDocument.DocumentNode.SelectNodes("//body//div"))
            {
                Console.WriteLine(d.OuterHtml);
            }
            //Console.WriteLine(doc);
            //ViewRepublicDizionario();


            Console.ReadKey();
        }
        public static void ViewRepublicDizionario()
        {
            // http://dizionari.repubblica.it/Italiano/g.html
            // http://dizionari.repubblica.it/Italiano/g_2.html
            // http://dizionari.repubblica.it/Inglese-Italiano/z.html
            // http://dizionari.repubblica.it/Inglese-Italiano/z_2.html

            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            string extensions = ".html";


            Console.WriteLine("DIZIONARIO DI ITALIANO");
            string urlita = "http://dizionari.repubblica.it/Italiano";
            int[] ita = new int[] { 206, 105, 247, 111, 87, 86, 72, 6, 162, 3, 5, 66, 137, 44, 55, 200, 13, 155, 323, 114, 22, 58, 4, 2, 2, 14 };
            RepDiz(urlita, ita);


            Console.WriteLine("DIZIONARIO DI INGLESE");
            string urleng = "http://dizionari.repubblica.it/Inglese-Italiano";
            int[] eng = new int[] { 133, 115, 205, 124, 90, 93, 81, 95, 89, 19, 20, 78, 134, 51, 67, 214, 12, 115, 298, 146, 85, 43, 63, 4, 8, 9 };
            RepDiz(urleng, eng);

            void RepDiz(string url, int[] indexlanguage)
            {
                string buff = null;
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\Research\Word.txt", true))
                {
                    for (int i = 0; i < alphabet.Count(); i++)
                    {
                        for (int j = 0; j <= indexlanguage[i]; j++)
                        {
                            if (j == 0)
                            {
                                buff = url + "/" + alphabet[i] + extensions;
                                Console.WriteLine(buff);
                            }
                            else
                            {
                                buff = url + "/" + alphabet[i] + "_" + (j + 1).ToString() + extensions;
                                Console.WriteLine(buff);
                                //Console.WriteLine(onWeb.htmlDocument.DocumentNode.SelectSingleNode("//section//div//ul").InnerHtml);
                            }

                            OnWeb onWeb = new OnWeb(buff);
                            try
                            {
                                foreach (HtmlAgilityPack.HtmlNode xn in onWeb.htmlDocument.DocumentNode.SelectSingleNode("//section//div//ul").ChildNodes)
                                {
                                    buff = url + "/" + xn.Attributes["href"].Value;
                                    Console.WriteLine(buff);
                                    OnWeb onWeb1 = new OnWeb(buff);
                                    var description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                                    //if (description.SelectSingleNode("//a").Attributes["href"].Value.EndsWith(".html")==true)
                                    //{
                                    //    buff = url + "/" + description.SelectSingleNode("//a").Attributes["href"].Value;
                                    //    Console.WriteLine(buff);
                                    //    onWeb1 = new Web.OnWeb(buff);
                                    //    description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                                    //}
                                    //else { }
                                    Console.WriteLine(description.OuterHtml);

                                    file.WriteLine(description.OuterHtml);

                                }
                            }
                            catch (NullReferenceException nre) { }
                        }
                    }
                }
            }
        }

        static void args()
        {
            string[] file_1b = File.ReadAllLines(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\Algoritm\Data\Text\ITA_All\VerbConjuged.txt");
            string[] file_2 = File.ReadAllLines(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\Algoritm\Data\Text\ITA_All\AllWord - Copy.txt");
            string[] file_1 = new string[file_1b.Count()];

            for (int i = 0; i <= file_1b.Count() - 1; i++)
            {
                int prim = 0;
                do { prim++; } while (file_1b[i][prim] == '\"');
                int second = prim;
                do { second++; } while (file_1b[i][second] == '\"');

                string te = file_1b[i].Substring(prim + 1, second - 1).TrimStart();

                if (te.Contains(' ') == true)
                {
                }
                else
                {
                    file_1[i] = te;
                }
            }

            string[] union = file_1.Concat(file_2).Distinct().ToArray();
            // Sort the roads.
            var result = from name in union
                         orderby name
                         select name;

            // Evaluate our query.
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\Algoritm\Data\Text\ITA_All\AllWord.txt", true))
            {
                foreach (string value in result)
                {

                    file.WriteLine(value);
                    Console.WriteLine(value);
                }
            }

            //string[] file_word = File.ReadAllLines(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\word2.txt");
            //for (int i =0; i <= file_word.Count()-1; i++)
            //{
            //    Match m;
            //    string Pattern = "(?<e>[a-zàèéìòù-]*).(?<a>([0-9]*))";
            //    try
            //    {
            //        //
            //        m = Regex.Match(file_word[i], Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
            //        while (m.Success)
            //        {
            //            Console.WriteLine(m.Groups["e"].Value);

            //            m = m.NextMatch();
            //        }

            //    }
            //    catch (RegexMatchTimeoutException)
            //    {
            //        Console.WriteLine("The matching operation timed out.");
            //    }
            //    Console.WriteLine();
            //}

            //for (int i = 0; i < file_word.Length; i++)
            //{
            //    //Console.WriteLine(file_word[i]);
            //}

            //List<string> abbr_comp = new List<string>();
            //List<string> abbr_comp2 = new List<string>();
            //for (int i = 0; i < file_word.Length; i++)
            //{
            //    //0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21
            //    //< w o r d   l e m m a  =  ""     k  i  n  d  =  "" / >

            //    Match m;
            //    string Pattern = "<[a-z= ]*.(?<e>([a-zàèéìòù-]*)).\\s*[a-z= ]*.(?<a>(.*?))..\\s.>";

            //    try
            //    {
            //        m = Regex.Match(file_word[i], Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
            //        while (m.Success)
            //        {
            //            Console.WriteLine("lemma: " + m.Groups["e"].Value +
            //                              " morfo: "+ m.Groups["a"].Value);
            //            string buf = m.Groups["a"].Value.Replace(".",". ");
            //            buf = buf.Replace("  "," ");

            //            string[] list = buf.Split(' ');
            //            foreach (string s in list.Where(x => x.EndsWith(".")))
            //            {
            //                if (abbr_comp.Contains(s) == true)
            //                { }
            //                else
            //                {
            //                    abbr_comp.Add(s);
            //                }
            //            }
            //            m = m.NextMatch();
            //        }
            //    }
            //    catch (RegexMatchTimeoutException)
            //    {
            //        Console.WriteLine("The matching operation timed out.");
            //    }

            //}

            //for (int i = 0; i < abbr_comp.Count; i++)
            //{
            //    if (abbr_comp[i].Contains("=") == true)
            //    { }
            //    else
            //    {
            //        Console.WriteLine(abbr_comp[i]);
            //        abbr_comp2.Add(abbr_comp[i]);
            //    }

            //}

            //List<string> clusters = new List<string>();
            //for (int i = 0; i < file_word.Length; i++)
            //{
            //    Match m;
            //    string Pattern = "<[a-z= ]*.(?<e>([a-zàèéìòù-]*)).\\s*[a-z= ]*.(?<a>(.*?))..\\s.>";

            //    try
            //    {
            //        m = Regex.Match(file_word[i], Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
            //        while (m.Success)
            //        {
            //            StringBuilder builder = new StringBuilder();
            //            foreach (string s in abbr_comp2)
            //                if (m.Groups["a"].Value.Contains(s) == true)
            //                    builder.Append("1 ");
            //                else builder.Append("0 ");

            //            Console.WriteLine("lemma: " + m.Groups["e"].Value +
            //                              " morfo: " + builder);
            //            if (clusters.Contains(builder.ToString()) == true)
            //            { }
            //            else
            //            {
            //                clusters.Add(builder.ToString());
            //                Console.WriteLine(builder.ToString());
            //                //using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\word1.txt", true))
            //                //{
            //                //    file.WriteLine(builder.ToString());
            //                //}
            //            }
            //            m = m.NextMatch();
            //        }
            //    }
            //    catch (RegexMatchTimeoutException)
            //    {
            //        Console.WriteLine("The matching operation timed out.");
            //    }
            //
            //}

            //for (int i = 0; i < file_word.Length; i++)
            //{
            //    Match m;
            //    string Pattern = "<[a-z= ]*.(?<e>([a-zàèéìòù-]*)).\\s*[a-z= ]*.(?<a>(.*?))..\\s.>";

            //    try
            //    {
            //        m = Regex.Match(file_word[i], Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
            //        while (m.Success)
            //        {
            //            //StringBuilder builder = new StringBuilder();
            //            //foreach (string s in abbr_comp2)
            //            //    if (m.Groups["a"].Value.Contains(s) == true)
            //            //        builder.Append("1 ");
            //            //    else builder.Append("0 ");

            //            Console.WriteLine("lemma: " + m.Groups["e"].Value);
            //            using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\NeuralNetwork.cs\RNN-BPTT-NPL\word3.txt", true))
            //            {
            //                file.WriteLine(m.Groups["e"].Value);
            //            }
            //            m = m.NextMatch();
            //        }
            //    }
            //    catch (RegexMatchTimeoutException)
            //    {
            //        Console.WriteLine("The matching operation timed out.");
            //    }

            //}

            Console.Read();
        }
        
        /*#region AcquiringDataDictionary
public static void SaveRepublicDizionarioITAENG(string destinationpath)
{
    // http://dizionari.repubblica.it/Italiano/g.html
    // http://dizionari.repubblica.it/Italiano/g_2.html
    // http://dizionari.repubblica.it/Inglese-Italiano/z.html
    // http://dizionari.repubblica.it/Inglese-Italiano/z_2.html

    string alphabet = "abcdefghijklmnopqrstuvwxyz";

    string extensions = ".html";


    Console.WriteLine("DIZIONARIO DI ITALIANO");
    string urlita = "http://dizionari.repubblica.it/Italiano";
    int[] ita = new int[] { 206, 105, 247, 111, 87, 86, 72, 6, 162, 3, 5, 66, 137, 44, 55, 200, 13, 155, 323, 114, 22, 58, 4, 2, 2, 14 };
    RepDiz(urlita, ita);


    Console.WriteLine("DIZIONARIO DI INGLESE");
    string urleng = "http://dizionari.repubblica.it/Inglese-Italiano";
    int[] eng = new int[] { 133, 115, 205, 124, 90, 93, 81, 95, 89, 19, 20, 78, 134, 51, 67, 214, 12, 115, 298, 146, 85, 43, 63, 4, 8, 9 };
    RepDiz(urleng, eng);

    void RepDiz(string url, int[] indexlanguage)
    {
        string buff = null;
        using (System.IO.StreamWriter file = new System.IO.StreamWriter(destinationpath, true))
        {
            for (int i = 0; i < alphabet.Count(); i++)
            {
                for (int j = 0; j <= indexlanguage[i]; j++)
                {
                    if (j == 0)
                    {
                        buff = url + "/" + alphabet[i] + extensions;
                        Console.WriteLine(buff);
                    }
                    else
                    {
                        buff = url + "/" + alphabet[i] + "_" + (j + 1).ToString() + extensions;
                        Console.WriteLine(buff);
                        //Console.WriteLine(onWeb.htmlDocument.DocumentNode.SelectSingleNode("//section//div//ul").InnerHtml);
                    }

                    OnWeb onWeb = new OnWeb(buff);
                    try
                    {
                        foreach (HtmlAgilityPack.HtmlNode xn in onWeb.htmlDocument.DocumentNode.SelectSingleNode("//section//div//ul").ChildNodes)
                        {
                            buff = url + "/" + xn.Attributes["href"].Value;
                            Console.WriteLine(buff);
                            OnWeb onWeb1 = new OnWeb(buff);
                            var description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                            //if (description.SelectSingleNode("//a").Attributes["href"].Value.EndsWith(".html")==true)
                            //{
                            //    buff = url + "/" + description.SelectSingleNode("//a").Attributes["href"].Value;
                            //    Console.WriteLine(buff);
                            //    onWeb1 = new Web.OnWeb(buff);
                            //    description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                            //}
                            //else { }
                            Console.WriteLine(description.OuterHtml);

                            file.WriteLine(description.OuterHtml);

                        }
                    }
                    catch (NullReferenceException) { }
                }
            }
        }
    }
}

public static void SaveRepublicDizionarioSynonimous(string destinationpath = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Synonimus.txt")
{
    // http://dizionari.repubblica.it/Sinonimi/a.html
    // http://https://dizionari.repubblica.it/Sinonimi/A/abaco.html
    // http://dizionari.repubblica.it/Sinonimi/z_2.html

    string alphabet = "abcdefghijklmnopqrstuvwxyz";

    string extension = ".html";


    Console.WriteLine("SINONIMI DI ITALIANO");
    string url = "http://www.dizionari.repubblica.it/Sinonimi";
    int[] ita = new int[] { 51, 19, 55, 33, 19, 22, 16, 1, 46, 1, 1, 11, 26, 8, 12, 46, 3, 39, 77, 24, 5, 14, 1, 1, 1, 3 };

    string buff = null;

    using (System.IO.StreamWriter file = new System.IO.StreamWriter(destinationpath, true))
    {
        for (int i = 0; i < alphabet.Count(); i++)
        {
            for (int j = 0; j <= ita[i]-1; j++)
            {
                if (j == 0)
                {
                    buff = url + "/" + alphabet[i] + extension;
                    Console.WriteLine(buff);
                }
                else
                {
                    buff = url + "/" + alphabet[i] + "_" + (j + 1).ToString() + extension;
                    Console.WriteLine(buff);
                    // Console.WriteLine(new OnWeb(buff).htmlDocument.DocumentNode.SelectSingleNode("//ul").InnerHtml);
                }
                HyperText ht = new HyperText();
                ht = new HyperText(buff);

                //OnWeb onWeb = new OnWeb(buff);
                //foreach (HtmlAgilityPack.HtmlNode xn in onWeb.htmlDocument.DocumentNode.SelectSingleNode("//ul//a").ChildNodes)
                foreach (HtmlAgilityPack.HtmlNode xn in ht._HtmlDocument.DocumentNode.SelectSingleNode("//ul//a").ChildNodes)
                {
                    buff = url + "/" + xn.Attributes["href"].Value;
                    Console.WriteLine(buff);
                    OnWeb onWeb1 = new OnWeb(buff);
                    var description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                    //if (description.SelectSingleNode("//a").Attributes["href"].Value.EndsWith(".html")==true)
                    //{
                    //    buff = url + "/" + description.SelectSingleNode("//a").Attributes["href"].Value;
                    //    Console.WriteLine(buff);
                    //    onWeb1 = new Web.OnWeb(buff);
                    //    description = onWeb1.htmlDocument.DocumentNode.SelectSingleNode("//section//div[@class=\"descrizione\"]");
                    //}
                    //else { }
                    Console.WriteLine("tre " + description.InnerHtml);

                    //file.WriteLine(description.OuterHtml);

                }
            }
        }
    }
}

public static void GetWordDictionary()
{

    //Util.Web.OnWeb onWeb = new Util.Web.OnWeb();
    //onWeb = new Util.Web.OnWeb(@"C: \Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Dizionario.txt");
    //string page = File.ReadAllText(@"C: \Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\Dizionario.txt");


    //HtmlWeb htmlWeb = new HtmlWeb() { AutoDetectEncoding = false, OverrideEncoding = Encoding.GetEncoding("iso-8859-2") };

    string pathdict = @"C: \Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\Dizionario.txt";
    string[] words = File.ReadAllLines(pathdict);
    string a = "<!doctype html><html><head><title></title></head><body>";
    string b = "</body></html>";
    foreach (string wd in words)
    {

        string sp =EncodeHtml( a + wd + b);
        string EncodeHtml(string text) 
        {
            text = text.Replace("&#x1e63;", "s");
            text = text.Replace("Ã ", "à");
            text = text.Replace("Ã©n", "é");
            text = text.Replace("Ã¨", "è");
            text = text.Replace("Ã©", "è");
            text = text.Replace("Ã¬", "ì");
            text = text.Replace("Ã³", "ò");
            text = text.Replace("Ã²", "ò");
            text = text.Replace("Ã¹", "ù");
            return text;
        }
        sp = sp.Replace("<div class=\"copy\">            Copyright &copy; Hoepli 2018        </div>", " ");
        sp = sp.Replace("><","> <");
        string pspec = "<span class=\"spec\">(.*?)</span> <span class=\"fras\">(?<cont>(.*?))</span>(.+?)<(span|div)";
        string pacc = "<span class=\"acc\">(.+?)</span>(?<cont>(.+?))<(span|div)";


          //string plem = "<span.class=\"lemma\">(?<cont>(.+?))</span>";
          //string pgram = "<span class=\"gram\">(?<cont>(.+?))</span>";
          //string pfles = "<span class=\"fless\">[(](?<cont>(.*?))[)]</span>";
          //string preg ="<span class=\"reg\">(.+?)</span>\\s+<span class=\"fras\">(?<cont>(.+?))</span>";

          //List<string[]> llem = RegexUtil.FindingAll(wd, plem);
          //List<string[]> lgram = RegexUtil.FindingAll(wd, pgram);
          //List<string[]> lacc = RegexUtil.FindingAll(wd, pacc);
          //List<string[]> lfless = RegexUtil.FindingAll(wd, pfles);
          //List<string[]> lreg = RegexUtil.FindingAll(wd, preg);
          //List<string[]> lspec = RegexUtil.FindingAll(wd, pspec);

          //foreach (string[] ss in llem)
          //    Console.WriteLine(String.Join(" ", ss));
          //foreach (string[] ss in lgram)
          //    Console.WriteLine(String.Join(" ", ss));
          //foreach (string[] ss in lacc)
          //    Console.WriteLine(String.Join(" ", ss));
          //foreach (string[] ss in lfless)
          //    Console.WriteLine(String.Join(" ", ss));
          //foreach (string[] ss in lreg)
          //    Console.WriteLine(String.Join(" ", ss));
          //foreach (string[] ss in lspec)
          //    Console.WriteLine(String.Join(" ", ss));


          HtmlDocument htmldoc = new HtmlDocument();
        htmldoc.LoadHtml(sp);
        var hn = htmldoc.DocumentNode;

        //Console.WriteLine("lemma: " + hn.SelectSingleNode("//span[@class=\"lemma\"]").InnerText);
        string lemma = hn.SelectSingleNode("//span[@class=\"lemma\"]").InnerText;
        string gram = "";
        try
        {
            //Console.Write("gram: ");
            foreach (HtmlAgilityPack.HtmlNode h in hn.SelectNodes("//span[@class=\"gram\"]"))
            {
                gram +=h.InnerText+" ";
                //Console.Write(h.InnerText + " ");
            }
            //Console.WriteLine();

        }
        catch (NullReferenceException) { }
        //try
        //{
        //    Console.WriteLine("sillab: " + hn.SelectSingleNode("//span[@class=\"sillab\"]").InnerText);
        //}
        //catch (NullReferenceException) { }
        //try
        //{
        //    Console.Write("fras: ");
        //    foreach (HtmlAgilityPack.HtmlNode h in hn.SelectNodes("//span[@class=\"fras\"]"))
        //    {
        //        Console.Write(h.InnerText + ". ");
        //    }
        //    Console.WriteLine();
        //}
        //catch (NullReferenceException) { }
        //try
        //{
        //    Console.WriteLine("reg: " + hn.SelectSingleNode("//span[@class=\"reg\"]").InnerText);
        //}
        //catch (NullReferenceException) { }

        //try
        //{
        //    Console.Write("fless: ");
        //    foreach (HtmlAgilityPack.HtmlNode h in hn.SelectNodes("//span[@class=\"fless\"]"))
        //    {
        //        Console.Write(h.InnerText + " ");
        //    }
        //    Console.WriteLine();

        //}
        //catch (NullReferenceException) { }
        //Console.WriteLine("inner text: " + hn.InnerText);


        Console.WriteLine("{0} ({1})",lemma, gram);
        using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\lemmagram.txt", true))
        {
            file.WriteLine(string.Format("{0} ({1})", lemma, gram));
        }


    Console.WriteLine();
    }


}

static void GetEncoding()
{
    //Italian.GetWordDictionary();
    string afile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\gramlemma.txt";
    string bfile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\gramverb.txt";
    string ofile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\gramlemmaEncode.txt";
    string ufile = @"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\gramverbEncode.txt";

    string[] arows = File.ReadAllLines(afile);
    string[] brows = File.ReadAllLines(bfile);
    //string[] occurance = new string[] { };
    //List<string> outputs = new List<string>() { };
    //foreach (string s in rows)
    //{
    //    string morps = s.Substring(s.IndexOf('(')).TrimEnd();
    //    Console.WriteLine(morps);
    //    outputs.AddRange(morps.Split(new char[] {'(',' '}));

    //}
    //foreach (string s in outputs.Distinct().OrderBy(x=>x).ToList())
    //{

    //    if(s.EndsWith(".")==true && s.IndexOf(".") == s.Count()-1)
    //        Console.WriteLine(s);
    //}

    //string sets = "agg.art.avv.card.cong.determ.dimostr.esclam.f.impers.indef.indeterm.inter.interrog.intr.inv.invar.loc.locc.m.numer.ordin.part.pass.pers.person.pl.poss.pref.prep.pres.pron.pronom.recipr.relat.rifl.sing.sost.suff.tr.verb.sempl.comp.1°pers.2°pers.3°pers.pers.sing.pl.pres.pass.imperf.rem.trapass.fut.indic.congtv.condiz.imperat.inf.part.gerund.";
    //string sets = "1°pers.2°pers.3°pers.agg.art.avv.card.comp.condiz.cong.congtv.determ.dimostr.esclam.f.fut.gerund.imperat.imperf.impers.indef.indeterm.indic.inf.inter.interrog.intr.inv.invar.loc.locc.m.numer.ordin.part.pass.pers.person.pl.poss.pref.prep.pres.pron.pronom.recipr.relat.rem.rifl.sempl.sing.sost.suff.tr.trapass.";
    string sets = "1°pers.2°pers.3°pers.pers.tr.intr.rifl.indic.congtv.condiz.imperat.gerund.part.inf.pres.pass.imperf.trapass.rem.fut.sempl.comp.prep.art.determ.indeterm.avv.agg.poss.numer.ordin.card.dimostr.esclam.impers.indef.inter.interrog.recipr.relat.loc.pron.atono.cong.pref.suff.s.primoelemento.secondoelemento.m.f.inv.sing.pl.";
    ////        //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
    ////        //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
    string essere = "essere/sono,sei,è,siamo,siete,sono;ero,eri,era,eravamo,eravate,erano;fui,fosti,fù,fummo,foste,furono;sarò,sarai,sarà,saremo,sarete,saranno/sia,sia,sia,siamo,siate,siano;fossi,fossi,fosse,fossimo,foste,fossero/sarei,saresti,sarebbe,saremmo,sareste,sarebbero/sii,sia,siamo,siate,siano/essendo/essente;stato/";
    string avere = "avere/ho,hai,ha,abbiamo,avete,hanno;avevo,avevi,aveva,avevamo,avevate,avevano;ebbi,avesti,ebbe,avemmo,aveste,ebbero;avrò,avrai,avrà,avremo,avrete,avranno/abbia,abbia,abbia,abbiamo,abbiate,abbiano; avessi,avessi,avesse,avessimo,aveste,avessero/avrei,avresti,avrebbe,avremmo,avreste,avrebbero/abbi,abbia,abbiamo,abbiate,abbiano/avendo/avente;avuto/";



    sets = sets.Replace(".", ". ");

    string[] inputneurons = sets.Split(' ');
    //using (System.IO.StreamWriter file = new System.IO.StreamWriter(ofile, true))
    //{
    //    file.WriteLine(String.Join("", inputneurons) + "\n");
    //    Console.WriteLine(String.Join("", inputneurons) + "\n");
    //}

    foreach (string s in arows)
    {
        string part = s.Substring(0, s.IndexOf(' ')).TrimEnd();
        using (System.IO.StreamWriter file = new System.IO.StreamWriter(ofile, true))
        {
            file.WriteLine(bujj(part, s));
        }

    }

    //using (System.IO.StreamWriter file = new System.IO.StreamWriter(ufile, true))
    //{
    //    file.WriteLine(String.Join("", inputneurons) + "\n");
    //    Console.WriteLine(String.Join("", inputneurons) + "\n");
    //}
    foreach (string s in brows)
    {
        string part = s.Substring(0, s.IndexOf(' ')).TrimEnd();
        if (essere.Contains(part) == true || avere.Contains(part) == true) { }
        else
        {
            using (System.IO.StreamWriter file1 = new System.IO.StreamWriter(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\gramverbsimpl.txt", true))
            {
                file1.WriteLine(s);
            }
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(ufile, true))
            {
                file.WriteLine(bujj(part, s));
            }
        }
    }


    string bujj(string art, string s)
    {
        string enc = art + " ";
        foreach (string ss in inputneurons.OrderBy(x => x))
        {
            if (s.Contains(ss) == true)
                enc += 1;
            else enc += 0;
        }
        Console.WriteLine(enc);
        return enc;
    }

    Console.ReadKey();
    Console.ReadKey();
}

#endregion*/
    }
    /* public static void CreateDictionaryDatabase()
{
    int[] card = new int[] { 205, 105, 246, 111, 86, 85, 71, 6, 162, 3, 5, 65, 137, 44, 55, 200, 12, 155, 323, 114, 22, 58, 3, 2, 2, 14 };
    string baseurl = @"http://dizionari.repubblica.it/Italiano/";
    HyperText page = new HyperText();
    int IDPAROLA = 0;
    string[] NotFoundUrl = new string[] { };
    for (int i = 97; i < 123; i++)
    {
        //Console.WriteLine("WE ARE IN: " + baseurl + (char)(i) + ".php");
        //Console.WriteLine(page.ReturnTokenBy("span","class","pagination").AsEnumerable().FirstOrDefault());
        for (int j = 1; j < card[i - 97]; j++)
        {
            if (j < 2)     page = new HyperText(baseurl + (char)(i) + ".php");
            else    page = new HyperText(baseurl + (char)(i) + "_" + j + ".php");
            foreach (string h in page._Hrefs)
            {
                //if ((h!="A/abbate.php")&&(h!= "A/abbiatico.php")&& (h!= "A/abbiatico.php"))
                // Console.WriteLine("\tNOW IN: " + h);
                if (h.StartsWith((char)(i - 32) + "/") == true)
                {
                    // Console.WriteLine("\tNOW IN: " + string.Format(baseurl + h));
                    page = new HyperText(baseurl + h);
                    if (page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault() == null)
                    {
                        NotFoundUrl = new string[] { h };
                        // Console.WriteLine("\t\t\t\t\t\t\tNot Found: " + h);
                        foreach (Token t in page.TOKPAGE)
                            if (t.TAG == "a")
                                foreach (Token.Attribute a in t.ATTRIBUTES)
                                    try
                                    {
                                        if ((a.PATH.Contains(page.ReturnTokenBy("div", "class", "defin").AsEnumerable().FirstOrDefault().PATH) == true))
                                        {
                                            page = new HyperText(baseurl + (char)(i - 32) + a.VALUE.Substring(a.VALUE.LastIndexOf("/")).Trim());
                                            //Console.WriteLine(baseurl + (char)(i-32) + a.VALUE.Substring(a.VALUE.LastIndexOf("/")).Trim());
                                        }
                                    }
                                    catch (NullReferenceException e) { Console.WriteLine(e.Message); }
                    }
                    Console.Write("\n{0,5} -> ", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT);
                    StringBuilder kindbuilder = new StringBuilder();
                    foreach (Token t in page.ReturnTokenBy("span", "class", "gram"))
                    {
                       kindbuilder.Append(t.CONTEXT + " ");
                        Console.Write(t.CONTEXT + " ");
                    }
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\dBDictionaryIT.txt", true))
                    {
                        file.WriteLine("<word lemma=\"{0}\" kind=\"{1}\" />", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT, kindbuilder);
                    }
                    using (SqlConnection connection = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = "+ connString+"; Integrated Security = True;"))
                    {
                           SqlCommand identChange = connection.CreateCommand();
                           identChange.CommandText = "SET IDENTITY_INSERT dbo.Parola ON";

                           connection.Open();
                           String query = "INSERT INTO dbo.Parola (Id,Lemma,Morfologia) VALUES (@id,@lemma,@morfo) SELECT SCOPE_IDENTITY()";
                        try
                        {
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@id", IDPAROLA);
                                command.Parameters.AddWithValue("@lemma", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT);
                                command.Parameters.AddWithValue("@morfo", page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault().CONTEXT);
                                identChange.ExecuteNonQuery();
                                command.ExecuteNonQuery();
                                connection.Close();
                            }
                        }
                        catch (NullReferenceException e)
                        {
                            Console.WriteLine(e.Message);
                        }
                    }
                    IDPAROLA += 1 ;
                }
            }
        }
    }

}
public static void CreateDictionaryText()
{
    int[] card = new int[] { 205, 105, 246, 111, 86, 85, 71, 6, 162, 3, 5, 65, 137, 44, 55, 200, 12, 155, 323, 114, 22, 58, 3, 2, 2, 14 };
    string baseurl = @"http://dizionari.repubblica.it/Italiano/";
    HyperText page = new HyperText();
    int IDPAROLA = 0;
    string[] NotFoundUrl = new string[] { };
    string[] words = new string[] { };
    for (int i = 97; i < 123; i++)
    {
        //Console.WriteLine("WE ARE IN: " + baseurl + (char)(i) + ".php");
        //Console.WriteLine(page.ReturnTokenBy("span","class","pagination").AsEnumerable().FirstOrDefault());
        for (int j = 1; j < card[i - 97]; j++)
        {
            if (j < 2)
            {
                page = new HyperText(baseurl + (char)(i) + ".php");
            }
            else
            {
                page = new HyperText(baseurl + (char)(i) + "_" + j + ".php");
            }
            foreach (string h in page._Hrefs)
            {
                //if ((h!="A/abbate.php")&&(h!= "A/abbiatico.php")&& (h!= "A/abbiatico.php"))

                // Console.WriteLine("\tNOW IN: " + h);
                if (h.StartsWith((char)(i - 32) + "/") == true)
                {
                    // Console.WriteLine("\tNOW IN: " + string.Format(baseurl + h));
                    page = new HyperText(baseurl + h);
                    if (page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault() != null)
                    {
                        Console.WriteLine("{0,1} {1,10}", page.ReturnTokenBy("span", "class", "lemma").AsEnumerable().FirstOrDefault().CONTEXT,
                                                         page.ReturnTokenBy("span", "class", "gram").AsEnumerable().FirstOrDefault().CONTEXT);

                        words = new string[] { };
                    }
                    else
                    {
                        NotFoundUrl = new string[] { h };
                        Console.WriteLine("\t\t\t\t\t\t\tNot Found: " + h);
                    }

                    System.IO.File.WriteAllLines(@"C:\Users\Studio\Desktop\Alecs\Brain Auto\wordslines.txt", words);
                    Console.WriteLine();
                    //Console.WriteLine("DESCRIPTION:\n" + (page.ReturnTokenBy("span", "class", "description").AsEnumerable().FirstOrDefault()));
                    //Console.WriteLine("SINONYMOUS:\n" + (page.ReturnTokenBy("span", "class", "sino").AsEnumerable().FirstOrDefault()));
                    foreach (string n in page._Hrefs)
                    {
                        if (n.StartsWith((char)(i - 32) + "/") == true)
                        {
                            Console.WriteLine(string.Format(baseurl + n));
                        }
                    }
                }
            }
        }
    }

}
*/

}
