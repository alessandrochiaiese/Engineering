using System;

namespace Mathematic.Algorithms.Sorting
{
    public class Sorting
    {
        public int[] InsertionSort(int[] dati)
        {
            int j;
            int k;
            bool fuori = false;

            // i è l'indice dell'elemento che viene considerato.
            for (int i = 1; i < dati.Length; i++)
            {
                k = dati[i];
                j = i;
                fuori = false;
                while (dati[j - 1] > k && !fuori)
                {
                    dati[j] = dati[j - 1];
                    j--;
                    if (j == 0)
                    {
                        fuori = true;
                        j++;
                    }
                }
                if (fuori)
                {
                    dati[j - 1] = k;
                }
                else
                {
                    dati[j] = k;
                }
            }
            return dati;
        }

        public int[] ShellSort(int[] dati)
        {
            int j;
            int k;
            int h;   // Passo.
            bool fuori = false;

            // Calcolo del passo iniziale.
            h = 1;
            while (h <= dati.Length)
                h = 3 * h + 1;
            h = h / 3;
            while (h >= 1)
            {
                // Questo è l'Insertion Sort con passo 'h'.
                for (int i = h; i < dati.Length; i++)
                {
                    k = dati[i];
                    j = i;
                    fuori = false;
                    while (dati[j - h] > k && !fuori)
                    {
                        dati[j] = dati[j - h];
                        j -= h; ;
                        if (j <= h)
                        {
                            fuori = true;
                            j += h;
                        }
                    }
                    if (fuori)
                    {
                        dati[j - h] = k;
                    }
                    else
                    {
                        dati[j] = k;
                    }
                }
                h = h / 3;
            }
            return dati;
        }
    }
    class SortingTest: Sorting
    {
        public int[] dati = new int[] { 45, 9, 81, 27, 18, 90, 63, 36, 54, 72 };
        SortingTest()
        {

        }
        public void InsertionSortTest()
        {
            int[] dati = InsertionSort(this.dati);
            for (int i = 0; i < dati.Length; i++)
                Console.WriteLine(dati[i].ToString());
        }
        public void shellSortTest()
        {
            int[] dati = ShellSort(this.dati);
            for (int i = 0; i < dati.Length; i++)
                Console.WriteLine(dati[i].ToString());
        }
    }
}
