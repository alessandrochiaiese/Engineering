using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mathematic
{
    class MathExpression
    {
        enum Condition
        {
            egual,
            greater_then,
            less_then,
        }

        #region condition
        string egual = "=";
        string greater_then = ">";
        string less_then = "<";
        #endregion

        private string expression;
        private string condition;
        private string[] members;

        public MathExpression(string expression)
        {
            this.expression = expression;
            if (expression.Contains(egual) == true) condition = "=";
            if (expression.Contains(greater_then) == true) condition = ">";
            if (expression.Contains(less_then) == true) condition = "<";

            this.members = expression.Split("=><".ToArray());
        }
        void OrderPoynomial() { }

        class MathTerm
        {
            enum Operation
            {
                production,
                dision,
                addiction,
                substruction,
                power
            }
            enum Function
            {
                sum,
                product,
                log,
                exp,
                pow//,\n add here//,
                //...
            }
            enum Trigonometry
            {
                cosine,
                sine,
                tangent,
                cotangent,
                arccosine,
                arcsine,
                arctangent,
                arccotangent
            }

            #region operation

            string multiplication = "*";
            string dision = "/";
            string addiction = "+";
            string substruction = "-";
            string power = "^";
            #endregion

            private string expression;
            private List<Term> terms;

            public MathTerm(string expression)
            {
                this.terms.Add(new Term());
            }
            class Term
            {
                public Term()
                {

                }

            }
        }

    }
    /*
    class AlgebraExpression
    {
        class Cell
        {
            internal Cell(double value, char action)
            {
                Value = value;
                Action = action;
            }
            internal double Value { get; set; }
            internal char Action { get; set; }
            static int GetPriority(char action)
            {
                switch (action)
                {
                    case '^': return 4;
                    case '*':
                    case '/': return 3;
                    case '+':
                    case '-': return 2;
                }
                return 0;
            }
            static bool CanMergeCells(Cell leftCell, Cell rightCell)
            {
                return GetPriority(leftCell.Action) >= GetPriority(rightCell.Action);
            }
            static void MergeCells(Cell leftCell, Cell rightCell)
            {
                switch (leftCell.Action)
                {
                    case '^':
                        leftCell.Value = Math.Pow(leftCell.Value, rightCell.Value);
                        break;
                    case '*':
                        leftCell.Value *= rightCell.Value;
                        break;
                    case '/':
                        leftCell.Value /= rightCell.Value;
                        break;
                    case '+':
                        leftCell.Value += rightCell.Value;
                        break;
                    case '-':
                        leftCell.Value -= rightCell.Value;
                        break;
                }
                leftCell.Action = rightCell.Action;
            }
            static double Merge(Cell current, ref int index, List<Cell> listToMerge, bool mergeOneOnly = false)
            {
                while (index < listToMerge.Count)
                {
                    Cell next = listToMerge[index++];
                    while (!CanMergeCells(current, next))
                    {
                        Merge(next, ref index, listToMerge, true );// mergeOneOnly 
                    }
                    MergeCells(current, next);
                    if (mergeOneOnly)
                    {
                        return current.Value;
                    }
                }
                return current.Value;
            }

            const char END_ARG = ')';
            const char START_ARG = '(';
            const char END_LINE = '\n';

            public static double LoadAndCalculate(string data, ref int from, char to = END_LINE)
            {
                if (from >= data.Length || data[from] == to)
                {
                    throw new ArgumentException("Loaded invalid data: " + data);
                }
                List<Cell> listToMerge = new List<Cell>(16);
                StringBuilder item = new StringBuilder();
                do // Main processing cycle of the first part.
                {
                    char ch = data[from++];
                    if (StillCollecting(item.ToString(), ch, to))
                    { // The char still belongs to the previous operand.
                        item.Append(ch);
                        if (from < data.Length && data[from] != to)
                        {
                            continue;
                        }
                    }
                    // I am done getting the next token. The getValue() call below may
                    // recursively call loadAndCalculate(). This will happen if extracted
                    // item is a function or if the next item is starting with a START_ARG '(.'
                    ParserFunction func = new ParserFunction(data, ref from, item.ToString(), ch);
                    double value = func.GetValue(data, ref from);
                    char action = ValidAction(ch) ? ch
                    : UpdateAction(data, ref from, ch, to);
                    listToMerge.Add(new Cell(value, action));
                    item.Clear();
                } while (from < data.Length && data[from] != to);
                if (from < data.Length && (data[from] == END_ARG || data[from] == to))
                { // This happens when called recursively: move one char forward.
                    from++;
                }
                Cell baseCell = listToMerge[0];
                int index = 1;
                return Merge(baseCell, ref index, listToMerge);
            }
            static bool StillCollecting(string item, char ch, char to)
            {
                char stopCollecting = (to == END_ARG || to == END_LINE) ? END_ARG : to;
                return (item.Length == 0 && (ch == '-' || ch == END_ARG)) ||
                      !(ValidAction(ch) || ch == START_ARG || ch == stopCollecting);
            }
            static bool ValidAction(char ch)
            {
                return ch == '*' || ch == '/' || ch == '+' || ch == '-' || ch == '^';
            }

            char action = ValidAction(ch) ? ch : UpdateAction(data, ref from, ch);
            static char UpdateAction(string item, ref int from, char ch, char to)
            {
                if (from >= item.Length || item[from] == END_ARG || item[from] == to)
                {
                    return END_ARG;
                }
                int index = from;
                char res = ch;
                while (!ValidAction(res) && index < item.Length)
                {
                    // Look to the next character in string until finding a valid action.
                    res = item[index++];
                }
                from = ValidAction(res) ? index
                                        : index > from ? index - 1
                                                        : from;
                return res;
            }

            ParserFunction func = new ParserFunction(data, ref from, item.ToString(), ch);
            double value = func.GetValue(data, ref from);
            private ParserFunction m_impl;

        }
    }
    internal class ParserFunction
    {
        private object data;
        private object from;
        private object p;
        private object ch;

        public ParserFunction(object data, ref object from, object p, object ch)
        {
            this.data = data;
            this.from = from;
            this.p = p;
            this.ch = ch;
        }
        internal ParserFunction(string data, ref int from, string item, char ch)
        {
            if (item.Length == 0 && ch == Parser.START_ARG)
            {
                // There is no function, just an expression in parentheses.
                m_impl = s_idFunction;
                return;
            }
            if (m_functions.TryGetValue(item, out m_impl))
            {
                // Function exists and is registered (e.g. pi, exp, etc.).
                return;
            }
            // Function not found, will try to parse this as a number.
            s_strtodFunction.Item = item;
            m_impl = s_strtodFunction;
        }
        private static Dictionary<string, ParserFunction> m_functions = new Dictionary<string, ParserFunction>();
        public static void AddFunction(string name, ParserFunction function)
        {
            m_functions[name] = function;
        }
        public double GetValue(string data, ref int from)
        {
            return m_impl.Evaluate(data, ref from);
        }
        protected virtual double Evaluate(string data, ref int from)
        {
            // The real implementation will be in the derived classes.
            return 0;
        }
        public ParserFunction()
        {
            m_impl = this;
        }
        private static IdentityFunction s_idFunction = new IdentityFunction();
        private static StrtodFunction s_strtodFunction = new StrtodFunction();
        class IdentityFunction : ParserFunction
        {
            protected override double Evaluate(string data, ref int from)
            {
                return Parser.LoadAndCalculate(data, ref from, Parser.END_ARG);
            }
        }
        class StrtodFunction : ParserFunction
        {
            protected override double Evaluate(string data, ref int from)
            {
                double num;
                if (!Double.TryParse(Item, out num))
                {
                    throw new ArgumentException("Could not parse token [" + Item + "]");
                }
                return num;
            }
            public string Item { private get; set; }
        }
        class PiFunction : ParserFunction
        {
            protected override double Evaluate(string data, ref int from)
            {
                return 3.141592653589793;
            }
        }
        class ExpFunction : ParserFunction
        {
            protected override double Evaluate(string data, ref int from)
            {
                double arg = Parser.LoadAndCalculate(data, ref from, Parser.END_ARG);
                return Math.Exp(arg);
            }
        }
        class PowFunction : ParserFunction
        {
            protected override double Evaluate(string data, ref int from)
            {
                double arg1 = Parser.LoadAndCalculate(data, ref from, ',');
                double arg2 = Parser.LoadAndCalculate(data, ref from, Parser.END_ARG);
                return Math.Pow(arg1, arg2);
            }
        }
    }
    */

}
