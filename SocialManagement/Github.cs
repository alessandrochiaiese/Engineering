using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows.Socials
{
    public static class GitHub
    {
        public static string auth=null;
        public static void Download(string auth, string url, string path)
        {
            var githubToken = auth; //var githubToken = "[token]";

            using (var client = new System.Net.Http.HttpClient())
            {
                var credentials = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}:", githubToken);
                credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(credentials));
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                var contents = client.GetByteArrayAsync(url).Result;
                System.IO.File.WriteAllBytes(path, contents);
            }
        }

        #region urls
        static string COVID = @"https://github.com/pcm-dpc/COVID-19.git";

        #endregion
    }
     
}
