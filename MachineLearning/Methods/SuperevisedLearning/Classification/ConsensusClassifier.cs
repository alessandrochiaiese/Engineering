using System;
using System.Collections.Generic;

namespace MachineLearning.SuperevisedLearning.Classification
{
    public class ConsensusClassifier
    {
        private int numConditions; // num if..then conditions in a rule
        private int maxNumRules; // if..then..result
        private List<int[]> ruleList; // [3 0 2 5 0] means if feature 3 = 0 and feature 2 = 5 then y = 0
        private Dictionary<string, int>[] stringToInt; // [feature/col]["value"]
        private static Random rnd;

        public ConsensusClassifier(int numConditions, int maxNumRules)
        {
            this.numConditions = numConditions;
            this.maxNumRules = maxNumRules;
            ruleList = new List<int[]>();
            rnd = new Random(0);
        }

        public int RuleCount()
        {
            return this.ruleList.Count;
        }

        public int ComputeOutput(string[] dataItem)
        {
            // dataItem may have Y (train data) or not (x data)
            // number of votes determines 0 or 1 output
            int numZeroVotes = 0;
            int numOneVotes = 0;
            for (int ri = 0; ri < ruleList.Count; ++ri) // each rule
            {
                int[] rule = ruleList[ri];
                if (IsApplicable(rule, dataItem) == false)
                    continue;
                if (rule[rule.Length - 1] == 0)
                    ++numZeroVotes;
                else
                    ++numOneVotes;
            }

            if (numZeroVotes > numOneVotes)
                return 0;
            else if (numOneVotes > numZeroVotes)
                return 1;
            else
                return -1; // tie
        }

        private bool IsApplicable(int[] rule, string[] dataItem)
        {
            // does rule apply to data item?
            // data item either includes Y or not
            for (int i = 0; i < rule.Length / 2; ++i) // each feature-value pair
            {
                int rFeature = rule[i * 2]; // rule feature
                int rValue = rule[i * 2 + 1]; // rule value of the feature
                string dsValue = dataItem[rFeature]; // value (as string) of data item feature
                int dValue = this.stringToInt[rFeature][dsValue]; // data item value as int
                if (rValue != dValue) // if any rule value != data item value, rule not applicable
                    return false;
            }
            return true;
        }

        // --- create rule routines

        private void CreateLookups(string[][] trainData)
        {
            int numRows = trainData.Length;
            int numCols = trainData[0].Length;

            this.stringToInt = new Dictionary<string, int>[numCols]; // one dict per column including Y

            for (int c = 0; c < numCols; ++c) // include Y
            {
                stringToInt[c] = new Dictionary<string, int>(); // dict for this column
                int idx = 0; // 'answer' int
                for (int r = 0; r < numRows; ++r)
                {
                    string s = trainData[r][c];
                    if (stringToInt[c].ContainsKey(s) == false)
                        stringToInt[c].Add(s, idx++);
                }
            }
        } // CreateLookups

        private void CreateRules(string[][] trainData, double minAccuracy)
        {
            int numRows = trainData.Length;
            int numCols = trainData[0].Length;

            int maxTrials = this.maxNumRules * 1000;
            int trial = 0;

            while (this.ruleList.Count < this.maxNumRules && trial <= maxTrials)
            {
                ++trial;

                int[] candidate = new int[numConditions * 2 + 1]; // feature=value -> Y
                int randomRow = rnd.Next(0, numRows); // select a random row

                // pick some distinct features (columns) from the row
                int[] features = RandomIndices(numConditions, numCols - 1); // sorted. not Y

                for (int i = 0; i < numConditions; ++i) // create the if..a=b's from random row
                {
                    int feature = features[i]; // a column of training data
                    string sValue = trainData[randomRow][feature]; // like "n"
                    int iValue = this.stringToInt[feature][sValue]; // like 0
                    candidate[i * 2] = features[i];
                    candidate[i * 2 + 1] = iValue;
                }
                // create the then part from the random row
                string sDependent = trainData[randomRow][numCols - 1]; // like 'republican'
                int iDependent = stringToInt[numCols - 1][sDependent];  // like 0
                candidate[numConditions * 2] = iDependent; // last cell

                if (IsRuleInList(candidate) == true) // is candidate rule already in list?
                    continue; // skip candidate

                if (RuleAccuracy(candidate, trainData) < minAccuracy) // is candidate accurate more than xx% of the time?
                    continue;

                //if (Support(candidate, trainData) < minSupport) // does candidate apply to enough items?
                //  continue;

                // candidate rule is good!
                int[] newRule = new int[candidate.Length];
                Array.Copy(candidate, newRule, candidate.Length);

                this.ruleList.Add(newRule);
            } // while
        } // CreateRules

        private double RuleAccuracy(int[] rule, string[][] trainData)
        {
            int numRows = trainData.Length;
            int numCols = trainData[0].Length;

            int numCorrect = 0;
            int numWrong = 0;
            for (int i = 0; i < numRows; ++i)
            {
                if (IsApplicable(rule, trainData[i]) == false)
                    continue; // rule not appliable

                int ruleY = rule[rule.Length - 1]; // Y part of rule
                string trainY = trainData[i][numCols - 1];
                int Y = this.stringToInt[numCols - 1][trainY]; // Y part of training item
                if (ruleY == Y)
                    ++numCorrect;
                else
                    ++numWrong;
            }
            if (numCorrect + numWrong == 0)
                return 0.0;
            return (numCorrect * 1.0) / (numCorrect + numWrong);
        }

        //private double Support(int[] rule, string[][] trainData)
        //{
        //  // percent of training items that rule applies to
        //  int numRows = trainData.Length;

        //  int numApplicable = 0;
        //  int numNotApplicable = 0;
        //  for (int i = 0; i < numRows; ++i)
        //  {
        //    if (IsApplicable(rule, trainData[i]) == true)
        //      ++numApplicable;
        //    else
        //      ++numNotApplicable;
        //  }
        //  return (numApplicable * 1.0) / (numApplicable + numNotApplicable);
        //}

        // ------------------------------------

        private bool IsRuleInList(int[] rule)
        {
            for (int i = 0; i < ruleList.Count; ++i) // each existing rule 
            {
                int[] currRuleInList = ruleList[i];
                if (AreEqual(rule, currRuleInList) == true)
                    return true;
            }
            return false;
        }

        private static bool AreEqual(int[] rule1, int[] rule2)
        {
            for (int i = 0; i < rule1.Length; ++i)
                if (rule1[i] != rule2[i])
                    return false;
            return true;
        }

        // ---------------------------------------------

        private static int[] RandomIndices(int n, int range)
        {
            int maxBruteAttempts = range * 2;
            int[] result;
            result = Brute(n, range, maxBruteAttempts);
            if (result == null)
                result = Reservoir(n, range); // guaranteed to succeed
            return result;
        }

        private static int[] Brute(int n, int range, int maxAttempts)
        {
            int[] result = new int[n];

            int attempt = 0;
            while (attempt < maxAttempts)
            {
                for (int i = 0; i < n; ++i)
                    result[i] = rnd.Next(0, range);
                Array.Sort(result);
                if (HasDups(result) == false)
                    return result;
                ++attempt;
            }
            return null;
        }

        private static bool HasDups(int[] array)
        {
            for (int i = 0; i < array.Length - 1; ++i)
                if (array[i] == array[i + 1])
                    return true;
            return false;
        }

        private static int[] Reservoir(int n, int range)
        {
            // select n random indices between [0, range)
            // helper for CreateRules()
            int[] result = new int[n];
            for (int i = 0; i < n; ++i)
                result[i] = i;

            for (int t = n; t < range; ++t)
            {
                int m = rnd.Next(0, t + 1);
                if (m < n)
                    result[m] = t;
            }
            Array.Sort(result);
            return result;
        }

        // ----------------------------------------

        public void Train(string[][] trainData, double minAccuracy)
        {
            CreateLookups(trainData); // create string-to-int lookups for feature-value
            CreateRules(trainData, minAccuracy);
            if (ruleList.Count == 0)
                throw new Exception("Unable to create any valid rules");
        }

        public double Accuracy(string[][] testData, out int numCorrect, out int numWrong, out int numUnknown)
        {
            int numRows = testData.Length;
            int numCols = testData[0].Length;

            numCorrect = 0;
            numWrong = 0;
            numUnknown = 0;
            for (int i = 0; i < numRows; ++i) // each data
            {
                int computedY = ComputeOutput(testData[i]); // 0 or 1
                if (computedY == -1) // indeterminate
                {
                    ++numUnknown;
                    continue;
                }
                string sDesired = testData[i][numCols - 1]; // ex: 'republican'
                int iDesired = this.stringToInt[numCols - 1][sDesired]; // 0 or 1
                if (computedY == iDesired)
                    ++numCorrect;
                else
                    ++numWrong;
            }

            if (numCorrect + numWrong == 0)
                return 0.0;
            return (1.0 * numCorrect) / (numCorrect + numWrong);
        }

        public double Accuracy(string[][] testData) // simpler interface
        {
            int numCorrect, numWrong, numUnknown;
            return Accuracy(testData, out numCorrect, out numWrong, out numUnknown);
        }


    } // ConsensusClassifier

}
