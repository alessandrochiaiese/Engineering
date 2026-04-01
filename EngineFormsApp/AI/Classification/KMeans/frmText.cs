using System.Windows.Forms;

namespace Intelligence_WindowsFormsApp.KMeans
{
    public partial class frmText : Form
    {
        public frmText(string text)
        {
            InitializeComponent();
            txtText.Text = text;
        }
    }
}
