using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Intelligence_WindowsForm.Diagram.Horizontal
{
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
}
