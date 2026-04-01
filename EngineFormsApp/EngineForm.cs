using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EngineBoard
{
    public partial class EngineForm : Form
    {
        public EngineForm()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Button to Open Tree if need it and Doc, Web, Image in sheets
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            string text = toolStripTextBox1.Text;
            switch (text)
            {/*
                case IsUrl(text): break;
                case IsPath(text):
                    int f = text.LastIndexOf('.');
                    string ext = text.Substring(f);
                    switch (ext)
                    {
                        #region Image
                        case "png": break;
                        case "jpeg": break;
                        case "gif": break;
                        #endregion

                        #region office
                        case "txt": break;
                        case "doc": break;
                        case "xdoc": break;
                        case "xls": break;
                        #endregion

                        #region frontend
                        case "xhtml": break;
                        case "html": break;
                        case "xml": break;
                        case "css": break;
                        #endregion

                        #region bacxkend
                        case "sol": break;

                        case "cs": break;
                        case "jv": break;
                        case "cpp": break;
                        case "py": break;
                        #endregion

                        default: break;
                    }
                    break;*/
                default: break;
            }
        }

    }
}
