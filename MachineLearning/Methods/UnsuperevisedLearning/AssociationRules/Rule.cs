using System;

namespace MachineLearning.UnsuperevisedLearning.AssociationRules
{
    public class Rule
    {
        public int[] antecedent;
        public int[] consequent;
        public double confidence;

        public Rule(int[] antecedent, int[] consequent, double confidence)
        {
            this.antecedent = new int[antecedent.Length];
            Array.Copy(antecedent, this.antecedent, antecedent.Length);
            this.consequent = new int[consequent.Length];
            Array.Copy(consequent, this.consequent, consequent.Length);
            this.confidence = confidence;
        }

        public override string ToString() // hacked for demo data
        {
            string s = "IF ( ";
            for (int i = 0; i < antecedent.Length; ++i)
                s += antecedent[i] + " ";
            s += ")";
            s = s.PadRight(13);

            string t = " THEN ( ";
            for (int i = 0; i < consequent.Length; ++i)
                t += consequent[i] + " ";
            t += ") ";
            t = t.PadRight(17);

            return s + t + "conf = " + confidence.ToString("F2");
        }

        //public string ToShortString()
        //{
        //  string s = "";
        //  for (int i = 0; i < antecedent.Length; ++i)
        //    s += antecedent[i] + " ";
        //  s += "-> ";
        //  for (int i = 0; i < consequent.Length; ++i)
        //    s += consequent[i] + " ";
        //  return s;
        //}

    } // Rule

}
