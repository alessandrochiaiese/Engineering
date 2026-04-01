using System;
using System.Collections.Generic;
using System.Linq;

namespace Mathematic.Graphical
{
    public class Dijkstra
    {
        // Descrive i nodi del grafo: ogni oggetto è un nodo.
        public class DijkstraNode
        {
            public int Node { get; set; }
            public int Distance { get; set; }
            public bool Definitive { get; set; }
            public int Predecessor { get; set; }
        }

        // Descrive i collegamenti tra i nodi del grafo: ogni oggetto è un collegamento tra Node1 e Node2.
        public class DijkstraEdge
        {
            public DijkstraNode Node1 { get; set; }
            public DijkstraNode Node2 { get; set; }
            public int Distance { get; set; }
        }
        public Dijkstra(List<DijkstraEdge> lstEdges, List<DijkstraNode> lstNodes)
        {
            // Inizializza il nodo di partenza: il primo della lista.
            lstNodes[0].Distance = 0;

            // Finché ci sono nodi non definitivi...
            while (lstNodes.Where(p => !p.Definitive).Count() != 0)
            {
                // Seleziona il nodo con distanza inferiore.
                var node = lstNodes.Where(p => !p.Definitive).OrderBy(p => p.Distance).FirstOrDefault();
                if (node != null)
                {
                    // Questo nodo diventa definitivo.
                    node.Definitive = true;
                    // Ricerca di tutti i nodi collegati al nodo selezionato, non definitivi.
                    List<DijkstraNode> linkedNodes = lstEdges.Where(p => p.Node1.Node == node.Node).Select(p => p.Node2).Where(p => p.Definitive == false).ToList();
                    // Per tutti i nodi collegati:
                    foreach (var linkedNode in linkedNodes)
                    {
                        // Calcolo della distanza tra il nodo iniziale e 'linkedNode', passando per 'node'.
                        int distanza = node.Distance + lstEdges.Where(p => p.Node1 == node && p.Node2 == linkedNode).First().Distance;
                        // Se la distanza appena calcolata è migliore della distanza attuale:
                        if (distanza < linkedNode.Distance)
                        {
                            // Si aggiorna il 'linkedNode'.
                            linkedNode.Distance = distanza;
                            linkedNode.Predecessor = node.Node;
                        }
                    }
                }
                else
                {
                    break;
                }
            }
        }
        public void Get_Example()
        {

            // Preparazione e inizializzazione lista dei nodi.
            List<DijkstraNode> lstNodes = new List<DijkstraNode>();
            for (int i = 0; i <= 7; i++)
            {
                lstNodes.Add(new DijkstraNode() { Node = i, Distance = Int32.MaxValue, Definitive = false, Predecessor = -1 });
            }

            // Preparazione lista degli archi.
            List<DijkstraEdge> lstEdges = new List<DijkstraEdge>();
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[0], Node2 = lstNodes[1], Distance = 8 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[0], Node2 = lstNodes[2], Distance = 6 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[1], Node2 = lstNodes[0], Distance = 5 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[1], Node2 = lstNodes[4], Distance = 7 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[2], Node2 = lstNodes[1], Distance = 4 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[2], Node2 = lstNodes[3], Distance = 4 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[2], Node2 = lstNodes[4], Distance = 6 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[2], Node2 = lstNodes[5], Distance = 5 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[3], Node2 = lstNodes[2], Distance = 4 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[3], Node2 = lstNodes[5], Distance = 3 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[3], Node2 = lstNodes[6], Distance = 6 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[4], Node2 = lstNodes[5], Distance = 2 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[4], Node2 = lstNodes[7], Distance = 5 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[5], Node2 = lstNodes[6], Distance = 2 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[5], Node2 = lstNodes[7], Distance = 5 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[6], Node2 = lstNodes[7], Distance = 2 });
            lstEdges.Add(new DijkstraEdge() { Node1 = lstNodes[7], Node2 = lstNodes[6], Distance = 2 });

            // Esegue l'algoritmo.
            new Dijkstra(lstEdges, lstNodes);

            // Stampa il risultato.
            foreach (var node in lstNodes)
            {
                Console.WriteLine(String.Format("Node: {0}   Definitive: {1}   Distance: {2}   Predecessor: {3}", node.Node, node.Definitive, node.Distance, node.Predecessor));
            }

        }
    }

}
