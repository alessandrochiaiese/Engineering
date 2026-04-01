using Mathematic.Statistical.Metrics.Distance;
using System;

namespace Mathematic.Statistical.Metrics.Similarity
{
    class Similarity
    {
        string wikiOK = "Wikipedia is a collaboratively edited, multilingual, free Internet encyclopedia supported by the non-profit Wikimedia Foundation";
        string wikiKO = "wiki is a collaboratively edited, unilangual, pay Internet encyclopedia supported by the non-profit Wikimedia Foundation";
        string wikiOKRevert = "Internet encyclopedia supported by the non-profit Wikimedia Foundation Wikipedia is a collaboratively edited, multilingual, free ";

        Similarity()
        {
            Levenshtein levenstein= new Levenshtein();
            NGram nGram = new NGram();
            JaroWinkler jaroWinkler = new JaroWinkler();

            double simlOkKo = Levenshtein.GetDistance(wikiOK, wikiKO);
            double simnOkKo = nGram.GetDistance(wikiOK, wikiKO);
            double simjOkKo = jaroWinkler.JaroWinkler(wikiOK, wikiKO);

            Console.WriteLine("==wikiOK - wikiKO ==");
            Console.WriteLine("levenstein: " + simlOkKo);
            Console.WriteLine("nGram: " + simnOkKo);
            Console.WriteLine("simjOkKo: " + simjOkKo);
            Console.WriteLine();
            //////////////////////////////////////////////////////

            double simlrevert = Levenshtein.GetDistance(wikiOK, wikiOKRevert);
            double simnrevert = nGram.GetDistance(wikiOK, wikiOKRevert);
            double simjrevert = jaroWinkler.getDistance(wikiOK, wikiOKRevert);

            Console.WriteLine("==wikiOK - wikiOKRevert ==");
            Console.WriteLine("levenstein: " + simlrevert);
            Console.WriteLine("nGram: " + simnrevert);
            Console.WriteLine("simjOkKo: " + simjrevert);
        }
    }
}
