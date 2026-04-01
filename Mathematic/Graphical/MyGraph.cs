using Mathematic.Matricial;
using System;
using System.IO;

namespace Mathematic.Graphical
{
    public class MyGraph
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2011/october/test-run-graph-structures-and-maximum-clique
        private BitMatrix data;
        private int numberNodes;
        private int numberEdges;
        private int[] numberNeighbors;

        public MyGraph(string graphFile, string fileFormat)
        {
            if (fileFormat.ToUpper() == "DIMACS")
                LoadDimacsFormatGraph(graphFile);
            else
                throw new Exception("Format " + fileFormat + " not supported");
        }

        private void LoadDimacsFormatGraph(string graphFile)
        {
            FileStream ifs = new FileStream(graphFile, FileMode.Open);
            StreamReader sr = new StreamReader(ifs);
            string line = "";
            string[] tokens = null;

            line = sr.ReadLine();
            line = line.Trim();
            while (line != null && line.StartsWith("p") == false)
            {
                line = sr.ReadLine();
                line = line.Trim();
            }

            tokens = line.Split(' ');
            int numNodes = int.Parse(tokens[2]);
            int numEdges = int.Parse(tokens[3]);
            sr.Close(); ifs.Close();
            this.data = new BitMatrix(numNodes);

            ifs = new FileStream(graphFile, FileMode.Open);
            sr = new StreamReader(ifs);
            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.StartsWith("e") == true)
                {
                    tokens = line.Split(' ');
                    int nodeA = int.Parse(tokens[1]) - 1;
                    int nodeB = int.Parse(tokens[2]) - 1;
                    data.SetValue(nodeA, nodeB, true);
                    data.SetValue(nodeB, nodeA, true);
                }
            }
            sr.Close(); ifs.Close();

            this.numberNeighbors = new int[numNodes];
            for (int row = 0; row < numNodes; ++row)
            {
                int count = 0;
                for (int col = 0; col < numNodes; ++col)
                {
                    if (data.GetValue(row, col) == true) ++count;
                }
                numberNeighbors[row] = count;
            }
            this.numberNodes = numNodes;
            this.numberEdges = numEdges;
            return;
        }

        public int NumberNodes => this.numberNodes;

        public int NumberEdges => this.numberEdges;

        public int NumberNeighbors(int node) => this.numberNeighbors[node];

        public bool AreAdjacent(int nodeA, int nodeB)
        {
            if (this.data.GetValue(nodeA, nodeB) == true)
                return true;
            else
                return false;
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < this.data.Dim; ++i)
            {
                s += i + ": ";
                for (int j = 0; j < this.data.Dim; ++j)
                {
                    if (this.data.GetValue(i, j) == true)
                        s += j + " ";
                }
                s += Environment.NewLine;
            }
            return s;
        }

        public static void ValidateGraphFile(string graphFile, string fileFormat, string line, string[] tokens)
        {
            if (fileFormat.ToUpper() == "DIMACS")
                ValidateDimacsGraphFile(graphFile, line, tokens);
            else
                throw new Exception("Format " + fileFormat + " not supported");
        }

        public static void ValidateDimacsGraphFile(string graphFile, string line, string[] tokens)
        {
            if (line.StartsWith("c") == false &&
     line.StartsWith("p") == false &&
     line.StartsWith("e") == false)
                throw new Exception("Unknown line type: " + line);
            try
            {
                if (line.StartsWith("p"))
                {
                    tokens = line.Split(' ');
                    int numNodes = int.Parse(tokens[2]);
                    int numEdges = int.Parse(tokens[3]);
                }
            }
            catch
            {
                throw new Exception("Error parsing line = " + line);
            }

        }

        public void ValidateGraph()
        {
            for (int i = 0; i < this.data.Dim; ++i)
            {
                for (int j = 0; j < this.data.Dim; ++j)
                {
                    if (this.data.GetValue(i, j) != this.data.GetValue(j, i))
                        throw new Exception("Not symmetric at " + i + " and " + j);
                }
            }
        }
    }

}
