using HtmlAgilityPack;
using System;
using System.Net;

namespace Management
{
    class MarketSurvey
    {
        static void Ecommerce()
        {

            //string url = @"https://it.aliexpress.com/?spm=a2g0o.productlist.1000002.1.3ac270007A9NUU";
            string url = @"https://www.amazon.it/";
            string html = DownloadPage(url);
            HtmlDocument htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);
            Console.WriteLine(html);
            Console.ReadLine();
        }
        static string DownloadPage(string url)
        {
            string htmlCode = "";
            using (WebClient client = new WebClient()) // WebClient class inherits IDisposable
            {
                //client.DownloadFile(url, @"C:\localfile.html");

                // Or you can get the file content without saving it
                htmlCode = client.DownloadString(url);
            }
            return htmlCode;
        }
    }
}
