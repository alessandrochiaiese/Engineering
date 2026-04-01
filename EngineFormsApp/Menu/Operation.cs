using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Intelligence_WindowsForm.Menu
{
    class Operation
    {
        private TreeView treeView1 = new TreeView();
        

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
                this.treeView1.Nodes.Add(Tree.Operations.ConvertXmlToTreeView(openFileDialog1.FileName));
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
                    //Bisogna convertire la TreeView in Xml secondo i schemi desiderati
                    xdoc.FirstChild.AppendChild(Tree.Operations.ConvertTreeviewToXml(treeView1));
                    xdoc.Save(saveFileDialog1.FileName);
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        #endregion
    }
}
