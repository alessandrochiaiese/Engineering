using System;
using System.Collections.Generic;

namespace Mathematic.Graphical
{
    //   A   B     C    D    E
    //A  0   8   +inf  +inf  9
    //B  7   0   +inf   5  +inf
    //C  6   +inf  0  +inf +inf   
    //D +inf +inf  4    0   3
    //E +inf +inf  5  +inf  0
    // 
    // +inf= +infinito = il collegamento non esiste
    // 0 = il collegamento con se stesso
    //
    public class FloydWarshall
    {
        public FloydWarshall(int[,] dati, int[,] pred)
        {
            int dim = dati.GetLength(0);

            for (int k = 0; k < dim; k++)
            {
                for (int i = 0; i < dim; i++)
                {
                    for (int j = 0; j < dim; j++)
                    {
                        if (dati[i, k] != Int32.MaxValue && dati[k, j] != Int32.MaxValue)
                        {
                            if (dati[i, j] > dati[i, k] + dati[k, j])
                            {
                                dati[i, j] = dati[i, k] + dati[k, j];
                                pred[i, j] = pred[k, j];
                            }
                        }
                    }
                }
            }
        }
        void Get_Example()
        {

            // Matrice delle distanze
            int[,] dist = new int[5, 5];

            // Matrice dei predecessori
            int[,] pred = new int[5, 5];

            // Inizializza la matrice delle distanze
            dist[0, 0] = 0; dist[0, 1] = 8; dist[0, 2] = Int32.MaxValue;
            dist[0, 3] = Int32.MaxValue; dist[0, 4] = 9;
            dist[1, 0] = 7; dist[1, 1] = 0; dist[1, 2] = Int32.MaxValue;
            dist[1, 3] = 5; dist[1, 4] = Int32.MaxValue;
            dist[2, 0] = 6; dist[2, 1] = Int32.MaxValue; dist[2, 2] = 0;
            dist[2, 3] = Int32.MaxValue; dist[2, 4] = Int32.MaxValue;
            dist[3, 0] = Int32.MaxValue; dist[3, 1] = Int32.MaxValue; dist[3, 2] = 4;
            dist[3, 3] = 0; dist[3, 4] = 3;
            dist[4, 0] = Int32.MaxValue; dist[4, 1] = Int32.MaxValue; dist[4, 2] = 5;
            dist[4, 3] = Int32.MaxValue; dist[4, 4] = 0;

            // Inizializza la matrice dei predecessori
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    pred[i, j] = i;
                }
            }

            // Esegue l'algoritmo
            new FloydWarshall(dist, pred);

            // Mostra la matrice delle distanze
            Console.WriteLine("Matrice distanze:");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write(dist[i, j] + "\t");
                }
                Console.WriteLine();
            }

            // Mostra la matrice dei predecessori
            Console.WriteLine("Matrice predecessori:");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write(pred[i, j] + "\t");
                }
                Console.WriteLine();
            }

            // Esempio di ricostruzione di un percorso
            // Da E (indice 4) a B (indice 1)
            List<string> nodi = new List<string>() { "A", "B", "C", "D", "E" };
            int ii = 4;
            int jj = 1;
            Console.WriteLine("Percorso inverso da {0} a {1}:", nodi[ii], nodi[jj]);
            Console.Write(nodi[jj] + "\t");   // Ultimo
            while (pred[ii, jj] != ii)
            {
                Console.Write(nodi[pred[ii, jj]] + "\t");
                jj = pred[ii, jj];
            }
            Console.Write(nodi[ii] + "\t");   // Primo


            //L’output in Console è la matrice di output:

            //Matrice distanze:
            //0   8   14  13  9
            //7   0   9   5   8
            //6   14  0   19  15
            //10  18  4   0   3
            //11  19  5   24  0
            //Matrice predecessori:
            //0   0   4   1   0
            //1   1   3   1   3
            //2   0   2   1   0
            //2   0   3   3   3
            //2   0   4   1   4
            //Percorso inverso da E a B:
            //B A   C E
        }
    }

}
