using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Statistic.InformationRetrival
{
    public class Util
    {
        #region IO
        string ReadAllText(string path) => File.ReadAllText(path);
        string[] ReadAllLines(string path)
        {
            Console.WriteLine("Read all lines of File\nContents of {0} = ", path);
            string[] lines = System.IO.File.ReadAllLines(path);
            foreach (string line in lines)
                Console.WriteLine("\t" + line);
            return lines;
        }
        void WriteAllLines(string path, string[] lines)
        {
            System.Console.WriteLine("Write all lines in a File");
            System.IO.File.WriteAllLines(path, lines);
        }
        void WriteAllText(string path, string text)
        {
            Console.WriteLine("Write all text in: {0}", path);
            System.IO.File.WriteAllText(path, text);
        }
        void WriteLinesIfContains(string path, string target)
        {
            Console.WriteLine("Write all specific lines that contains a specific word");
            // Write only some strings in an array to a file.
            // The using statement automatically flushes AND CLOSES the stream and calls 
            // IDisposable.Dispose on the stream object.
            // NOTE: do not use FileStream for text files because it writes bytes, but StreamWriter
            // encodes the output as text.
            string[] lines = new string[] { };
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(path))
            {
                foreach (string line in lines)
                {
                    if (!line.Contains(target))
                    {
                        file.WriteLine(line);
                    }
                }
            }
        }
        void Append(string path, string text)
        {
            Console.WriteLine("Append some text on File");
            // Append new text to an existing file.
            // The using statement automatically flushes AND CLOSES the stream and calls 
            // IDisposable.Dispose on the stream object.
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(path, true))
            {
                file.WriteLine(text);
            }
        }
#endregion

        #region Collection
        public string[] ReverseList(string[] texts)
        {
            string[] reverse = new string[] { String.Empty };

            for (int i = texts.Length - 1; i > -1; i--)
            {

                reverse = new string[] { texts[i] };
            }
            return reverse;
        }
        public string Reverse(string text)
        {
            char[] cArray = text.ToCharArray();
            string reverse = String.Empty;
            for (int i = cArray.Length - 1; i > -1; i--)
            {
                reverse += cArray[i];
            }
            return reverse;
        }

        public static string[] ArrayListToArray(ArrayList arraylist)
        {
            string[] array = new string[arraylist.Count];
            for (int i = 0; i < arraylist.Count; i++) array[i] = (string)arraylist[i];
            return array;
        }
        string[] ReadAllPhrase(string text)
        {
            char[] delimiterChars = { ',', '.', ':', ';', '\n', '\t' };
            return text.Split(delimiterChars);
        } static List<string> Get(string text, char[] delimiters)
        {
            List<string> sentences = new List<String>();
            string buffer = null;
            int position = 0;
            int start = 0;
            do
            {
                position = text.IndexOfAny(delimiters, start);
                if (position > 0)
                {
                    buffer += text.Substring(start, position - start + 1);
                    sentences.Add(text.Substring(start, position - start + 1));
                    //sentences.Add(text.Substring(start, position - start ).Trim());
                    //sentences.Add(text[position].ToString());
                    start = position + 1;
                }
            }
            while (position == text.Count());

            sentences.Add(text.Remove(buffer.Length));

            return sentences;
        }
        static string[] SplitSub(string text, char[] delimiters)
        {
            string[] finale = new string[] { };
            string[] rows = text.Split(delimiters);
            foreach (string row in rows)
            {
                foreach (char c in delimiters)
                {
                    if (row.Contains(c))
                    {
                        if (row[0] == c)
                        {
                            finale = new string[] { c.ToString() };
                            finale = new string[] { row.Substring(1) };
                        }
                        if ((row[0] > c) && (c < row[row.Count()]))
                        {
                            finale = new string[] { row.Substring(0, row.IndexOf(c) - 1) };
                            finale = new string[] { c.ToString() };
                            finale = new string[] { row.Substring(row.IndexOf(c) + 1) };
                        }
                        if (row[row.Count()] == c)
                        {
                            finale = new string[] { row.Substring(0, row.Count() - 1) };
                            finale = new string[] { c.ToString() };
                        }
                    }
                    else
                    {
                        finale = new string[] { row };
                    }
                }
            }
            return finale;
        }
        static string[] SplitSub2(string text, char[] delimiters)
        {
            int[] position = new int[] { -1 };
            string[] period = new string[] { };
            for (int i = 0; i <= text.Count(); i++)
                for (int j = 0; j <= delimiters.Count(); i++)
                    if (text[i] == delimiters[j])
                        position = new int[] { i };
            if (position.Count() > 1)
                for (int i = 1; i <= position.Count(); i++)
                    for (int j = 0; j <= text.Count(); j++)
                        if (position[i] == j)
                        {
                            period = new string[] { text.Substring(position[i - 1] + 1, j - (position[i - 1] + 1)) };
                            period = new string[] { text[j].ToString() };
                        }
            return period;
        }
        static string[] RetrieveParts(string text, char[] delimiters)
        {
            string[] parts = text.Split(' ');
            string[] PARTS = new string[] { };
            int j = 0;
            for (int i = 0; i <= parts.Count() - 1; i++)
            {
                foreach (char d in delimiters)
                {
                    if (parts[i].Contains(d))
                    {
                        if ((parts[i].IndexOf(d) >= 1) && (parts[i].IndexOf(d) < parts[i].Count()))
                        {
                            PARTS[j] = parts[i].Substring(0, parts[i].IndexOf(d) - 1);
                            PARTS[j + 1] = parts[i].Substring(parts[i].IndexOf(d), 1);
                            PARTS[j + 2] = parts[i].Substring(parts[i].IndexOf(d) + 1);
                            j = j + 2;
                        }
                        if (parts[i].IndexOf(d) == 0)
                        {
                            PARTS[j] = parts[0].ToString();
                            PARTS[j + 1] = parts[i].Substring(1);
                            j = j + 1;
                        }
                        if (parts[i].IndexOf(d) == parts[i].Count())
                        {
                            PARTS[j] = parts[i].Substring(0, (parts[i].Count() - 1));
                            PARTS[j + 1] = parts[i][parts[i].Count()].ToString();
                            j = j + 1;
                        }
                    }
                    else
                    {
                        PARTS[j] = parts[i];
                    }
                }
                j++;
            }
            return PARTS;
        }
  
        #endregion

        public double[,] PositivePointwiseMutalInformation(double[,] input)
        {
            double[,] output = PointwiseMutalInformation(input);
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Max(output[i, j], 0);
            return output;
        }
        public double[,] PointwiseMutalInformation(double[,] input)
        {
            double[,] output = new double[,] { };

            double[] frwords = new double[] { };
            int card = (int)Math.Sqrt(input.Length - 1);
            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    frwords[i] *= input[i, j];

            for (int i = 0; i <= card; i++)
                for (int j = 0; j <= card; j++)
                    output[i, j] = Math.Log(input[i, j] / (frwords[i] * frwords[j]));

            return output;
        }


        /// <summary>
        /// text.Replace(str1,str2);
        /// </summary>
        /// <param name="text"></param>
        /// <param name="str1"></param>
        /// <param name="str2"></param>
        /// <returns></returns> 
        public string Replace(string text, string str1, string str2) => text.Replace(str1, str2);

        public string Between(string STR, string FirstString, string LastString)
        {
            string FinalString;
            int Pos1 = STR.IndexOf(FirstString) + FirstString.Length;
            int Pos2 = STR.IndexOf(LastString);
            FinalString = STR.Substring(Pos1, Pos2 - Pos1);
            return FinalString;
        }

         }
}
