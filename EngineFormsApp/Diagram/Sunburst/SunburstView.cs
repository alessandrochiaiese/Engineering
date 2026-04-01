using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Intelligence_WindowsForm.Diagram.Sunburst
{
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
}
