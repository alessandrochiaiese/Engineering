using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace imageOverlay
{
    public partial class FormParameters : Form
    {
        FormImageOverlay form;

        public FormParameters(FormImageOverlay f)
        {
            InitializeComponent();
            form = f;
        }

        private void FormParameters_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (form!=null)
            {
                form.ApplyRangeFitler(trackBar1.Value, trackBar2.Value);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
