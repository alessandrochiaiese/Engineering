using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntelligencDesktop
{
    public partial class AddingTreeNode : Form
    {
        #region Variables
        private string mNewNodeName;
        private string mNewNodeText;
        #endregion

        #region Properties
        public string NewNodeName
        {
            get
            {
                return mNewNodeName;
            }
            set
            {
                mNewNodeName = value;
            }
        }

        public string NewNodeText
        {
            get
            {
                return mNewNodeText;
            }
            set
            {
                mNewNodeText = value;
            }
        }
        #endregion

        public AddingTreeNode()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty && textBox2.Text != string.Empty)
            {
                NewNodeName = textBox1.Text;
                NewNodeText = textBox2.Text;
            }
            else if (textBox1.Text != string.Empty && textBox2.Text == string.Empty)
            {
                NewNodeName = textBox1.Text;
                NewNodeText = null;
            }
            else if (textBox1.Text == string.Empty && textBox2.Text != string.Empty)
            {
                MessageBox.Show("Provide the new node's Name");
                return;
            }
            else if (textBox1.Text != string.Empty && textBox2.Text == string.Empty)
            {
                MessageBox.Show("Provide the new node's Text");
                return;
            }
            else if (textBox1.Text == string.Empty && textBox2.Text == string.Empty)
            {
                MessageBox.Show("Provide the new node's Name and Text");
                return;
            }

            this.Close();
        }


    }
}
