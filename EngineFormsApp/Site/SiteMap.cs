using HtmlAgilityPack;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IntelligencBook.Site
{
    public class SiteMap
    {
        public string _BaseUrl { get; set; }
        public List<string> _AllUrl { get; set; }

        bool RelativeToBaseUrl = true;
        public SiteMap()
        {
            _BaseUrl = null;
            _AllUrl = new List<string>();
        }
        public SiteMap(string url)
        {
            _BaseUrl = url;
            GetListSiteMap(url);
        }
        public SiteMap(Uri uri) { }
        public void GetListSiteMap(string FirstUrl)
        {
            string path = @"C:\Users\Studio\Desktop\MicrosoftSiteMap.txt";
            HtmlDocument doc = new HtmlDocument();
            using (WebClient client = new WebClient())
                try
                {
                    using (var read = client.OpenRead(FirstUrl))
                    {
                        if (read != null)
                        {
                            doc.Load(read);
                        }
                    }
                }
                catch (WebException we) { }

            foreach (var href in doc.DocumentNode.SelectNodes("//a[@href]"))
            {
                Console.WriteLine(href.Attributes["href"].Value);
                /*
                string fullurl = null;
                if (href.StartsWith("/")==true)
                {
                    fullurl = FirstUrl + href;
                    if (HyperText.Exist(fullurl) == true)
                    {
                        using (StreamWriter sw = File.AppendText(path))
                        {
                            sw.WriteLine(fullurl);
                            Console.WriteLine(fullurl);
                        }
                    }
                }*/
            }
        }

        public void GetSiteMap(string FirstUrl)
        {
            XmlDocument XmlDoc = new XmlDocument();

            XmlNode DeclNode = XmlDoc.CreateXmlDeclaration("1.0", /*"UTF-8"*/null, null);

            XmlDoc.AppendChild(DeclNode);
            XmlDoc.AppendChild(CreationInMode(FirstUrl));
            XmlDoc.Save(Console.Out);

            XmlNode CreationInMode(string BaseUrl)
            {
                HyperText hyper = new HyperText(BaseUrl);
                XmlNode pageNode = null;
                if (_AllUrl.Contains(hyper._Url) == false)
                {

                    pageNode = CreatePageNode(hyper._Title, hyper._Url);
                    _AllUrl.Add(hyper._Url);
                    foreach (HyperText hls in hyper._HyperLinks)
                    {
                        pageNode.AppendChild(CreatePageNode(hls._Title, hls._Url));
                    }
                }
                else
                {

                }

                return pageNode;
            }
            XmlNode CreatePageNode(string title, string url)
            {
                XmlNode pageNode = XmlDoc.CreateElement("page");

                XmlAttribute urlAttribute = XmlDoc.CreateAttribute("title");
                urlAttribute.Value = title;
                pageNode.Attributes.Append(urlAttribute);

                XmlAttribute titleAttribute = XmlDoc.CreateAttribute("url");
                titleAttribute.Value = url;
                pageNode.Attributes.Append(titleAttribute);

                return pageNode;
            }
        }


        public SiteMap(string FirstUrl, int method) // method=0 Recursive | method=1 Level
        {
            XmlDocument XmlDoc = new XmlDocument();
            // Create Declaration Xml Document Node: <xml vers="" enc="" />
            XmlNode DeclNode = XmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlDoc.AppendChild(DeclNode);
            XmlDoc.AppendChild(CreationInMode(FirstUrl));
            XmlDoc.Save(Console.Out);

            XmlNode CreationInMode(string linkToUrl)
            {
                XmlNode pageNode = CreatePageNode(linkToUrl);
                HyperText hyperText = new HyperText(linkToUrl);
                bool got = false;
                foreach (string href in hyperText._Hrefs)
                {
                    if (HaveGotYet(href) == false)
                    {
                        switch (method)
                        {
                            case 0:
                                pageNode.AppendChild(CreationInMode(FirstUrl + href));
                                break;
                            case 1: goto case 2;
                            case 2:
                                pageNode.AppendChild(CreatePageNode(FirstUrl + href));
                                break;
                            default:
                                break;
                        }
                    }
                    else got = true;
                }
                if (got == false)
                    switch (method)
                    {
                        case 1:
                            foreach (XmlNode pN in pageNode.ChildNodes)
                                pN.AppendChild(CreationInMode(FirstUrl));
                            break;
                    }
                return pageNode;
            }
            XmlNode CreatePageNode(string linkToUrl)
            {
                XmlNode pageNode = null;
                HyperText hyperText = new HyperText(linkToUrl);
                try
                {
                    pageNode = XmlDoc.CreateElement("page");

                    XmlAttribute urlAttribute = XmlDoc.CreateAttribute("title");
                    urlAttribute.Value = hyperText._Title;
                    pageNode.Attributes.Append(urlAttribute);

                    XmlAttribute titleAttribute = XmlDoc.CreateAttribute("url");
                    titleAttribute.Value = linkToUrl;
                    pageNode.Attributes.Append(titleAttribute);
                }
                catch (NullReferenceException nre) { }
                return pageNode;
            }

            bool HaveGotYet(string Anything)
            {
                if (XmlDoc.ToString().Contains(Anything))
                    return true;
                else
                    return false;
            }
        }
        public void WriteSerialize(Object T)
        {
            System.Xml.Serialization.XmlSerializer writer =
                new System.Xml.Serialization.XmlSerializer(typeof(Object));

            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "//SerializationOverview.xml";
            System.IO.FileStream file = System.IO.File.Create(path);

            writer.Serialize(file, T);
            file.Close();
        }
        public void ReadSerializeL(Object T)
        {
            // WriteSerialize(T);
            System.Xml.Serialization.XmlSerializer reader =
                new System.Xml.Serialization.XmlSerializer(typeof(Object));
            System.IO.StreamReader file = new System.IO.StreamReader(
                @"c:\temp\SerializationOverview.xml");
            Object overview = (Object)reader.Deserialize(file);
            file.Close();

            Console.WriteLine(overview.ToString());

        }
    }
 
    public class OnWeb
    {
        public HtmlDocument htmlDocument = new HtmlDocument();

        static string googlebaseurl = "http://www.google.it";
        static string googlesearchurl = googlebaseurl + "/search?q=";
        public OnWeb() { }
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

        private static string ScrubContent(string content)
        {
            return new string(content.Where(c => c != '\n').ToArray());
        }

        public static string GetPage(string url)
        {
            WebResponse response = null;
            Stream stream = null;
            StreamReader reader = null;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                response = request.GetResponse();
                stream = response.GetResponseStream();

                if (!response.ContentType.ToLower().StartsWith("text/"))
                    return null;

                string buffer = "", line;

                reader = new StreamReader(stream);

                while ((line = reader.ReadLine()) != null)
                {
                    buffer += line + "\r\n";
                }

                return buffer;
            }
            catch (WebException e)
            {
                System.Console.WriteLine("Can't download:" + e);
                return null;
            }
            catch (IOException e)
            {
                System.Console.WriteLine("Can't download:" + e);
                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                if (stream != null)
                    stream.Close();

                if (response != null)
                    response.Close();
            }
        }
    }


}
