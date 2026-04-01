using System;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Windows.Forms;
using System.Xml;
using IntelligencBook.Window;
using Newtonsoft.Json;

namespace IntelligencDesktop
{
    public partial class Formex : Form
    {
        //localhost.WebService1 proxy = new localhost.WebService1();
        HttpClient client = new HttpClient();

        TreeView treeView1 = new TreeView();
        //TabControl tabControl1;
        public Formex()
        {
            InitializeComponent();
            InitializeComponentResearch();
        }
        
        #region Image
        private string ConvertImageToString(string path)
        {
            var img = new Bitmap(path);
            var ocr = new TesseractEngine("./tessdata", "eng", EngineMode.TesseractAndCube);
            var page = ocr.Process(img);
            return page.GetText();
        }
        #endregion
        
        #region ManageWeb
        private void webToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IsOpenedManageWeb = true;


        }
        private void InitializeComponentResearch()
        {
            // 
            // cmnuAddNode
            // 
            ToolStripMenuItem cmnuAddNode = new ToolStripMenuItem
            {
                Name = "cmnuAddNode",
                Size = new System.Drawing.Size(149, 22),
                Text = "Add Node"
            };
            cmnuAddNode.Click += new EventHandler(cmnuAddNode_Click);
            // 
            // cmnuEditNode
            // 
            ToolStripMenuItem cmnuEditNode = new ToolStripMenuItem
            {
                Name = "cmnuEditNode",
                Size = new System.Drawing.Size(149, 22),
                Text = "Edit Node"
            };
            cmnuEditNode.Click += new EventHandler(cmnuEditNode_Click);
            // 
            // cmnuLoadLinkNode
            // 
            ToolStripMenuItem cmnuLoadLinkNode = new ToolStripMenuItem
            {
                Name = "cmnuEditNode",
                Size = new System.Drawing.Size(149, 22),
                Text = "Load Link Node"
            };
            cmnuLoadLinkNode.Click += new EventHandler(cmnuLoadLink_Click);
            // 
            // cmnuRemoveNode
            //  
            ToolStripMenuItem cmnuRemoveNode = new ToolStripMenuItem
            {
                Name = "cmnuRemoveNode",
                Size = new System.Drawing.Size(149, 22),
                Text = "Remove Node"
            };
            cmnuRemoveNode.Click += new EventHandler(cmnuRemoveNode_Click);
            // 
            // contextMenuStrip1
            // 
            ContextMenuStrip contextMenuStrip1 = new ContextMenuStrip();
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] {
            cmnuAddNode, cmnuRemoveNode, cmnuEditNode, cmnuLoadLinkNode});
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(150, 48);
            // 
            // treeView1
            // 
            // Declared locally
            treeView1 = new System.Windows.Forms.TreeView
            {
                Dock = DockStyle.Left,
                Location = new Point(0, 0),
                Name = "treeView1",
                Size = new Size(240, 319),
                TabIndex = 7,
                CheckBoxes = true
            };
            treeView1.AfterSelect += new TreeViewEventHandler(treeView1_AfterSelect);
            treeView1.ContextMenuStrip = contextMenuStrip1;

            // 
            // tabPage1
            // 
            TabPage tabPage1 = new TabPage
            {
                Location = new Point(4, 22),
                Name = "tabPage1",
                Padding = new Padding(3),
                Size = new Size(419, 293),
                TabIndex = 0,
                Text = "tabPage1",
                UseVisualStyleBackColor = true
            };
            // 
            // tabPage2
            // 
            TabPage tabPage2 = new TabPage
            {
                Location = new System.Drawing.Point(4, 22),
                Name = "tabPage2",
                Padding = new System.Windows.Forms.Padding(3),
                Size = new System.Drawing.Size(538, 293),
                TabIndex = 1,
                Text = "tabPage2",
                UseVisualStyleBackColor = true
            };

            // 
            // tabControl1
            // 
            // Declared locally
            tabControl1 = new TabControl();
            tabControl1.ResumeLayout(false);
            tabControl1.Location = new System.Drawing.Point(240, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(427, 319);
            tabControl1.TabIndex = 8;
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;

            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);


            tabControl1.SuspendLayout();
            panel1.Controls.Add(tabControl1);
            panel1.Controls.Add(treeView1);



        }




        #region TreeView
        bool IsOpenedManageWeb = false;
        public XmlDocument _XmlDocument { get; private set; }


        #region ContextMenuStrip
        private void cmnuLoadLink_Click(object sender, EventArgs e)
        {
            HyperText hyperText = new HyperText();
            if (HyperText.ValidHttpUrl(treeView1.SelectedNode.Text) == true)
                hyperText = new HyperText(treeView1.SelectedNode.Text);
            TreeNode buf = new TreeNode();
            foreach (string href in hyperText._Hrefs)
            {
                buf.Name = hyperText._Title; //Get parent that IsValidUrl
                buf.Text = href;
                treeView1.SelectedNode.Nodes.Add(buf);
            }
        }
        private void cmnuEditNode_Click(object sender, EventArgs e)
        {
            AddingTreeNode n = new AddingTreeNode();
            n.ShowDialog();
            n.NewNodeName = treeView1.SelectedNode.Name;
            n.NewNodeText = treeView1.SelectedNode.Text;

            n.Close();
        }

        private void cmnuAddNode_Click(object sender, EventArgs e)
        {
            AddingTreeNode n = new AddingTreeNode();
            n.ShowDialog();

            TreeNode nod = new TreeNode();
            nod.Name = n.NewNodeName.ToString();
            nod.Text = n.NewNodeText.ToString();
            if (treeView1.SelectedNode != null)
            {
                try {
                    treeView1.SelectedNode.Nodes.Add(nod);
                    treeView1.SelectedNode.ExpandAll();
                } catch (NullReferenceException nre) { }
            }
            else
            {
                treeView1.Nodes.Add(nod);
            }


            n.Close();

        }

        private void cmnuRemoveNode_Click(object sender, EventArgs e)
        {
             treeView1.SelectedNode.Remove();
        }
        #endregion

        #region Function
        void treeView1_AfterSelect(object sender, TreeViewEventArgs e) { }

        #endregion
        public void InitializeTreeWeb(TreeNode root, string url)
        {
            using (WebClient client = new WebClient())
            using (var read = client.OpenRead(url))
            {
                if (read != null)
                {
                    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                    doc.Load(read);
                    treeView1.Nodes.Add(root);

                    //LoadInfoPageTree(root, doc.DocumentNode);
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
            void LoadPageTree(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
            {
                foreach (var node in rootNode.ChildNodes.Where(n => n.Name != "#text"))
                {
                    TreeNode n = new TreeNode(node.Name);
                    node.Attributes.Select(a => a.Name + "=" + a.Value)
                                   .ToList()
                                   .ForEach(x => n.Nodes.Add(x));
                    treeNode.Nodes.Add(n);

                    LoadPageTree(n, node);
                }
            }
        }
        
        // Convert TreeViewToXml
        public XmlDocument ConvertTreeviewToXml()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlNode xmlNode = null;
            try
            {
                xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                foreach (TreeNode t in treeView1.Nodes)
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
        
        // Convert XmlToTreeView
        private void XmlToTreeView(string path)
        {
            try
            {
                string strXPath = "XML/I140";
                // Load the XML file.
                XmlDocument dom = new XmlDocument();
                dom.Load(path);
                TreeNode root = new TreeNode("Root");
                // Load the XML into the TreeView.
                this.treeView1.Nodes.Clear();
                this.treeView1.Nodes.Add(root);
                TreeNode tNode = new TreeNode();
                tNode = this.treeView1.Nodes[0];

                XmlNodeList oNodes = dom.SelectNodes(strXPath);
                XmlNode xNode = oNodes.Item(0).ParentNode;

                AddNode(ref xNode, ref tNode);

                this.treeView1.CollapseAll();
                this.treeView1.Nodes[0].Expand();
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
      
        /*// Convert XmlToTreeView Class XML
        private TreeNode XMLtoTREE(XmlDocument dom)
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
                    AddNode(treeView1.Nodes, node);
                }

                treen.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return treen;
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
        */
        
        // Convert XmlToTreeView
        private TreeNode ConvertXmlToTreeView(string xmldoc)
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
        #endregion

        #endregion


        private void WebServicesSettings()
        {
            //client.BaseAddress = new Uri("");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //string countriesJson = proxy.Countries();
            //DataTable dbCountries = JsonConvert.DeserializeObject<DataTable>(countriesJson);

            //dataGridView1.DataSource = dbCountries;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
        //TEXT BOX
        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }
        //TREE
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        //TAB 1
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        //GO
        private void toolStripButton5_Click(object sender, EventArgs e)
        {

        }

        //GO IN DEEP
        private void toolStripButton6_Click(object sender, EventArgs e)
        {

        }

       

        private void textToolStripMenuItem_Click(object sender, EventArgs e)
        {

            // 
            // pictureBox1
            // 
            System.Windows.Forms.PictureBox pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).BeginInit();
            pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            pictureBox1.Location = new System.Drawing.Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(342, 319);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            System.Windows.Forms.TextBox textBox1 = new System.Windows.Forms.TextBox();
            textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            textBox1.Location = new System.Drawing.Point(342, 0);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(325, 319);
            textBox1.TabIndex = 8;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(openFileDialog1.FileName);
                textBox1.Text = ConvertImageToString(openFileDialog1.FileName);
            }

            this.panel1.Controls.Add(textBox1);
            this.panel1.Controls.Add(pictureBox1);
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).EndInit();
        }

        private void folderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool IsFile = false;
            bool IsDirectory = false;

            try
            {
                string[] subfolders = new string[] { };
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    subfolders = Directory.GetDirectories(openFileDialog1.FileName);

                IsDirectory = true;
                IsFile = false;
            }
            catch (System.IO.IOException)
            {
                IsDirectory = false;
                IsFile = true;
            }

            //detect whether its a directory or file
            FileAttributes attr = File.GetAttributes(@"c:\Temp");
            if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
                MessageBox.Show("Its a directory");
            else
                MessageBox.Show("Its a file");
            if (attr.HasFlag(FileAttributes.Directory))
                MessageBox.Show("Its a directory");
            else
                MessageBox.Show("Its a file");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            openFileDialog1.Title = "Open Files";
            openFileDialog1.Filter = "Xml files (*.xml)|*.xml|Html files (*.html)|*.html|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 4;
            openFileDialog1.RestoreDirectory = true;
            InitializeComponentResearch();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
               this.treeView1.Nodes.Add(ConvertXmlToTreeView(openFileDialog1.FileName));
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XmlDocument xdoc = new XmlDocument();
            /*try
            {
                xdoc = ConvertTreeviewToXml();
                saveFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                saveFileDialog1.Filter = "XML-File(*.xml)| *.xml| Text files(*.txt) | *.txt | All files(*.*) | *.* ";
                if (saveFileDialog1.ShowDialog() == DialogResult.Yes)
                {
                    // Create the XML file if it does not exist
                    if (File.Exists(saveFileDialog1.FileName) == false)
                    {
                        FileInfo MyFile = new FileInfo(saveFileDialog1.FileName);
                        MyFile.Delete();

                        File.WriteAllText(saveFileDialog1.FileName, xdoc.DocumentElement.ToString());
                        //xdoc.Save(AppDomain.CurrentDomain.BaseDirectory + "out.xml");
                        //xdoc.Save(saveFileDialog1.FileName);
                    }
                }
            }
            catch (XmlException xe)
            {

            }*/

            string strFileName = "";
            saveFileDialog1.Title = "Select XML";
            saveFileDialog1.Filter = "XML (*.xml)|*.xml";
            saveFileDialog1.RestoreDirectory = true;
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            saveFileDialog1.InitialDirectory = dir;
            DialogResult result = saveFileDialog1.ShowDialog();
            try
            {
                if (result == DialogResult.OK)
                {

                    xdoc.LoadXml("<?xml version=\"1.0\" ?>");
                    xdoc.FirstChild.AppendChild(ConvertTreeviewToXml());
                    xdoc.Save(saveFileDialog1.FileName);
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        #region treeview

        public void InitializeTreeWeb(TreeNode root, string url)
        {
            using (WebClient client = new WebClient())
            using (var read = client.OpenRead(url))
            {
                if (read != null)
                {
                    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                    doc.Load(read);
                    treeView1.Nodes.Add(root);

                    //LoadInfoPageTree(root, doc.DocumentNode);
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
            void LoadPageTree(TreeNode treeNode, HtmlAgilityPack.HtmlNode rootNode)
            {
                foreach (var node in rootNode.ChildNodes.Where(n => n.Name != "#text"))
                {
                    TreeNode n = new TreeNode(node.Name);
                    node.Attributes.Select(a => a.Name + "=" + a.Value)
                                   .ToList()
                                   .ForEach(x => n.Nodes.Add(x));
                    treeNode.Nodes.Add(n);

                    LoadPageTree(n, node);
                }
            }
        }

        // Convert TreeViewToXml
        public XmlDocument ConvertTreeviewToXml()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlNode xmlNode = null;
            try
            {
                xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                foreach (TreeNode t in treeView1.Nodes)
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

        // Convert XmlToTreeView
        private void XmlToTreeView(string path)
        {
            try
            {
                string strXPath = "XML/I140";
                // Load the XML file.
                XmlDocument dom = new XmlDocument();
                dom.Load(path);
                TreeNode root = new TreeNode("Root");
                // Load the XML into the TreeView.
                this.treeView1.Nodes.Clear();
                this.treeView1.Nodes.Add(root);
                TreeNode tNode = new TreeNode();
                tNode = this.treeView1.Nodes[0];

                XmlNodeList oNodes = dom.SelectNodes(strXPath);
                XmlNode xNode = oNodes.Item(0).ParentNode;

                AddNode(ref xNode, ref tNode);

                this.treeView1.CollapseAll();
                this.treeView1.Nodes[0].Expand();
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

        /*// Convert XmlToTreeView Class XML
        private TreeNode XMLtoTREE(XmlDocument dom)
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
                    AddNode(treeView1.Nodes, node);
                }

                treen.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return treen;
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
        */

        // Convert XmlToTreeView
        private TreeNode ConvertXmlToTreeView(string xmldoc)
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

        #endregion

        #region opentool
        public OpenFileDialog openFileDialog1 = new OpenFileDialog();
        void OpenFile()
        {
            openFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            openFileDialog1.Title = "Open Files";
            openFileDialog1.Filter = "Xml files (*.xml)|*.xml|Html files (*.html)|*.html|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 4;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.treeView1.Nodes.Add(ConvertXmlToTreeView(openFileDialog1.FileName));
            }
        }
        #endregion

        #region savetool
        public SaveFileDialog saveFileDialog1 = new SaveFileDialog();
        public XmlDocument xdoc = new XmlDocument();

        public void SaveFile()
        {
            string strFileName = "";
            saveFileDialog1.Title = "Select XML";
            saveFileDialog1.Filter = "XML (*.xml)|*.xml";
            saveFileDialog1.RestoreDirectory = true;
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            saveFileDialog1.InitialDirectory = dir;
            DialogResult result = saveFileDialog1.ShowDialog();
            try
            {
                if (result == DialogResult.OK)
                {

                    xdoc.LoadXml("<?xml version=\"1.0\" ?>");
                    xdoc.FirstChild.AppendChild(ConvertTreeviewToXml());
                    xdoc.Save(saveFileDialog1.FileName);
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        #endregion


        #region _TREEVIEW

        private void ListDirectoryRecursive(TreeView treeView, string path)
        {
            treeView.Nodes.Clear();
            var rootDirectoryInfo = new DirectoryInfo(path);
            treeView.Nodes.Add(CreateDirectoryNode(rootDirectoryInfo));
        }
        private void ListDirectoryNonRecursive(TreeView treeView, string path)
        {
            treeView.Nodes.Clear();

            var stack = new Stack<TreeNode>();
            var rootDirectory = new DirectoryInfo(path);
            var node = new TreeNode(rootDirectory.Name) { Tag = rootDirectory };
            stack.Push(node);

            while (stack.Count > 0)
            {
                var currentNode = stack.Pop();
                var directoryInfo = (DirectoryInfo)currentNode.Tag;
                foreach (var directory in directoryInfo.GetDirectories())
                {
                    var childDirectoryNode = new TreeNode(directory.Name) { Tag = directory };
                    currentNode.Nodes.Add(childDirectoryNode);
                    stack.Push(childDirectoryNode);
                }
                foreach (var file in directoryInfo.GetFiles())
                    currentNode.Nodes.Add(new TreeNode(file.Name));
            }

            treeView.Nodes.Add(node);
        }
        private TreeNode CreateDirectoryNode(DirectoryInfo directoryInfo)
        {
            var directoryNode = new TreeNode(directoryInfo.Name);
            foreach (var directory in directoryInfo.GetDirectories())
                directoryNode.Nodes.Add(CreateDirectoryNode(directory));
            foreach (var file in directoryInfo.GetFiles())
                directoryNode.Nodes.Add(new TreeNode(file.Name));
            return directoryNode;
        }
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
            treeView1.Nodes.Clear();
            treeView1.Nodes.Add(new TreeNode(xmldoc.DocumentElement.Name));
            TreeNode tNode;
            tNode = treeView1.Nodes[0];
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
        public void InitializeTreeWeb(TreeNode root, string url)
        {
            using (WebClient client = new WebClient())
            using (var read = client.OpenRead(url))
            {
                if (read != null)
                {
                    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                    doc.Load(read);
                    treeView1.Nodes.Add(root);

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
        public static XmlDocument ConvertTreeviewToXml(TreeView treeView)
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
        private void XmlToTreeView(string path)
        {
            try
            {
                string strXPath = "XML/I140";
                // Load the XML file.
                XmlDocument dom = new XmlDocument();
                dom.Load(path);
                TreeNode root = new TreeNode("Root");
                // Load the XML into the TreeView.
                this.treeView1.Nodes.Clear();
                this.treeView1.Nodes.Add(root);
                TreeNode tNode = new TreeNode();
                tNode = this.treeView1.Nodes[0];

                XmlNodeList oNodes = dom.SelectNodes(strXPath);
                XmlNode xNode = oNodes.Item(0).ParentNode;

                AddNode(ref xNode, ref tNode);

                this.treeView1.CollapseAll();
                this.treeView1.Nodes[0].Expand();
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
        /*// Convert XmlToTreeView Class XML
        private TreeNode XMLtoTREE(XmlDocument dom)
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
                    AddNode(treeView1.Nodes, node);
                }

                treen.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return treen;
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
        */
        public static TreeNode ConvertXmlToTreeView(string xmldoc)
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

        #endregion

        #region _DIAGRAM

        #region __Horizontal
        class CircleNode : IDrawable
        {
            // The string we will draw.
            public string Text;

            // Constructor.
            public CircleNode(string new_text)
            {
                Text = new_text;
            }

            // Return the size of the string plus a 10 pixel margin.
            public SizeF GetSize(Graphics gr, Font font)
            {
                return gr.MeasureString(Text, font) + new SizeF(10, 10);
            }

            // Draw the object centered at (x, y).
            void IDrawable.Draw(float x, float y, Graphics gr, Pen pen, Brush bg_brush, Brush text_brush, Font font)
            {
                // Fill and draw an ellipse at our location.
                SizeF my_size = GetSize(gr, font);
                RectangleF rect = new RectangleF(
                    x - my_size.Width / 2,
                    y - my_size.Height / 2,
                    my_size.Width, my_size.Height);
                gr.FillEllipse(bg_brush, rect);
                gr.DrawEllipse(pen, rect);

                // Draw the text.
                using (StringFormat string_format = new StringFormat())
                {
                    string_format.Alignment = StringAlignment.Center;
                    string_format.LineAlignment = StringAlignment.Center;
                    gr.DrawString(Text, font, text_brush, x, y, string_format);
                }
            }

            // Return true if the node is above this point.
            // Note: The equation for an ellipse with half
            // width w and half height h centered at the origin is:
            //      x*x/w/w + y*y/h/h <= 1.
            bool IDrawable.IsAtPoint(Graphics gr, Font font, PointF center_pt, PointF target_pt)
            {
                // Get our size.
                SizeF my_size = GetSize(gr, font);

                // translate so we can assume the
                // ellipse is centered at the origin.
                target_pt.X -= center_pt.X;
                target_pt.Y -= center_pt.Y;

                // Determine whether the target point is under our ellipse.
                float w = my_size.Width / 2;
                float h = my_size.Height / 2;
                return
                    target_pt.X * target_pt.X / w / w +
                    target_pt.Y * target_pt.Y / h / h
                    <= 1;
            }
        }
        class Horizontal
        {// The root node.
            private TreeNode<CircleNode> root = new TreeNode<CircleNode>(new CircleNode("Research"));

            private PictureBox pictureBox2 = new PictureBox();
            private TreeView treeView1 = new TreeView();


            // Make a tree.
            private void LoadTreeVertical()
            {
                foreach (TreeNode tr in treeView1.Nodes)
                {

                    TreeNode<CircleNode> _node = new TreeNode<CircleNode>(new CircleNode(tr.Text));
                    root.AddChild(_node);
                    LoadTV(tr, _node);
                }
                void LoadTV(TreeNode tr, TreeNode<CircleNode> _node)
                {
                    foreach (TreeNode t in tr.Nodes)
                    {

                        TreeNode<CircleNode> node = new TreeNode<CircleNode>(new CircleNode(t.Text));
                        _node.AddChild(node);
                        LoadTV(t, _node);
                    }
                }

                // Arrange the tree.
                ArrangeTree();

            }

            // Draw the tree.
            private void pictureBox2_Paint(object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                root.DrawTree(e.Graphics);
            }

            // Center the tree on the form.
            private void pictureBox2_Resize(object sender, EventArgs e)
            {
                ArrangeTree();
            }
            private void ArrangeTree()
            {
                pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
                using (Graphics gr = pictureBox2.CreateGraphics())
                {
                    // Arrange the tree once to see how big it is.
                    float xmin = 0, ymin = 0;
                    root.Arrange(gr, ref xmin, ref ymin);

                    // Arrange the tree again to center it horizontally.
                    xmin = (pictureBox2.ClientSize.Width - xmin) / 2;
                    ymin = 10;
                    root.Arrange(gr, ref xmin, ref ymin);
                }

                pictureBox2.Refresh();
            }

            // The currently selected node.
            private TreeNode<CircleNode> SelectedNode;
            // Display the text of the node under the mouse.
            private void pictureBox2_MouseMove(object sender, MouseEventArgs e)
            {
                // Find the node under the mouse.
                FindNodeUnderMouse(e.Location);

                // If there is a node under the mouse,
                // display the node's text.
                if (SelectedNode == null)
                {
                    // lblNodeText.Text = "";
                }
                else
                {
                    //lblNodeText.Text = SelectedNode.Data.Text;
                }
            }

            // If this is a right button down and the
            // mouse is over a node, display a context menu.
            private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Right) return;

                // Find the node under the mouse.
                FindNodeUnderMouse(e.Location);

                // If there is a node under the mouse,
                // display the context menu.
                if (SelectedNode != null)
                {
                    // Don't let the user delete the root node.
                    // (The TreeNode class can't do that.)
                    //!ctxNodeDelete.Enabled = (SelectedNode != root);

                    // Display the context menu.
                    //!ctxNode.Show(this, e.Location);
                }
            }

            // Set SelectedNode to the node under the mouse.
            private void FindNodeUnderMouse(PointF pt)
            {
                using (Graphics gr = pictureBox2.CreateGraphics())
                {
                    SelectedNode = root.NodeAtPoint(gr, pt);
                }
            }

            // Add a child to the selected node.
            /* private void ctxNodeAddChild_Click(object sender, EventArgs e)
            {
                NodeTextDialog dlg = new NodeTextDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    TreeNode<CircleNode> child =
                        new TreeNode<CircleNode>(new CircleNode(dlg.txtNodeText.Text));
                    SelectedNode.AddChild(child);

                    // Rearrange the tree to show the new node.
                    ArrangeTree();
                }
            }*/

            // Delete this node from the tree.
            private void ctxNodeDelete_Click(object sender, EventArgs e)
            {
                if (MessageBox.Show("Are you sure you want to delete this node?",
                    "Delete Node?", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Delete the node and its subtree.
                    root.DeleteNode(SelectedNode);

                    // Rearrange the tree to show the new structure.
                    ArrangeTree();
                }
            }

        }
        interface IDrawable
        {
            // Return the object's needed size.
            SizeF GetSize(Graphics gr, Font font);

            // Return true if the node is above this point.
            bool IsAtPoint(Graphics gr, Font font, PointF center_pt, PointF target_pt);

            // Draw the object centered at (x, y).
            void Draw(float x, float y, Graphics gr, Pen pen,
                Brush bg_brush, Brush text_brush, Font font);
        }
        class TreeNode<T> where T : IDrawable
        {
            // The data.
            public T Data;

            // Child nodes in the tree.
            public List<TreeNode<T>> Children = new List<TreeNode<T>>();

            // Space to skip horizontally between siblings
            // and vertically between generations.
            private const float Hoffset = 5;
            private const float Voffset = 10;

            // The node's center after arranging.
            private PointF Center;

            // Drawing properties.
            public Font MyFont = null;
            public Pen MyPen = Pens.Black;
            public Brush FontBrush = Brushes.Black;
            public Brush BgBrush = Brushes.White;

            // Constructor.
            public TreeNode(T new_data)
                : this(new_data, new Font("Times New Roman", 12))
            {
                Data = new_data;
            }
            public TreeNode(T new_data, Font fg_font)
            {
                Data = new_data;
                MyFont = fg_font;
            }

            // Add a TreeNode to out Children list.
            public void AddChild(TreeNode<T> child)
            {
                Children.Add(child);
            }

            // Arrange the node and its children in the allowed area.
            // Set xmin to indicate the right edge of our subtree.
            // Set ymin to indicate the bottom edge of our subtree.
            public void Arrange(Graphics gr, ref float xmin, ref float ymin)
            {
                // See how big this node is.
                SizeF my_size = Data.GetSize(gr, MyFont);

                // Recursively arrange our children,
                // allowing room for this node.
                float x = xmin;
                float biggest_ymin = ymin + my_size.Height;
                float subtree_ymin = ymin + my_size.Height + Voffset;
                foreach (TreeNode<T> child in Children)
                {
                    // Arrange this child's subtree.
                    float child_ymin = subtree_ymin;
                    child.Arrange(gr, ref x, ref child_ymin);

                    // See if this increases the biggest ymin value.
                    if (biggest_ymin < child_ymin) biggest_ymin = child_ymin;

                    // Allow room before the next sibling.
                    x += Hoffset;
                }

                // Remove the spacing after the last child.
                if (Children.Count > 0) x -= Hoffset;

                // See if this node is wider than the subtree under it.
                float subtree_width = x - xmin;
                if (my_size.Width > subtree_width)
                {
                    // Center the subtree under this node.
                    // Make the children rearrange themselves
                    // moved to center their subtrees.
                    x = xmin + (my_size.Width - subtree_width) / 2;
                    foreach (TreeNode<T> child in Children)
                    {
                        // Arrange this child's subtree.
                        child.Arrange(gr, ref x, ref subtree_ymin);

                        // Allow room before the next sibling.
                        x += Hoffset;
                    }

                    // The subtree's width is this node's width.
                    subtree_width = my_size.Width;
                }

                // Set this node's center position.
                Center = new PointF(
                    xmin + subtree_width / 2,
                    ymin + my_size.Height / 2);

                // Increase xmin to allow room for
                // the subtree before returning.
                xmin += subtree_width;

                // Set the return value for ymin.
                ymin = biggest_ymin;
            }

            // Draw the subtree rooted at this node
            // with the given upper left corner.
            public void DrawTree(Graphics gr, ref float x, float y)
            {
                // Arrange the tree.
                Arrange(gr, ref x, ref y);

                // Draw the tree.
                DrawTree(gr);
            }

            // Draw the subtree rooted at this node.
            public void DrawTree(Graphics gr)
            {
                // Draw the links.
                DrawSubtreeLinks(gr);

                // Draw the nodes.
                DrawSubtreeNodes(gr);
            }

            // Draw the links for the subtree rooted at this node.
            private void DrawSubtreeLinks(Graphics gr)
            {
                foreach (TreeNode<T> child in Children)
                {
                    // Draw the link between this node this child.
                    gr.DrawLine(MyPen, Center, child.Center);

                    // Recursively make the child draw its subtree nodes.
                    child.DrawSubtreeLinks(gr);
                }
            }

            // Draw the nodes for the subtree rooted at this node.
            private void DrawSubtreeNodes(Graphics gr)
            {
                // Draw this node.
                Data.Draw(Center.X, Center.Y, gr, MyPen, BgBrush, FontBrush, MyFont);

                // Recursively make the child draw its subtree nodes.
                foreach (TreeNode<T> child in Children)
                {
                    child.DrawSubtreeNodes(gr);
                }
            }

            // Return the TreeNode at this point (or null if there isn't one there).
            public TreeNode<T> NodeAtPoint(Graphics gr, PointF target_pt)
            {
                // See if the point is under this node.
                if (Data.IsAtPoint(gr, MyFont, Center, target_pt)) return this;

                // See if the point is under a node in the subtree.
                foreach (TreeNode<T> child in Children)
                {
                    TreeNode<T> hit_node = child.NodeAtPoint(gr, target_pt);
                    if (hit_node != null) return hit_node;
                }

                return null;
            }

            // Delete a target node from this node's subtree.
            // Return true if we delete the node.
            public bool DeleteNode(TreeNode<T> target)
            {
                // See if the target is in our subtree.
                foreach (TreeNode<T> child in Children)
                {
                    // See if it's the child.
                    if (child == target)
                    {
                        // Delete this child.
                        Children.Remove(child);
                        return true;
                    }

                    // See if it's in the child's subtree.
                    if (child.DeleteNode(target)) return true;
                }

                // It's not in our subtree.
                return false;
            }
        }
        #endregion
        #region __Sunburst
        class SunburstView
        {
            private XmlDocument XmlDoc = new XmlDocument();
            private PictureBox pictureBox1 = new PictureBox();
            private TreeView treeView1 = new TreeView();
            private TreeNode Root = new TreeNode();

            // Make the sunburst chart for the current size.
            private void MakeSunburst()
            {
                // Display the modified XML document             Console.WriteLine(doc.OuterXml);

                using (Font font = new Font("Times New Roman", 10))
                {
                    pictureBox1.Image = MakeSunburst(
                         pictureBox1.ClientSize.Width,
                         pictureBox1.ClientSize.Height,
                         4, treeView1.Nodes, Color.White, Pens.Black, font);

                }
            }

            // Load a TreeView control from an XML file.
            public void LoadTreeViewFromXmlDoc(XmlDocument xml_doc, TreeView trv)
            {
                // Add the root node's children to the TreeView.
                trv.Nodes.Clear();
                AddTreeViewNode(trv.Nodes, xml_doc.DocumentElement);
            }

            // Add the children of this XML node to this child nodes collection.
            private void AddTreeViewNode(
                TreeNodeCollection parent_nodes, XmlNode xml_node)
            {
                // Make the new TreeView node.
                TreeNode new_node = parent_nodes.Add(xml_node.Name);

                // Add child nodes.
                foreach (XmlNode child_node in xml_node.ChildNodes)
                {
                    // Recursively make this node's descendants.
                    AddTreeViewNode(new_node.Nodes, child_node);
                }
            }

            // Make a sunburst chart from the XML data.
            private Bitmap MakeSunburst(int wid, int hgt, int margin,
                TreeNodeCollection treeNodes, Color bm_color, Pen arc_pen, Font font)
            {
                Bitmap bm = new Bitmap(wid, hgt);
                using (Graphics gr = Graphics.FromImage(bm))
                {
                    gr.Clear(bm_color);
                    gr.SmoothingMode = SmoothingMode.AntiAlias;

                    // See how deep we must go.
                    int depth = FindDepth(treeView1.Nodes[0]);

                    // Calculate geometry.
                    float cx = wid / 2f;
                    float cy = hgt / 2f;
                    wid -= 2 * margin;
                    hgt -= 2 * margin;
                    float dr = (Math.Min(wid, hgt) / 2f / depth);

                    // Draw the root.
                    RectangleF rect = new RectangleF(cx - dr, cy - dr, 2 * dr, 2 * dr);
                    //Color bg_color = GetNodeColor(XmlDoc.DocumentElement,"BgColor", Color.Transparent);
                    Color bg_color = Color.Transparent;
                    using (Brush brush = new SolidBrush(bg_color))
                    {
                        gr.FillEllipse(brush, rect);
                    }
                    gr.DrawEllipse(arc_pen, rect);

                    //Color fg_color = GetNodeColor(XmlDoc.DocumentElement, "FgColor", Color.Black);
                    //DrawCenteredText(gr, font, fg_color, XmlDoc.DocumentElement.Name,  new PointF(cx, cy));
                    DrawCenteredText(gr, font, Color.Black, Root.Text, new PointF(cx, cy));

                    // Draw the other nodes.
                    DrawSunburstChildren(gr, cx, cy, dr, 1,
                       treeView1.Nodes, 0, 360, font, bg_color, Color.Black);
                }
                return bm;
            }

            // Return the depth of the XML sub-document rooted at this node.
            private int FindDepth(TreeNode tnode)
            {
                int depth = 1;
                foreach (TreeNode child in tnode.Nodes)
                {
                    int child_depth = FindDepth(child);
                    if (depth < 1 + child_depth) depth = 1 + child_depth;
                }
                return depth + 1;
            }

            // Draw the children of this node.
            private void DrawSunburstChildren(Graphics gr,
                float cx, float cy, float dr, int level,
               TreeNodeCollection children, float min_angle, float max_angle,
                Font font, Color parent_bg_color, Color parent_fg_color)
            {
                // Draw child arcs.
                int num_children = children.Count;
                float angle = min_angle;
                float dangle = (max_angle - min_angle) / num_children;
                foreach (TreeNode child in children)
                {
                    // Draw this child.
                    Color child_bg_color, child_fg_color;
                    DrawSunburstChild(gr,
                        cx, cy, dr, level,
                        child, angle, angle + dangle, font,
                        parent_bg_color, parent_fg_color,
                        out child_bg_color, out child_fg_color);

                    // Draw this child's children.
                    DrawSunburstChildren(gr, cx, cy, dr, level + 1,
                        child.Nodes, angle, angle + dangle, font,
                        child_bg_color, child_fg_color);

                    // Move to the next child's section.
                    angle = angle + dangle;
                }
            }

            // Draw a single node.
            private void DrawSunburstChild(Graphics gr,
                float cx, float cy, float dr, int level,
                TreeNode node, float min_angle, float max_angle, Font font,
                Color default_bg_color, Color default_fg_color,
                out Color bg_color, out Color fg_color)
            {
                // Draw the outline.
                double min_theta = min_angle / 180f * Math.PI;
                double max_theta = max_angle / 180f * Math.PI;
                float inner_r = level * dr;
                float outer_r = inner_r + dr;
                RectangleF outer_rect = new RectangleF(cx - outer_r, cy - outer_r, 2 * outer_r, 2 * outer_r);
                RectangleF inner_rect = new RectangleF(cx - inner_r, cy - inner_r, 2 * inner_r, 2 * inner_r);

                float inner_min_x = (float)(cx + inner_r * Math.Cos(min_theta));
                float inner_min_y = (float)(cy + inner_r * Math.Sin(min_theta));
                float outer_min_x = (float)(cx + outer_r * Math.Cos(min_theta));
                float outer_min_y = (float)(cy + outer_r * Math.Sin(min_theta));

                float inner_max_x = (float)(cx + inner_r * Math.Cos(max_theta));
                float inner_max_y = (float)(cy + inner_r * Math.Sin(max_theta));
                float outer_max_x = (float)(cx + outer_r * Math.Cos(max_theta));
                float outer_max_y = (float)(cy + outer_r * Math.Sin(max_theta));

                GraphicsPath path = new GraphicsPath();
                path.AddArc(outer_rect, min_angle, max_angle - min_angle);
                path.AddLine(outer_max_x, outer_max_y, inner_max_x, inner_max_y);
                path.AddArc(inner_rect, max_angle, min_angle - max_angle);
                path.AddLine(inner_min_x, inner_min_y, outer_min_x, outer_min_y);
                path.CloseFigure();

                //bg_color = GetNodeColor(node, "BgColor", default_bg_color);
                bg_color = default_bg_color;
                using (Brush brush = new SolidBrush(default_bg_color))
                {
                    gr.FillPath(brush, path);
                }
                gr.DrawPath(Pens.Black, path);

                // Draw the text.
                double mid_theta = (min_theta + max_theta) / 2;
                float mid_r = (inner_r + outer_r) / 2;
                float text_x = (float)(cx + mid_r * Math.Cos(mid_theta));
                float text_y = (float)(cy + mid_r * Math.Sin(mid_theta));
                //string text = node.Name;
                //string text = node.Attributes["url"].Value;
                string text = node.Text;
                //fg_color = GetNodeColor(node, "FgColor", default_fg_color);
                fg_color = default_fg_color;
                //DrawCenteredText(gr, font, fg_color, text, new PointF(text_x, text_y));
                DrawCenteredText(gr, font, fg_color, text, new PointF(text_x, text_y));
            }

            // Return a node's Color attribute or  the default value if there is no color.
            private Color GetNodeColor(XmlNode node, string color_name, Color default_color)
            {
                if (node.Attributes[color_name] == null) return default_color;
                try
                {
                    return Color.FromName(node.Attributes[color_name].Value);
                }
                catch
                {
                    return default_color;
                }
            }

            // Draw text centered at the position.
            private void DrawCenteredText(Graphics gr, Font font, Color color, string text, PointF center)
            {
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    using (Brush brush = new SolidBrush(color))
                    {
                        gr.DrawString(text, font, brush, center, sf);
                    }
                }
            }
        }

        #endregion

        #endregion

        #region _IO

        #region __CSV
        public static List<double[]> ImportCSVFileAsList(string CSVFilePath, bool skipHeader, char splitChar, params int[] importColumns)
        {
            List<double[]> resultList = new List<double[]>();

            string[] lines = File.ReadAllLines(CSVFilePath);

            foreach (string line in lines)
            {
                if (skipHeader)
                {
                    skipHeader = false;
                    continue;
                }

                string[] lineData = line.Split(splitChar);

                List<double> doubleLineData = new List<double>();
                foreach (int colIndex in importColumns)
                {
                    if (colIndex > lineData.Length) throw new IndexOutOfRangeException();

                    double value = Double.Parse(lineData[colIndex]);
                    doubleLineData.Add(value);
                }

                resultList.Add(doubleLineData.ToArray());
            }
            return resultList;
        }
        public static double[][] ImportCSVFile(string CSVFilePath, bool skipHeader, char splitChar, params int[] importColumns)
        {
            List<double[]> resultList = new List<double[]>();

            string[] lines = File.ReadAllLines(CSVFilePath);

            foreach (string line in lines)
            {
                if (skipHeader)
                {
                    skipHeader = false;
                    continue;
                }

                string[] lineData = line.Split(splitChar);

                List<double> doubleLineData = new List<double>();
                foreach (int colIndex in importColumns)
                {
                    if (colIndex > lineData.Length) throw new IndexOutOfRangeException();

                    double value = Double.Parse(lineData[colIndex]);
                    doubleLineData.Add(value);
                }

                resultList.Add(doubleLineData.ToArray());
            }
            return resultList.ToArray();
        }

        #endregion
        #region __Dialog
        void OpenFile()
        {
            openFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            openFileDialog1.Title = "Open Files";
            openFileDialog1.Filter = "Xml files (*.xml)|*.xml|Html files (*.html)|*.html|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 4;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.treeView1.Nodes.Add(ConvertXmlToTreeView(openFileDialog1.FileName));
            }
        }
        public void SaveFile()
        {
            string strFileName = "";
            saveFileDialog1.Title = "Select XML";
            saveFileDialog1.Filter = "XML (*.xml)|*.xml";
            saveFileDialog1.RestoreDirectory = true;
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            saveFileDialog1.InitialDirectory = dir;
            DialogResult result = saveFileDialog1.ShowDialog();
            try
            {
                if (result == DialogResult.OK)
                {

                    xdoc.LoadXml("<?xml version=\"1.0\" ?>");
                    //Bisogna convertire la TreeView in Xml secondo i schemi desiderati
                    xdoc.FirstChild.AppendChild(ConvertTreeviewToXml(treeView1));
                    xdoc.Save(saveFileDialog1.FileName);
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        #endregion

        #endregion

        #region _HTML
        public HtmlDocument GetHtml(string search)
        {
            HtmlDocument hdoc = new HtmlDocument();
            using (var client = new WebClient())
            {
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
            }
            return hdoc;
        }
        public bool CleanUrl(string search)
        {
            bool verified = false;
            string googlebaseurl = "http://www.google.it";
            string googlesearchurl = googlebaseurl + "/search?q=";
            using (var client = new WebClient())
            {
                if (search.Contains("https://www.") == true) search.Replace("https://www.", "http://www.");
                else if (search.StartsWith("www.") == true) search = "http://" + search;
                else if (search.Contains("http://www.") == true) { }
                else if (search.Substring(0, "http://www.".Length).Trim() != "http://www.") search.Replace("http://", "http://www.");
                else { }
                if (search.Contains("http://www.") == true)
                    try
                    {
                        verified = true;
                    }
                    catch (WebException we) { }
                else
                    try
                    {
                    }
                    catch (WebException we) { }
            }
            return verified;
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
        #endregion

        #region _FORM
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {

        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {

        }
        private void toolStripButton4_Click(object sender, EventArgs e)
        {

        }
        private void toolStripButton5_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
