using Seq2SeqLearn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleTranslator
{
    public partial class SimpleTranslator 
    {
        public SimpleTranslator()
        {

        }

        AttentionSeq2Seq ss;
        Thread mainThread;

        string siteration;
        string scost;
        string stime;
        public bool IsTraining { get; private set; }
        public bool StopTraining { get; private set; }
        public string translation { get; private set; }
         
        public void Progress(CostEventArg cost)
        {
            siteration = cost.Iteration.ToString(); 
            scost = cost.Cost.ToString();
            stime = DateTime.Now.ToLongTimeString();
        }

        private void Train()
        { 
            IsTraining = false;
            StopTraining = true;
            stime = DateTime.Now.ToLongTimeString();
            ss.Train(300);

            ss.Save(); 
        }

        private void Load()
        {
            IsTraining = true; 
            ss.Load();
        }

        private void Stop()
        {
            if (mainThread != null)
                mainThread.Abort();
            ss.Save(); 
            StopTraining = false;
            IsTraining = true;
        }

        private void Predict()
        {
            var pred = ss.Predict(translation.ToLower().Trim().Split(' ').ToList());
            translation="";
             
            int i = 0;
            foreach (var item in pred)
            {
                translation += item + " ";
                 
                i++;
            }
        }

        private void Create()
        {


            var data_sents_raw1 = File.ReadAllLines("en.txt");
            var data_sents_raw2 = File.ReadAllLines("ar.txt");

            List<List<string>> input = new List<List<string>>();
            List<List<string>> output = new List<List<string>>();
            for (int i = 0; i < data_sents_raw1.Length; i++)
            {
                input.Add(data_sents_raw1[i].ToLower().Trim().Split(' ').ToList());
                output.Add(data_sents_raw2[i].ToLower().Trim().Split(' ').ToList());
            }


            ss = new AttentionSeq2Seq(64, 32, 1, input, output, true);

            this.IsTraining= true; 
        }
    }
}
