using Language.NaturalProcessingLanguage.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{ 
    partial class Verb
    {
        public List<string> before = new List<string>() { "atono", "v" };
        public List<string> after = new List<string>() { "v", "agg", "avv" };
        public string _Conjugated;
        public string _VoiceOf;
        public string _Mood;
        public string _Temp;
        public string _Kind;
        public string _Person;

        public string coniug;
        public string modo;
        public string tempo;
        public int persona;
        public string quantita;
        public string founddesin;

        //public int _Mood;
        //public int _Temp;
        //public int _Kind;
        //public int _Person;
        public string _Verb;
        public string _Infiniteverb;
        public string _Desinance_Conj;
        public string _Radix;
       
        public Verb()
        {
            _Conjugated = null;
            _VoiceOf = null;
            _Mood = null;
            _Temp = null;
            _Kind = null;
            _Person = null;

            coniug = null;
            modo = null;
            tempo = null;
            persona = 0;
            quantita = null;
            founddesin = null;

            _Verb = null;
            _Infiniteverb = null;
            _Desinance_Conj = null;
            _Radix = null;
        } 
        public Verb(string word)//verb is infinite
        {
            //__0_/______________1__________________/________2__________/_____3________/_____4______/___5______/____6_______/
            //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
            //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
            // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
            //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

            bool isA = false;
            List<string> simiList = new List<string>();
            foreach (string s in File.ReadAllLines(Util.GetPathFile("ConjugationVerbsDesin", "txt")))
            {

                string[] splitted = s.Split('/');
                int l = 0;
                do
                {
                    switch (l)
                    {
                        case 0:
                            direct(splitted[l]);//desinenza infinito
                            _VoiceOf = splitted[0];
                            break;
                        case 1:
                            splitcommpoint(splitted[l]);//desinenza indicativo
                            _VoiceOf = splitted[0];
                            _Mood = "indicativo";
                            break;
                        case 2:
                            splitcommpoint(splitted[l]);//desinenza congiuntivo
                            _VoiceOf = splitted[0];
                            _Mood = "congiuntivo";
                            break;
                        case 3:
                            splitcommpoint(splitted[l]);//desinenza condizionale
                            _VoiceOf = splitted[0];
                            _Mood = "condizionale";
                            break;
                        case 4:
                            splitcomm(splitted[l]);//desinenza imperativo
                            _VoiceOf = splitted[0];
                            _Mood = "imperativo";
                            break;
                        case 5:
                            direct(splitted[l]);//desinenza gerundio
                            _VoiceOf = splitted[0];
                            _Mood = "gerundio";
                            break;
                        case 6:
                            splitcommpoint(splitted[l]);//desinenza participio
                            _VoiceOf = splitted[0];
                            _Mood = "participio";
                            break;
                        default: break;

                    }

                    void direct(string part)
                    {
                        if (word.EndsWith(part) == true)
                            simiList.Add(part);
                    }
                    void splitcommpoint(string part)
                    {
                        string[] splitted1 = part.Split(';');
                        foreach (string s1 in splitted1)
                        {
                            if (s1.Contains(",") == true)
                                splitcomm(s1);
                            else if (s1.Contains("-") == true)
                                splittratt(s1);
                            else
                                direct(s1);
                        }
                    }
                    void splitcomm(string part)
                    {
                        string[] splitted2 = part.Split(',');
                        foreach (string s1 in splitted2)
                        {
                            if (s1.Contains("-") == true)
                                splittratt(s1);
                            else
                                direct(s1);
                        }
                    }
                    void splittratt(string part)
                    {
                        string[] splitted3 = part.Split('-');
                        foreach (string s1 in splitted3)
                            direct(s1);
                    }
                    l = l + 1;
                }
                while (l <= splitted.Count() || isA == true);
                /*
                string[] splitted = s.Split('/');
                if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                    simiList.Add(splitted[0]);//desinenza infinito
                else if (wds[i]._Lemma.EndsWith(splitted[6]) == true)
                    simiList.Add(splitted[6]);//desinenza gerundio
                else
                {
                    string[] splitted1 = splitted[1].Split(';');//INDICATIVO
                    foreach (string s1 in splitted1)
                    {
                        string[] splitted4 = s1.Split(',');
                        foreach (string s2 in splitted4)
                            if (wds[i]._Lemma.EndsWith(s2) == true)
                                simiList.Add(s2);//desinenza indicativo
                    }
                    string[] splitted2 = splitted[2].Split(';');//CONGIUNTIVO
                    foreach (string s1 in splitted2)
                    {
                        string[] splitted4 = s1.Split(',');
                        foreach (string s2 in splitted4)
                            if (wds[i]._Lemma.EndsWith(s2) == true)
                                simiList.Add(s2);//desinenza congiuntivo
                    }
                    string[] splitted3 = splitted[7].Split(';');//PARTICIPIO
                    if (wds[i]._Lemma.EndsWith(splitted3[0]) == true)
                        simiList.Add(splitted3[0]);//desinenza part presente
                    else if (splitted3[1].Contains("-") == true)
                    {
                        string[] splitted4 = splitted3[1].Split('-');
                        foreach (string s2 in splitted4)
                            if (wds[i]._Lemma.EndsWith(s2) == true)
                                simiList.Add(s2);//desinenza part passato
                    }
                    else if (wds[i]._Lemma.EndsWith(splitted3[1]) == true)
                        simiList.Add(splitted3[1]);//desinenza part passato

                }*/



                /*if (wds[i]._Lemma.EndsWith(splitted[0]) == true)
                        simiList.Add(splitted[0]);
                    else
                        foreach (string s1 in splitted)
                        {
                            if (s1.Contains(";") == true)
                            {
                                string[] splitted1 = s1.Split(';');
                                foreach (string s2 in splitted1)
                                {
                                    if (s2.Contains("-") == true)
                                    {
                                        string[] splitted2 = s2.Split('-');
                                        foreach (string s3 in splitted2)
                                            if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                simiList.Add(s3);
                                    }
                                    else
                                    if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                        simiList.Add(s2);
                                }
                            }
                            else if (s1.Contains(",") == true)
                            {
                                string[] splitted1 = s1.Split(',');
                                foreach (string s2 in splitted1)
                                {
                                    if (s2.Contains("-") == true)
                                    {
                                        string[] splitted2 = s2.Split('-');
                                        foreach (string s3 in splitted2)
                                            if (wds[i]._Lemma.EndsWith(s3) == true)//rem, partpass
                                                simiList.Add(s3);
                                    }
                                    else
                                        if (wds[i]._Lemma.EndsWith(s2) == true)//indicativo,congtv
                                        simiList.Add(s2);
                                }
                            }
                            else
                            if (wds[i]._Lemma.EndsWith(s1) == true)//infinito,gerundio
                                simiList.Add(s1);
                        }*/
            }
            string maxsim = "";
            foreach (string s in simiList)
                if (s.Count() > maxsim.Count()) maxsim = s;

            string radix = word.Substring(0, word.Count() - maxsim.Count()).Trim();

            string[] VerbInfinite = System.IO.File.ReadAllLines(Util.GetPathFile("InfiniteVerb","txt"));
            foreach (string s in VerbInfinite)
                if (s.Contains(radix) == true)
                {
                    isA = true;
                }
            if (isA == true)
            {
                string fullverb = radix + maxsim;
                if ((fullverb == word) || (Cleaning.RemoveAccents(fullverb) == Cleaning.RemoveAccents(word)))
                { }
                else isA = false;
            }

            string[] desinens = File.ReadAllLines(Util.GetPathFile("ConjugationVerbsDesin","txt"));
            int pa = 0;
            do
            {
                string[] moods = desinens[pa].Split('/');
                int pe = 0;
                do
                {
                    if (moods[pe].Contains(";") == true)
                    {
                        string[] temps = desinens[pe].Split(';');
                        int pi = 0;
                        do
                        {
                            if (moods[pe].Contains(",") == true)
                            {
                                string[] person = desinens[pi].Split(',');
                                if (moods[pe].Contains("-") == true)
                                    foreach (string alt in desinens[pa].Split('-'))
                                    {

                                    }
                                else { }
                            }
                            else { }
                        } while (pe <= moods.Count());
                        pe = pe + 1;
                    }
                    else { }
                } while (pe <= moods.Count());
                pa = pa + 1;
            } while (pa <= desinens.Count());
            /*
            string[] l = new string[] { "are", "ere", "ire", "rre" };
            string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
            string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
            string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

            string verb = wds[i]._Lemma;

            int y = 6;

            do
            {
                if (VerbInfinite[k].Length > y)
                {
                    string radix = verb.Substring(VerbInfinite[k].Length - y).Trim();
                    string desin = verb.Substring(radix.Length).Trim();

                    if (l3.Contains(radix) == true)
                    { }
                    else if (l2.Contains(radix) == true)
                    { }
                    else if (l1.Contains(radix) == true)
                    { }
                    else if (l.Contains(radix) == true)
                    { }
                    else { }
                }

                y = y - 1;
            }
            while (y <= 3);*/

        }

        void der(string verb)//verb is infinite
        {
            string[] l = new string[] { "are", "ere", "ire", "rre" };
            string[] l1 = new string[] { "iare", "cere", "dere", "gere", "iere", "lere", "mere", "nere", "rere", "rire", "tere", "tire", "urre", "vere" };
            string[] l2 = new string[] { "apere", "ggere", "gnere", "guere", "edere", "enire", "enere", "imere", "igere", "ndere", "scere", "ttere", "olete", "otere", "overe", "orire" };
            string[] l3 = new string[] { "gliere", "ellere", "ettere", "ingere", "ompere", "ondere", "uocere", "uotere", "uovere" };

            string essere = "essere/sono,sei,è,siamo,siete,sono;ero,eri,era,eravamo,eravate,erano;fui,fosti,fù,fummo,foste,furono;sarò,sarai,sarà,saremo,sarete,saranno/sia,sia,sia,siamo,siate,siano;fossi,fossi,fosse,fossimo,foste,fossero/sarei,saresti,sarebbe,saremmo,sareste,sarebbero/sii,sia,siamo,siate,siano/essendo/essente;stato/";
            string avere = "avere/ho,hai,ha,abbiamo,avete,hanno;avevo,avevi,aveva,avevamo,avevate,avevano;ebbi,avesti,ebbe,avemmo,aveste,ebbero;avrò,avrai,avrà,avremo,avrete,avranno/abbia,abbia,abbia,abbiamo,abbiate,abbiano; avessi,avessi,avesse,avessimo,aveste,avessero/avrei,avresti,avrebbe,avremmo,avreste,avrebbero/abbi,abbia,abbiamo,abbiate,abbiano/avendo/avente;avuto/";

            if (essere.Contains(verb) == true)
            {
                Console.WriteLine(verb);
            }
            else if (avere.Contains(verb) == true)
            {
                Console.WriteLine(verb);
            }
            else
            {

                int y = 6;
                do
                {
                    if (verb.Length > y)
                    {
                        string radix = verb.Substring(verb.Length - y).Trim();
                        if (l3.Contains(radix) == true)
                        { }
                        else if (l2.Contains(radix) == true)
                        { }
                        else if (l1.Contains(radix) == true)
                        { }
                        else if (l.Contains(radix) == true)
                        { }
                        else { }
                    }

                    y = y - 1;
                }
                while (y <= 3);
            }
            void t(string desininf)
            {
                foreach (string s in File.ReadAllLines(Util.GetPathFile("ConjugationVerbsDesin","txt")))
                {
                    string[] splitted = s.Split('/');
                    foreach (string s1 in splitted)
                    {
                        if (s1.Contains("-") == true)
                        {
                            string[] splitted1 = s1.Split(';');
                            foreach (string s2 in splitted1)
                            {
                                if (s2.Contains("-") == true)
                                {
                                    string[] splitted2 = s2.Split('-');
                                    foreach (string s3 in splitted2)
                                    {

                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        bool IsAVerb(string verb)//verb is infinite
        {
            //__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
            //_ / PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
            // / 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
            //,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/

            bool isA = false;
            List<string> simiList = new List<string>();
            foreach (string s in System.IO.File.ReadAllLines(Util.GetPathFile("ConjugationVerbsDesin","txt")))
            {

                string[] splitted = s.Split('/');
                int l = 0;

                do
                {

                    switch (l)
                    {
                        case 0:
                            direct(splitted[l]);//desinenza infinito
                            break;
                        case 1:
                            splitcommpoint(splitted[l]);//desinenza indicativo
                            break;
                        case 2:
                            splitcommpoint(splitted[l]);//desinenza congiuntivo
                            break;
                        case 3:
                            splitcommpoint(splitted[l]);//desinenza condizionale
                            break;
                        case 4:
                            splitcomm(splitted[l]);//desinenza imperativo
                            break;
                        case 5:
                            direct(splitted[l]);//desinenza gerundio
                            break;
                        case 6:
                            splitcommpoint(splitted[l]);//desinenza participio
                            break;

                        default: break;
                    }

                    void direct(string part)
                    {

                        if (verb.EndsWith(part) == true)
                            simiList.Add(part);

                    }
                    void splitcommpoint(string part)
                    {
                        string[] splitted1 = part.Split(';');
                        foreach (string s1 in splitted1)
                        {
                            if (s1.Contains(",") == true)
                                splitcomm(s1);
                            else if (s1.Contains("-") == true)
                                splittratt(s1);
                            else
                                direct(s1);
                        }
                    }
                    void splitcomm(string part)
                    {
                        string[] splitted2 = part.Split(',');
                        foreach (string s1 in splitted2)
                        {
                            if (s1.Contains("-") == true)
                                splittratt(s1);
                            else
                                direct(s1);
                        }
                    }
                    void splittratt(string part)
                    {
                        string[] splitted3 = part.Split('-');
                        foreach (string s1 in splitted3)
                            direct(s1);
                    }
                    l++;
                }
                while (l <= splitted.Count() || isA == true);

            }
            string maxsim = "";
            foreach (string s in simiList)
                if (s.Count() > maxsim.Count()) maxsim = s;

            string radix = verb.Substring(0, verb.Count() - maxsim.Count()).Trim();

            string[] VerbInfinite = System.IO.File.ReadAllLines(Util.GetPathFile("InfiniteVerb","txt"));
            foreach (string s in VerbInfinite)
                if (s.Contains(radix) == true)
                {
                    isA = true;
                }
            if (isA == true)
            {
                string fullverb = radix + maxsim;
                if ((fullverb == verb) || (Cleaning.RemoveAccents(fullverb) == Cleaning.RemoveAccents(verb)))
                { }
                else isA = false;
            }
            return isA;

        }

        void IsReflexive(string word)
        {
            List<string> list = new List<string>()
            {
                        "lo",  "la",  "le",
                "mi", "melo","mela","mele",
                "ti", "telo","tela","tele",
                "si", "selo","sela","sele",
                "gli","glielo","gliela","gliele",
                "ci", "celo","cela","cele",
                "vi", "velo","vela","vele",

            };
            //art 1 det 1 m 1 sing 1
            string but = null;
            if (word.Count() > 2)
            {
                but = word.Substring(0, word.Count() - 3).Trim();
                but += "i";
                if (word.EndsWith("lo") == true)
                {
                    EndsWith_i();
                }
                if (word.EndsWith("la") == true)
                {
                    EndsWith_i();
                }
                if (word.EndsWith("le") == true)
                {
                    EndsWith_i();
                }

                void EndsWith_i()
                {
                    if (word.Count() > 4)
                        if (word.EndsWith("i") == true)
                        {
                            if (word.EndsWith("mi") == true)
                            {

                            }
                            if (word.EndsWith("ti") == true)
                            {

                            }
                            if (word.EndsWith("si") == true)
                            {

                            }
                            if (word.EndsWith("gli") == true)
                            {

                            }
                            if (word.EndsWith("ci") == true)
                            {

                            }
                            if (word.EndsWith("vi") == true)
                            {

                            }
                        }
                }
            }
        }
   
        void Verbl(string verb)//verb is infinite
        {
            //INFINITO__ / ________INDICATIVO_______________ / ____CONGIUNTIVO____ / CONDIZIONALE / IMPERATIVO / GERUNDIO / PARTICIPIO /
            //___________/ PRESENTE; IMPERFETTO; REMOTO; FUTURO / PRESENTE; IMPERFETTO / PRESENTE____ / PRESENTE__ / PRESENTE / PRESENTE; PASSATO /
            //_________/ 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6; 1,2,3,4,5,6 / 1,2,3,4,5,6 / 2,3,4,5,6 / 1 / 1; 1 /
            ///////////,,,,,;,,,,,;,,,,,;,,,,,/,,,,,;,,,,,/,,,,,/,,,,//;/
            int row = 0;
            int splittedslash = 0;
            int splittedpoincomma = 0;
            int splittedcomma = 0;
            int splittedtratt = 0;

            List<string> simiList = new List<string>();
            string[] rows = System.IO.File.ReadAllLines(@"C:\Users\Studio\source\repos\Intelligence\Intelligence\Dictionary\ITA\ConjugationVerbs.txt");
            for (int i = 0; i <= rows.Count() - 1; i++)
            {
                if (rows[i].Contains('/') == true)
                {
                    string[] splitslash = rows[i].Split('/');
                    for (int j = 0; j <= splitslash.Count() - 1; j++)
                    {
                        if (rows[i].Contains(';') == true)
                        {
                            string[] splitpoincomma = splitslash[j].Split(';');
                            for (int k = 0; k <= splitpoincomma.Count() - 1; k++)
                            {
                                if (rows[i].Contains(',') == true)
                                {
                                    string[] splitcomma = splitslash[j].Split(',');
                                    for (int m = 0; m <= splitpoincomma.Count() - 1; m++)
                                    {
                                        if (rows[i].Contains('-') == true)
                                        {
                                            string[] splittrat = splitslash[j].Split('-');
                                            for (int n = 0; n <= splittrat.Count() - 1; n++)
                                            {
                                                AddIfEndsWith(splittrat[n]);

                                            }
                                        }
                                        else AddIfEndsWith(splitcomma[m]);
                                    }
                                }
                                else AddIfEndsWith(splitpoincomma[k]);
                            }
                        }
                        else AddIfEndsWith(splitslash[j]);
                    }
                }
                else { }

            }

            void AddIfEndsWith(string desin)
            {
                if (verb.EndsWith(desin) == true)
                    simiList.Add(desin);
            }

            string maxsim = "";
            foreach (string s in simiList)
                if (s.Count() > maxsim.Count()) maxsim = s;
            bool IsVerb = false;
            int ii = 0;
            do
            {
                if (rows[ii].Contains('/') == true)
                {
                    string[] splitslash = rows[ii].Split('/');
                    int jj = 0;
                    do
                    {
                        if (splitslash[jj].Contains(';') == true)
                        {
                            string[] splitpoincomma = splitslash[jj].Split(';');
                            int kk = 0;
                            do
                            {
                                if (splitpoincomma[kk].Contains(',') == true)
                                {
                                    string[] splitcomma = splitslash[kk].Split(',');
                                    int mm = 0;
                                    do
                                    {
                                        if (splitcomma[mm].Contains('-') == true)
                                        {
                                            string[] splittrat = splitslash[mm].Split('-');
                                            int nn = 0;
                                            do
                                            {
                                                if (verb.Contains(splittrat[nn]) == true)
                                                    IsVerb = IsThisDesin(splittrat[nn], ii, jj, kk, mm, nn);
                                                else
                                                    IsVerb = IsThisDesin(splittrat[nn], ii, jj, kk, mm, 0);
                                                nn++;
                                            } while (nn <= splittrat[nn].Count() - 1 || IsVerb == true);
                                        }
                                        else IsVerb = IsThisDesin(splitcomma[mm], ii, jj, kk, 0, 0);
                                        mm++;
                                    } while (mm <= splitcomma[mm].Count() - 1 || IsVerb == true);
                                }
                                else IsVerb = IsThisDesin(splitpoincomma[kk], ii, jj, 0, 0, 0);
                                kk++;
                            } while (kk <= splitpoincomma[kk].Count() - 1 || IsVerb == true);
                        }
                        else IsVerb = IsThisDesin(splitslash[jj], ii, 0, 0, 0, 0);
                        jj++;
                    } while (jj <= splitslash[jj].Count() - 1 || IsVerb == true);
                }
                else IsVerb = IsThisDesin(null, 0, 0, 0, 0, 0);
                ii++;
            } while (ii <= rows[ii].Count() - 1 || IsVerb == true);

            bool IsThisDesin(string desin, int a, int b, int c, int d, int e)
            {
                bool found = false;
                if (verb.Contains(desin) == true)
                {
                    found = true;
                    row = a;
                    splittedslash = b;
                    splittedpoincomma = c;
                    splittedcomma = d;
                    splittedtratt = e;
                    this.founddesin = desin;
                }
                return found;
            }

            if (founddesin != null)
            {
                this.coniug = rows[row].Substring(0, rows[row].IndexOf('/')).Trim();
                splittedcomma++;
                if (splittedslash == 0) modo = "infinito";
                if (splittedslash == 1) modo = "indicativo";
                if (splittedslash == 2) modo = "congiuntivo";
                if (splittedslash == 3) modo = "condizionale";
                if (splittedslash == 4)
                {
                    modo = "imperativo";
                    splittedcomma++;
                }
                if (splittedslash == 5) modo = "gerundio";
                if (splittedslash == 6) modo = "participio";

                if (splittedpoincomma == 0) tempo = "presente";
                if (splittedpoincomma == 1) tempo = "imperfetto";
                if (splittedpoincomma == 2) tempo = "remoto";
                if (splittedpoincomma == 4) tempo = "futuro";

                if (splittedcomma == 1) { persona = 1; quantita = "singolare"; }
                if (splittedcomma == 2) { persona = 2; quantita = "singolare"; }
                if (splittedcomma == 3) { persona = 3; quantita = "singolare"; }
                if (splittedcomma == 4) { persona = 1; quantita = "plurale"; }
                if (splittedcomma == 5) { persona = 2; quantita = "plurale"; }
                if (splittedcomma == 6) { persona = 3; quantita = "plurale"; }
            }

        }

        /*
        public void Verbll(string verb)
        {
            string[] rowsconjugation = System.IO.File.ReadAllLines
                (Util.GetPathFile("ConjugationVerbsDesin", "txt"));
            string essere = "essere/sono,sei,è,siamo,siete,sono;ero,eri,era,eravamo,eravate,erano;fui,fosti,fù,fummo,foste,furono;sarò,sarai,sarà,saremo,sarete,saranno/sia,sia,sia,siamo,siate,siano;fossi,fossi,fosse,fossimo,foste,fossero/sarei,saresti,sarebbe,saremmo,sareste,sarebbero/sii,sia,siamo,siate,siano/essendo/essente;stato/";
            string avere = "avere/ho,hai,ha,abbiamo,avete,hanno;avevo,avevi,aveva,avevamo,avevate,avevano;ebbi,avesti,ebbe,avemmo,aveste,ebbero;avrò,avrai,avrà,avremo,avrete,avranno/abbia,abbia,abbia,abbiamo,abbiate,abbiano; avessi,avessi,avesse,avessimo,aveste,avessero/avrei,avresti,avrebbe,avremmo,avreste,avrebbero/abbi,abbia,abbiamo,abbiate,abbiano/avendo/avente;avuto/";
            if (essere.Contains(verb) == true || avere.Contains(verb) == true)
            {
                Console.WriteLine("{0}", verb);
            }
            else
            {
                int i = 0;
                Dictionary<string, string> similars = new Dictionary<string, string>();
                do
                {
                    //imperativo o infinito e le forme riflessive
                    string[] pronounpersonal = new string[]
                    {
                        "mi", "me", "melo", "mela",
                        "ti", "te", "telo", "tela", "temi",
                        "si", "se", "selo", "sela", "glielo", "glieli", "gliela", "gliele", "gliene", "ne",
                        "ci", "ce", "celo", "cela",
                        "vi", "ve", "velo", "vela",
                    };
                    string radixdesin = null;
                    string[] moods = rowsconjugation[i].Split('/');
                    int j = 0;
                    do
                    {

                        //if (j == 0)
                        //{
                        //    radixdesin = moods[0].Substring(0, moods[0].Count() - 1).Trim();
                        //    int r = 0;
                        //    bool found = false;
                        //    do
                        //    {
                        //        if ((verb.EndsWith(radixdesin + pronounpersonal[r]) == true))
                        //        {
                        //            similars.Add(radixdesin + pronounpersonal[r], string.Format(i.ToString() + " " + j.ToString() + " " + 0.ToString() + " " + 0.ToString()));
                        //            found = true;
                        //        }
                        //        r++;
                        //    } while (r <= pronounpersonal.Count()-1 || found == true);
                        //}
                        if (moods[j].Contains(";") == true)
                        {
                            string[] temps = moods[j].Split(';');
                            int k = 0;
                            do
                            {
                                if (temps[k].Contains(",") == true)
                                {
                                    string[] persons = temps[k].Split(',');
                                    int l = 0;
                                    do
                                    {
                                        if (persons[l].Contains("-") == true)
                                        {
                                            string[] ways = persons[l].Split('-');
                                            // diverse voci per una persona (es. 1° sing pass. rem.)
                                            if ((verb.EndsWith(ways[0]) == true) && similars.ContainsKey(ways[0]) == false)
                                                similars.Add(ways[0], string.Format(i.ToString() + " " + j.ToString() + " " + k.ToString() + " " + l.ToString()));

                                            else if ((verb.EndsWith(ways[1]) == true) && similars.ContainsKey(ways[1]) == false)
                                                similars.Add(ways[1], string.Format(i.ToString() + " " + j.ToString() + " " + k.ToString() + " " + l.ToString()));
                                        }
                                        else
                                        {
                                            // una voce per una persona (es. tutte - {1° sing pass. rem.} di modo finito)
                                            if ((verb.EndsWith(persons[l]) == true || verb == persons[l]) && similars.ContainsKey(persons[l]) == false)
                                                similars.Add(persons[l], string.Format(i.ToString() + " " + j.ToString() + " " + k.ToString() + " " + l.ToString()));
                                        }
                                        l++;
                                    } while (l <= persons.Count() - 1);

                                    ///if (k == 4)
                                    // {
                                    //     int r = 0;
                                    //     bool found = false;
                                    //     do
                                    //     {
                                    //         if ((verb.EndsWith(pronounpersonal[r]) == true || verb == temps[k]) && similars.ContainsKey(temps[k]) == false)
                                    //         {
                                    //             similars.Add(temps[k], string.Format(i.ToString() + " " + j.ToString() + " " + k.ToString() + " " + 0.ToString()));
                                    //             found = true;
                                    //         }
                                    //         r++;
                                    //     } while (r <= pronounpersonal.Count() || found == true);
                                    // }
                                }
                                else
                                {
                                    // una voce per tempo di modo infinito
                                    if ((verb.EndsWith(temps[k]) == true || verb == temps[k]) && similars.ContainsKey(temps[k]) == false)
                                        similars.Add(temps[k], string.Format(i.ToString() + " " + j.ToString() + " " + k.ToString() + " " + 0.ToString()));
                                }
                                k++;
                            } while (k <= temps.Count() - 1);
                        }
                        else
                        {
                            // una voce per tempo per un modo infinito
                            if ((verb.EndsWith(moods[j]) == true || verb == moods[j]) && similars.ContainsKey(moods[j]) == false)
                                similars.Add(moods[j], string.Format(i.ToString() + " " + j.ToString() + " " + 0.ToString() + " " + 0.ToString()));
                        }
                        j++;
                    } while (j <= moods.Count() - 1);

                    i++;
                } while (i <= rowsconjugation.Count() - 1);


                int max = 0;
                string desinence = null;
                string conjuction = null;
                foreach (KeyValuePair<string, string> s in similars)
                {
                    if (s.Key.Count() >= max)
                    {
                        desinence = s.Key;
                        conjuction = s.Value;
                        max = s.Key.Count();
                    }
                }
                //Console.WriteLine("{0}: {1}",desinence, conjuction);
                string[] conj = conjuction.Split(' ');
                _Verb = verb;
                _Desinance_Conj = desinence;
                _Radix = verb.Substring(0, verb.Count() - desinence.Count()).Trim();

                string h = rowsconjugation[int.Parse(conj[0])];
                _Infiniteverb = h.Substring(0, h.IndexOf("/"));
                _Mood = int.Parse(conj[1]);
                _Temp = int.Parse(conj[2]) + 1;
                if (_Mood > 0 && _Mood < 5)
                    _Person = int.Parse(conj[3]) + 1;
                else _Person = -1;
            }
        }
        */
    }
}
