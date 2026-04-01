using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Mathematic
{
    public static class Parsing
    {
        #region Mathematic
        //Get members and simbol between them
        public static string[] GetMembersExpression(string expression, out char  simbol)
        {
            simbol = '?';
            string[] members = new string[2];
            if (expression.Contains('=') == true) simbol = '=';
            else if (expression.Contains('<') == true) simbol = '<';
            else if (expression.Contains('>') == true) simbol = '>';

            if (simbol != '?')
            {
                members[0] = expression;
                members[1] = "0";
            }
            else
                members = expression.Split(simbol);

            return members;
        }
        //Get balanced string of parethesis
        public static string EncodeParethesiesExpression(string expression)
        {

            expression = expression.Trim();
            if(expression[0] != '-')
                expression = "+" + expression;
            expression = " " + expression;
            string ex = null;
            int op = 0;
            for (int i = 0; i <= expression.Count() - 1; i++)
            {
                if (expression[i] == '(') op += 1;
                else if (expression[i] == ')') op -= 1;

                if (op != 0) ex += '1';
                else if (op == 0) ex += '0';
            }
            return ex;
        }
        //Get terms on first level
        public static string[] GetTermsExpression(string expression)
        {
            string ex = EncodeParethesiesExpression(expression);

            List<string> ext = new List<string>() { };
            string sex = ex.Replace("01", "0,1").Replace("10", "1,0");
            ext = sex.Split(",".ToArray()).ToList();

            foreach (string s in ext)
                Console.WriteLine(s);

            List<string> terms = new List<string>() { };

            foreach (string e in ext)
            {
                string buff = expression.Substring(0, e.Count() - 1);
                if (buff[0] != '(')
                    buff = buff
                        .Replace("+", " +")
                        .Replace("-", " -")
                        .Replace("*", " * ")
                        .Replace("/", " / ");
                terms.Add(buff);
                expression = expression.Substring(e.Count());
            }
            foreach (string s in terms)
                Console.WriteLine(s);

            return string.Join("", terms).Split(' ').ToArray();
        }
        #endregion
        public static string unionlists(List<string> lists)
        {
            string row = "";
            foreach (string l in lists)
                row += l;
            return row;
        }

        public static bool CointainsChars(string expression, string alphabet)
        {
            bool truth= false;

            int i = 0;
            do {
                if (alphabet.Contains(expression[i]) == true)
                    truth = true;
                i++;
            } while (i<=alphabet.Count()-1 || truth==false);
            return truth;
        }
    }
    partial class Term : IEnumerable
    {
        // Holds list of Nodes
        private List<Term> TermList = new List<Term>();

        public Term(List<Term> TermList) => this.TermList = TermList;

        //string exen = null; //expression encoding

        // Indexer for Node Farm created with this[]
        public Term this[int index]
        {
            get
            {
                try
                {
                    return (Term)TermList[index];
                }
                catch (ArgumentOutOfRangeException e)  // CS0168
                {
                    return null;
                }
            }
            set { TermList.Insert(index, value); }
        }

        // Returns the number of values in the 
        // collection
        public int Count => TermList.Count;

        // Returns an enumerator that is used to 
        // iterate through the collection
        IEnumerator IEnumerable.GetEnumerator() => TermList.GetEnumerator();
    }
    enum type
    {
        costant,
        function
    }
    partial class Term
    {
        string alphabets_upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string alphabets_lower = "abcdefghijklmnopqrstuvwxyz";
        string numbers = "0123456789";
        string dipendence = "*/";
        string indipendence = "+-";
        string parenthesies = "()";

        string expression { get; set; }
        type type { get; set; }
        string[] s_terms { get; set; }
        int n_terms { get; set; } //sterms
        Term[] t_terms { get; set; } //sterms//coniviene la lista per poter fare la somma die elementi nella lista
        Term()
        {
            this.expression = null;
            this.s_terms = null;
            this.n_terms = 0;
            this.t_terms = null;
        }
        Term(string expression)
        {

            //non va
            if (IsMathematicalExpression(expression) == true)
            {
                this.expression = expression;
                this.type = type.function;
                
                s_terms = Parsing.GetTermsExpression(expression);
                n_terms = s_terms.Count()-1;
                t_terms = new Term[n_terms];
                if (n_terms > 1)
                    Add(s_terms);
                else t_terms[0] = new Term(s_terms[0]);
            }
                 
        }

        private void Add(string[] sterms)
        {
            //non va
            for (int i = 0; i <= n_terms; i++)
            {
                t_terms[i] = new Term(s_terms[i]);
                if (IsConstant(s_terms[i]) == true)
                    t_terms[i].type = type.costant;
                else if (IsInParenthesies(s_terms[i]) == true)
                    t_terms[i].type = type.function;
            }
        }

        private bool IsMathematicalExpression(string expression)
        {
            return Parsing.CointainsChars(
                            expression,
                            Parsing.unionlists(
                            new List<string>() { alphabets_lower, alphabets_lower, numbers, dipendence, indipendence, parenthesies }
                            )
                            );
        }
        private bool IsFunction(string expression)
        {
            return Parsing.CointainsChars(
                            expression.Substring(0, expression.IndexOf('(')),
                            Parsing.unionlists(
                            new List<string>() { alphabets_lower, alphabets_lower, indipendence, "_" }
                            )
                            );
        }
        private bool IsConstant(string expression)
        {
            return Parsing.CointainsChars(
                            expression.Substring(0, expression.IndexOf('(')),
                            Parsing.unionlists(
                            new List<string>() { numbers, indipendence }
                            )
                            );
        }
        private bool IsInParenthesies(string expression)
        {
            if (expression[1] == '(' && expression[expression.Length] == ')' && expression.Length > 2)
                return true;
            else return false;
        }


    }
    /*
    partial class Term 
    {
        string alphabets_upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string alphabets_lower = "abcdefghijklmnopqrstuvwxyz";
        string numbers = "0123456789";
        string dipendence = "\*\/";
        string indipendence = "+-";
        string parenthesies = "()";

        bool IsExpression;
        bool IsFunction;
        bool IsVariable;

        bool IsTensor;
        bool IsMatrix;//Maiusc A = {+-1.2,,;,,;,,}
        bool IsVector;// {+-1.2,,,,}
        bool IsScalar;//+-1.2

        bool IsDipendence;
        bool IsIndipendence;

        string expression;
        double valor;
        string[] sterms;
        Term[] tterms;

        public Term()
        {
            expression = "";
            IsExpression = false;
            IsFunction = false;
            IsVariable = false;

            IsTensor = false;
            IsMatrix = false;
            IsVector = false;
            IsScalar = false;

            IsDipendence = false;
            IsIndipendence = false;

            sterms = null;
        }
        public Term(string term)
        {
            expression = term;
            new Term();
            if ("()".Contains(term) == true)
                IsExpression = true;
            else if (indipendence.Contains(term[0]) == true && IsA(alphabets_lower, term.Substring(1, term.IndexOf('('))) == true)
                IsFunction = true;
            else if (indipendence.Contains(term[0]) == true && IsA(alphabets_lower, term.Substring(1)) == true)
                IsVariable = true;
            else if (indipendence.Contains(term[0]) == true && IsA(alphabets_upper, term.Substring(1)) == true)
                IsMatrix = true;
            else if (indipendence.Contains(term[0]) == true && IsA(numbers, term.Substring(1, term.IndexOf('.'))) == true
                 && IsA(numbers, term.Substring(term.IndexOf('.') + 1)) == true)
                IsScalar = true;
            else if (dipendence.Contains(term[0]) == true)
                IsDipendence = true;

            sterms = GetTopLevel(term);
            tterms = Convert(term);
        }
        static Term[] Convert(string exp)
        {
            string[] sterms = GetTopLevel(exp);
            int lterms = sterms.Length - 1;
            Term[] t = new Term[lterms];
            for (int i = 0; i <= lterms; i++)
            {
                if ("()".Contains(sterms[i]) == true && sterms[i].Length - sterms[i].Replace("+", "").Length > 1)
                    t[i].tterms = Convert(sterms[i]);
                else t[i] = new Term(sterms[i]);
            }
            return t;
        }
        static Term Reduce(Term exp)
        {
            Term term = exp;
            int i = 0;
            do
            {
                if (term.tterms[i + 1].IsDipendence == true && (term.tterms[i + 2].IsExpression == true || term.tterms[i + 2].IsFunction == true))
                {
                    Term propotion = new Term(term.tterms[i].expression);
                    Term parenthesy = new Term(term.tterms[i + 2].expression);
                    if (term.tterms[i + 1].expression == "*")
                    {

                    }
                    else if (term.tterms[i + 1].expression == "/")
                    { }
                }
                else if ((term.tterms[i + 1].IsExpression == true || term.tterms[i + 1].IsFunction == true) && term.tterms[i + 2].IsDipendence == true)
                {
                    Term propotion = new Term(term.tterms[i + 2].expression);
                    Term parenthesy = new Term(term.tterms[i].expression);
                    if (term.tterms[i + 2].expression == "*")
                    { }
                    else if (term.tterms[i + 2].expression == "/")
                    { }
                }
                else { }
                i++;
            } while (i <= term.tterms.Length - 2);
            return term;
        }
        static Term Order(string exp)
        {
            Term[] terms = Convert(exp);
            Term reduced = Reduce(terms);


            return reduced;
        }
        static double GetResult(Term exp)
        {
            double output = 0;
            if (exp.IsExpression == true)
            {
                foreach (Term t in exp.tterms)
                {

                }
            }
            else if (exp.IsFunction == true)
            {
                string function = exp.expression.Substring(1, exp.expression.IndexOf('('));
                string argument = exp.expression.Substring(exp.expression.IndexOf('(') + 1, exp.expression.LastIndexOf(')') - 1);
                double result = GetResult(new Term(argument));
                // trigonometry function
                if (function == "sin") return Math.Sin(result);
                else if (function == "cosin") return Math.Cos(result);
                else if (function == "cosh") return Math.Cosh(result);
                else if (function == "sinh") return Math.Sinh(result);
                else if (function == "tan") return Math.Tan(result);
                else if (function == "tanh") return Math.Tanh(result);

                // activation neural network function
                else if (function == "sigm") { }
                else if (function == "relu") { }
                // logic operator function
                else if (function == "sum") { }
                else if (function == "prod") { }
                else { }
            }
            else if (exp.IsVariable == true) { }
            else if (exp.IsMatrix == true) { }
            else if (exp.IsScalar == true) { }
            else if (exp.IsDipendence == true)
            { }
            return output;
        }
        bool IsA(string cluster, string txt)
        {
            bool truth = false;
            int i = 0;
            do
            {
                if (cluster.Contains(txt) == true) truth = true;
                else truth = false;
                i++;
            } while (truth == false || i <= txt.Length - 1);
            return truth;
        }
        static string[] GetTopLevel(string ex)
        {
            ex = ex.Trim();
            ex.Trim().Replace(")(", ")*(");
            if (ex[0] != '+') ex = "+" + ex + " ";
            if (ex.Contains("=") == true)
            {
                string[] members = ex.Split('=');
                string bufff = members[1].Replace("+", "@");
                bufff = members[1].Replace("-", "+");
                bufff = members[1].Replace("@", "-");
                ex = members[0] + bufff;
            }
            List<string> firstly = new List<string>() { };
            firstly.Add(ex);
            //Console.WriteLine("\nBELANCED");
            IsBalanced(ex);
            bool IsBalanced(string input)
            {
                var first = input.IndexOf('('); // first opening bracket position
                var last = input.LastIndexOf(')'); // last closing bracket position
                if (first == -1 && last == -1)
                    return true; // no more brackets - balanced
                if (first == -1 && last != -1 || first != -1 && last == -1)
                    return false; // error - one of brackets is missing
                if (first > last)
                    return false; // error - closing bracket is BEFORE opening
                string h = input.Substring(first, last - first + 1);

                //Console.WriteLine("---"+h);
                firstly.Add(h);
                return IsBalanced(input.Substring(first, last - first)); // not sure, might need to tweak it, parameter should be without first and last bracket (what is inside)
            }

            //Console.WriteLine("\n///////////////////////////////");
            string[] secondly = firstly.ToArray();
            for (int i = firstly.Count() - 1, j = 0; i >= 1; i--)
            {
                int p = 0;
                int pp = 0;
                for (int k = 0; k <= firstly[i].Length - 1; k++)
                    if (firstly[i][k] == '(') p++;
                    else if (firstly[i][k] == ')') pp++;
                if (p == pp)
                {
                    secondly[j] = firstly[i];
                    //Console.WriteLine(secondly[j]);
                    j++;
                }
            }

            //Console.WriteLine("\n///////////////////////////////");
            string[] thirdly = new string[secondly.Length];
            thirdly[0] = secondly[0];
            //Console.WriteLine("0: " + thirdly[0]);
            for (int i = 1, j = 0; i <= secondly.Length - 1; i++, j++)
            {
                try
                {
                    thirdly[i] = secondly[i].Substring(secondly[j].Length);
                    //Console.WriteLine(i + ": " + thirdly[i]);//.Substring(thirdly[i].IndexOf('(')));
                }
                catch (ArgumentOutOfRangeException aore) { }
            }

            //Console.WriteLine("\n///////////////////////////////");
            List<string> buff = new List<string>();
            buff.Add(ex.Substring(0, ex.IndexOf('(')));
            buff.Add(thirdly[0].Substring(thirdly[1].IndexOf('(') - 1));
            for (int i = 1; i <= thirdly.Length - 1; i++)
            {
                try
                {
                    int inx = thirdly[i].IndexOf('(');
                    buff.Add(thirdly[i].Substring(0, inx));
                    buff.Add(thirdly[i].Substring(inx));
                }
                catch (NullReferenceException nre) { }
            }
            buff.Add(ex.Substring(ex.LastIndexOf(')') + 1));
            //Console.WriteLine("\n///////////////////////////////");
            //foreach (string s in buff) Console.WriteLine(s);
            //Console.WriteLine("\n///////////////////////////////");
            string[] later = buff.ToArray();
            for (int i = 0; i <= later.Count() - 1; i++)
                if (later[i].Contains('(') == true) { }
                else
                {
                    later[i] = later[i].Replace("+", " +");
                    later[i] = later[i].Replace("-", " -");
                    later[i] = later[i].Replace("*", " * ");
                    later[i] = later[i].Replace("/", " / ");
                    later[i] = later[i].Replace("^", " ^ ");
                }
            //Console.WriteLine("\n///////////////////////////////");
            string test = null;
            foreach (string s in later)
                test += s;
            //Console.WriteLine(test);
            //Console.WriteLine("\n///////////////////////////////");
            //string[] terms = test.Split(' ');
            //foreach (string s in terms) Console.WriteLine(s);
            return test.Split(' ');
        }

    }
    */
    
    /*partial class Term
    {
        string term;
        type type;

        bool IsCostant()
        {
            return;
        }
        bool IsVariable()
        {

            return;
        }
        bool IsFunction()
        {

            return;
        }
    }
   */ enum parameter
    {
        input,
        process,
        output
    }
    partial class System
    {
        string term;
        parameter parameter;

        public static object Globalization { get; internal set; }
    }

}
