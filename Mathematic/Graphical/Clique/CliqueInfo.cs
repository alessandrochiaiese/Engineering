using System.Collections.Generic;
using System.Text;

namespace Mathematic.Graphical
{
    public class CliqueInfo
    {
        private List<int> clique;
        private int lastSeen;
        public CliqueInfo(List<int> clique, int lastSeen)
        {
            this.clique = new List<int>();
            this.clique.AddRange(clique);
            this.lastSeen = lastSeen;
        }
        public int LastSeen
        {
            get { return this.lastSeen; }
            set { this.lastSeen = value; }
        }
        public override int GetHashCode()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < clique.Count; ++i)
            {
                sb.Append(clique[i]);
                sb.Append(" ");
            }
            string s = sb.ToString();
            return s.GetHashCode();
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < clique.Count; ++i)
                s += clique[i] + " ";
            return s;
        }
    }
}
