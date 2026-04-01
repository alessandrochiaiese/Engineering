namespace Intelligence_WindowsFormsApp.KMeans
{
    partial class ArticleClassifier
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
            this.btnLoadTrainingSet = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.btnPreview = new System.Windows.Forms.Button();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnWord2Vec = new System.Windows.Forms.Button();
            this.lblWords = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.objPresentResults = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.nClusters = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nClusters)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadTrainingSet
            // 
            this.btnLoadTrainingSet.Location = new System.Drawing.Point(13, 13);
            this.btnLoadTrainingSet.Name = "btnLoadTrainingSet";
            this.btnLoadTrainingSet.Size = new System.Drawing.Size(375, 30);
            this.btnLoadTrainingSet.TabIndex = 0;
            this.btnLoadTrainingSet.Text = "Load Training Set";
            this.btnLoadTrainingSet.UseVisualStyleBackColor = true;
            this.btnLoadTrainingSet.Click += new System.EventHandler(this.btnLoadTrainingSet_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Files:";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(16, 75);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(82, 22);
            this.numericUpDown1.TabIndex = 2;
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(104, 71);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(75, 28);
            this.btnPreview.TabIndex = 3;
            this.btnPreview.Text = "Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // txtFile
            // 
            this.txtFile.Location = new System.Drawing.Point(16, 104);
            this.txtFile.Multiline = true;
            this.txtFile.Name = "txtFile";
            this.txtFile.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFile.Size = new System.Drawing.Size(372, 317);
            this.txtFile.TabIndex = 4;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(276, 50);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(112, 21);
            this.checkBox1.TabIndex = 5;
            this.checkBox1.Text = "Process Text";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnWord2Vec
            // 
            this.btnWord2Vec.Location = new System.Drawing.Point(16, 427);
            this.btnWord2Vec.Name = "btnWord2Vec";
            this.btnWord2Vec.Size = new System.Drawing.Size(375, 30);
            this.btnWord2Vec.TabIndex = 6;
            this.btnWord2Vec.Text = "Word to Vector";
            this.btnWord2Vec.UseVisualStyleBackColor = true;
            this.btnWord2Vec.Click += new System.EventHandler(this.btnWord2Vec_Click);
            // 
            // lblWords
            // 
            this.lblWords.AutoSize = true;
            this.lblWords.Location = new System.Drawing.Point(13, 471);
            this.lblWords.Name = "lblWords";
            this.lblWords.Size = new System.Drawing.Size(57, 17);
            this.lblWords.TabIndex = 7;
            this.lblWords.Text = "Words: ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(276, 464);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(115, 30);
            this.button1.TabIndex = 8;
            this.button1.Text = "Display Words";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnTrain
            // 
            this.btnTrain.Location = new System.Drawing.Point(16, 500);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(375, 30);
            this.btnTrain.TabIndex = 9;
            this.btnTrain.Text = "Train";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // objPresentResults
            // 
            this.objPresentResults.Location = new System.Drawing.Point(16, 536);
            this.objPresentResults.Name = "objPresentResults";
            this.objPresentResults.Size = new System.Drawing.Size(375, 30);
            this.objPresentResults.TabIndex = 11;
            this.objPresentResults.Text = "Present Results";
            this.objPresentResults.UseVisualStyleBackColor = true;
            this.objPresentResults.Click += new System.EventHandler(this.objPresentResults_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(207, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 17);
            this.label2.TabIndex = 12;
            this.label2.Text = "Clusters:";
            // 
            // nClusters
            // 
            this.nClusters.Location = new System.Drawing.Point(276, 75);
            this.nClusters.Name = "nClusters";
            this.nClusters.Size = new System.Drawing.Size(112, 22);
            this.nClusters.TabIndex = 13;
            this.nClusters.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 573);
            this.Controls.Add(this.nClusters);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.objPresentResults);
            this.Controls.Add(this.btnTrain);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblWords);
            this.Controls.Add(this.btnWord2Vec);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoadTrainingSet);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nClusters)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoadTrainingSet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button btnWord2Vec;
        private System.Windows.Forms.Label lblWords;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button objPresentResults;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nClusters;
    }
}

