using Language.NaturalProcessingLanguage.Processing;
using PatternRecognition;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


namespace Statistic.InformationRetrival
{


    public class TermVector
    {
        public static float ComputeCosineSimilarity(float[] vector1, float[] vector2)
        {
            if (vector1.Length != vector2.Length)
                throw new Exception("DIFER LENGTH");


            float denom = (VectorLength(vector1) * VectorLength(vector2));
            if (denom == 0F)
                return 0F;
            else
                return (InnerProduct(vector1, vector2) / denom);

        }

        public static float InnerProduct(float[] vector1, float[] vector2)
        {

            if (vector1.Length != vector2.Length)
                throw new Exception("DIFFER LENGTH ARE NOT ALLOWED");


            float result = 0F;
            for (int i = 0; i < vector1.Length; i++)
                result += vector1[i] * vector2[i];

            return result;
        }

        public static float VectorLength(float[] vector)
        {
            float sum = 0.0F;
            for (int i = 0; i < vector.Length; i++)
                sum = sum + (vector[i] * vector[i]);

            return (float)Math.Sqrt(sum);
        }

    }
    
    public class TermFrequency
    {
        string text;
        string[] words;
        public int[] counting = new int[] { };
        public double[] frnatural = new double[] { };
        public double[] frlogarithm = new double[] { };
        public double[] fraugmented = new double[] { };
        public bool[] frboolean = new bool[] { };
        public double[] frlogave = new double[] { };
        //public Dictionary<string, int> counting = new Dictionary<string, int>();
        //public Dictionary<string, double> frnatural = new Dictionary<string, double>();
        //public Dictionary<string, double> frlogarithm = new Dictionary<string, double>();
        //public Dictionary<string, double> fraugmented = new Dictionary<string, double>();
        //public Dictionary<string, bool> frboolean = new Dictionary<string, bool>();
        //public Dictionary<string, double> frlogave = new Dictionary<string, double>();
        //public static string stpwrd = "ad,al,allo,ai,agli,all,agl,alla,alle,con,col,coi,da,dal,dallo,dai,dagli,dall,dagl,dalla,dalle,di,del,dello,dei,degli,dell,degl,della,delle,in,nel,nello,nei,negli,nell,negl,nella,nelle,su,sul,sullo,sui,sugli,sull,sugl,sulla,sulle,per,tra,contro,io,tu,lui,lei,noi,voi,loro,mio,mia,miei,mie,tuo,tua,tuoi,tue,suo,sua,suoi,sue,nostro,nostra,nostri,nostre,vostro,vostra,vostri,vostre,mi,ti,ci,vi,lo,la,li,le,gli,ne,il,un,uno,una,ma,ed,se,perché,anche,come,dov,dove,che,chi,cui,non,più,quale,quanto,quanti,quanta,quante,quello,quelli,quella,quelle,questo,questi,questa,queste,si,tutto,tutti,a,c,e,i,l,o,ho,hai,ha,abbiamo,avete,hanno,abbia,abbiate,abbiano,avrò,avrai,avrà,avremo,avrete,avranno,avrei,avresti,avrebbe,avremmo,avreste,avrebbero,avevo,avevi,aveva,avevamo,avevate,avevano,ebbi,avesti,ebbe,avemmoaveste,ebbero,avessi,avesse,avessimo,avessero,avendo,avuto,avuta,avuti,avute,sono,sei,è,siamo,siete,sia,siate,siano,sarò,sarai,sarà,saremo,sarete,saranno,sarei,saresti,sarebbe,saremmo,sareste,sarebbero,ero,eri,era,eravamo,eravate,erano,fui,fosti,fu,fummo,foste,furono,fossi,fosse,fossimo,fossero,essendo,faccio,fai,facciamo,fanno,faccia,facciate,facciano,farò,farai,farà,faremo,farete,faranno,farei,faresti,farebbe,faremmo,fareste,farebbero,facevo,facevi,faceva,facevamo,facevate,facevano,feci,facesti,fece,facemmo,faceste,fecero,facessi,facesse,facessimo,facessero,facendo,sto,stai,sta,stiamo,stanno,stia,stiate,stiano,starò,starai,starà,staremo,starete,staranno,starei,staresti,starebbe,staremmo,stareste,starebbero,stavo,stavi,stava,stavamo,stavate,stavano,stetti,stesti,stette,stemmo,steste,stettero,stessi,stesse,stessimo,stessero,stando";
        public static string[] stopword = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt");

        public TermFrequency()
        { }
        public TermFrequency(string text)
        {
            List<string> sequence = new List<string>();
            sequence = RegularExpressionsExtension.GetOnlyWord(text);
            //words = sequence.ToArray();
            words = RemoveAll(sequence.ToArray());
            words = words.Distinct().OrderBy(x => x).ToArray();
            for (int i = 0; i <= words.Count() - 1; i++)
            {
                int coun = 0;
                for (int j = 0; j <= sequence.Count() - 1; j++)
                    if (words[i] == sequence[j])
                        coun++;
                //Console.WriteLine("{0} {1}", words[i], coun);
                //counting.Add(words[i], coun);
                counting[i] = coun;
            }
            frnatural = GetFrequencyNatural(counting);
            frlogarithm = GetFrequencyLogarithm(frnatural);
            fraugmented = GetFrequencyAugmented(frnatural);
            frboolean = GetFrequencyBoolean(frnatural);
            frlogave = GetFrequencyLogAve(frnatural);

            frnatural = GetFrequencyNatural(counting);
            frlogarithm = GetFrequencyLogarithm(frnatural);
            fraugmented = GetFrequencyAugmented(frnatural);
            frboolean = GetFrequencyBoolean(frnatural);
            frlogave = GetFrequencyLogAve(frnatural);
        }
        public bool IsStopWord(string word)
        {
            string[] stopword = File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\StopWord.txt");
            if (stopword.Contains(word) == true) return true;
            else return false;
        }

        string[] RemoveAll(string[] all) => all.Where(x => IsStopWord(x) == false).ToArray();
        string Replaces(string txt, char[] cs, char iin)
        {
            foreach (char c in cs)
                txt = txt.Replace(c, iin);

            return txt;
        }

        public Dictionary<string, double> GetFrequencyNatural(Dictionary<string, int> wordcounting)
        {
            Dictionary<string, double> wordfrequency = new Dictionary<string, double>();
            double sum = 0;
            foreach (KeyValuePair<string, int> s in wordcounting)
                sum += s.Value;
            foreach (KeyValuePair<string, int> s in wordcounting)
                wordfrequency.Add(s.Key, s.Value / sum);

            return wordfrequency;
        }
        public Dictionary<string, double> GetFrequencyLogarithm(Dictionary<string, double> wordfrequencynatural)
        {
            Dictionary<string, double> wordfrequencylogarithm = new Dictionary<string, double>();
            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                wordfrequencylogarithm.Add(ro.Key, (1 + Math.Log(ro.Value)));
            return wordfrequencylogarithm;
        }
        public Dictionary<string, double> GetFrequencyAugmented(Dictionary<string, double> wordfrequencynatural)
        {
            Dictionary<string, double> wordfrequencyaugmented = new Dictionary<string, double>();
            double maxtf = 0;

            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                if (ro.Value > maxtf) maxtf = ro.Value;

            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                wordfrequencyaugmented.Add(ro.Key, (double)0.5 + ((0.5 * ro.Value) / (maxtf)));

            return wordfrequencyaugmented;
        }
        public Dictionary<string, bool> GetFrequencyBoolean(Dictionary<string, double> wordfrequencynatural)
        {
            Dictionary<string, bool> wordfrequencyboolean = new Dictionary<string, bool>();
            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                if (ro.Value > 0)
                    wordfrequencyboolean.Add(ro.Key, true);
                else
                    wordfrequencyboolean.Add(ro.Key, false);

            return wordfrequencyboolean;
        }
        public Dictionary<string, double> GetFrequencyLogAve(Dictionary<string, double> wordfrequencynatural)
        {
            Dictionary<string, double> wordfrequencylogave = new Dictionary<string, double>();
            double sum = 0;
            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                sum += ro.Value;
            double avg = sum / wordfrequencynatural.Count();
            foreach (KeyValuePair<string, double> ro in wordfrequencynatural)
                wordfrequencylogave.Add(ro.Key, ((1 + Math.Log(ro.Value)) / (1 + Math.Log(avg))));

            return wordfrequencylogave;
        }


        public int[] GetWordCountin(string[] wdoc)
        {
            int[] counting = new int[] { };
            foreach (string s in wdoc)
                counting = new int[] { CountOccourance(text, s) };

            return counting;
        }
        public double[] GetFrequencyNatural(int[] counting)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (int s in counting)
                sum += s;
            foreach (int s in counting)
                fr = new double[] { s / sum };

            return fr;
        }
        public double[] GetFrequencyLogarithm(double[] frnatural)
        {
            double[] fr = new double[] { };
            foreach (double ro in frnatural)
                fr = new double[] { 1 + Math.Log(ro) };
                //fr = new double[] { Math.Log(ro + 1) };
            return fr;
        }
        public double[] GetFrequencyAugmented(double[] frnatural)
        {
            double[] fr = new double[] { };
            //double maxtf = 0;
            //foreach (double ro in frnatural) if (ro > maxtf) maxtf = ro;

            foreach (double ro in frnatural)
                fr = new double[] { 0.5 + ((0.5 * ro) / frnatural.Max()) };
                //fr = new double[] { 0.5 + ((0.5 * ro) / (maxtf)) };

            return fr;
        }
        public bool[] GetFrequencyBoolean(double[] frnatural)
        {
            bool[] fr = new bool[] { };
            foreach (double ro in frnatural)
                if (ro > 0)
                    fr = new bool[] { true };
                else
                    fr = new bool[] { false };

            return fr;
        }
        public double[] GetFrequencyLogAve(double[] frnatural)
        {
            double[] fr = new double[] { };
            double sum = 0;
            foreach (double ro in frnatural)
                sum += ro;
            double avg = sum / frnatural.Count();
            foreach (double ro in frnatural)
                fr = new double[] { ((1 + Math.Log(ro)) / (1 + Math.Log(avg))) };

            return fr;
        }

        public void ShowFrequency(double[] frequency)
        {
            for (int i = 0; i <= frequency.Count() - 1; i++)
                Console.WriteLine("{0} {1}", words[i], frequency[i]);
        }

        static Int32 CountOccourance(string input, string find)
        {
            string s2 = input.Replace(find, "");
            return (input.Length - s2.Length) / find.Length;
        }
        public static int CheckOccurrences(string str1, string pattern)
        {
            int count = 0;
            int a = 0;

            while ((a = str1.IndexOf(pattern, a)) != -1)
            {
                a += pattern.Length;
                count++;
            }
            return count;
        }

    }

}
