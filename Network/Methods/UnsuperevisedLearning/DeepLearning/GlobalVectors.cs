using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Algorithms.MachineLearning.RepresentationLearning.NeuralNetwork.Methods.UnsuperevisedLearning.DeepLearning
{
    class GlobalVectors
    {
        //(1) Create word vectors that capture meaning in vector space
        //(2) Takes advantage of global count statistics instead of only local information

        public double[,] GetCoOccurenceMatrix(string input)
        {
            string[] onegrams = ReadAllWords(input);
            int numgram = onegrams.Count()-1;
            double[,] cooccurence = new double[numgram, numgram];

            for (int i = 0; i <= numgram; i++)
            {
                for (int j = 0; j <= numgram; j++)
                {
                    if (input.Contains(onegrams[i] + onegrams[j]) == true||
                        input.Contains(onegrams[j] + onegrams[j]) == true)
                            cooccurence[i, j] += 1;
                        else cooccurence[i, j] += 0; 
                }
            }
            return cooccurence;
        }
        string[] ReadAllWords(string text)
        {
            char[] delimiterChars = { ' ', ',', '.', ':', ';', '\n', '\t' };
            return text.Split(delimiterChars);
        }

    }
}
