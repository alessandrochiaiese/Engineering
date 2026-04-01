using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntelligencBook.Algorithms.Mathematic.Type;

namespace Management
{ 
    public class BusinessProcesses
    {
        struct Processes
        {
            Process modelSystem;

        }
        class Process
        {
            Matrix input; //material
            List<Matrix> controllable_factors;
            List<Matrix> uncontrollable_factors;
            Matrix output; //product service characteristic

            public Matrix Input
            {
                get { return input; }
                set { input = value; }
            }
            public Matrix Output
            {
                get { return output; }
                set { output = value; }
            }
            public Process() { }
            public Process(Matrix input)
            {
                this.input = input;
            }
            public Process(Matrix input,
            List<Matrix> controllable_factors,
            List<Matrix> uncontrollable_factors)
            {
                this.input = input;
                this.controllable_factors controllable_factors;
                this.uncontrollable_factors = uncontrollable_factors;
            }
            public Matrix Do(Matrix input)
            {
                //Process
                return Filter(output);
            }
            public void FeedBack(Matrix ofiltered)
            {
                //Backpropagation//Control
                this.input = input;
            }
            public Matrix Filter(Matrix output)
            {
                //Process
                return output;
            }
        }
      
    }
}
