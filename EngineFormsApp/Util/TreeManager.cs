using System;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using System.Xml;

namespace EngineBoard.Util
{
    class TreeManager
    {
        TreeView treeView = new TreeView();
        private void reff()
        {
            XmlDocument xmldoc = new XmlDocument();
            XmlNode xmlnode;


            string path = @"C:\Users\Studio\Desktop\Alecs\Brain Auto\youtube.txt";

            using (XmlReader reader = XmlReader.Create("2books.xml"))
            {
                while (reader.NodeType != XmlNodeType.Element)
                    reader.Read();
                System.Xml.Linq.XElement e = System.Xml.Linq.XElement.Load(reader);
                Console.WriteLine(e);
                // Move the reader to the second book node.
                //reader.MoveToContent();
                //reader.ReadToDescendant("book");
                //reader.Skip(); //Skip the first book.

                // Parse the file starting with the second book node.
                do
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            Console.Write("<{0}", reader.Name);
                            while (reader.MoveToNextAttribute())
                            {
                                Console.Write(" {0}='{1}'", reader.Name, reader.Value);
                            }
                            Console.Write(">");
                            break;
                        case XmlNodeType.Text:
                            Console.Write(reader.Value);
                            break;
                        case XmlNodeType.EndElement:
                            Console.Write("</{0}>", reader.Name);
                            break;
                    }
                } while (reader.Read());

                xmldoc.Load(reader);
            }
            xmlnode = xmldoc.ChildNodes[1];
            treeView.Nodes.Clear();
            treeView.Nodes.Add(new TreeNode(xmldoc.DocumentElement.Name));
            TreeNode tNode;
            tNode = treeView.Nodes[0];
            AddNode(xmlnode, tNode);
        }
        private void AddNode(XmlNode inXmlNode, TreeNode inTreeNode)
        {
            XmlNode xNode;
            TreeNode tNode;
            XmlNodeList nodeList;
            int i = 0;
            if (inXmlNode.HasChildNodes != null)
            {
                nodeList = inXmlNode.ChildNodes;
                for (i = 0; i <= nodeList.Count - 1; i++)
                {
                    xNode = inXmlNode.ChildNodes[i];
                    inTreeNode.Nodes.Add(new TreeNode(xNode.Name));
                    tNode = inTreeNode.Nodes[i];
                    AddNode(xNode, tNode);
                }
            }
            else
            {
                inTreeNode.Text = inXmlNode.InnerText.ToString();
            }
        }
        private void AddNode(TreeNodeCollection nodes, XmlNode inXmlNode)
        {
            if (inXmlNode.HasChildNodes)
            {
                string text = GetAttributeText(inXmlNode, "name");
                if (string.IsNullOrEmpty(text))
                    text = inXmlNode.Name;
                TreeNode newNode = nodes.Add(text);
                XmlNodeList nodeList = inXmlNode.ChildNodes;
                for (int i = 0; i <= nodeList.Count - 1; i++)
                {
                    XmlNode xNode = inXmlNode.ChildNodes[i];
                    AddNode(newNode.Nodes, xNode);
                }
            }
            else
            {
                // If the node has an attribute "name", use that.  Otherwise display the entire text of the node.
                string text = GetAttributeText(inXmlNode, "name");
                if (string.IsNullOrEmpty(text))
                    text = (inXmlNode.OuterXml).Trim();
                TreeNode newNode = nodes.Add(text);
            }
        }

        #region Web
        public void TreeWeb(TreeNode root, string url)
        {
            using (WebClient client = new WebClient())
            using (var read = client.OpenRead(url))
            {
                if (read != null)
                {
                    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                    doc.Load(read);
                    treeView.Nodes.Add(root);

                    LoadInfoPageTree(root, doc.DocumentNode);
                }
            }
            void LoadInfoPageTree(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
            {
                foreach (var node in rootNode.ChildNodes.Where(n => n.Name != "#text"))
                {
                    TreeNode n = new TreeNode(node.SelectSingleNode("\title").InnerHtml);
                    node.Attributes.Select(a => a.Name + "=" + a.Value)
                                   .ToList()
                                   .ForEach(x => n.Nodes.Add(x));
                    treeNode.Nodes.Add(n);

                    LoadInfoPageTree(n, node);
                }
            }
            void LoadAllHtmlTaginTree(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
            {
                foreach (var node in rootNode.ChildNodes.Where(n => n.Name != "#text"))
                {
                    TreeNode n = new TreeNode(node.Name);
                    node.Attributes.Select(a => a.Name + "=" + a.Value)
                                   .ToList()
                                   .ForEach(x => n.Nodes.Add(x));
                    treeNode.Nodes.Add(n);

                    LoadAllHtmlTaginTree(n, node);
                }
            }
        }
        #endregion

        #region Converter
        public XmlDocument TreeviewToXml(TreeView treeView)
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlNode xmlNode = null;
            try
            {
                xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                foreach (TreeNode t in treeView.Nodes)
                {
                    xmlNode.AppendChild(getXmlNode(t));
                }
                xmlDoc.AppendChild(xmlNode);
            }
            catch (NullReferenceException nre) { }
            return xmlDoc;


            XmlNode getXmlNode(TreeNode tnode)
            {
                XmlNode xn = null;
                try
                {
                    xn = xmlDoc.CreateNode(XmlNodeType.Element, tnode.Text, "");

                    foreach (TreeNode t in tnode.Nodes)
                    {
                        xn.AppendChild(getXmlNode(t));
                    }
                }
                catch (ArgumentException ae) { }
                return xn;
            }
        }
        /*public static void XmlToTreeView(string path)
        {
            try
            {
                string strXPath = "XML/I140";
                // Load the XML file.
                XmlDocument dom = new XmlDocument();
                dom.Load(path);
                TreeNode root = new TreeNode("Root");
                // Load the XML into the TreeView.
                this.treeView.Nodes.Clear();
                this.treeView.Nodes.Add(root);
                TreeNode tNode = new TreeNode();
                tNode = this.treeView.Nodes[0];

                XmlNodeList oNodes = dom.SelectNodes(strXPath);
                XmlNode xNode = oNodes.Item(0).ParentNode;

                AddNode(ref xNode, ref tNode);

                this.treeView.CollapseAll();
                this.treeView.Nodes[0].Expand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }

            void AddNode(ref XmlNode inXmlNode, ref TreeNode inTreeNode)
            {
                // Recursive routine to walk the XML DOM and add its nodes to a TreeView.
                XmlNode xNode;
                TreeNode tNode;
                XmlNodeList nodeList;
                int i;

                // Loop through the XML nodes until the leaf is reached.
                // Add the nodes to the TreeView during the looping process.
                if (inXmlNode.HasChildNodes)
                {
                    nodeList = inXmlNode.ChildNodes;
                    for (i = 0; i <= nodeList.Count - 1; i++)
                    {
                        xNode = inXmlNode.ChildNodes[i];
                        inTreeNode.Nodes.Add(new TreeNode(xNode.Name));
                        tNode = inTreeNode.Nodes[i];
                        AddNode(ref xNode, ref tNode);
                    }
                }
                else
                {
                    inTreeNode.Text = inXmlNode.OuterXml.Trim();
                }
            }
        }
        */
        public TreeNode XmlToTreeView(string xmldoc)
        {
            TreeNode treeNode = new TreeNode();
            try
            {
                // SECTION 1. Create a DOM Document and load the XML data into it.
                XmlDocument dom = new XmlDocument();
                dom.Load(xmldoc);

                // SECTION 2. Initialize the TreeView control.
                //treeView1.Nodes.Clear();
                treeNode.Nodes.Add(new TreeNode(dom.DocumentElement.Name));
                TreeNode tNode = new TreeNode();
                tNode = treeNode.Nodes[0];

                // SECTION 3. Populate the TreeView with the DOM nodes.
                AddNode(dom.DocumentElement, tNode);
                treeNode.ExpandAll();
            }
            catch (XmlException xmlEx)
            {
                MessageBox.Show(xmlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return treeNode;

            void AddNode(XmlNode inXmlNode, TreeNode inTreeNode)
            {
                XmlNode xNode;
                TreeNode tNode;
                XmlNodeList nodeList;
                int i;

                // Loop through the XML nodes until the leaf is reached.
                // Add the nodes to the TreeView during the looping process.
                if (inXmlNode.HasChildNodes)
                {
                    nodeList = inXmlNode.ChildNodes;
                    for (i = 0; i <= nodeList.Count - 1; i++)
                    {
                        xNode = inXmlNode.ChildNodes[i];
                        inTreeNode.Nodes.Add(new TreeNode(xNode.Name));
                        tNode = inTreeNode.Nodes[i];
                        AddNode(xNode, tNode);
                    }
                }
                else
                {
                    // Here you need to pull the data from the XmlNode based on the
                    // type of node, whether attribute values are required, and so forth.
                    inTreeNode.Text = (inXmlNode.OuterXml).Trim();
                }
            }
        }
        public TreeNode XmlToTreeView(XmlDocument dom)
        {
            TreeNode treen = new TreeNode();
            try
            {
                // SECTION 2. Initialize the TreeView control.
                treen.Nodes.Clear();

                // SECTION 3. Populate the TreeView with the DOM nodes.
                foreach (XmlNode node in dom.DocumentElement.ChildNodes)
                {
                    if (node.Name == "namespace" && node.ChildNodes.Count == 0 && string.IsNullOrEmpty(GetAttributeText(node, "name")))
                        continue;
                    AddNode(treeView.Nodes, node);
                }

                treen.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return treen;
        }
        #endregion
    }
}
