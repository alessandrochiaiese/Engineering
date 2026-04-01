using System;
using System.Collections;
using System.Collections.Generic;
using Mathematic.Matricial;

namespace Mathematic.Graphical
{
    static class TabuMaximunClique
    {
        //https://docs.microsoft.com/it-it/archive/msdn-magazine/2011/december/test-run-tabu-algorithms-and-maximum-clique
        static Random random = null;
        private static int currNode;
        private static double[] result;

        static TabuMaximunClique() {
            Console.WriteLine("\nBegin tabu algorithm maximum clique demo\n");
            string graphFile = "..\\..\\DimacsGraph.clq";
            MyGraph graph = new MyGraph(graphFile, "DIMACS");
            int maxTime = 50;
            int targetCliqueSize = graph.NumberNodes;
            List<int> maxClique = FindMaxClique(graph, maxTime, targetCliqueSize);
            Console.WriteLine("\nSize of best clique found = " + maxClique.Count);
            Console.WriteLine(string.Join(" ", maxClique));
        }
        static List<int> FindMaxClique(MyGraph graph, int maxTime, int targetCliqueSize)
        {
            List<int> clique = new List<int>();
            random = new Random(1);
            int time = 0;
            int timeBestClique = 0;
            int timeRestart = 0;
            int nodeToAdd = -1;
            int nodeToDrop = -1;

            int prohibitPeriod = 1;
            int timeProhibitChanged = 0;
            int[] lastMoved = new int[graph.NumberNodes];
            for (int i = 0; i < lastMoved.Length; ++i)
            {
                lastMoved[i] = int.MinValue;
            }
            Hashtable history = new Hashtable();

            int randomNode = random.Next(0, graph.NumberNodes);
            clique.Add(randomNode);
            List<int> bestClique = new List<int>();
            bestClique.AddRange(clique);
            int bestSize = bestClique.Count;
            timeBestClique = time;

            List<int> possibleAdd = MakePossibleAdd(graph, clique);
            List<int> oneMissing = MakeOneMissing(graph, clique);
            while (time < maxTime && bestSize < targetCliqueSize)
            {
                ++time;
                bool cliqueChanged = false;

                if (possibleAdd.Count > 0)
                {
                    List<int> allowedAdd = SelectAllowedNodes(possibleAdd, time,
                      prohibitPeriod, lastMoved);
                    if (allowedAdd.Count > 0)
                    {
                        nodeToAdd = GetNodeToAdd(graph, allowedAdd, possibleAdd);
                        clique.Add(nodeToAdd);
                        lastMoved[nodeToAdd] = time;
                        clique.Sort(); cliqueChanged = true;
                        if (clique.Count > bestSize)
                        {
                            bestSize = clique.Count;
                            bestClique.Clear();
                            bestClique.AddRange(clique);
                            timeBestClique = time;
                        }
                    }
                }
                if (time > lastMoved[currNode] + prohibitPeriod)
                    result.Add(currNode); // Allowed
                if (cliqueChanged == false)
                {
                    if (clique.Count > 0)
                    {
                        List<int> allowedInClique = SelectAllowedNodes(clique, time,
                          prohibitPeriod, lastMoved);
                        if (allowedInClique.Count > 0)
                        {
                            nodeToDrop = GetNodeToDrop(graph, clique, oneMissing);
                            clique.Remove(nodeToDrop);
                            lastMoved[nodeToDrop] = time;
                            clique.Sort(); cliqueChanged = true;
                        }
                    }
                }
                if (cliqueChanged == false)
                {
                    if (clique.Count > 0)
                    {
                        nodeToDrop = clique[random.Next(0, clique.Count)];
                        clique.Remove(nodeToDrop);
                        lastMoved[nodeToDrop] = time;
                        clique.Sort();
                        cliqueChanged = true;
                    }
                }
                int restart = 100 * bestSize;
                if (time - timeBestClique > restart && time - timeRestart > restart)
                {
                    timeRestart = time;
                    prohibitPeriod = 1;
                    timeProhibitChanged = time;
                    history.Clear();
                }
                int seedNode = -1;
                List<int> temp = new List<int>();
                for (int i = 0; i < lastMoved.Length; ++i)
                {
                    if (lastMoved[i] == int.MinValue) temp.Add(i);
                }
                if (temp.Count > 0)
                    seedNode = temp[random.Next(0, temp.Count)];
                else
                    seedNode = random.Next(0, graph.NumberNodes);

                clique.Clear();
                clique.Add(seedNode);
                possibleAdd = MakePossibleAdd(graph, clique);
                oneMissing = MakeOneMissing(graph, clique);
                prohibitPeriod = UpdateProhibitPeriod(graph, clique, bestSize,
                  history, time, prohibitPeriod, ref timeProhibitChanged);
            } // Main processing loop
            return bestClique;
        }
        static List<int> MakePossibleAdd(MyGraph graph, List<int> clique) =>null;
        static bool FormsALargerClique(MyGraph graph, List<int> clique, int node) =>false;
        static int GetNodeToAdd(MyGraph graph, List<int> allowedAdd, List<int> possibleAdd) =>-1;
        static int GetNodeToDrop(MyGraph graph, List<int> clique, List<int> oneMissing) =>-1;
        static List<int> MakeOneMissing(MyGraph graph, List<int> clique) =>null;
        static List<int> SelectAllowedNodes(List<int> listOfNodes, int time, int prohibitPeriod, int[] lastMoved) =>null;
        static int UpdateProhibitPeriod(MyGraph graph, List<int> clique,
          int bestSize, Hashtable history, int time, int prohibitPeriod,
          ref int timeProhibitChanged)
        {
            int result = prohibitPeriod;
            CliqueInfo cliqueInfo = new CliqueInfo(clique, time);

            if (history.Contains(cliqueInfo.GetHashCode()))
            {
                CliqueInfo ci = (CliqueInfo)history[CliqueInfo.GetHashCode()];
              
                int intervalSinceLastVisit = time - ci.LastSeen;
                ci.LastSeen = time;
                if (intervalSinceLastVisit < 2 * graph.NumberNodes - 1)
                {
                    timeProhibitChanged = time;
                    if (prohibitPeriod + 1 < 2 * bestSize) return prohibitPeriod + 1;
                    else return 2 * bestSize;
                }
            }
            else history.Add(cliqueInfo.GetHashCode(), cliqueInfo);

            if (time - timeProhibitChanged > 10 * bestSize)
            {
                timeProhibitChanged = time;
                if (prohibitPeriod - 1 > 1)
                    return prohibitPeriod - 1;
                else
                    return 1;
            }
            else
            {
                return result; // no change
            }

        }       
    }
}

