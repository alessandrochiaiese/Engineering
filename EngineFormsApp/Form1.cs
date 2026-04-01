//using Language;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Intelligence_WindowsForm
{
    public partial class Form1 : Form
    {

        private List<string> McmLinks = new List<string>();
        private TreeNode Root = new TreeNode();
        private string _Url = @"http://docs.microsoft.com";
        public Form1()
        {
            InitializeComponent();

            McmLinks.Add(_Url);
            InizializeTreeView(_Url);
            
        }


        #region Menustrip

        #region File
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenXmlintoTree();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveTreeintoXml();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        void OpenXmlintoTree()
        {
            openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            openFileDialog.Title = "Open Files";
            openFileDialog.Filter = "Xml files (*.xml)|*.xml|Html files (*.html)|*.html|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 4;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //this.treeView.Nodes.Add(ConvertXmlToTreeView(openFileDialog.FileName));
            }
        }

        public void SaveTreeintoXml()
        {
            //string strFileName = "";
            saveFileDialog.Title = "Select XML";
            saveFileDialog.Filter = "XML (*.xml)|*.xml";
            saveFileDialog.RestoreDirectory = true;
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            saveFileDialog.InitialDirectory = dir;
            DialogResult result = saveFileDialog.ShowDialog();
            try
            {
                if (result == DialogResult.OK)
                {
                    ConvertTreeViewToXml();
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        #endregion


        #endregion


        #region  View

        #region TreeView
        private void DeselectCheckBox()
        {
            foreach (TreeNode t in treeView.Nodes)
            {
                if (t.Checked == true)
                    t.Checked = false;
                Recursive(t);
            }
            void Recursive(TreeNode treeNode)
            {
                foreach (TreeNode tr in treeNode.Nodes)
                    if (tr.Checked == true)
                        tr.Checked = false;
            }
        }
        public int GetDeepestNodeLevel()
        {
            int level = -1;
            foreach (TreeNode node in treeView.Nodes)
            {
                int deep = DigInNodes(node);
                if (deep > level)
                    level = deep;
            }
            return level;
            int DigInNodes(TreeNode node)
            {
                int dlevel = node.Level;
                foreach (TreeNode subnode in node.Nodes)
                {
                    int deep = DigInNodes(subnode);
                    if (deep > dlevel)
                        dlevel = deep;
                }
                return dlevel;
            }

        }

        void InizializeTreeView(string _url)
        {
            HtmlAgilityPack.HtmlDocument doc = GetHtmlDoc(_url + @"/it-it");
            TreeNode root = new TreeNode(_url);
            treeView.Nodes.Add(root);
            LoadLinkTree(root, doc.DocumentNode.SelectSingleNode("//body"));
        }
        private HtmlAgilityPack.HtmlDocument GetHtmlDoc(string url)
        {

            HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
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
                catch (WebException we) { Console.WriteLine(we); }
            return doc;
        }

        public void ConvertTreeViewToXml()
        {

            XmlDocument xdoc = new XmlDocument();
            xdoc.LoadXml("<root type='page'></root>");

            //Create an XML declaration. 
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", null, null);

            //Add the root to the document.
            XmlElement root = xdoc.DocumentElement;
            xdoc.InsertBefore(xmldecl, root);

            ConvertTreeXml(root, treeView.Nodes);

            // Save the document to a file. White space is
            // preserved (no white space).
            xdoc.PreserveWhitespace = true;

            xdoc.Save(saveFileDialog.FileName);

            /*
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            // Save the document to a file and auto-indent the output.
            XmlWriter writer = XmlWriter.Create("data.xml", settings);
            xdoc.Save(writer);
                */
            void ConvertTreeXml(XmlNode xn, TreeNodeCollection collection)
            {
                foreach (TreeNode t in collection)
                {
                    // Add a page node.
                    XmlNode newNode = xdoc.CreateElement("page");
                    XmlAttribute newAttr = xdoc.CreateAttribute("url");
                    newAttr.Value = t.Text;
                    newNode.Attributes.Append(newAttr);
                    xn.AppendChild(newNode);

                    XmlNode foldNode = xdoc.CreateElement("links");
                    xn.AppendChild(foldNode);
                    ConvertTreeXml(foldNode, t.Nodes);
                }
            }
            void ConvertListXml(XmlElement xel, TreeNodeCollection collection)
            {
                foreach (TreeNode t in collection)
                {
                    // Add a page element.
                    XmlElement newElem = xdoc.CreateElement("page");
                    XmlAttribute newAttr = xdoc.CreateAttribute("url");
                    newAttr.Value = t.Text;
                    newElem.SetAttributeNode(newAttr);
                    xel.AppendChild(newElem);

                    ConvertListXml(xel, t.Nodes);
                }
            }
        }


        void LoadAllTag(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
        {
            foreach (var node in rootNode.ChildNodes.Where(n => n.Name != "#text"))
            {
                TreeNode n = new TreeNode(node.Name);
                node.Attributes.Select(a => a.Name + "=" + a.Value)
                               .ToList()
                               .ForEach(x => n.Nodes.Add(x));
                treeNode.Nodes.Add(n);

                LoadAllTag(n, node);
            }
        }
        void LoadReadableTag(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
        {
            List<string> readabletag = new List<string>() { "p", "h1", "h2", "h3", "h4", "h5", "h6", "h7", "a", "table", "tr", "td", "th", "ol", "ul", "li", "img", "code" };

            foreach (var node in rootNode.ChildNodes.Where(n => readabletag.Contains(n.Name.ToString())==true))
            {
                TreeNode n = new TreeNode(node.InnerText);
                node.Attributes.Select(a => a.Name + "=" + a.Value)
                               .ToList()
                               .ForEach(x => n.Nodes.Add(x));
                treeNode.Nodes.Add(n);
                LoadReadableTag(n, node);
            }
        }
        void LoadLinkTree(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
        {
            List<string> hrefs = new List<string>();

            try
            {
                string url;
                foreach (HtmlAgilityPack.HtmlNode node in rootNode.SelectSingleNode("//main").SelectNodes("//a"))
                {
                    url = node.Attributes["href"].Value;
                    if (McmLinks.Contains(_Url + url) == false || (McmLinks.Contains(url) == false))
                    {
                        if (url.StartsWith("/") == true && (url.EndsWith("/") == true))
                            url = _Url + url;

                        else if (url.StartsWith("https:") == true)
                        {
                            // url = url.Replace("https", "http");
                        }

                        else if (url.StartsWith("http:") == true)
                        { }
                        else
                        {
                            url = null;
                        }
                        McmLinks.Add(url);
                        hrefs.Add(url);
                        hrefs.Remove(null);
                    }
                }
            }
            catch (NullReferenceException nre) { Console.WriteLine(nre); }

            foreach (string href in hrefs.Distinct())
                treeNode.Nodes.Add(new TreeNode(href));

        }
        private void btnTV1_Click(object sender, EventArgs e)
        {
            HtmlAgilityPack.HtmlDocument doc = GetHtmlDoc(treeView.SelectedNode.Text);
            LoadLinkTree(treeView.SelectedNode, doc.DocumentNode);
        }
        private void btnTV2_Click(object sender, EventArgs e)
        {

            HtmlAgilityPack.HtmlDocument doc = GetHtmlDoc(treeView.SelectedNode.Text);
            LoadReadableTag(treeView.SelectedNode, doc.DocumentNode);
        }
        private void btnTV3_Click(object sender, EventArgs e)
        {

            HtmlAgilityPack.HtmlDocument doc = GetHtmlDoc(treeView.SelectedNode.Text);
            LoadAllTag(treeView.SelectedNode, doc.DocumentNode);
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        { 
            string selectnode = treeView.SelectedNode.Text;
            try
            {
                if (selectnode.StartsWith("/") == true)
                {
                    selectnode = @"http://docs.microsoft.com" + selectnode;
                }
                else if (selectnode.StartsWith("https:") == true)
                {
                    selectnode = selectnode.Replace("https:", "http:");
                }
                if (IsUrlValid(selectnode) == true)
                {
                    WebBrowser webBrowser1 = new WebBrowser();
                    webBrowser1.Dock = DockStyle.Fill;
                    webBrowser1.Navigate(new Uri(selectnode));
                    TabPage tab = new TabPage(selectnode);
                    tab.Controls.Add(webBrowser1);
                    tabControl.TabPages.Add(tab);
                }
                bool IsUrlValid(string url)
                {

                    string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
                    Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    return reg.IsMatch(url);
                }
            }
            catch (System.UriFormatException)
            {
                return;
            }
        }
       
        #endregion

        #region TabControl
        
        #endregion

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

       
        private void toolStripButton3_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {

        }
        #endregion

    }
}
