using System.Collections.Generic;
using System.Linq;

namespace Management
{
    enum criteria //helping allocation base
    {
        Deliverable,
        Phase,
        Area,
        Mix
    }
    public class BreakdownStructure
    {
        NodeStructure Tree;
        BreakdownStructure(List<NodeStructure> list)
        {
            Initialize();
            Initialize();

        }
        private void Initialize()
        {

            Tree.Initialize();

        }
        private void Initialize(List<NodeStructure> list)
        {

            Tree.Initialize();

        }
    }
    class NodeStructure
    {
        public int code;
        public string title;
        public string[] descriptions;
        criteria criteria;
        public List<NodeStructure> nodeModels;
        public string path => GetPath();
        //public string[] references;
        public NodeStructure previous_node;
        public NodeStructure(string title, string[] descriptions)
        {
            this.title = title;
            this.descriptions= descriptions;
        }
        public void Initialize()
        {
            code = 0;
            title = "";
            descriptions = new string[] { };
            previous_node = null;
            nodeModels = new List<NodeStructure>();
        }

        public void AddRange(List<NodeStructure> list) => nodeModels.AddRange(list);
        public void Add(NodeStructure node) => nodeModels.Add(node);
        public string GetPath() => string.Join(".", GetPreviousCodes());
        public string[] GetPreviousCodes()
        {
            string[] buffcode = new string[code];
            for (int i = 0; i <= code; i++) buffcode[code - i + 1] = previous_node.code.ToString();
            //for (int i = code; i==0; i--) buffcode[i] = previous_node.code.ToString();

            return buffcode.Reverse().ToArray();
        }
    }
}
