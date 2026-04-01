using System;
using System.Collections.Generic;

namespace Mathematic.Graphical
{
    class GreedyMaxClique
    {
        static Random random = null;
        private static int timeBestCliqueFound;
        private static int timeLastRestart;

        static GreedyMaxClique()
        {
            try
            {
                Console.WriteLine("\nBegin greedy maximum clique demo\n");

                string graphFile = "..\\..\\DimacsGraph.clq";
                Console.WriteLine("Loading graph into memory");
                Console.WriteLine("Graph loaded and validated\n");
                MyGraph graph = new MyGraph(graphFile, "DIMACS");

                int maxTime = 20;
                int targetCliqueSize = graph.NumberNodes;

                List<int> maxClique = FindMaxClique(graph, maxTime, targetCliqueSize);
                Console.WriteLine("\nMaximum time reached");
                Console.WriteLine("\nSize of best clique found = " + maxClique.Count);

                Console.WriteLine("\nBest clique found:");
                Console.WriteLine(ListAsString(maxClique));

                Console.WriteLine("\nEnd greedy maximum clique demo\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fatal: " + ex.Message);
            }
        } // Main

        static List<int> FindMaxClique(MyGraph graph, int maxTime, int targetCliqueSize)
        {
            List<int> clique = new List<int>();
            random = new Random(1);
            int time = 0;
            int timeBestClique = 0;
            int timeRestart = 0;
            int nodeToAdd = -1;
            int nodeToDrop = -1;

            int randomNode = random.Next(0, graph.NumberNodes);
            Console.WriteLine("Adding node " + randomNode);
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
                    nodeToAdd = GetNodeToAdd(graph, possibleAdd);
                    Console.WriteLine("Adding node " + nodeToAdd);
                    clique.Add(nodeToAdd);
                    clique.Sort();
                    cliqueChanged = true;
                    if (clique.Count > bestSize)
                    {
                        bestSize = clique.Count;
                        bestClique.Clear();
                        bestClique.AddRange(clique);
                    }
                } // add
                if (cliqueChanged == false)
                {
                    if (clique.Count > 0)
                    {
                        nodeToDrop = GetNodeToDrop(graph, clique, oneMissing);
                        Console.WriteLine("Dropping node " + nodeToDrop);
                        clique.Remove(nodeToDrop);
                        clique.Sort();
                        cliqueChanged = true;
                    }
                } // drop
                int restart = 2 * bestSize;
                if (time - timeBestCliqueFound > restart &&
                  time - timeLastRestart > restart)
                {
                    Console.WriteLine("\nRestarting\n");
                    timeLastRestart = time;
                    int seedNode = random.Next(0, graph.NumberNodes);
                    clique.Clear();
                    Console.WriteLine("Adding node " + seedNode);
                    clique.Add(seedNode);
                } // restart
                possibleAdd = MakePossibleAdd(graph, clique);
                oneMissing = MakeOneMissing(graph, clique);
            } // loop
            return bestClique;
        }


        static List<int> MakePossibleAdd(MyGraph graph, List<int> clique)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < graph.NumberNodes; ++i)
            {
                if (FormsALargerClique(graph, clique, i) == true)
                    result.Add(i);
            }
            return result;
        }

        static bool FormsALargerClique(MyGraph graph, List<int> clique, int node)
        {
            for (int i = 0; i < clique.Count; ++i)
            {
                if (graph.AreAdjacent(clique[i], node) == false)
                    return false;
            }
            return true;
        }

        static int GetNodeToAdd(MyGraph graph, List<int> possibleAdd)
        {
            if (possibleAdd.Count == 1)
                return possibleAdd[0];


            int maxDegree = 0;
            for (int i = 0; i < possibleAdd.Count; ++i)
            {
                int currNode = possibleAdd[i];
                int degreeOfCurrentNode = 0;
                for (int j = 0; j < possibleAdd.Count; ++j)
                {
                    int otherNode = possibleAdd[j];
                    if (graph.AreAdjacent(currNode, otherNode) == true)
                        ++degreeOfCurrentNode;
                }
                if (degreeOfCurrentNode > maxDegree)
                    maxDegree = degreeOfCurrentNode;
            }

            List<int> candidates = new List<int>();
            for (int i = 0; i < possibleAdd.Count; ++i)
            {
                int currNode = possibleAdd[i];
                int degreeOfCurrentNode = 0;
                for (int j = 0; j < possibleAdd.Count; ++j)
                {
                    int otherNode = possibleAdd[j];
                    if (graph.AreAdjacent(currNode, otherNode) == true)
                        ++degreeOfCurrentNode;
                }
                if (degreeOfCurrentNode == maxDegree)
                    candidates.Add(currNode);
            }
            return candidates[random.Next(0, candidates.Count)];
        }

        static int GetNodeToDrop(MyGraph graph, List<int> clique,
          List<int> oneMissing)
        {
            if (clique.Count == 1)
                return clique[0];

            int maxCount = 0;
            for (int i = 0; i < clique.Count; ++i)
            {
                int currCliqueNode = clique[i];
                int countNotAdjacent = 0;
                for (int j = 0; j < oneMissing.Count; ++j)
                {
                    int currOneMissingNode = oneMissing[j];
                    if (graph.AreAdjacent(currCliqueNode, currOneMissingNode) == false)
                        ++countNotAdjacent;
                }
                if (countNotAdjacent > maxCount)
                    maxCount = countNotAdjacent;
            }

            List<int> candidates = new List<int>();
            for (int i = 0; i < clique.Count; ++i)
            {
                int currCliqueNode = clique[i];
                int countNotAdjacent = 0;
                for (int j = 0; j < oneMissing.Count; ++j)
                {
                    int currOneMissingNode = oneMissing[j];
                    if (graph.AreAdjacent(currCliqueNode, currOneMissingNode) == false)
                        ++countNotAdjacent;
                }
                if (countNotAdjacent == maxCount)
                    candidates.Add(currCliqueNode);
            }


            return candidates[random.Next(0, candidates.Count)];
        }

        static List<int> MakeOneMissing(MyGraph graph, List<int> clique)
        {
            int count;
            List<int> result = new List<int>();
            for (int i = 0; i < graph.NumberNodes; ++i)
            {
                count = 0;
                if (graph.NumberNeighbors(i) < clique.Count - 1) continue;
                if (clique.BinarySearch(i) >= 0) continue;
                for (int j = 0; j < clique.Count; ++j)
                {
                    if (graph.AreAdjacent(i, clique[j]))
                        ++count;
                }
                if (count == clique.Count - 1)
                    result.Add(i);
            }
            return result;
        }

        static string ListAsString(List<int> list) => list.ToString();
    } // class Program
    
    /*
    public class MyGraph
    {
       
    }*/
}
