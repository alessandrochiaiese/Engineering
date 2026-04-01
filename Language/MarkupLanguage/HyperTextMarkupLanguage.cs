using HtmlAgilityPack; 
using PatternRecognition;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml; 

namespace Language.MarkupLanguage
{
    class HyperTextMarkupLanguage
    {
        //for ethereum contract??
        Head head { set; get; }
        Body body { set; get; }
        
        #region external
        class Script { }
        #endregion

        #region internal
        class Head {
            Title title;
            List<Meta> meta { get; set; }
            List<Script> scripts { get; set; }
            class Meta { }
            class Title { }
        }
        class Body {
            Dictionary<int, object> tokens { get; set; }
            int count => tokens.Count;
            Body()
            {
                tokens = new Dictionary<int, object>();
            }
            void Add(object t)
            {
                tokens.Add(count+1, t);
            }
            class a:link { }
            class image:link { }
            class link { }
            class h: p { }
            class p { }
            class div {

            }
        }
        //class Arms { }
        #endregion
    }

    /// Methods to remove HTML from strings.
    public static class HyperTextMarkupLanguageRemoval
    {
        /// Remove HTML from string with Regex.
        public static string StripTagsRegex(string source)
        {
            return Regex.Replace(source, "<.*?>", string.Empty);
        }

        /// Compiled regular expression for performance.
        static Regex _htmlRegex = new Regex("<.*?>", RegexOptions.Compiled);

        /// Remove HTML from string with compiled Regex.
        public static string StripTagsRegexCompiled(string source)
        {
            return _htmlRegex.Replace(source, string.Empty);
        }

        /// Remove HTML tags from string using char array.
        public static string StripTagsCharArray(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }
    }
   
     
    public class OnWeb
    {
        public HtmlDocument htmlDocument = new HtmlDocument();

        static string googlebaseurl = "http://www.google.it";
        static string googlesearchurl = googlebaseurl + "/search?q=";

        public List<string> _Links { get; set; }
        public HtmlNode _Root { get; set; }
        public HtmlNode _Readable_Root { get; set; }
        public HtmlDocument _Document_HTML { get; set; }
        bool _IsByPath;
        bool _IsByUrl;
        public OnWeb()
        {
            _Root = null;
            _Readable_Root = null;
            _Document_HTML = new HtmlDocument();
            _IsByPath = false;
            _IsByUrl = false;
        }
        public OnWeb(string search)
        {
            HtmlDocument hdoc = new HtmlDocument();
            using (var client = new WebClient())
            {
                search = ApplicationProgrammingLanguage.ReplacinHttps2Http(search);

                if (search.Contains("http://www.") == true)
                {
                    try
                    {
                        hdoc.LoadHtml(ScrubContent(client.DownloadString(search)));
                    }
                    catch (WebException we) { }
                }
                else
                {
                    try
                    {
                        hdoc.LoadHtml(ScrubContent(search));
                    }
                    catch (WebException we) { }
                }
                htmlDocument = hdoc;
                //else htmlDocument.LoadHtml(ScrubContent(client.DownloadString(googlesearchurl + search)));
            }
        }
        /*
        public OnWeb(string documenthtml_or_url)
        {
            //if (documenthtml_or_url) { _IsByPath = true; } else
            if (ExistingUrl(documenthtml_or_url) == true)
            {

                _IsByUrl = true;
                try
                {
                    _Document_HTML.Load(GetPageFrom(documenthtml_or_url));
                    if (_Document_HTML.DocumentNode == null)
                    {
                        _Root = _Document_HTML.DocumentNode;
                        _Links = SelectLinks(_Root);

                        _Readable_Root = PageToToken(_Root);

                    }
                }
                catch (NullReferenceException nre) { }
            }
            else { }
        }

        public OnWeb(string address)
        {
            HtmlDocument hdoc = new HtmlDocument();
            using (var client = new WebClient())
            {
                if (address.Contains("https://www.") == true) address.Replace("https://www.", "http://www.");
                else if (address.StartsWith("www.") == true) address = "http://" + address;
                else if (address.Contains("http://www.") == true) { }
                else if (address.Substring(0, "http://www.".Length).Trim() != "http://www.") address.Replace("http://", "http://www.");
                else { }

                if (address.Contains("http://www.") == true)
                {
                    try
                    {
                        hdoc.LoadHtml(ScrubContent(client.DownloadString(address)));

                    }
                    catch (WebException we) { }
                }

                else
                {
                    try
                    {
                        hdoc.LoadHtml(File.ReadAllText(address));
                    }
                    catch (WebException we) { }
                }
                htmlDocument = hdoc;
                //else htmlDocument.LoadHtml(ScrubContent(client.DownloadString(googlesearchurl + search)));
            }
        }
        */
        public OnWeb(Uri url) { }

        public static List<HtmlNode> GetReadableText(HtmlNode root, int option)
        {
            List<HtmlNode> readers = new List<HtmlNode>();
            if (option == 0)
                readers.AddRange(FromTop(root));
            else if (option == 1)
                readers.AddRange(FromBottom(root));
            else { }

            return readers;
        }
        //From DocumentNode so Top ->Option = 0
        public static List<HtmlNode> FromTop(HtmlNode root)
        {
            List<HtmlNode> fromtop = new List<HtmlNode>();
            foreach (HtmlNode node in root.ChildNodes)            
                FromTop(node);
            
            return fromtop;
        }

        //From InnerText so Bottom ->Option = 1
        public static List<HtmlNode> FromBottom(HtmlNode root)
        {
            List<HtmlNode> innertexts = new List<HtmlNode>();
            List<string> tagreadable = new List<string>{"h1", "h2", "h3", "h4", "h5", "h6", "h7",
                                                      "p", "a", "img",
                                                      "b", "i","u", "sup","blink", "marquee","tt", "pre", "center",
                                                      "table", "tr", "td", "th",
                                                      "ul", "ol", "li"};

            if (tagreadable.Contains(root.Name) == true)
            {
                Console.WriteLine(root.InnerHtml);
                innertexts.Add(root);
            }
            else if (root.HasChildNodes == true)
                foreach (HtmlNode node in root.ChildNodes)
                {
                    Console.WriteLine(node.InnerHtml);
                    innertexts.AddRange(FromBottom(node));
                }
            
            return innertexts;
        }

        public static HtmlNode PageToToken(HtmlNode node)
        {
            List<string> tagreadable = new List<string>{"h1", "h2", "h3", "h4", "h5", "h6", "h7",
                                                      "p", "a", "img",
                                                      "b", "i","u", "sup","blink", "marquee","tt", "pre", "center",
                                                      "table", "tr", "td", "th",
                                                      "ul", "ol", "li"};

            HtmlNode result = null;
            if (tagreadable.Contains(node.Name) == true && node.NodeType == HtmlNodeType.Element)
            {
                result = HtmlNode.CreateNode("<" + node.Name + ">" + node.InnerHtml + "</" + node.Name + ">");

                if (node.HasAttributes == true)
                    foreach (HtmlAttribute attr in node.Attributes)
                        result.SetAttributeValue(attr.Name, attr.Value);

                if (node.HasChildNodes == true)
                    foreach (HtmlNode n in node.ChildNodes)
                        result.ChildNodes.Add(PageToToken(n));
                Console.WriteLine(result.ToString());
            }
            return result;
        }


        private static List<string> SelectLinks(HtmlNode root)=> root.SelectNodes("//a[@href]")
                                                                     .Select(node => node.Attributes["href"].Value)
                                                                     .ToList();        
        public static List<string> SelectLinks(string htmlSource)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlSource);
            return SelectLinks(doc.DocumentNode);
        }
        private static List<string> SelectTags(HtmlNode root, string tag, string attribute)
        {
            if (attribute != null)
                return root.SelectNodes("//" + tag + "[@" + attribute + "]")
                           .Select(node => node.Attributes[attribute].Value)
                           .ToList();
            else return root.SelectNodes("//" + tag)
                           .Select(node => node.Attributes[attribute].Value)
                           .ToList();
        }
        public static List<string> GetTags(string tag, string htmlSource)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlSource);
            return doc
                .DocumentNode
                .SelectNodes("//" + tag).Select(node => node.InnerHtml)
                .ToList();
        }

        public static string GetTag(string tag, string htmlsource) => GetTags(tag, htmlsource).AsEnumerable().FirstOrDefault();
        public static string ScrubContent(string content) => new string(content.Where(c => c != '\n').ToArray());


    }
    class Test
    {
        Test(string[] args)
        {
            string htmlCode = null;
            string url = "https://it.investing.com/equities/facebook-inc-historical-data";
            using (WebClient client = new WebClient()) // WebClient class inherits IDisposable
            {
                //client.DownloadFile("http://yoursite.com/page.html", @"C:\localfile.html");

                // Or you can get the file content without saving it
                htmlCode = client.DownloadString(url);
            }
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlCode);

            Console.WriteLine("Il sito è: " + url);
            ///*[@id="curr_table"]
            Console.WriteLine();
             

            // From String
            //var doc = new HtmlDocument();
            //doc.LoadHtml(html);

            // From Web
            //var url = "http://html-agility-pack.net/";
            //var web = new HtmlWeb();
            //var doc = web.Load(url);
        }
    }


    // IEnumerable provides for iteration over a collection
    partial class HyperTextArray : IEnumerable
    {
        // Holds list of HtmlPage
        private List<HyperText> HtmlPageList = new List<HyperText>();

        public HyperTextArray(List<HyperText> WordList)
        {
            this.HtmlPageList = WordList;
        }

        public HyperTextArray()
        {
        }

        // Indexer for AnimalFarm created with this[]
        public HyperText this[int index]
        {
            get { return (HyperText)HtmlPageList[index]; }
            set { HtmlPageList.Insert(index, value); }
        }

        // Returns the number of values in the 
        // collection
        public int Count
        {
            get
            {
                return HtmlPageList.Count;
            }
        }

        // Returns an enumerator that is used to 
        // iterate through the collection
        IEnumerator IEnumerable.GetEnumerator()
        {
            return HtmlPageList.GetEnumerator();
        }


    }
    partial class HyperText
    {
        public string _Url { get; set; }
        public string _Title { get; set; }
        public List<string> _Hrefs { get; set; }
        public HtmlDocument _HtmlDocument { get; set; }
        public HyperText[] _HyperLinks { get; set; }
        public List<HtmlNode> _ReadableNode { get; set; }

        public HyperText()
        {
            _Url = null;
            _Title = null;
            _HtmlDocument = new HtmlDocument();
            _ReadableNode = new List<HtmlNode>();
            _HyperLinks = new HyperText[] { };
            _Hrefs = new List<string>();
        }
        public HyperText(string url_path)
        {
            if (url_path.StartsWith("https:") == true || url_path.StartsWith("http:") == true)
            {
                Uri uriResult;
                //bool result = ValidHttpURL(url_path, out uriResult);  Console.WriteLine(result + "\t" + uriResult?.AbsoluteUri);
                if (RegularExpressionsExtension.ValidHttpUrl(url_path, out uriResult) == true)
                    _HtmlDocument = GetHtmlDoc(url_path);

                _Title = _HtmlDocument.DocumentNode.SelectSingleNode("//title").InnerHtml;

                int i = 0;
                foreach (string href in GetStringLinks())
                {
                    _HyperLinks[i] = new HyperText(uriResult?.AbsoluteUri);
                    _Hrefs.Add(href);
                    i = i + 1;
                }
                _ReadableNode = GetReadableTag(_HtmlDocument.DocumentNode);
            }
            else
            { }
        }
        public HyperText(Uri url) { }

    
        #region Document Html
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
        #endregion

        #region Tag Html
        private List<string> ExtractAllAHref(HtmlNode htmlnode)
        {
            List<string> hrefTags = new List<string>();
            foreach (HtmlNode link in htmlnode.SelectNodes("//a[@href]"))
            {
                HtmlAttribute att = link.Attributes["href"];
                hrefTags.Add(att.Value);
            }
            return hrefTags;
        }
        public List<String> GetInnerTags(string tag)
        {
            return _HtmlDocument
                .DocumentNode
                .SelectNodes("//" + tag).Select(node => node.InnerHtml)
                .ToList();
        }
        public List<string> SelectTags(HtmlNode root, string tag, string attribute)
        {
            if (attribute != null)
                return root.SelectNodes("//" + tag + "[@" + attribute + "]")
                           .Select(node => node.Attributes[attribute].Value)
                           .ToList();
            else return root.SelectNodes("//" + tag)
                           .Select(node => node.Attributes[attribute].Value)
                           .ToList();
        }
        public HtmlNodeCollection SelectTags(HtmlNode root, string tag, string attributename, string attributevalue)
        {
            HtmlNodeCollection tags = null;
            if (attributevalue != null)
            {

                HtmlNodeCollection tg = root.FirstChild.SelectNodes(string.Format("//{0}[@{1}]", tag, attributename));
                foreach (HtmlNode hn in tg)
                {
                    tags.Add(hn);
                }
            }
            else
            {
                tags = root.FirstChild.SelectNodes(string.Format("//{0}[@{1}]", tag, attributename));
            }
            return tags;
        }
        public List<HtmlNode> GetLinks()
        {
            return _HtmlDocument
                .DocumentNode
                .SelectNodes("//a[@href]").ToList();
        }
        public List<String> GetStringLinks()
        {
            return _HtmlDocument
                .DocumentNode
                .SelectNodes("//a[@href]")
                .Select(node => node.Attributes["href"].Value)
                .ToList();
        }

        public static HtmlNode PageToToken(HtmlNode node)
        {
            List<string> tagreadable = new List<string>{"h1", "h2", "h3", "h4", "h5", "h6", "h7",
                                                      "p", "a", "img",
                                                      "b", "i","u", "sup","blink", "marquee","tt", "pre", "center",
                                                      "table", "tr", "td", "th",
                                                      "ul", "ol", "li"};

            HtmlNode result = null;
            if (tagreadable.Contains(node.Name) == true && node.NodeType == HtmlNodeType.Element)
            {
                result = HtmlNode.CreateNode("<" + node.Name + ">" + node.InnerHtml + "</" + node.Name + ">");

                if (node.HasAttributes == true)
                    foreach (HtmlAttribute attr in node.Attributes)
                        result.SetAttributeValue(attr.Name, attr.Value);

                if (node.HasChildNodes == true)
                    foreach (HtmlNode n in node.ChildNodes)
                        result.ChildNodes.Add(PageToToken(n));
                Console.WriteLine(result.ToString());
            }
            return result;
        }
        public List<HtmlNode> GetReadableTag()
        {
            /*return _HtmlDocument
                .DocumentNode
                .SelectNodes("//*")
                .Where(n => n.InnerHtml != null)
                .ToList();
                */

            return _HtmlDocument
                 .DocumentNode
                 .SelectNodes("//*")
                 .Where(n => new string[] { "p", "a",
                     "h1", "h2", "h3", "h4", "h5", "h6", "h7",
                     "table",
                     "ul",
                     "ol",
                     "img",
                     "code" }.Contains(n.Name) == true)
                 .ToList();
        }
        public List<HtmlNode> GetReadableTag(HtmlNode rootNode)
        {
            List<HtmlNode> list = new List<HtmlNode>();
            foreach (HtmlNode node in rootNode.ChildNodes.Where(n =>
                                   n.Name == "p"
                                || n.Name == "a"
                                || (n.Name == "h1" && n.Name == "h2" && n.Name == "h3" && n.Name == "h4" && n.Name == "h5" && n.Name == "h6" && n.Name == "h7")
                                || n.Name == "table"
                                || n.Name == "ul"
                                || n.Name == "ol"
                                || n.Name == "img"
                                || n.Name == "code"))
            {
                list.Add(node);
                GetReadableTag(node);
            }
            return list;
        }

        public static List<HtmlNode> GetReadableText(HtmlNode root, int option)
        {
            List<HtmlNode> readers = new List<HtmlNode>();
            if (option == 0)
                readers.AddRange(FromTop(root));
            else if (option == 1)
                readers.AddRange(FromBottom(root));
            else { }

            return readers;
        }
        //From DocumentNode so Top ->Option = 0
        public static List<HtmlNode> FromTop(HtmlNode root)
        {
            List<HtmlNode> fromtop = new List<HtmlNode>();
            foreach (HtmlNode node in root.ChildNodes)
            {
                FromTop(node);
            }
            return fromtop;
        }
        //From InnerText so Bottom ->Option = 1
        public static List<HtmlNode> FromBottom(HtmlNode root)
        {
            List<HtmlNode> innertexts = new List<HtmlNode>();
            List<string> tagreadable = new List<string>{"h1", "h2", "h3", "h4", "h5", "h6", "h7",
                                                      "p", "a", "img",
                                                      "b", "i","u", "sup","blink", "marquee","tt", "pre", "center",
                                                      "table", "tr", "td", "th",
                                                      "ul", "ol", "li"};

            if (tagreadable.Contains(root.Name) == true)
            {
                Console.WriteLine(root.InnerHtml);
                innertexts.Add(root);
            }
            else
            {
                if (root.HasChildNodes == true)
                    foreach (HtmlNode node in root.ChildNodes)
                    {
                        Console.WriteLine(node.InnerHtml);
                        innertexts.AddRange(FromBottom(node));
                    }
            }
            return innertexts;
        }

        #endregion
        
        void ReadHtmlAgility(string url)
        {
            // _URL = ContainTargets(new List<string>(ExtractAllAHref(doc)), new List<string>(TARGETS));
            HtmlWeb htmlWeb = new HtmlWeb() { AutoDetectEncoding = false, OverrideEncoding = Encoding.GetEncoding("iso-8859-2") };
            HtmlDocument htmldoc = htmlWeb.Load(url);

            recursivly(htmldoc.DocumentNode);

            void recursivly(HtmlNode htmlnode)
            {
                foreach (HtmlNode hn in htmlnode.ChildNodes)
                {
                    if (hn is HtmlNode)
                    {
                        //Console.Write("\nThe node: <{0}>\t", node.Name);
                        if (hn.ChildNodes != null)
                        {
                            if ((hn.Attributes != null))
                            {
                                HtmlAttributeCollection attributeCollection = hn.Attributes;
                                //Console.Write("\n\t\t\tHave {0,7} child and {1,10} Attribute:\t", node.ChildNodes.Count, node.Attributes.Count);
                                foreach (HtmlAttribute a in attributeCollection)
                                {
                                    //Console.Write("{0}='{1}'\t", a.Name, a.Value);
                                }
                            }
                            else
                            {
                                //Console.Write("Not have Attributes");
                            }
                            foreach (HtmlNode hnc in hn.ChildNodes)
                            {
                                recursivly(hnc);
                            }
                        }
                        else
                        {
                            //Console.Write("Not have Attributes");}
                        }
                    }
                    else
                    {
                        //Console.Write("Not Node");}
                    }

                }
            }
        }

    }
     



}
