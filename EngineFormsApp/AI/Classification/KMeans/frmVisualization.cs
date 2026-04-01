using Intelligence_WindowsFormsApp.KMeans;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Intelligence_WindowsFormsApp.KMeans
{
    public partial class frmVisualization : Form
    {
        public frmVisualization()
        {
            InitializeComponent();
        }

        public void AddItem(string columnName, List<ColumnItem> columnItemList)
        {
            VisualColumn objVisualColumn = new VisualColumn(columnName, columnItemList);
            objVisualColumn.Dock = DockStyle.Left;
            objVisualColumn.Width = 200;
            this.Controls.Add(objVisualColumn);
        }
    }
}
