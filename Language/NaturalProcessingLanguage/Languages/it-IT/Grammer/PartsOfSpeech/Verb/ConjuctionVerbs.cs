using System.Collections.Generic;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    class ConjugationVerbs
    {


        ////    void desination(string verb)//verb is infinite
        ////    {
        ////        string[] l = new string[] { "are", "ere", "ire", "rre" };
        ////        string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
        ////        string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
        ////        string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

        ////        string essere = "essere/sono,sei,è,siamo,siete,sono;ero,eri,era,eravamo,eravate,erano;fui,fosti,fù,fummo,foste,furono;sarò,sarai,sarà,saremo,sarete,saranno/sia,sia,sia,siamo,siate,siano;fossi,fossi,fosse,fossimo,foste,fossero/sarei,saresti,sarebbe,saremmo,sareste,sarebbero/sii,sia,siamo,siate,siano/essendo/essente;stato/";
        ////        string avere = "avere/ho,hai,ha,abbiamo,avete,hanno;avevo,avevi,aveva,avevamo,avevate,avevano;ebbi,avesti,ebbe,avemmo,aveste,ebbero;avrò,avrai,avrà,avremo,avrete,avranno/abbia,abbia,abbia,abbiamo,abbiate,abbiano; avessi,avessi,avesse,avessimo,aveste,avessero/avrei,avresti,avrebbe,avremmo,avreste,avrebbero/abbi,abbia,abbiamo,abbiate,abbiano/avendo/avente;avuto/";

        ////        if (essere.Contains(verb) == true)
        ////        {
        ////            Console.WriteLine(verb);
        ////        }
        ////        else if (avere.Contains(verb) == true)
        ////        {
        ////            Console.WriteLine(verb);
        ////        }
        ////        else
        ////        {

        ////            int y = 6;
        ////            do
        ////            {
        ////                if (verb.Length > y)
        ////                {
        ////                    string radix = verb.Substring(verb.Length - y).Trim();
        ////                    if (l3.Contains(radix) == true)
        ////                    { }
        ////                    else if (l2.Contains(radix) == true)
        ////                    { }
        ////                    else if (l1.Contains(radix) == true)
        ////                    { }
        ////                    else if (l.Contains(radix) == true)
        ////                    { }
        ////                    else { }
        ////                }

        ////                y = y - 1;
        ////            }
        ////            while (y <= 3);
        ////        }
        ////        void t(string desininf)
        ////        {
        ////            foreach (string s in File.ReadAllLines(@"C:\Users\Studio\source\repos\Artificial Intelligence\Artificial Intelligence\LimitLess\ConjugationVerbs.txt"))
        ////            {
        ////                string[] splitted = s.Split('/');
        ////                foreach (string s1 in splitted)
        ////                {
        ////                    if (s1.Contains("-") == true)
        ////                    {
        ////                        string[] splitted1 = s1.Split(';');
        ////                        foreach (string s2 in splitted1)
        ////                        {
        ////                            if (s2.Contains("-") == true)
        ////                            {
        ////                                string[] splitted2 = s2.Split('-');
        ////                                foreach (string s3 in splitted2)
        ////                                {

        ////                                }
        ////                            }
        ////                        }
        ////                    }
        ////                }
        ////            }
        ////        }
        ////    }



        ////    #region WhatKindofPhrase

        ////    bool IsAVerb1(string verb)//verb is infinite
        ////    {
        ////        //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
        ////        //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
        ////        // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
        ////        //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

        ////        bool isA = false;
        ////        List<string> simiList = new List<string>();
        ////        foreach (string s in System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\ConjugationVerbsDesin.txt"))
        ////        {

        ////            string[] splitted = s.Split('/');
        ////            int l = 0;
        ////            do
        ////            {
        ////                switch (l)
        ////                {
        ////                    case 0:
        ////                        direct(splitted[l]);//desinenza infinito
        ////                        break;
        ////                    case 1:
        ////                        splitcommpoint(splitted[l]);//desinenza indicativo
        ////                        break;
        ////                    case 2:
        ////                        splitcommpoint(splitted[l]);//desinenza congiuntivo
        ////                        break;
        ////                    case 3:
        ////                        splitcommpoint(splitted[l]);//desinenza condizionale
        ////                        break;
        ////                    case 4:
        ////                        splitcomm(splitted[l]);//desinenza infinito
        ////                        break;
        ////                    case 5:
        ////                        direct(splitted[l]);//desinenza gerundio
        ////                        break;
        ////                    case 6:
        ////                        splitcommpoint(splitted[l]);//desinenza participio
        ////                        break;

        ////                    default: break;
        ////                }

        ////                void direct(string part)
        ////                {
        ////                    if (verb.EndsWith(part) == true)
        ////                        simiList.Add(part);
        ////                }
        ////                void splitcommpoint(string part)
        ////                {
        ////                    string[] splitted1 = part.Split(';');
        ////                    foreach (string s1 in splitted1)
        ////                    {
        ////                        if (s1.Contains(",") == true)
        ////                            splitcomm(s1);
        ////                        else if (s1.Contains("-") == true)
        ////                            splittratt(s1);
        ////                        else
        ////                            direct(s1);
        ////                    }
        ////                }
        ////                void splitcomm(string part)
        ////                {
        ////                    string[] splitted2 = part.Split(',');
        ////                    foreach (string s1 in splitted2)
        ////                    {
        ////                        if (s1.Contains("-") == true)
        ////                            splittratt(s1);
        ////                        else
        ////                            direct(s1);
        ////                    }
        ////                }
        ////                void splittratt(string part)
        ////                {
        ////                    string[] splitted3 = part.Split('-');
        ////                    foreach (string s1 in splitted3)
        ////                        direct(s1);
        ////                }
        ////                l = l + 1;
        ////            }
        ////            while (l <= splitted.Count() || isA == true);
        ////            /*
        ////            string[] splitted = s.Split('/');
        ////            if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
        ////                simiList.Add(splitted[0]);//desinenza infinito
        ////            else if (wds[i]._Lemma.EndsWith(splitted[6]) == true)
        ////                simiList.Add(splitted[6]);//desinenza gerundio
        ////            else
        ////            {
        ////                string[] splitted1 = splitted[1].Split(';');//INDICATIVO
        ////                foreach (string s1 in splitted1)
        ////                {
        ////                    string[] splitted4 = s1.Split(',');
        ////                    foreach (string s2 in splitted4)
        ////                        if (wds[i]._Lemma.EndsWith(s2) == true)
        ////                            simiList.Add(s2);//desinenza indicativo
        ////                }
        ////                string[] splitted2 = splitted[2].Split(';');//CONGIUNTIVO
        ////                foreach (string s1 in splitted2)
        ////                {
        ////                    string[] splitted4 = s1.Split(',');
        ////                    foreach (string s2 in splitted4)
        ////                        if (wds[i]._Lemma.EndsWith(s2) == true)
        ////                            simiList.Add(s2);//desinenza congiuntivo
        ////                }
        ////                string[] splitted3 = splitted[7].Split(';');//PARTICIPIO
        ////                if (wds[i]._Lemma.EndsWith(splitted3[0]) == true)
        ////                    simiList.Add(splitted3[0]);//desinenza part presente
        ////                else if (splitted3[1].Contains("-") == true)
        ////                {
        ////                    string[] splitted4 = splitted3[1].Split('-');
        ////                    foreach (string s2 in splitted4)
        ////                        if (wds[i]._Lemma.EndsWith(s2) == true)
        ////                            simiList.Add(s2);//desinenza part passato
        ////                }
        ////                else if (wds[i]._Lemma.EndsWith(splitted3[1]) == true)
        ////                    simiList.Add(splitted3[1]);//desinenza part passato

        ////            }*/



        ////            /*if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
        ////                    simiList.Add(splitted[0]);
        ////                else
        ////                    foreach (string s1 in splitted)
        ////                    {
        ////                        if (s1.Contains(";") == true)
        ////                        {
        ////                            string[] splitted1 = s1.Split(';');
        ////                            foreach (string s2 in splitted1)
        ////                            {
        ////                                if (s2.Contains("-") == true)
        ////                                {
        ////                                    string[] splitted2 = s2.Split('-');
        ////                                    foreach (string s3 in splitted2)
        ////                                        if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
        ////                                            simiList.Add(s3);
        ////                                }
        ////                                else
        ////                                if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
        ////                                    simiList.Add(s2);
        ////                            }
        ////                        }
        ////                        else if (s1.Contains(",") == true)
        ////                        {
        ////                            string[] splitted1 = s1.Split(',');
        ////                            foreach (string s2 in splitted1)
        ////                            {
        ////                                if (s2.Contains("-") == true)
        ////                                {
        ////                                    string[] splitted2 = s2.Split('-');
        ////                                    foreach (string s3 in splitted2)
        ////                                        if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
        ////                                            simiList.Add(s3);
        ////                                }
        ////                                else
        ////                                    if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
        ////                                    simiList.Add(s2);
        ////                            }
        ////                        }
        ////                        else
        ////                        if (wds[i]._Lemma.EndsWith(s1) == true)//infinito,gerundio
        ////                            simiList.Add(s1);
        ////                    }*/
        ////        }
        ////        string maxsim = "";
        ////        foreach (string s in simiList)
        ////            if (s.Count() > maxsim.Count()) maxsim = s;

        ////        string radix = verb.Substring(0, verb.Count() - maxsim.Count()).Trim();

        ////        string[] VerbInfinite = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence_Library\Intelligence_Library\Grammar\Analysis\Dictionary\InfiniteVerb.txt");
        ////        foreach (string s in VerbInfinite)
        ////            if (s.Contains(radix) == true)
        ////            {
        ////                isA = true;
        ////            }
        ////        if (isA == true)
        ////        {
        ////            string fullverb = radix + maxsim;
        ////            if ((fullverb == verb) || (ItalianUtil.RemoveAccents(fullverb) == ItalianUtil.RemoveAccents(verb)))
        ////            { }
        ////            else isA = false;
        ////        }
        ////        return isA;
        ////        /*
        ////        string[] l = new string[] { "are", "ere", "ire", "rre" };
        ////        string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
        ////        string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
        ////        string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

        ////        string verb = wds[i]._Lemma;

        ////        int y = 6;

        ////        do
        ////        {
        ////            if (VerbInfinite[k].Length > y)
        ////            {
        ////                string radix = verb.Substring(VerbInfinite[k].Length - y).Trim();
        ////                string desin = verb.Substring(radix.Length).Trim();

        ////                if (l3.Contains(radix) == true)
        ////                { }
        ////                else if (l2.Contains(radix) == true)
        ////                { }
        ////                else if (l1.Contains(radix) == true)
        ////                { }
        ////                else if (l.Contains(radix) == true)
        ////                { }
        ////                else { }
        ////            }

        ////            y = y - 1;
        ////        }
        ////        while (y <= 3);*/

        ////    }

        ////    void IsVerbPhrase1()
        ////    {
        ////        //Il Verbo:
        ////        // XmlNode Conjugition Verb
        ////        // Ausiliare, Regolare o Irregolare?
        ////        // Coniugazione, Modo, Tempo, Persona ?
        ////        // Transitivo, Intransitivo o Riflessivo?
        ////        // Parole invariabili e monosillabe "mi", "ti", "si", "ci", "vi", seguite dalle forme atone "lo", "la", "li", "le", "ne"


        ////        List<string> Ausiliars = new List<string> { "essere", "avere" };

        ////        List<string> Serviles = new List<string> { "volere", "dovere", "potere", "sapere", "preferire", };

        ////        List<string> Regulars = new List<string>() { "are", "ere", "ire" };
        ////        List<string> Irregulars = new List<string>()
        ////                    {
        ////                        "andare", "avere",
        ////                        "bere",
        ////                        "cercare", "cuocere",
        ////                        "dare", "dimenticare", "dire", "dovere",
        ////                        "essere",
        ////                        "fare", "finire",
        ////                        "giocare",
        ////                        "morire",
        ////                        "nevicare",
        ////                        "pagare", "piacere", "piovere", "potere", "preferire",
        ////                        "rimanere",
        ////                        "salire", "sapere", "spegnere", "stare",
        ////                        "uscire",
        ////                        "venire", "volere"
        ////                    };
        ////        List<string> IrregularsMod = Irregulars.Except(Ausiliars).ToList();
        ////        IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

        ////        List<string> AllInfiniteVerb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Except(Irregulars).ToList();
        ////        List<string> AllInfiniteVerbMod = AllInfiniteVerb.Where(x => x.EndsWith("re") == true).ToList();
        ////        IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

        ////        while (wds[i]._FullMorpho == null)
        ////        {
        ////            if (AllInfiniteVerbMod.Where(x => Miscellaneous.LevenshteinDistanceCompute(x, wds[i]._Lemma) == 0).First() != null)
        ////            {
        ////                if (IsRegular() == true)
        ////                {
        ////                    Console.Write(" " + wds[i]._Lemma);
        ////                }
        ////            }
        ////            else if (Serviles.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
        ////            {//dovevo
        ////                if (IsServil() == true)
        ////                {
        ////                    Console.Write(" " + wds[i]._Lemma);
        ////                    i = i + 1;
        ////                    if (Serviles.Contains(wds[i]._Lemma) == true)
        ////                    {// saper
        ////                        Console.Write(" " + wds[i]._Lemma);
        ////                        i = i + 1;
        ////                        if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Contains(wds[i]._Lemma) == true)
        ////                        {// mangiare
        ////                            Console.Write(" " + wds[i]._Lemma);
        ////                            i = i + 1;
        ////                        }
        ////                    }
        ////                }
        ////            }
        ////            else if (Ausiliars.Where(x => Conjugation(x, wds[i]._Lemma) != null).Single() != null)
        ////            {//sono ho
        ////                if (IsAusiliar() == true)
        ////                {
        ////                    Console.Write(" " + wds[i]._Lemma);
        ////                    i = i + 1;
        ////                    if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(wds[i]._Lemma) == true)
        ////                    {//stato avuto mangiato
        ////                        Console.Write(" " + wds[i]._Lemma);
        ////                        i = i + 1;
        ////                        if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(wds[i]._Lemma) == true)
        ////                        {//mangiato
        ////                            Console.Write(" " + wds[i]._Lemma);
        ////                            i = i + 1;
        ////                        }

        ////                    }
        ////                    else { }
        ////                }
        ////            }
        ////            else { }

        ////        };

        ////        bool IsRegular()
        ////        {
        ////            string verbradix = AllInfiniteVerbMod.Where(x => Miscellaneous.LevenshteinDistanceCompute(x, wds[i]._Lemma) == 0).First();
        ////            string verbdesin = verbradix.Substring(verbradix.Count()).Trim();
        ////            string verbinf = AllInfiniteVerb.Where(x => Miscellaneous.LevenshteinDistanceCompute(x, verbradix) == 0).First();
        ////            string conj = verbinf.Substring(verbinf.Count() - 3).Trim();

        ////            if (Conjugation(conj, verbdesin) != null) return true;
        ////            else return false;

        ////        }
        ////        bool IsAusiliar()
        ////        {
        ////            if (Conjugation("essere", wds[i]._Lemma) != null) return true;
        ////            else if (Conjugation("avere", wds[i]._Lemma) != null) return true;
        ////            else return false;
        ////        }
        ////        bool IsServil()
        ////        {
        ////            bool found = false;
        ////            foreach (string servile in Serviles)
        ////                if (Conjugation(servile, wds[i]._Lemma) != null) found = true;
        ////            return found;
        ////        }
        ////        // necessary get path about value attribute  

        ////        XmlNode Conjugation(string vinf, string v)
        ////        {
        ////            var parent = System.IO.Directory.GetParent(Environment.CurrentDirectory);
        ////            var cpath = parent.Parent.FullName + "\\ConjugationVerb.xml";
        ////            Markup_Language.EXtensible xtensible = new Markup_Language.EXtensible(cpath);

        ////            XmlNode result = null;
        ////            var node = Markup_Language.EXtensible.FindNodeOfBy(xtensible._XmlDocument, "coniug", "type", vinf);
        ////            var elem = node.SelectNodes("//vc");
        ////            foreach (XmlNode x in elem)
        ////                if (x.InnerText == v) result = x.Clone();

        ////            return result;
        ////        }
        ////    }
        ////    void IsVerbPhrase2()
        ////    {
        ////        Console.Write(" " + wds[i]._Lemma);
        ////        i = i + 1;
        ////        if (wds[i]._FullMorpho.Contains(" v.") == true)
        ////            IsVerbPhrase2();

        ////        else if (_Prep_Simpl.Contains(wds[i]._Lemma) == true)
        ////            IsVerbPhrase2();

        ////        else IsAdjNoun();
        ////    }
        ////    #endregion
        ////}

        ////public class ConjugationVerb
        ////{
        ////    string _Verb;
        ////    bool _Infinite;
        ////    bool _Finite;
        ////    ConjugationVerb()
        ////    {
        ////        _Verb = null;
        ////    }
        ////    public ConjugationVerb(WordArray verbs)
        ////    {
        ////        //Il Verbo:
        ////        // XmlNode Conjugition Verb
        ////        // Ausiliare, Regolare o Irregolare?
        ////        // Coniugazione, Modo, Tempo, Persona ?
        ////        // Transitivo, Intransitivo o Riflessivo?
        ////        // Parole invariabili e monosillabe "mi", "ti", "si", "ci", "vi", seguite dalle forme atone "lo", "la", "li", "le", "ne"


        ////        List<string> Ausiliars = new List<string> { "essere", "avere" };

        ////        List<string> Serviles = new List<string> { "volere", "dovere", "potere", "sapere", "preferire", };

        ////        List<string> Regulars = new List<string>() { "are", "ere", "ire" };
        ////        List<string> Irregulars = new List<string>()
        ////        {
        ////            "andare", "avere",
        ////            "bere",
        ////            "cercare", "cuocere",
        ////            "dare", "dimenticare", "dire", "dovere",
        ////            "essere",
        ////            "fare", "finire",
        ////            "giocare",
        ////            "morire",
        ////            "nevicare",
        ////            "pagare", "piacere", "piovere", "potere", "preferire",
        ////            "rimanere",
        ////            "salire", "sapere", "spegnere", "stare",
        ////            "uscire",
        ////            "venire", "volere"
        ////        };
        ////        List<string> IrregularsMod = Irregulars.Except(Ausiliars).ToList();
        ////        IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));

        ////        List<string> AllInfiniteVerb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Inf").Except(Irregulars).ToList();
        ////        List<string> AllInfiniteVerbMod = AllInfiniteVerb.Where(x => x.EndsWith("re") == true).ToList();
        ////        IrregularsMod.ForEach(x => x.Remove(x.Count() - 3, 3));
        ////        int i = 0;
        ////        do
        ////        {
        ////            if (verbs[i]._FullMorpho == null)
        ////                if (AllInfiniteVerbMod.Where(x => TextUtil.LevenshteinDistanceCompute(x, verbs[i]._Lemma) == 0).First() != null)
        ////                    goto Regular;
        ////                else if (Serviles.Where(x => Conjugation(x, verbs[i]._Lemma) != null).Single() != null)
        ////                    goto Servile;
        ////                else if (Ausiliars.Where(x => Conjugation(x, verbs[i]._Lemma) != null).Single() != null)
        ////                    goto Ausiliar;
        ////                else { }
        ////            else if (Vocabulary.GetLemmaWord("Select Lemma, Morpho From Verb_Part").Contains(verbs[i]._Lemma) == true)
        ////            { }
        ////            i = i + 1;
        ////        }
        ////        while (i <= verbs.Count);

        ////        Regular:
        ////        string verbradix = AllInfiniteVerbMod.Where(x => TextUtil.LevenshteinDistanceCompute(x, verbs[i]._Lemma) == 0).First();
        ////        string verbdesin = verbradix.Substring(verbradix.Count()).Trim();
        ////        string verbinf = AllInfiniteVerb.Where(x => TextUtil.LevenshteinDistanceCompute(x, verbradix) == 0).First();
        ////        string conj = verbinf.Substring(verbinf.Count() - 3).Trim();

        ////        if (Conjugation(conj, verbdesin) != null) { }

        ////        Irregular:;

        ////        Ausiliar:
        ////        foreach (string ausiliar in Ausiliars)
        ////        {
        ////            if (Conjugation(ausiliar, verbs[i]._Lemma) != null) { }
        ////        };

        ////        Servile:
        ////        foreach (string servile in Serviles)
        ////        {
        ////            if (Conjugation(servile, verbs[i]._Lemma) != null) { }
        ////        };
        ////        // necessary get path about value attribute
        ////    }
        ////    public XmlNode Conjugation(string vinf, string v)
        ////    {
        ////        var parent = System.IO.Directory.GetParent(Environment.CurrentDirectory);
        ////        var cpath = parent.Parent.FullName + "\\ConjugationVerb.xml";
        ////        XmlUtil xtensible = new XmlUtil(cpath);

        ////        XmlNode result = null;
        ////        var node = XmlUtil.FindNodeOfBy(xtensible._XmlDocument, "coniug", "type", vinf);
        ////        var elem = node.SelectNodes("//vc");
        ////        foreach (XmlNode x in elem)
        ////            if (x.InnerText == v) result = x.Clone();

        ////        return result;
        ////    }

        ////    public string GetInfoVerb(Word word)
        ////    {
        ////        string result = null;
        ////        bool DerivedByVerb = false;
        ////        List<string> InfinteVerb = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%' and Lemma like '%_re%'");
        ////        if (InfinteVerb.Contains(word._Lemma) == true)
        ////        {
        ////            //InfinteVerb.ForEach(x => x.Remove(x.Length - 3));
        ////            List<string> RadixInfiniteVerb = new List<string>();
        ////            foreach (string verb in InfinteVerb)
        ////            {
        ////                RadixInfiniteVerb.Add(verb.Remove(verb.Length - 3));
        ////            }
        ////            foreach (string s in RadixInfiniteVerb)
        ////                if (TextUtil.LevenshteinDistanceCompute(s, word._Lemma) == 0)
        ////                {
        ////                    DerivedByVerb = true;
        ////                    result = s;
        ////                }
        ////        }
        ////        if (DerivedByVerb == true)
        ////        {
        ////            //Find Corrispondence in Xml 
        ////        }
        ////        return result;
        ////    }

        ////    /*public bool Getetrhtrs(Word word)
        ////    {
        ////        bool found = false;
        ////        if (word._Morpho.Contains(" s.") == true)
        ////        {
        ////            string lemma = word._Lemma;
        ////            string vocals = "aeiou";
        ////            int lastvocal = 0;
        ////            lastvocal = lemma.LastIndexOfAny(vocals.ToCharArray());
        ////            if (lastvocal > 0) lemma = lemma.Remove(lastvocal);
        ////            if (Word.GetLemmaWord("Select Lemma, Morpho From Word Where Morpho like '% v.%' and Lemma like '%_re%'").Contains(lemma) == true)
        ////            {
        ////                //sostantive is verb
        ////                return found = true;
        ////            }
        ////        }
        ////        else if (word._Morpho.Contains(" v.") == true)
        ////        {
        ////            string radice = word._Lemma;
        ////            string consonant = "bcdfghjklmnpqrstvwxyz";
        ////            while (consonant.Contains(radice.Last()) == true) radice = radice.Remove(radice.Count() - 1);
        ////            while (consonant.Contains(radice.Last()) == true) radice = radice.Remove(radice.Count() - 1);
        ////            string desinenza = word._Lemma.Substring(radice.Count()).Trim();
        ////            XmlDocument xmlDocument = new XmlDocument();
        ////            xmlDocument.Load(@"C:\Users\Studio\source\repos\............\ConjugationVerb.xml");
        ////            foreach (XmlNode xn in xmlDocument.ChildNodes)
        ////            {
        ////                if (xn.InnerText == desinenza)
        ////                {

        ////                }
        ////                else
        ////                {
        ////                    recursiveDown(xn);
        ////                }
        ////            }
        ////            void recursiveUp(XmlNode node)
        ////            {
        ////                if (node.ParentNode != null)
        ////                {
        ////                }
        ////                else
        ////                {
        ////                    recursiveDown(node.ParentNode);
        ////                }
        ////            }
        ////            void recursiveDown(XmlNode node)
        ////            {
        ////                foreach (XmlNode xn in node.ChildNodes)
        ////                {
        ////                    if (xn.InnerText == desinenza)
        ////                    {
        ////                        found = true;
        ////                        recursiveUp(xn);
        ////                    }
        ////                    else
        ////                    {
        ////                        recursiveDown(xn);
        ////                    }
        ////                }

        ////            }
        ////        }
        ////        return found;
        ////    }*/
    }
   
}
