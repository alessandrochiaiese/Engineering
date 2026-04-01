using Network.Layers.FeedForward;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Network
{
    public class MultiPerceptron : IEnumerable
    {
        //feedfarward propagation (bias(input, hidden, output=+1)
        //backfarward propagation
        //Schema di Monte Carlo
        //Selection-> Expansion-> Simulation-> BackPropagation

        // Holds list of Sentence
        public List<ptron> percetrons = new List<ptron>() { };
        // Returns the number of values in the collection
        public int Count => percetrons.Count;

        public MultiPerceptron() { }
        public MultiPerceptron(List<ptron> obj)
        {
            this.percetrons = obj;
        }

        // Indexer for SentenceArray created with this[]
        public ptron this[int index]
        {
            get
            {
                try
                {
                    return (ptron)percetrons[index];
                }
                catch (ArgumentOutOfRangeException e)  // CS0168
                {
                    return null;
                }
            }
            set { percetrons.Insert(index, value); }
        }
        // Returns an enumerator that is used to iterate through the collection
        IEnumerator IEnumerable.GetEnumerator() => percetrons.GetEnumerator();
        //AddWord in new instance
        public void Add(ptron obj) => percetrons.Add(obj);

        public static double[] SoftmaxRegression(MultiPerceptron input, int[] bias)
        {
            double[] output = new double[] { };
            for (int i = 0; i <= bias.Count() - 1; i++)
                for (int j = 0; j <= input.Count; j++)
                    output[i] += input[i].xs[j] * input[i].weights[j] + bias[i];
            double[] ys = new double[bias.Count() - 1];
            double sum = 0;
            for (int i = 0; i <= output.Count() - 1; i++)
                sum += Math.Pow(Math.E, output[i]);
            for (int i = 0; i <= output.Count() - 1; i++)
                ys[i] = Math.Pow(Math.E, output[i]) / sum;

            return ys;
        }
    }

}
