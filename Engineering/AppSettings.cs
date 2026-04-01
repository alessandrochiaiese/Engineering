using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace Engineering
{
    /// <summary>
    /// Variabili globali dell'applicazione, lette da appsettings.json.
    /// I valori veri vanno in appsettings.Local.json (ignorato da git), che ha la precedenza.
    /// </summary>
    static class AppSettings
    {
        // I valori che iniziano così sono segnaposto e valgono come "non configurato"
        private const string PlaceholderPrefix = "YOUR_";

        private static readonly JObject settings = Load();

        public static string InstagramUsername => Get("Instagram.Username");
        public static string InstagramPassword => Get("Instagram.Password");
        public static string FacebookAccessToken => Get("Facebook.AccessToken");

        public static bool IsInstagramConfigured
            => InstagramUsername.Length > 0 && InstagramPassword.Length > 0;

        /// <returns>Il valore, oppure stringa vuota se manca o è ancora un segnaposto</returns>
        private static string Get(string path)
        {
            var value = (string)settings.SelectToken(path) ?? string.Empty;
            return value.StartsWith(PlaceholderPrefix, StringComparison.Ordinal) ? string.Empty : value;
        }

        private static JObject Load()
        {
            var result = new JObject();
            foreach (var file in new[] { "appsettings.json", "appsettings.Local.json" })
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file);
                if (File.Exists(path))
                    result.Merge(JObject.Parse(File.ReadAllText(path)));
            }
            return result;
        }
    }
}
