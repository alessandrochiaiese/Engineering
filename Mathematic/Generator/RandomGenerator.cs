using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mathematic.Generator
{
    [Serializable]
    public class RandomGenerator
    {

        public bool Return_V { get; set; }
        public double V_Val { get; set; }

        private Random random = new Random(3);
        public double GaussRandom()
        {
            if (Return_V)
            {
                Return_V = false;
                return V_Val;
            }
            var u = 2 * random.NextDouble() - 1;
            var v = 2 * random.NextDouble() - 1;
            var r = (u * u) + (v * v);

            if (r == 0 || r > 1) return GaussRandom();
            var c = Math.Sqrt(-2 * Math.Log(r) / r);
            V_Val = v * c;
            Return_V = true;
            return u * c;
        }

        public double FloatRandom(double a, double b) => random.NextDouble() * (b - a) + a;

        public double IntegarRandom(double a, double b) => Math.Floor(random.NextDouble() * (b - a) + a);

        public double NormalRandom(double mu, double std) => mu + GaussRandom() * std;


        // Generate a random number between two numbers  
        public int RandomNumber(int min, int max) => random.Next(min, max);

        // Generate a random string with a given size  
        public string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }

        // Generate a random password  
        public string RandomPassword()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(4, true));
            builder.Append(RandomNumber(1000, 9999));
            builder.Append(RandomString(2, false));
            return builder.ToString();
        }
    }

}
