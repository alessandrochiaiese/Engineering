using System;

namespace Mathematic
{
    public static class PrimeNumber
    {
        public static bool IsPrime(int number)
        {
            for (int i = 2; i <= Math.Sqrt(number); ++i)
                if (number % i == 0) return false;
            return true;
        }
        public static int[] ElencoPrimi(int maxNumber)
        {
            // Array di boolean di supporto: num[i] = true se i è primo
            bool[] num = new bool[maxNumber + 1];

            // Si inizializza l'array
            for (int i = 2; i < num.Length; i++)
            {
                num[i] = true;
            }

            // Qua c'è il Crivello di Eratostene
            int index = 2;
            while (index < num.Length)
            {
                // Si eliminano tutti i multipli di i
                int j = 2 * index;
                while (j < num.Length)
                {
                    num[j] = false;
                    j += index;
                }
                // Si procede fino al successivo elemento di num[] che è true
                index++;
                while (index < num.Length)
                {
                    if (num[index])
                        break;
                    index++;
                }
            }

            // Si prepara l'array di ritorno
            int[] ret = new int[0];   // è l'array di ritorno

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i])
                {
                    // Se i è primo, lo si aggiunge all'array di ritorno
                    Array.Resize(ref ret, ret.Length + 1);
                    ret[ret.Length - 1] = i;
                }
            }

            return ret;
        }

        public static bool IsNumberPrime()
        {
            bool result = false;
            int num1;

            Console.WriteLine("Accept number:");
            num1 = Convert.ToInt32(Console.ReadLine());
            if (num1 == 0 || num1 == 1)
            {
                Console.WriteLine(num1 + " is not prime number");
                Console.ReadLine();
            }
            else
            {
                for (int a = 2; a <= num1 / 2; a++)
                {
                    if (num1 % a == 0)
                    {
                        Console.WriteLine(num1 + " is not prime number");

                    }

                }
                Console.WriteLine(num1 + " is a prime number");
                Console.ReadLine();
                result = true;
            }
            return result;
        }
        //Operation to execute for prime number
        //Find it
        //Save it
        //Save Addition between operand: assolute (ref: max number prime) and relative (ref: between max number prime and next)
        //Determine more Pigreco number
        public static double PiGreco()
        {
            // Find value of pi using 
            // acos() function 
            return 2 * Math.Acos(0.0);
        }
    }

}
