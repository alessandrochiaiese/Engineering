using System;
using System.Collections.Generic;
using System.Linq;

namespace Mathematic.Graphical
{
    //  A  B C D  E  F  G H  J
    //A 0  0 9 9 11 11 10 9 10
    //B 0  0 8 0  0  0  0 0  7
    //C 9  8 0 0  0  0  0 0  7
    //D 9  0 0 0  8  0  0 0  0
    //E11  0 0 8  0  0 12 0  0 
    //F11  0 0 0  0  0 12 0  
    //G...
    //H
    //I
    //J
    public class Kruskal
    {
        public class KruskalEdge
        {
            public int Node1 { get; set; }
            public int Node2 { get; set; }
            public int Value { get; set; }
            public bool Selected { get; set; }
        }

        public Kruskal(List<KruskalEdge> list)
        {
            // Ordinamento della lista degli archi
            list = list.OrderBy(p => p.Value).ToList();

            // Definizione dove tenere i percorsi connessi
            List<List<int>> nodi = new List<List<int>>();

            // Qua inizia l'algoritmo, si analizza un arco per volta
            for (int i = 0; i < list.Count; i++)
            {
                int nodo1 = list[i].Node1;
                int nodo2 = list[i].Node2;

                // Se cerca se il nodo1 è in una delle liste dei nodi (altrimenti -1)
                int indexNodo1 = -1;
                for (int j = 0; j < nodi.Count; j++)
                {
                    if (nodi[j].Contains(nodo1))
                    {
                        indexNodo1 = j;
                        break;
                    }
                }

                // Se cerca se il nodo2 è in una delle liste dei nodi (altrimenti -1)
                int indexNodo2 = -1;
                for (int j = 0; j < nodi.Count; j++)
                {
                    if (nodi[j].Contains(nodo2))
                    {
                        indexNodo2 = j;
                        break;
                    }
                }

                if (indexNodo1 == -1 && indexNodo2 == -1)
                {
                    // È un nuovo segmento da aggiungere
                    nodi.Add(new List<int> { nodo1, nodo2 });
                    list[i].Selected = true;
                }
                else if (indexNodo1 != -1 && indexNodo2 == -1)
                {
                    // Nodo1 è presente, Nodo2 non è presente: si aggiunge Nodo2
                    nodi[indexNodo1].Add(nodo2);
                    list[i].Selected = true;
                }
                else if (indexNodo1 == -1 && indexNodo2 != -1)
                {
                    // Nodo2 è presente, Nodo1 non è presente: si aggiunge Nodo1
                    nodi[indexNodo2].Add(nodo1);
                    list[i].Selected = true;
                }
                else if (indexNodo1 == indexNodo2)
                {
                    // Nodo1 e Nodo2 sono presenti nella stessa lista: si formerebbe un circuito chiuso, non si aggiunge
                }
                else
                {
                    // Nodo1 e Nodo2 sono presenti in liste diverse: si uniscono le due liste
                    while (nodi[indexNodo2].Count > 0)
                    {
                        nodi[indexNodo1].Add(nodi[indexNodo2][0]);
                        nodi[indexNodo2].RemoveAt(0);
                    }
                    nodi.RemoveAt(indexNodo2);
                    list[i].Selected = true;
                }
            }
        }

        void Get_Example()
        {

            // Preparazione lista degli archi
            List<KruskalEdge> list = new List<KruskalEdge>();
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 2, Value = 9, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 3, Value = 9, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 4, Value = 11, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 5, Value = 11, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 6, Value = 10, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 7, Value = 9, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 0, Node2 = 8, Value = 10, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 1, Node2 = 2, Value = 8, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 1, Node2 = 8, Value = 7, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 2, Node2 = 8, Value = 6, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 3, Node2 = 4, Value = 8, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 4, Node2 = 6, Value = 12, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 5, Node2 = 6, Value = 12, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 6, Node2 = 7, Value = 13, Selected = false });
            list.Add(new KruskalEdge() { Node1 = 7, Node2 = 8, Value = 8, Selected = false });

            // Esegue l'algoritmo
            new Kruskal(list);

            // In Console, l'elenco degli archi dell'albero minimo
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Selected)
                {
                    Console.WriteLine("Arco da nodo {0} a nodo {1}, valore {2}.", list[i].Node1, list[i].Node2, list[i].Value);
                }
            }
            //             Output.

            //Arco da nodo 0 a nodo 2, valore 9.
            //Arco da nodo 0 a nodo 3, valore 9.
            //Arco da nodo 0 a nodo 5, valore 11.
            //Arco da nodo 0 a nodo 6, valore 10.
            //Arco da nodo 1 a nodo 8, valore 7.
            //Arco da nodo 2 a nodo 8, valore 6.
            //Arco da nodo 3 a nodo 4, valore 8.
            //Arco da nodo 7 a nodo 8, valore 8.

        }
    }
}
