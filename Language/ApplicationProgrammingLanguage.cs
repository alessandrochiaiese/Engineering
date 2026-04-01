using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Language
{
    public class ApplicationProgrammingLanguage
    {
        public string url { get; set; }
        public string code { get; set; }

        #region Ctor
        public ApplicationProgrammingLanguage()
        {
            url = null;
        }
        public ApplicationProgrammingLanguage(string url)
        {
            if (Existing(url))
            {
                this.url = url;
                this.code = Requering(url);
                if (this.code == null)
                    this.code = EncodingPage(code);
            }
        }
        #endregion

        /// <summary>
        /// Get content of url if exist
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string Requering(string url)
        {
            string htmldoc = null;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                htmldoc = reader.ReadToEnd();
            }

            return htmldoc;
        }
        
        /*
        public static string Requering(string url)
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
        
        public static string Requering(string url)
        {
            url = Correcturl(url);

            WebClient vc = new WebClient();
            byte[] data = vc.DownloadData(url);
            return Encoding.ASCII.GetString(data);
        }
        */

        /// <summary>
        /// Check if exist url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool Existing(string url)
        {
            try
            {
                HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
                request.Timeout = 5000; //set the timeout to 5 seconds to keep the user from waiting too long for the page to load
                request.Method = "HEAD"; //Get only the header information -- no need to download any content

                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    int statusCode = (int)response.StatusCode;
                    if (statusCode >= 100 && statusCode < 400) //Good requests
                    {
                        return true;
                    }
                    else if (statusCode >= 500 && statusCode <= 510) //Server Errors
                    {
                        //log.Warn(String.Format("The remote server has thrown an internal error. Url is not valid: {0}", url));
                        Console.WriteLine(String.Format("The remote server has thrown an internal error. Url is not valid: {0}", url));
                        return false;
                    }
                }
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.ProtocolError) //400 errors
                {
                    return false;
                }
                else
                {
                    //Console.WriteLine(String.Format("Unhandled status [{0}] returned for url: {1}", ex.Status, url), ex);
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine(String.Format("Could not test url {0}.", url), ex);
            }
            return false;
        }
        
        /// <summary>
        /// Trasnformd "https://wwww." in"http://wwww."
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string ReplacinHttps2Http(string url)
        {
            if (url.StartsWith("https://") == true)
                url.Replace("https", "http");
            else if (url.StartsWith("www.") == true)
                url = "http//" + url;
            else if (url.Contains('/') == true || url.StartsWith("/") == true || url.EndsWith("/") == true)
            { }
            return url;
        }

        /// <summary>
        /// Encoding XML string in UTF-8 byte array
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public string EncodingPage(string page)
        {
            byte[] encodedString = Encoding.UTF8.GetBytes(page);                          // Encode the XML string in a UTF-8 byte array
            MemoryStream ms = new MemoryStream(encodedString);    // Put the byte array into a stream and rewind it to the beginning
            ms.Flush();
            ms.Position = 0;

            return ms.ToString();
        } 

    }
}
