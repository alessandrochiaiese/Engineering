using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IntelligencDesktop.Selenium
{
    class TouchSelenium
    {
        public string url { get; set; }
        /*void background() {
            DesiredCapabilities capabilities = Chrome();
            capabilities.SetCapability("chrome.switches", new List<String>() {
    "--start-maximized",
    "--disable-popup-blocking" });
           var driver = new OpenQA.Selenium.Chrome.ChromeDriver(capabilities);
        }*/
        private static void Conversationhtmltostring(string url)
        {

            //"http://it.wikipedia.org/wiki/Pagina_principale"
            /*Console.WriteLine("Enter a URL:\n");
            url = Console.ReadLine();
            Prependhttp(url);

            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);

             if (!url.Contains("google"))
             {
                 file.WriteLine(url);
             }

            //Declaration og IWebelement
            IWebElement element;
            //Find the Search text box UI Element
            element = driver.FindElement(By.Name("q"));
            Console.WriteLine("What do you want digit on text are's google?");

            string Digited = "";
            Console.ReadKey();
            //Perform Ops
            element.SendKeys(Digited);

            //Close the browser
            driver.Close();*/

        }

        class SiteModel : SiteElementsByInfo
        {
            public static IWebElement GetElement(By by)
            {
                return driver.FindElement(by);
            }
            public static bool WaitForElementVisible(By by, int timeoutInSeconds)
            {
                bool elementDisplayed = false;

                for (int i = 0; i < timeoutInSeconds; i++)
                {
                    try
                    {
                        if (timeoutInSeconds > 0)
                        {
                            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                            wait.Until(drv => drv.FindElement(by));
                        }
                        elementDisplayed = driver.FindElement(by).Displayed;
                    }
                    catch
                    { }
                }
                return elementDisplayed;
            }
            public string CaptureKindSWord(string _word)
            {

                WaitForElementVisible(GetFieldByInfo(), 10);
                GetElement(GetFieldByInfo()).SendKeys(_word);

                WaitForElementVisible(GetGoByInfo(), 5);
                GetElement(GetGoByInfo()).Click();

                WaitForElementVisible(GetgramByInfo(), 30);
                var GramText = GetElement(GetgramByInfo()).Text;
                Console.WriteLine(GramText);
                return GramText.ToString();
            }


            public void fer()
            {
                string Url = @"http://dizionari.repubblica.it/Italiano/A/a.php";
                //Database Dictionary was Created yet
                string[] words = File.ReadAllLines(@"C:\Users\Studio\Desktop\Alecs\Dizionario.txt");
                setup();
                ChromeDriver driver = new ChromeDriver();
                driver.Navigate().GoToUrl(Url);

                XmlDocument doc = new XmlDocument();
                string grammatica;
                int numbword = 0;
                foreach (string w in words)
                {
                    grammatica = CaptureKindSWord(w);
                    /*doc.Load(page);                          
                    XmlNode node = doc.DocumentElement;
                    XmlElement element = doc.DocumentElement;
                    foreach (XmlNode d in doc.ChildNodes)
                    {
                        grammatica =FindingInNode(d, "class", "gram");
                    }*/

                    Console.WriteLine("Word is: '{0}' ; a kind of '{1}'", w, grammatica);
                    numbword++;
                }
                TearDown();
                Console.ReadKey();
            }
            private void setup()
            {
                try
                {
                    string Url = "http://dizionari.repubblica.it/Italiano/A/a.php";
                    var driver = new ChromeDriver();
                    driver.Manage().Timeouts().ImplicitWait.TotalSeconds.ToString("3");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Cannot start Web Driver and Launch the browser");
                }
            }
            public void TearDown()
            {
                driver.Close();
            }
        }
        class SiteElementsByInfo
        {
            protected static IWebDriver driver = null;

            public static By GetgramByInfo()
            {
                return By.ClassName("gram");
            }
            public static By GetFieldByInfo()
            {
                return By.ClassName("cerca");
            }
            public static By GetGoByInfo()
            {
                return By.ClassName("vai");
            }

        }


        class operation
        {
            public static By GetGramByKeyword() { return By.Name("gramm"); }
        }
        public TouchSelenium() { }

        public static string SearchInDictionay(string url, string Keyword)
        {
            //"http:\\www.dizionario-italiano.it"


            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);
            driver.FindElementByName("cerca").SendKeys(Keyword);
            driver.FindElementByName("vai").Click();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            IWebElement grammatica = driver.FindElement(By.ClassName("gram"));

            return grammatica.Text;
        }
        public static string SearchInSapere(string Keyword)
        {
            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(@"http://dizionari.repubblica.it/Italiano/A/" + Keyword + ".php");

            IWebElement textbox = driver.FindElementByName("cerca");
            textbox.SendKeys(Keyword);

            IWebElement grammatica = driver.FindElementByClassName("gram");
            driver.Close();
            Console.WriteLine(grammatica.ToString());
            return grammatica.ToString();
        }
        public void SearchInUrl(string url)
        {
            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);
            IWebElement element;
            //element = driver.FindElementsByTagName();
            //element = driver.FindElements(By.XPath("df\df")); //String + attributi syntax: [@href=""]
            //element = driver.GetScreenshot();
            driver.Close();
        }
        public void SearchInGoogle(string keyword)
        {
            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http:\\www.google.it");
            IWebElement element;
            element = driver.FindElement(By.Name("q"));
            element.SendKeys(keyword);
            driver.Close();
        }

        public void SearchOnGoogle(string KeySearch)
        {

            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http:www.google.com");
            IWebElement element = driver.FindElement(By.Name("q"));
            element.SendKeys(KeySearch);
            driver.Close();
        }
        public void SearchOnUrl(string url, string KeySearch)
        {
            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);
            driver.Close();
        }
        public string SearchOnDictionary(string KeySearch)
        {
            //<input name="parola" id="txt_parola" size="30" type="text" value="re" autofocus="" required="">            //XPath://*[@id="txt_parola"]     Selector:#txt_parola           textbox
            //<input type="submit" value="Trova">                                                                        //XPath://*[@id="middle"]/center[1]/form/input[2]    button
            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http://www.dizionario-italiano.it/");
            IWebElement elementbox = driver.FindElementByTagName("input");
            elementbox.SendKeys(KeySearch);
            elementbox.Submit();

            string kindofword = "";

            driver.Close();
            return kindofword;
        }


        public static bool waitTillElementisDisplayed(ChromeDriver _driver, By by, int timeoutInSeconds)
        {
            bool elementDisplayed = false;

            for (int i = 0; i < timeoutInSeconds; i++)
            {
                try
                {
                    if (timeoutInSeconds > 0)
                    {
                        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutInSeconds));
                        wait.Until(drv => drv.FindElement(by));
                    }
                    elementDisplayed = _driver.FindElement(by).Displayed;
                    elementDisplayed = true;
                }
                catch
                { }
            }
            return elementDisplayed;

        }
        /*
                    driver.FindElementByClassName("cerca").SendKeys(word);
                    driver.FindElementByClassName("vai").Click();
                    driver.PageSource.ToString();
                    driver.Url.ToString();
                    if (waitTillElementisDisplayed(driver,By.XPath(nodeOperation.FindXPath(node,word)),5) = true)
                    {
                    }
                    */

        public static string FindingInNode(XmlNode node, string TargetTag, string TargetAttribute)
        {
            int ResultFinding = 0;
            if (node is XmlNode)
            {
                Console.Write("\nThe node: <{0}>\t", node.Name);
                if (node.ChildNodes != null)
                {
                    if ((node.Attributes != null))
                    {
                        XmlAttributeCollection attributes = node.Attributes;
                        Console.Write("\n\t\t\tHave {0,7} child and {1,10} Attribute:\t", node.ChildNodes.Count, node.Attributes.Count);
                        foreach (XmlAttribute a in attributes)
                        {
                            if ((a.Name.ToString() == TargetTag) && (a.Value.ToString() == TargetAttribute))
                            {
                                Console.Write("{0}='{1}'\t", a.Name, a.Value);
                                ResultFinding = 1;
                                break;
                            }
                        }
                    }
                    if (ResultFinding == 1)
                    {
                        foreach (XmlNode n in node)
                        {
                            FindingInNode(n, TargetTag, TargetAttribute);

                        }
                    }
                }
            }
            return node.InnerText;
        }


    }

    class IntelliSel
    {
    }
    class DriveIn
    {
        DriveIn()
        {
            //string sites = "instagram,facebook,twitter,google,amazon,alibaba,aliexpress";
            //DriveIn diw = new DriveIn("https://www."+sites.Split(',')[0]+".com");

            DriveInInstagram inInstagram = new DriveInInstagram();
        }
    }

    public class DriveInInstagram//Constructor-->
    {
        /// <summary>
        /// To create simply a bot web is necessary create a standard vector
        /// 0.open chrome
        /// 1.www.google.com
        /// 2.click on site
        /// 
        /// n.close chrome
        /// </summary>
        string path = @"D:\_alecs\_project\Libraries\IntelligencSharp\IntelligencWebSearch";
        string pathdriver => path + "\\Drivers";
        string browserdrivername = "chrome";
        string instagram = "instagram";

        string InstagramUrl => "https://www." + instagram + ".com";
        string InstagramUrlLogin => InstagramUrl + "/accounts/login/";
        IWebDriver driver = null;

        string url;
        string title;
        string page;
        DriveInInstagram()
        {
            driver = Open();
            driver = MenageWindow(10001, 10001);
            driver = Goto(InstagramUrlLogin);
            //IWebElement email = driver.FindElement(By.XPath("//i[contains(@class, '_k6cv7')]"));
            //driver.FindElement(By.CssSelector("input._kp5f7"));
            //driver.FindElement(By.CssSelector("input[name='email']"));
            IWebElement email = driver.FindElement(By.CssSelector("input[name='username']"));
            email.SendKeys("YOUR_INSTAGRAM_USERNAME");//number, email, username

        }

        IWebDriver Open()
        {
            switch (browserdrivername.ToUpper())
            {
                case "CHROME":
                    new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
                    driver = new ChromeDriver(pathdriver);
                    break;
                case "FIREFOX":
                    new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
                    driver = new FirefoxDriver(pathdriver);
                    break;
                //case "IE":
                //    new WebDriverManager.DriverManager().SetUpDriver(new IEConfig());
                //    driver = new IEDriver(pathdriver);
                //    break;
                default:
                    Console.WriteLine("Please give valid input: " + browserdrivername);
                    break;
            }
            Thread.Sleep(5000);
            return driver;
        }

        IWebDriver MenageWindow(int pxh, int pxv)
        {
            //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            #region MenageScreen
            if (pxh > 10000 && pxv == 10000)
                //Maximize dimension screen
                driver.Manage().Window.Maximize();
            else
                //Set dimensione screen
                driver.Manage().Window.Size = new System.Drawing.Size(pxh, pxv);//Size(480, 320);
            #endregion
            return driver;
        }

        IWebDriver Goto(string url)
        {
            if (url != null || url != "")
            {
                //driver.Url = homeURL;
                //driver.Navigate();
                driver.Navigate().GoToUrl(url);
                url = driver.Url;
                title = driver.Title;
                page = driver.PageSource;
                ShowDetail();
            }
            return driver;
        }

        void Close()
        {
            driver.Close();
        }
        void GetDisplayResolution(out int pxh, out int pxv)
        {
            pxh = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
            pxv = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;
        }
        void ShowDetail()
        {
            Console.WriteLine("Url: {0}", url);
            Console.WriteLine("Title: {0}", title);
            Console.WriteLine("Page:\n{0}", page);
        }
    }


    interface IDrive
    {
        //string buff = "Instagram Facebook Alibaba Amazon Aliexpress Linkedin Github";
    }
    static class DriveInnet
    {
        static void Prependhttp(string url)
        {
            if (!url.StartsWith("http://"))
            {
                Console.WriteLine("ERROR: NO  HTTP://\nADDING ONE..");
                url = "http//" + url;
            }
            WebClient vc = new WebClient();
            byte[] data = vc.DownloadData(url);
            string body = Encoding.ASCII.GetString(data);

            Console.WriteLine(body);
            Console.ReadKey();
        }
        private static void Conversationhtmltostring(string url)
        {

            //"http://it.wikipedia.org/wiki/Pagina_principale"
            /*Console.WriteLine("Enter a URL:\n");
            url = Console.ReadLine();
            Prependhttp(url);

            var driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);

             if (!url.Contains("google"))
             {
                 file.WriteLine(url);
             }

            //Declaration og IWebelement
            IWebElement element;
            //Find the Search text box UI Element
            element = driver.FindElement(By.Name("q"));
            Console.WriteLine("What do you want digit on text are's google?");

            string Digited = "";
            Console.ReadKey();
            //Perform Ops
            element.SendKeys(Digited);

            //Close the browser
            driver.Close();*/

        }
        private static string ValidateUrl(string url)
        {
            if (url.Contains("https://www.") == true) url.Replace("https://www.", "http://www.");
            else if (url.StartsWith("www.") == true) url = "http://" + url;
            else if (url.Contains("http://www.") == true) { }
            else if (url.Substring(0, "http://www.".Length).Trim() != "http://www.") url.Replace("http://", "http://www.");
            else { }

            return url;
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
    class DriveInGoogle
    {
        string GoogleUrl = "https://www.google.com";
        IWebDriver driver;
        public DriveInGoogle(string arg)
        {
            arg = Bonificationkeyquery(arg);
            string GoogleUrlSearch = GoogleUrl + "/search?q=" + arg;
            //driver =  DriveIn.Open(GoogleUrlSearch);
            //driver.Close(driver);
        }

        private static string Bonificationkeyquery(string arg)
        {
            arg = arg.Trim();
            if (arg.Contains(" ") == true)
                arg = arg.Replace(" ", "+");
            if (arg.Contains(" e ") == true || arg.Contains(" and ") == true)
            {
                arg = arg.Replace(" e ", "+");
                arg = arg.Replace(" and ", "+");
            }
            if (arg.Contains(" o ") == true || arg.Contains(" or ") == true)
            {
                arg = arg.Replace(" o ", "+");
                arg = arg.Replace(" or ", "+");
            }
            else if (arg.Contains(", ") == true || arg.Contains(" , ") == true || arg.Contains(" ,") == true)
            {
                arg = arg.Replace(", ", "+");
                arg = arg.Replace(" , ", "+");
                arg = arg.Replace(" ,", "+");
            }

            return arg;
        }
    }
    class DriveInLinkedin { }
    class DriveInFacebook
    {
        string FacebookUrl = "https://www.facebook.com";
        IWebDriver driver;
        string FacebookUrlLogin => FacebookUrl + "/accounts/login/";
        public DriveInFacebook()
        {
            //driver = new DriveIn(FacebookUrlLogin);
        }
    }
    class DriveInTwitter { }
    class DriveInYoutube { }
}
