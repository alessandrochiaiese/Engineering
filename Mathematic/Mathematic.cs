using System;

namespace Mathematic
{
    public class Mathematic
    {
        /*
        public static int Fattoriale(int number)
        {
            if (number < 0)
                return 0;
            else if (number <= 1)
                return 1;
            else
            {
                int prod = 1;
                for (int i = 2; i <= number; i++)
                {
                    prod *= i;
                }
                return prod;
            }
        }
        */
        public int[] Fattorizzazione(int number, bool completa)
        {
            // Restituisce tutti i fattori del numero dato.
            //    Parametro 'completa' = true, ogni fattore è restituito 
            //                           tante volte quante volte compare nella fattorizzazione
            //                         = false, ogni fattore è restituito una sola volta
            int[] ret = new int[0];

            if (number < 2)
                return ret;

            // Si calcolano tutti i numeri primi che possono dividere 'number'
            int[] primi = PrimeNumber.ElencoPrimi(Convert.ToInt32(Math.Sqrt(number)));

            for (int i = 0; i < primi.Length; i++)
            {
                if (number % primi[i] == 0)
                {
                    // primi[i] è un fattore
                    if (completa || (!completa && ret.Length == 0)
                                 || (!completa && ret.Length > 0 && ret[ret.Length - 1] != primi[i]))
                    {
                        Array.Resize(ref ret, ret.Length + 1);
                        ret[ret.Length - 1] = primi[i];
                    }
                    number /= primi[i];
                    if (number == 1)
                        break;
                    // Si riprova con lo stesso divisore
                    i--;
                }
            }
            // Si aggiunge l'ultimo fattore rimasto
            if (number != 1)
            {
                if (completa || (!completa && ret.Length == 0)
                             || (!completa && ret.Length > 0 && ret[ret.Length - 1] != number))
                {
                    Array.Resize(ref ret, ret.Length + 1);
                    ret[ret.Length - 1] = number;
                }
            }

            return ret;
        }
        void Fattorizzazione_Example()
        {
            for (int i = 0; i < 101; i++)
            {
                Console.WriteLine("Fattori di " + i + ": ");

                int[] f1 = Fattorizzazione(i, true);
                for (int j = 0; j < f1.Length; j++)
                {
                    Console.Write(f1[j].ToString() + " ");
                }
                Console.WriteLine("");

                int[] f2 = Fattorizzazione(i, false);
                for (int j = 0; j < f2.Length; j++)
                {
                    Console.Write(f2[j].ToString() + " ");
                }
                Console.WriteLine("");
            }
        }

        // Massimo Comun Divisore
        public int gcd(int a, int b)
        {
            int resto;
            while (b != 0)
            {
                resto = a % b;
                a = b;
                b = resto;
            }
            return a;
        }
        // Function comparing all LCM pairs 
        int maxLcmOfPairs(int[] arr, int n)
        {
            // To store the highest LCM 
            int maxLCM = -1;

            // To generate all pairs from array 
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {

                    // Find LCM of the pair 
                    // Update the maxLCM if this is 
                    // greater than its existing value 
                    maxLCM = Math.Max(maxLCM, (arr[i] * arr[j])/ gcd(arr[i], arr[j]));
                }
            }

            // Return the highest value of LCM 
            return maxLCM;
        }

    }

}
