namespace Management
{ 
    class LawsSurvey
    {
        //costituzione, codici
        //http://www.brocardi.it/
        //
        //
    }
    class LawExtraction
    {
        //    https://www.brocardi.it/
        //    https://www.brocardi.it/codice-civile/

        LawExtraction()
        {
            string url = @"http://www.brocardi.it/";
            FindLinks(url);
            Console.ReadLine();
        }

        private static void FindLinks(string url)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(downloadhtml(url));
            var inputString = doc.DocumentNode.InnerHtml;

            //Console.WriteLine(doc.DocumentNode.InnerHtml);

            var regex = new Regex("<a [^>]*href=(?:'(?<href>.*?)')|(?:\"(?<href>.*?)\")", RegexOptions.IgnoreCase);
            var urls = regex.Matches(inputString).OfType<Match>().Select(m => m.Groups["href"].Value);

            foreach (string s in urls)
            {
                if (s.StartsWith("/") == true && s.StartsWith("//") == false)
                {
                    string newurl = url + s;
                    FindLinks(newurl);
                }
            }
        }

        static string downloadhtml(string url)
        {
            string htmlCode = "";
            using (WebClient client = new WebClient()) // WebClient class inherits IDisposable
            {
                // Or you can get the file content without saving it
                htmlCode = client.DownloadString(url);

            }
            return htmlCode;
        }
    }

}
