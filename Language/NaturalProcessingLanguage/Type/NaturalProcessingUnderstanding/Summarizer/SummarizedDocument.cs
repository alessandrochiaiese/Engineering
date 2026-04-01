using Language.NaturalProcessinglanguage.Languages.it_IT.Grammer;
using System.Collections.Generic;

namespace Language.NaturalProcessingLanguage.Type.NaturalProcessingUnderstanding.Summarizer
{
    public class SummarizedDocument
    {
        public List<string> Concepts { get; internal set; }
        public List<Sentence> Sentences { get; internal set; }
    }
}