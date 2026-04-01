using Intelligence.Util.Tests;
using Intelligence.Util.Theory;
using Intelligence.Util.Utilities;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Language.ProgrammingLanguage
{
    class Test
    {
        public static object Text { get; internal set; }

        Test(IDynamicMetaObjectProvider mop)
        {
            Console.WriteLine(mop);
        }

        static object AddTest(object a, object b)
        {
            return Primitives.add(a, b);
        }

        static void Tests(string[] args)
        {
            ArithmeticTests.Tests();
            SExprTests.Tests();
            JsonTests.Tests();
            UnifierTests.Tests();
            CatTests.Tests();
            ILTests.Tests();
            LambdaCalculus.Test();
            EmbeddedScheme.Tests();
            CodeDOMCompilerTests.Tests();
            CSharpFunctionCompilerTests.Tests();
            JavaScriptTests.Tests();
            CodeProjectArticleSnippets.Tests();
            Console.WriteLine("And that's it. Press any key to go home ...");
            Console.ReadKey();
        }
    }
}
