using Language.NaturalProcessingLanguage.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using PatternRecognition;

namespace Language.NaturalProcessingLanguage.Processing
{
    /// <summary>
    /// Summary description for Tokeniser.
    /// Partition string into SUBwords
    /// </summary>

    class BagOfWord
    {
        public int[] BagofWords(string[] uniqueword)
        {
            int[] pos_into_dictionary = new int[uniqueword.Count() - 1];
            for (int i = 0; i < uniqueword.Count() - 1; i++)
                for (int j = 0; j < uniqueword.Count() - 1; j++)
                    pos_into_dictionary[i] += i == j ? 1 : 0;

            return pos_into_dictionary;
        }
        public int[] SumBagofWords(int[] a, int[] b)
        {
            int[] sum = new int[] { };
            if (a.Count() == b.Count())
                for (int i = 0; i <= b.Count() - 1; i++)
                    if (a[i] == 0 && b[i] == 0)
                        sum[i] = 0;
                    else if (a[i] == 1 && b[i] == 1)
                        sum[i] = 1;
                    else if ((a[i] == 0 && b[i] == 1) || (a[i] == 1 && b[i] == 0))
                        sum[i] = 1;
            return sum;
        }
        double[] MultiplyWeightsBagWords(int[] bows, double[] wgs)
        {
            double[] outputs = new double[] { };
            if (bows.Count() == wgs.Count())
                for (int i = 0; i <= wgs.Count() - 1; i++)
                    outputs[i] = bows[i] * wgs[i];
            return outputs;
        }

    }
    class NLPExtension
    {
        public static string[] ArrayListToArray(ArrayList arraylist)
        {
            string[] array = new string[arraylist.Count];
            for (int i = 0; i < arraylist.Count; i++) array[i] = (string)arraylist[i];
            return array;
        }

        public static string[] Partition(string input)
        {
            Regex r = new Regex("([ \\t{}():;. \n])");
            input = input.ToLower();
            String[] tokens = r.Split(input);

            return tokens;
        }
        public static string[] GetWords(string text) => RegularExpressionsExtension.GetOnlyWord(text).ToArray();

        public static string[] GetUntilPoints(string text, string points = "\t:;.!?\n ") => RegularExpressionsExtension.GetCombitionsRegex(text, "(.*?)", points);

        public static string[] GetUntilDelimiters(string text, string delimiters)
        {
            string[] outputs = new string[] { };
            string patternPeriod = "(?<period>.*?)(?<point>[" + delimiters + "])";
            // Define a regular expression for repeated words.
            Regex rxper = new Regex(patternPeriod, RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Find matches.
            MatchCollection mtcpers = rxper.Matches(text);

            // Report on each match.
            foreach (Match mtcper in mtcpers)
            {
                GroupCollection grper = mtcper.Groups;
                string period = grper["period"].Value;
                char delimiter = grper["point"].Value[0];
                outputs = new string[] { period + delimiter };
                //Console.WriteLine("\n**PERIOD:\t'{0}'\n**POINT: {1}", period, point
            }
            return outputs;
        }

    }

    class Tokeniser
    {
        public List<string> list;
        Tokeniser()
        {
            list = new List<string>();
        }/*
        Tokeniser(List<string> list)
        {
            //input: list string
            //system: Get all specific sets (words, points) in array 
            //        Find max length of list of array or considered 512
            //          
            //output: vettore di vettore di pesi di elementi parole punteggiature spazi
        }*/
        void Tokenise()
        {
            var result = getContent();
            var length = result.GetLength(0);
            double[] doc1Array = new double[length];
            double[] doc2Array = new double[length];

            //first doc
            for (int i = 0; i < length; i++)
            {
                doc1Array[i] = result[i][0];
            }

            //second doc
            for (int i = 0; i < length; i++)
            {
                doc2Array[i] = result[i][1];
            }

            var cosSimilarity = Mathematic.Statistical.Metrics.Distance.Cosine.Measure(doc1Array, doc2Array);

            Console.WriteLine("Similarity between Query and Doc1: ");
            Console.WriteLine(cosSimilarity);
            Console.ReadKey();
        }

        static double[][] getContent()
        {
            List<List<string>> documents = new List<List<string>>();

            string query = "access control policies game";
            string document1 = "The game of life. is a game of, everlasting learning";

            char[] separator = new char[] { ' ', '.', ',', ':', ';' };
            var splitedQuery = query.Split(separator).ToList();
            var splitedDocument1 = document1.Split(separator).ToList();

            var unicalWords_D1 = (query + " " + document1).Split(separator).GroupBy(g => g).Select(s => s.Key).ToArray();

            documents.Add(splitedQuery);
            documents.Add(splitedDocument1);
            double[][] matrix = GetWeights(documents, unicalWords_D1);

            return matrix;
        }

        private static double[][] GetWeights(List<List<string>> documents, string[] unicalWords)
        {
            double[][] matrix = new double[unicalWords.Count()][];
            for (int i = 0; i <= unicalWords.Count(); i++)
                matrix[i] = new double[documents.Count];
            // some processing for term frequency (tf) and inverse term frequency (idf)
            //return matrix[j][i] = weight; 
            //matrix=TFIDF();
            return matrix;
        } 
        object GetItem<T>(T example, Property property) =>
           // getting label
           property.isMethod ?
           typeof(T).GetMethod(property.Name, new System.Type[] { }).Invoke(example, new object[] { }) :
           typeof(T).GetProperty(property.Name, property.Type).GetValue(example, new object[] { });
        IEnumerable<string> GetChars(string s, string[] exclusions = null)
        {
            s = s.Trim().ToUpperInvariant();

            foreach (char a in s.ToCharArray())
            {
                string key = a.ToString();

                // ignore whitespace (should maybe set as option? I think it's noise)
                if (string.IsNullOrWhiteSpace(key)) continue;

                // ignore excluded items
                if (exclusions != null && exclusions.Length > 0 && exclusions.Contains(key))
                    continue;

                // make numbers and symbols a single feature
                // I think it is noise....
                key = char.IsSymbol(a) || char.IsPunctuation(a) || char.IsSeparator(a) ? "#SYM#" : key;
                key = char.IsNumber(a) ? "#NUM#" : key;

                yield return key;
            }
        }

        IEnumerable<string> GetWords(string s, string separator, string[] exclusions = null)
        {
            s = s.Trim().ToUpperInvariant();

            foreach (string w in s.Split(separator.ToCharArray()))
            {
                string key = w.Trim();

                // kill inlined stuff that creates noise
                // (like punctuation etc.)
                key = key.Aggregate("",
                    (x, a) =>
                    {
                        if (char.IsSymbol(a) || char.IsPunctuation(a) || char.IsSeparator(a))
                            return x;
                        else
                            return x + a.ToString();
                    }
                );

                // null or whitespace
                if (string.IsNullOrWhiteSpace(key)) continue;

                // if stemming or anything of that nature is going to
                // happen, it should happen here. The exclusion dictionary
                // should also be modified to take into account the 
                // excluded terms

                // in excluded list
                if (exclusions != null && exclusions.Length > 0 && exclusions.Contains(key))
                    continue;

                // found a number! decimal pointed numbers should work since we
                // killed all of the punctuation!
                key = key.Where(c => char.IsNumber(c)).Count() == key.Length ? "#NUM#" : key;

                yield return key;
            }
        }

        Dictionary<string, double> BuildDictionary<T>(IEnumerable<T> examples, StringProperty property)
        {
            System.Type t = typeof(T);
            Dictionary<string, double> d = new Dictionary<string, double>();
            MethodInfo m = null;
            PropertyInfo p = null;
            if (property.isMethod)
                m = t.GetMethod(property.Name, new System.Type[] { });
            else
                p = t.GetProperty(property.Name, property.Type);

            // for holding string
            string s = string.Empty;
            // for params/indices
            var nothing = new object[] { };

            foreach (T o in examples)
            {
                // get proper string
                s = property.isMethod ? (string)m.Invoke(o, nothing) : (string)p.GetValue(o, nothing);

                if (property.SplitType == StringType.Character)
                {
                    foreach (string key in GetChars(s, property.Exclude))
                    {
                        if (d.ContainsKey(key))
                            d[key] += 1;
                        else
                            d.Add(key, 1);
                    }
                }
                else if (property.SplitType == StringType.Word)
                {
                    foreach (string key in GetWords(s, property.Separator, property.Exclude))
                    {
                        if (d.ContainsKey(key))
                            d[key] += 1;
                        else
                            d.Add(key, 1);
                    }
                }
            }

            // remove words occurring only once !! NOT A GOOD
            // IDEA WHEN TRIMMING OUT THINGS...
            //var remove = d.Where(kv => kv.Value == 1).Select(kv => kv.Key).ToArray();
            //for (int i = 0; i < remove.Length; i++)
            //    d.Remove(remove[i]);


            // calculate relative term weight
            var sum = d.Select(kv => kv.Value).ToArray().Sum();
            foreach (var key in d.Select(kv => kv.Key).ToArray())
                d[key] /= sum;

            return d;
        }

        TypeDescription GetDescription(System.Type t)
        {
            List<Property> feat = new List<Property>();
            List<Property> targ = new List<Property>();

            // go through properties
            foreach (PropertyInfo property in t.GetProperties())
            {
                var feature = property.GetCustomAttributes(typeof(MainAttribute), false);

                // nothing to see here
                if (feature.Length == 0) continue;

                if (feature.Length == 1 && feature[0] is FeatureAttribute)
                {
                    feat.Add(new Property
                    {
                        isMethod = false,
                        Name = property.Name,
                        Type = property.PropertyType
                    });
                }

                if (feature.Length == 1 && feature[0] is StringFeatureAttribute)
                {
                    if (property.PropertyType != typeof(string))
                        throw new InvalidOperationException(string.Format("Cannot mark {0} as a StringFeature since it is not of type string!", property.Name));

                    StringFeatureAttribute s = feature[0] as StringFeatureAttribute;

                    // calculate dictionary exclusions
                    s.CalculateExclusions();

                    feat.Add(new StringProperty
                    {
                        isMethod = false,
                        Name = property.Name,
                        Type = property.PropertyType,
                        Separator = s.Separator ?? " ",
                        SplitType = s.SplitType,
                        Exclude = s.Exclusions
                    });
                }

                // this makes it so that only one learn attribute survives
                if (feature.Length == 1 && feature[0] is LabelAttribute)
                {
                    targ.Add(new Property
                    {
                        isMethod = false,
                        Name = property.Name,
                        Type = property.PropertyType
                    });
                }
            }

            // go through methods
            foreach (MethodInfo method in t.GetMethods())
            {
                var feature = method.GetCustomAttributes(typeof(MainAttribute), false);

                // nothing to see here
                if (feature.Length == 0) continue;

                if (method.GetGenericArguments().Length > 0)
                    throw new InvalidOperationException("Feature and Label methods cannot take paramters!");

                if (feature.Length == 1 && feature[0] is FeatureAttribute)
                {
                    feat.Add(new Property
                    {
                        isMethod = true,
                        Name = method.Name,
                        Type = method.ReturnType
                    });
                }

                if (feature.Length == 1 && feature[0] is StringFeatureAttribute)
                {
                    if (method.ReturnType != typeof(string))
                        throw new InvalidOperationException(string.Format("Cannot mark {0} as a StringFeature since it is not of type string!", method.Name));

                    StringFeatureAttribute s = feature[0] as StringFeatureAttribute;

                    // calculate dictionary exclusions
                    s.CalculateExclusions();

                    feat.Add(new StringProperty
                    {
                        isMethod = true,
                        Name = method.Name,
                        Type = method.ReturnType,
                        Separator = s.Separator ?? " ",
                        SplitType = s.SplitType,
                        Exclude = s.Exclusions
                    });
                }

                // this makes it so that only one learn attribute survives
                if (feature.Length == 1 && feature[0] is LabelAttribute)
                {
                    targ.Add(new Property
                    {
                        isMethod = true,
                        Name = method.Name,
                        Type = method.ReturnType
                    });
                }
            }

            return new TypeDescription
            {
                Features = feat.ToArray(),
                Label = targ.Count == 1 ? targ[0] : null
            };

        }

        TypeDescription BuildDictionaries<T>(this TypeDescription desc, IEnumerable<T> examples)
        {
            // build dictionaries for string properties
            foreach (var p in desc.Features.Where(p => p is StringProperty))
            {
                var sprop = p as StringProperty;

                // get dictionary of terms/chars to use in word vector
                var d = BuildDictionary<T>(examples, p as StringProperty);

                List<string> bagOfWords = new List<string>();

                // just add them all together
                // need to look into eliminating
                // *bad* tokens...
                foreach (var kv in d)
                    bagOfWords.Add(kv.Key);

                sprop.Dictionary = bagOfWords.ToArray();
            }

            return desc;
        }

        double[] GetWordCount(string item, StringProperty desc)
        {
            double[] counts = new double[desc.Dictionary.Length];
            var d = new Dictionary<string, int>();

            for (int i = 0; i < counts.Length; i++)
            {
                counts[i] = 0;
                // for quick index lookup
                d.Add(desc.Dictionary[i], i);
            }

            IEnumerable<string> words = desc.SplitType == StringType.Character ? GetChars(item) : GetWords(item, desc.Separator);

            foreach (var s in words)
            {
                if (d.ContainsKey(s))
                    counts[d[s]]++;
            }

            return counts;
        }

    }

    /*
    public class SuggestWordQueue : PriorityQueue
    {

        internal SuggestWordQueue(int size)
        {
            Initialize(size);
        }

        override public bool LessThan(SuggestWord a, SuggestWord b)
        {
            var val = a.CompareTo(b);
            return val < 0;
        }
    }
    /// <summary>  SuggestWord Class, used in suggestSimilar method in SpellChecker class.
    /// 
    /// </summary>
    /// <author>  Nicolas Maisonneuve
    /// </author>
    public class SuggestWord
    {
        /// <summary> the score of the word</summary>
        public float score;

        /// <summary> The freq of the word</summary>
        public int freq;

        /// <summary> the suggested word</summary>
        public System.String termString;

        public int CompareTo(SuggestWord a)
        {
            //first criteria: the edit distance
            if (score > a.score)
            {
                return 1;
            }
            if (score < a.score)
            {
                return -1;
            }

            //second criteria (if first criteria is equal): the popularity
            if (freq > a.freq)
            {
                return 1;
            }

            if (freq < a.freq)
            {
                return -1;
            }

            return 0;
        }
    }
    /// <summary>  <p>
    /// Spell Checker class  (Main class) <br/>
    /// (initially inspired by the David Spencer code).
    /// </p>
    /// 
    /// <p>Example Usage:</p>
    /// 
    /// <pre>
    /// SpellChecker spellchecker = new SpellChecker(spellIndexDirectory);
    /// // To index a field of a user index:
    /// spellchecker.indexDictionary(new LuceneDictionary(my_lucene_reader, a_field));
    /// // To index a file containing words:
    /// spellchecker.indexDictionary(new PlainTextDictionary(new File("myfile.txt")));
    /// String[] suggestions = spellchecker.suggestSimilar("misspelt", 5);
    /// </pre>
    /// 
    /// </summary>
    /// <author>  Nicolas Maisonneuve
    /// </author>
    /// <version>  1.0
    /// </version>
    public class SpellChecker : IDisposable
    {
        /// <summary> Field name for each word in the ngram index.</summary>
        public const System.String F_WORD = "word";
        private readonly Term F_WORD_TERM = new Term(F_WORD);

        /// <summary> the spell index</summary>
        internal Directory spellindex;

        /// <summary> Boost value for start and end grams</summary>
        private const float bStart = 2.0f;
        private const float bEnd = 1.0f;

        // don't use this searcher directly - see #swapSearcher()
        private IndexSearcher searcher;

        /// <summary>
        /// this locks all modifications to the current searcher. 
        /// </summary>
        private static readonly System.Object searcherLock = new System.Object();




        private static readonly System.Object modifyCurrentIndexLock = new System.Object();
        private volatile bool closed = false;

        internal float minScore = 0.5f;  //LUCENENET-359 Spellchecker accuracy gets overwritten

        private StringDistance sd;

        /// <summary>
        /// Use the given directory as a spell checker index. The directory
        /// is created if it doesn't exist yet.
        /// </summary>
        /// <param name="spellIndex">the spell index directory</param>
        /// <param name="sd">the <see cref="StringDistance"/> measurement to use </param>
        public SpellChecker(Directory spellIndex, StringDistance sd)
        {
            this.SetSpellIndex(spellIndex);
            this.setStringDistance(sd);
        }

        /// <summary>
        /// Use the given directory as a spell checker index with a
        /// <see cref="LevenshteinDistance"/> as the default <see cref="StringDistance"/>. The
        /// directory is created if it doesn't exist yet.
        /// </summary>
        /// <param name="spellIndex">the spell index directory</param>
        public SpellChecker(Directory spellIndex)
            : this(spellIndex, new LevenshteinDistance())
        { }

        /// <summary>
        /// Use a different index as the spell checker index or re-open
        /// the existing index if <code>spellIndex</code> is the same value
        /// as given in the constructor.
        /// </summary>
        /// <param name="spellIndexDir">spellIndexDir the spell directory to use </param>
        /// <throws>AlreadyClosedException if the Spellchecker is already closed</throws>
        /// <throws>IOException if spellchecker can not open the directory</throws>
        virtual public void SetSpellIndex(Directory spellIndexDir)
        {
            // this could be the same directory as the current spellIndex
            // modifications to the directory should be synchronized 
            lock (modifyCurrentIndexLock)
            {
                EnsureOpen();
                if (!IndexReader.IndexExists(spellIndexDir))
                {
                    var writer = new IndexWriter(spellIndexDir, null, true,
                        IndexWriter.MaxFieldLength.UNLIMITED);
                    writer.Close();
                }
                SwapSearcher(spellIndexDir);
            }
        }

        /// <summary>
        /// Sets the <see cref="StringDistance"/> implementation for this
        /// <see cref="SpellChecker"/> instance.
        /// </summary>
        /// <param name="sd">the <see cref="StringDistance"/> implementation for this
        /// <see cref="SpellChecker"/> instance.</param>
        public void setStringDistance(StringDistance sd)
        {
            this.sd = sd;
        }

        /// <summary>
        /// Returns the <see cref="StringDistance"/> instance used by this
        /// <see cref="SpellChecker"/> instance.
        /// </summary>
        /// <returns>
        /// Returns the <see cref="StringDistance"/> instance used by this
        /// <see cref="SpellChecker"/> instance.
        /// </returns>
        public StringDistance GetStringDistance()
        {
            return sd;
        }


        /// <summary>  Set the accuracy 0 &lt; min &lt; 1; default 0.5</summary>
        virtual public void SetAccuracy(float minScore)
        {
            this.minScore = minScore;
        }

        /// <summary> Suggest similar words</summary>
        /// <param name="word">String the word you want a spell check done on
        /// </param>
        /// <param name="num_sug">int the number of suggest words
        /// </param>
        /// <throws>  IOException </throws>
        /// <returns> String[]
        /// </returns>
        public virtual System.String[] SuggestSimilar(System.String word, int num_sug)
        {
            return this.SuggestSimilar(word, num_sug, null, null, false);
        }


        /// <summary> Suggest similar words (restricted or not to a field of a user index)</summary>
        /// <param name="word">String the word you want a spell check done on
        /// </param>
        /// <param name="numSug">int the number of suggest words
        /// </param>
        /// <param name="ir">the indexReader of the user index (can be null see field param)
        /// </param>
        /// <param name="field">String the field of the user index: if field is not null, the suggested
        /// words are restricted to the words present in this field.
        /// </param>
        /// <param name="morePopular">boolean return only the suggest words that are more frequent than the searched word
        /// (only if restricted mode = (indexReader!=null and field!=null)
        /// </param>
        /// <throws>  IOException </throws>
        /// <returns> String[] the sorted list of the suggest words with this 2 criteria:
        /// first criteria: the edit distance, second criteria (only if restricted mode): the popularity
        /// of the suggest words in the field of the user index
        /// </returns>
        public virtual System.String[] SuggestSimilar(System.String word, int numSug, IndexReader ir, System.String field, bool morePopular)
        {    // obtainSearcher calls ensureOpen
            IndexSearcher indexSearcher = ObtainSearcher();
            try
            {
                float min = this.minScore;
                int lengthWord = word.Length;

                int freq = (ir != null && field != null) ? ir.DocFreq(new Term(field, word)) : 0;
                int goalFreq = (morePopular && ir != null && field != null) ? freq : 0;
                // if the word exists in the real index and we don't care for word frequency, return the word itself
                if (!morePopular && freq > 0)
                {
                    return new String[] { word };
                }

                var query = new BooleanQuery();
                String[] grams;
                String key;

                var alreadySeen = new HashSet<string>();
                for (var ng = GetMin(lengthWord); ng <= GetMax(lengthWord); ng++)
                {
                    key = "gram" + ng; // form key

                    grams = FormGrams(word, ng); // form word into ngrams (allow dups too)

                    if (grams.Length == 0)
                    {
                        continue; // hmm
                    }

                    if (bStart > 0)
                    { // should we boost prefixes?
                        Add(query, "start" + ng, grams[0], bStart); // matches start of word

                    }
                    if (bEnd > 0)
                    { // should we boost suffixes
                        Add(query, "end" + ng, grams[grams.Length - 1], bEnd); // matches end of word

                    }
                    for (int i = 0; i < grams.Length; i++)
                    {
                        Add(query, key, grams[i]);
                    }
                }

                int maxHits = 10 * numSug;

                //    System.out.println("Q: " + query);
                ScoreDoc[] hits = indexSearcher.Search(query, null, maxHits).ScoreDocs;
                //    System.out.println("HITS: " + hits.length());
                SuggestWordQueue sugQueue = new SuggestWordQueue(numSug);

                // go thru more than 'maxr' matches in case the distance filter triggers
                int stop = Math.Min(hits.Length, maxHits);
                SuggestWord sugWord = new SuggestWord();
                for (int i = 0; i < stop; i++)
                {
                    sugWord.termString = indexSearcher.Doc(hits[i].Doc).Get(F_WORD); // get orig word

                    // don't suggest a word for itself, that would be silly
                    if (sugWord.termString.Equals(word))
                    {
                        continue;
                    }

                    // edit distance
                    sugWord.score = sd.GetDistance(word, sugWord.termString);
                    if (sugWord.score < min)
                    {
                        continue;
                    }

                    if (ir != null && field != null)
                    { // use the user index
                        sugWord.freq = ir.DocFreq(new Term(field, sugWord.termString)); // freq in the index
                                                                                        // don't suggest a word that is not present in the field
                        if ((morePopular && goalFreq > sugWord.freq) || sugWord.freq < 1)
                        {
                            continue;
                        }
                    }

                    if (alreadySeen.Add(sugWord.termString) == false) // we already seen this word, no point returning it twice
                        continue;

                    sugQueue.InsertWithOverflow(sugWord);
                    if (sugQueue.Size() == numSug)
                    {
                        // if queue full, maintain the minScore score
                        min = ((SuggestWord)sugQueue.Top()).score;
                    }
                    sugWord = new SuggestWord();
                }

                // convert to array string
                String[] list = new String[sugQueue.Size()];
                for (int i = sugQueue.Size() - 1; i >= 0; i--)
                {
                    list[i] = ((SuggestWord)sugQueue.Pop()).termString;
                }

                return list;
            }
            finally
            {
                ReleaseSearcher(indexSearcher);
            }

        }


        /// <summary> Add a clause to a boolean query.</summary>
        private static void Add(BooleanQuery q, System.String k, System.String v, float boost)
        {
            Query tq = new TermQuery(new Term(k, v));
            tq.Boost = boost;
            q.Add(new BooleanClause(tq, Occur.SHOULD));
        }


        /// <summary> Add a clause to a boolean query.</summary>
        private static void Add(BooleanQuery q, System.String k, System.String v)
        {
            q.Add(new BooleanClause(new TermQuery(new Term(k, v)), Occur.SHOULD));
        }


        /// <summary> Form all ngrams for a given word.</summary>
        /// <param name="text">the word to parse
        /// </param>
        /// <param name="ng">the ngram length e.g. 3
        /// </param>
        /// <returns> an array of all ngrams in the word and note that duplicates are not removed
        /// </returns>
        private static System.String[] FormGrams(System.String text, int ng)
        {
            int len = text.Length;
            System.String[] res = new System.String[len - ng + 1];
            for (int i = 0; i < len - ng + 1; i++)
            {
                res[i] = text.Substring(i, (i + ng) - (i));
            }
            return res;
        }

        /// <summary>
        /// Removes all terms from the spell check index.
        /// </summary>
        public virtual void ClearIndex()
        {
            lock (modifyCurrentIndexLock)
            {
                EnsureOpen();
                Directory dir = this.spellindex;
                IndexWriter writer = new IndexWriter(dir, null, true, IndexWriter.MaxFieldLength.UNLIMITED);
                writer.Close();
                SwapSearcher(dir);
            }
        }


        /// <summary> Check whether the word exists in the index.</summary>
        /// <param name="word">String
        /// </param>
        /// <throws>  IOException </throws>
        /// <returns> true iff the word exists in the index
        /// </returns>
        public virtual bool Exist(System.String word)
        {
            // obtainSearcher calls ensureOpen
            IndexSearcher indexSearcher = ObtainSearcher();
            try
            {
                return indexSearcher.DocFreq(F_WORD_TERM.CreateTerm(word)) > 0;
            }
            finally
            {
                ReleaseSearcher(indexSearcher);
            }
        }


        /// <summary> Index a Dictionary</summary>
        /// <param name="dict">the dictionary to index</param>
        /// <param name="mergeFactor">mergeFactor to use when indexing</param>
        /// <param name="ramMB">the max amount or memory in MB to use</param>
        /// <throws>  IOException </throws>
        /// <throws>AlreadyClosedException if the Spellchecker is already closed</throws>
        public virtual void IndexDictionary(IDictionary dict, int mergeFactor, int ramMB)
        {
            lock (modifyCurrentIndexLock)
            {
                EnsureOpen();
                Directory dir = this.spellindex;
                IndexWriter writer = new IndexWriter(spellindex, new WhitespaceAnalyzer(), IndexWriter.MaxFieldLength.UNLIMITED);
                writer.MergeFactor = mergeFactor;
                writer.SetMaxBufferedDocs(ramMB);

                System.Collections.IEnumerator iter = dict.GetWordsIterator();
                while (iter.MoveNext())
                {
                    System.String word = (System.String)iter.Current;

                    int len = word.Length;
                    if (len < 3)
                    {
                        continue; // too short we bail but "too long" is fine...
                    }

                    if (this.Exist(word))
                    {
                        // if the word already exist in the gramindex
                        continue;
                    }

                    // ok index the word
                    Document doc = CreateDocument(word, GetMin(len), GetMax(len));
                    writer.AddDocument(doc);
                }
                // close writer
                writer.Optimize();
                writer.Close();
                // also re-open the spell index to see our own changes when the next suggestion
                // is fetched:
                SwapSearcher(dir);
            }
        }

        /// <summary>
        /// Indexes the data from the given <see cref="IDictionary"/>.
        /// </summary>
        /// <param name="dict">dict the dictionary to index</param>
        public void IndexDictionary(IDictionary dict)
        {
            IndexDictionary(dict, 300, 10);
        }

        private int GetMin(int l)
        {
            if (l > 5)
            {
                return 3;
            }
            if (l == 5)
            {
                return 2;
            }
            return 1;
        }


        private int GetMax(int l)
        {
            if (l > 5)
            {
                return 4;
            }
            if (l == 5)
            {
                return 3;
            }
            return 2;
        }


        private static Document CreateDocument(System.String text, int ng1, int ng2)
        {
            Document doc = new Document();
            doc.Add(new Field(F_WORD, text, Field.Store.YES, Field.Index.NOT_ANALYZED)); // orig term
            AddGram(text, doc, ng1, ng2);
            return doc;
        }


        private static void AddGram(System.String text, Document doc, int ng1, int ng2)
        {
            int len = text.Length;
            for (int ng = ng1; ng <= ng2; ng++)
            {
                System.String key = "gram" + ng;
                System.String end = null;
                for (int i = 0; i < len - ng + 1; i++)
                {
                    System.String gram = text.Substring(i, (i + ng) - (i));
                    doc.Add(new Field(key, gram, Field.Store.NO, Field.Index.NOT_ANALYZED));
                    if (i == 0)
                    {
                        doc.Add(new Field("start" + ng, gram, Field.Store.NO, Field.Index.NOT_ANALYZED));
                    }
                    end = gram;
                }
                if (end != null)
                {
                    // may not be present if len==ng1
                    doc.Add(new Field("end" + ng, end, Field.Store.NO, Field.Index.NOT_ANALYZED));
                }
            }
        }

        private IndexSearcher ObtainSearcher()
        {
            lock (searcherLock)
            {
                EnsureOpen();
                searcher.IndexReader.IncRef();
                return searcher;
            }
        }

        private void ReleaseSearcher(IndexSearcher aSearcher)
        {
            // don't check if open - always decRef 
            // don't decrement the private searcher - could have been swapped
            aSearcher.IndexReader.DecRef();
        }

        private void EnsureOpen()
        {
            if (closed)
            {
                throw new AlreadyClosedException("Spellchecker has been closed");
            }
        }

        public void Close()
        {
            lock (searcherLock)
            {
                EnsureOpen();
                closed = true;
                if (searcher != null)
                {
                    searcher.Close();
                }
                searcher = null;
            }
        }

        private void SwapSearcher(Directory dir)
        {

            //* opening a searcher is possibly very expensive.
            //* We rather close it again if the Spellchecker was closed during
            //* this operation than block access to the current searcher while opening.

            IndexSearcher indexSearcher = CreateSearcher(dir);
            lock (searcherLock)
            {
                if (closed)
                {
                    indexSearcher.Close();
                    throw new AlreadyClosedException("Spellchecker has been closed");
                }
                if (searcher != null)
                {
                    searcher.Close();
                }
                // set the spellindex in the sync block - ensure consistency.
                searcher = indexSearcher;
                this.spellindex = dir;
            }
        }

        /// <summary>
        /// Creates a new read-only IndexSearcher (for testing purposes)
        /// </summary>
        /// <param name="dir">dir the directory used to open the searcher</param>
        /// <returns>a new read-only IndexSearcher. (throws IOException f there is a low-level IO error)</returns>
        public virtual IndexSearcher CreateSearcher(Directory dir)
        {
            return new IndexSearcher(dir, true);
        }

        /// <summary>
        /// Returns <code>true</code> if and only if the <see cref="SpellChecker"/> is
        /// closed, otherwise <code>false</code>.
        /// </summary>
        /// <returns><code>true</code> if and only if the <see cref="SpellChecker"/> is
        ///         closed, otherwise <code>false</code>.
        ///</returns>
        bool IsClosed()
        {
            return closed;
        }

        ~SpellChecker()
        {
            this.Dispose(false);
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposeOfManagedResources)
        {
            if (disposeOfManagedResources)
            {
                if (!this.closed)
                    this.Close();
            }
        }
    }
    /// <summary> Dictionary represented by a file text.
    /// <p/>Format allowed: 1 word per line:<br/>
    /// word1<br/>
    /// word2<br/>
    /// word3<br/>
    /// 
    /// </summary>
    /// <author>  Nicolas Maisonneuve
    /// </author>
    public class PlainTextDictionary : IDictionary, System.Collections.Generic.IEnumerable<string>
    {
        virtual public System.Collections.Generic.IEnumerator<string> GetWordsIterator()
        {
            return new FileIterator(this);
        }

        public System.Collections.Generic.IEnumerator<string> GetEnumerator()
        {
            return GetWordsIterator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private System.IO.StreamReader in_Renamed;
        private System.String line;
        private bool has_next_called;

        public PlainTextDictionary(System.IO.FileInfo file)
        {
            in_Renamed = new System.IO.StreamReader(new System.IO.StreamReader(file.FullName, System.Text.Encoding.Default).BaseStream, new System.IO.StreamReader(file.FullName, System.Text.Encoding.Default).CurrentEncoding);
        }

        public PlainTextDictionary(System.IO.Stream dictFile)
        {
            in_Renamed = new System.IO.StreamReader(new System.IO.StreamReader(dictFile, System.Text.Encoding.Default).BaseStream, new System.IO.StreamReader(dictFile, System.Text.Encoding.Default).CurrentEncoding);
        }


        internal sealed class FileIterator : System.Collections.Generic.IEnumerator<string>
        {
            public FileIterator(PlainTextDictionary enclosingInstance)
            {
                InitBlock(enclosingInstance);
            }

            private void InitBlock(PlainTextDictionary enclosingInstance)
            {
                this.enclosingInstance = enclosingInstance;
            }

            private PlainTextDictionary enclosingInstance;

            public string Current
            {
                get
                {
                    if (!Enclosing_Instance.has_next_called)
                    {
                        MoveNext();
                    }
                    Enclosing_Instance.has_next_called = false;
                    return Enclosing_Instance.line;
                }
            }

            object System.Collections.IEnumerator.Current
            {
                get
                {
                    if (!Enclosing_Instance.has_next_called)
                    {
                        MoveNext();
                    }
                    Enclosing_Instance.has_next_called = false;
                    return Enclosing_Instance.line;
                }

            }

            public PlainTextDictionary Enclosing_Instance
            {
                get { return enclosingInstance; }

            }

            public bool MoveNext()
            {
                Enclosing_Instance.has_next_called = true;
                try
                {
                    Enclosing_Instance.line = Enclosing_Instance.in_Renamed.ReadLine();
                }
                catch (System.IO.IOException ex)
                {
                    System.Console.Error.WriteLine(ex.StackTrace);
                    Enclosing_Instance.line = null;
                    return false;
                }
                return (Enclosing_Instance.line != null) ? true : false;
            }


            public void Remove()
            {
            }

            public void Reset()
            {
            }

            public void Dispose()
            {

            }
        }
    }
*/
}
