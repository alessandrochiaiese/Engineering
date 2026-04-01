using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Intelligence_WindowsFormsApp.Bayes
{
	public partial class BayesClassifier : Form
	{
		Bayes.Classifier m_Classifier = new Bayes.Classifier();
		public BayesClassifier()
		{
			InitializeComponent();
		}

		private void buttonTest_Click(object sender, EventArgs e)
		{
			string file = @"..\..\Test.txt";
			// Cat1 is a match with the file itself
			m_Classifier.TeachCategory("Cat1", new System.IO.StreamReader(file));
			// Cat2 is a match with totally different Data
			m_Classifier.TeachPhrases("Cat2", new string[] { "Hi", "Ho Ho" });
			// Cat3 is again a perfect match and should give the same results as cat1
			m_Classifier.TeachCategory("Cat3", new System.IO.StreamReader(file));
			// Cat4 is a match with double the original data
			m_Classifier.TeachCategory("Cat4", new System.IO.StreamReader(file));
			m_Classifier.TeachCategory("Cat4", new System.IO.StreamReader(file));
			// Cat5 does not match (but trained with less Data then Cat2
			m_Classifier.TeachPhrases("Cat5", new string[] { "B" });
			this.listBox1.Items.Clear();
			Dictionary<string, double> score = m_Classifier.Classify(new System.IO.StreamReader(file));
			foreach (string c in score.Keys)
			{
				this.listBox1.Items.Add(c + ":" + score[c].ToString());
			}
		}
	}
}