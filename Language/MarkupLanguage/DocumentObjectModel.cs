using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.CodeDom;
using System.CodeDom.Compiler;
using Microsoft.CSharp;
using Microsoft.VisualBasic;
using Microsoft.JScript;
using System.Reflection;
using System.IO;
using Intelligence.Util.Compilers;
using Intelligence.Util.Utilities;

namespace Language.MarkupLanguage
{
    class DocumentObjectModel

    {
        public static Assembly CompileJScriptFile(string filename)
        {
            return CompileJScript(File.ReadAllLines(filename));
        }

        public static Assembly CompileVBFile(string filename)
        {
            return CompileVB(File.ReadAllLines(filename));
        }

        public static Assembly CompileCSharpFile(string filename)
        {
            return CompileCSharp(File.ReadAllLines(filename));
        }

        public static Assembly CompileJScript(params string[] input)
        {
            return CompileWithProvider(new JScriptCodeProvider(), input);
        }

        public static Assembly CompileVB(params string[] input)
        {
            return CompileWithProvider(new VBCodeProvider(), input);
        }

        public static Assembly CompileCSharp(params string[] input)
        {
            return CompileWithProvider(new CSharpCodeProvider(), input);
        }

        public static Assembly CompileWithProvider(CodeDomProvider provider, params string[] input)
        {
            var param = new System.CodeDom.Compiler.CompilerParameters();
            var result = provider.CompileAssemblyFromSource(param, input);
            foreach (var e in result.Errors)
                Console.WriteLine("Error occured during compilation {0}", e.ToString());
            if (result.Errors.Count > 0)
                return null;
            else
                return result.CompiledAssembly;
        }
    }

    class CodeDOMCompilerTests
    {
        public static void Tests()
        {
            string s = @"
            using System;

            namespace Test
            {
                public class Program
                {
                    public static void Main(string[] args)
                    {
                        Console.WriteLine(""C# compiles C#!"");
                        int argc = 0;
                        foreach (var a in args)
                            Console.WriteLine(""Argument #{0} is {1}"", argc++, a);
                    }
                }
            }
            ";
            var asm = CodeDOMCompilers.CompileCSharp(s);
            if (asm != null)
                Utilities.Run(asm, "Happy", "Sad");
            else
                Console.WriteLine("Compilation failed");
        }
        public static void Tests(string s)
        { 
            var asm = CodeDOMCompilers.CompileCSharp(s);
            if (asm != null)
                Utilities.Run(asm, "Happy", "Sad");
            else
                Console.WriteLine("Compilation failed");
        }
    }
}
