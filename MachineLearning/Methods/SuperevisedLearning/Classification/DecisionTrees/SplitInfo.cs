using System.Collections.Generic;

namespace MachineLearning.SuperevisedLearning.Classification.DecisionTrees
{
    public class SplitInfo  // helper struc
    {
        public int splitCol;
        public double splitVal;
        public List<int> lessRows;
        public List<int> greaterRows;
        public double meanImpurity;
    }

}
