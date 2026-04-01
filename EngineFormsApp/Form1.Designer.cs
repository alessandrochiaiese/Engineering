namespace Intelligence_WindowsForm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.toolStripTabControl = new System.Windows.Forms.ToolStrip();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.treeView = new System.Windows.Forms.TreeView();
            this.toolStripTreeView = new System.Windows.Forms.ToolStrip();
            this.TreeViewType = new System.Windows.Forms.ToolStripComboBox();
            this.btnTV1 = new System.Windows.Forms.ToolStripButton();
            this.btnTV2 = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton7 = new System.Windows.Forms.ToolStripButton();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.OptionTreeView = new System.Windows.Forms.TabPage();
            this.SelectedNodeInfo = new System.Windows.Forms.GroupBox();
            this.lbPathNode = new System.Windows.Forms.Label();
            this.lbParentNode = new System.Windows.Forms.Label();
            this.lbNode = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SelectNode = new System.Windows.Forms.GroupBox();
            this.lbText = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbFuncLoadLink = new System.Windows.Forms.Label();
            this.btnTV3 = new System.Windows.Forms.ToolStripButton();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStripTabControl.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.panel2.SuspendLayout();
            this.toolStripTreeView.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.OptionTreeView.SuspendLayout();
            this.SelectedNodeInfo.SuspendLayout();
            this.SelectNode.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(0, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1081, 427);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.toolStripTabControl);
            this.panel3.Controls.Add(this.tabControl);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(336, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(745, 427);
            this.panel3.TabIndex = 2;
            // 
            // toolStripTabControl
            // 
            this.toolStripTabControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripTextBox1,
            this.toolStripButton5});
            this.toolStripTabControl.Location = new System.Drawing.Point(0, 0);
            this.toolStripTabControl.Name = "toolStripTabControl";
            this.toolStripTabControl.Size = new System.Drawing.Size(745, 25);
            this.toolStripTabControl.TabIndex = 1;
            this.toolStripTabControl.Text = "toolStripTabControl";
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton3.Text = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(400, 25);
            this.toolStripTextBox1.Click += new System.EventHandler(this.toolStripTextBox1_Click);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton5.Text = "toolStripButton5";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton5_Click);
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.OptionTreeView);
            this.tabControl.Location = new System.Drawing.Point(6, 28);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(736, 399);
            this.tabControl.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.AllowDrop = true;
            this.panel2.Controls.Add(this.treeView);
            this.panel2.Controls.Add(this.toolStripTreeView);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(336, 427);
            this.panel2.TabIndex = 1;
            // 
            // treeView
            // 
            this.treeView.CheckBoxes = true;
            this.treeView.Dock = System.Windows.Forms.DockStyle.Left;
            this.treeView.Location = new System.Drawing.Point(0, 25);
            this.treeView.Name = "treeView";
            this.treeView.Size = new System.Drawing.Size(326, 402);
            this.treeView.TabIndex = 4;
            this.treeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // toolStripTreeView
            // 
            this.toolStripTreeView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TreeViewType,
            this.btnTV1,
            this.btnTV2,
            this.btnTV3});
            this.toolStripTreeView.Location = new System.Drawing.Point(0, 0);
            this.toolStripTreeView.Name = "toolStripTreeView";
            this.toolStripTreeView.Size = new System.Drawing.Size(336, 25);
            this.toolStripTreeView.TabIndex = 0;
            this.toolStripTreeView.Text = "toolStripTreeView";
            // 
            // TreeViewType
            // 
            this.TreeViewType.Items.AddRange(new object[] {
            "SiteMap",
            "Xml",
            "Html"});
            this.TreeViewType.Name = "TreeViewType";
            this.TreeViewType.Size = new System.Drawing.Size(121, 25);
            this.TreeViewType.ToolTipText = "SiteMap\r\nXml\r\nHtml";
            this.TreeViewType.Click += new System.EventHandler(this.toolStripComboBox1_Click);
            // 
            // btnTV1
            // 
            this.btnTV1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnTV1.Image = ((System.Drawing.Image)(resources.GetObject("btnTV1.Image")));
            this.btnTV1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTV1.Name = "btnTV1";
            this.btnTV1.Size = new System.Drawing.Size(23, 22);
            this.btnTV1.Text = "btnTV1";
            this.btnTV1.ToolTipText = "To Load Hypelink of SelectedNode";
            this.btnTV1.Click += new System.EventHandler(this.btnTV1_Click);
            // 
            // btnTV2
            // 
            this.btnTV2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnTV2.Image = ((System.Drawing.Image)(resources.GetObject("btnTV2.Image")));
            this.btnTV2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTV2.Name = "btnTV2";
            this.btnTV2.Size = new System.Drawing.Size(23, 22);
            this.btnTV2.Text = "btnTV2";
            this.btnTV2.ToolTipText = "To Load ReadableTag";
            this.btnTV2.Click += new System.EventHandler(this.btnTV2_Click);
            // 
            // btnTV3
            // 
            this.btnTV3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnTV3.Image = ((System.Drawing.Image)(resources.GetObject("btnTV3.Image")));
            this.btnTV3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTV3.Name = "btnTV3";
            this.btnTV3.Size = new System.Drawing.Size(23, 22);
            this.btnTV3.Text = "btnTV3";
            this.btnTV3.ToolTipText = "To Load All Tag";
            this.btnTV3.Click += new System.EventHandler(this.btnTV3_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Location = new System.Drawing.Point(0, 482);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1081, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip";
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1081, 24);
            this.menuStrip.TabIndex = 2;
            this.menuStrip.Text = "menuStrip";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton6,
            this.toolStripButton7});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1081, 25);
            this.toolStrip.TabIndex = 3;
            this.toolStrip.Text = "toolStrip";
            // 
            // toolStripButton6
            // 
            this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton6.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton6.Image")));
            this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton6.Name = "toolStripButton6";
            this.toolStripButton6.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton6.Text = "toolStripButton6";
            this.toolStripButton6.Click += new System.EventHandler(this.toolStripButton6_Click);
            // 
            // toolStripButton7
            // 
            this.toolStripButton7.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton7.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton7.Image")));
            this.toolStripButton7.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton7.Name = "toolStripButton7";
            this.toolStripButton7.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton7.Text = "toolStripButton7";
            this.toolStripButton7.Click += new System.EventHandler(this.toolStripButton7_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.FileName = "openFileDialog";
            // 
            // OptionTreeView
            // 
            this.OptionTreeView.Controls.Add(this.groupBox3);
            this.OptionTreeView.Controls.Add(this.SelectNode);
            this.OptionTreeView.Controls.Add(this.SelectedNodeInfo);
            this.OptionTreeView.Location = new System.Drawing.Point(4, 22);
            this.OptionTreeView.Name = "OptionTreeView";
            this.OptionTreeView.Padding = new System.Windows.Forms.Padding(3);
            this.OptionTreeView.Size = new System.Drawing.Size(728, 373);
            this.OptionTreeView.TabIndex = 0;
            this.OptionTreeView.Text = "OptionTreeView";
            this.OptionTreeView.UseVisualStyleBackColor = true;
            // 
            // SelectedNodeInfo
            // 
            this.SelectedNodeInfo.Controls.Add(this.lbNode);
            this.SelectedNodeInfo.Controls.Add(this.lbParentNode);
            this.SelectedNodeInfo.Controls.Add(this.lbPathNode);
            this.SelectedNodeInfo.Location = new System.Drawing.Point(15, 15);
            this.SelectedNodeInfo.Name = "SelectedNodeInfo";
            this.SelectedNodeInfo.Size = new System.Drawing.Size(247, 91);
            this.SelectedNodeInfo.TabIndex = 2;
            this.SelectedNodeInfo.TabStop = false;
            this.SelectedNodeInfo.Text = "Selected Node Info";
            // 
            // lbPathNode
            // 
            this.lbPathNode.AutoSize = true;
            this.lbPathNode.Location = new System.Drawing.Point(11, 25);
            this.lbPathNode.Name = "lbPathNode";
            this.lbPathNode.Size = new System.Drawing.Size(55, 13);
            this.lbPathNode.TabIndex = 0;
            this.lbPathNode.Text = "PathNode";
            // 
            // lbParentNode
            // 
            this.lbParentNode.AutoSize = true;
            this.lbParentNode.Location = new System.Drawing.Point(11, 47);
            this.lbParentNode.Name = "lbParentNode";
            this.lbParentNode.Size = new System.Drawing.Size(64, 13);
            this.lbParentNode.TabIndex = 1;
            this.lbParentNode.Text = "ParentNode";
            // 
            // lbNode
            // 
            this.lbNode.AutoSize = true;
            this.lbNode.Location = new System.Drawing.Point(11, 69);
            this.lbNode.Name = "lbNode";
            this.lbNode.Size = new System.Drawing.Size(33, 13);
            this.lbNode.TabIndex = 2;
            this.lbNode.Text = "Node";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(185, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(56, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // SelectNode
            // 
            this.SelectNode.Controls.Add(this.textBox1);
            this.SelectNode.Controls.Add(this.button1);
            this.SelectNode.Controls.Add(this.lbText);
            this.SelectNode.Location = new System.Drawing.Point(15, 112);
            this.SelectNode.Name = "SelectNode";
            this.SelectNode.Size = new System.Drawing.Size(247, 47);
            this.SelectNode.TabIndex = 4;
            this.SelectNode.TabStop = false;
            this.SelectNode.Text = "Select Node (By Text)";
            // 
            // lbText
            // 
            this.lbText.AutoSize = true;
            this.lbText.Location = new System.Drawing.Point(11, 16);
            this.lbText.Name = "lbText";
            this.lbText.Size = new System.Drawing.Size(28, 13);
            this.lbText.TabIndex = 0;
            this.lbText.Text = "Text";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(52, 13);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(127, 20);
            this.textBox1.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(185, 19);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(56, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbFuncLoadLink);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Location = new System.Drawing.Point(15, 165);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(247, 56);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // lbFuncLoadLink
            // 
            this.lbFuncLoadLink.AutoSize = true;
            this.lbFuncLoadLink.Location = new System.Drawing.Point(11, 24);
            this.lbFuncLoadLink.Name = "lbFuncLoadLink";
            this.lbFuncLoadLink.Size = new System.Drawing.Size(144, 13);
            this.lbFuncLoadLink.TabIndex = 4;
            this.lbFuncLoadLink.Text = "To Load HyperLinks of Node";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 504);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.panel1);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStripTabControl.ResumeLayout(false);
            this.toolStripTabControl.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.toolStripTreeView.ResumeLayout(false);
            this.toolStripTreeView.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.OptionTreeView.ResumeLayout(false);
            this.SelectedNodeInfo.ResumeLayout(false);
            this.SelectedNodeInfo.PerformLayout();
            this.SelectNode.ResumeLayout(false);
            this.SelectNode.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ToolStrip toolStripTabControl;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStrip toolStripTreeView;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.ToolStripComboBox TreeViewType;
        private System.Windows.Forms.ToolStripButton btnTV1;
        private System.Windows.Forms.ToolStripButton btnTV2;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox toolStripTextBox1;
        private System.Windows.Forms.ToolStripButton toolStripButton6;
        private System.Windows.Forms.ToolStripButton toolStripButton7;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.TabPage OptionTreeView;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lbFuncLoadLink;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox SelectNode;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbText;
        private System.Windows.Forms.GroupBox SelectedNodeInfo;
        private System.Windows.Forms.Label lbNode;
        private System.Windows.Forms.Label lbParentNode;
        private System.Windows.Forms.Label lbPathNode;
        private System.Windows.Forms.ToolStripButton btnTV3;
    }
}

