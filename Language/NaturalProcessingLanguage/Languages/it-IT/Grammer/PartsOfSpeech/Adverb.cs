using System.Collections.Generic;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Adverb
    {
        public List<string> before = new List<string>() { };
        public List<string> after = new List<string>() { };
        bool IsSimple;
        bool IsComplex;
        string _Adverb { get; set; }

        public Adverb() { _Adverb = null; }
        public Adverb(string adverb)
        {//scomporre la avverbio attraverso avverbi e preposizioni

        }

        List<string> IsCompost(string adverb)
        {
            List<string> list = new List<string>();
            int i = 0, b = 0;
            List<string> insiem = Vocabulary.GetLemmaWord("Select Lemma, Morpho From Adverb");
            insiem.AddRange(Vocabulary.GetLemmaWord("Select Lemma, Morpho From Prep_Sempl"));
            insiem.OrderByDescending(x => x.Length);
            bool IsEmpty = false;
            do
            {
                int j = 0;
                do
                {
                    if (adverb.Contains(insiem[j]) == true)
                    {
                        list.Add(insiem[j]);
                        adverb.Replace(insiem[j], "");
                    }
                    else IsEmpty = true;
                } while (j <= insiem.Count());

            } while (IsEmpty = true);
            return list;
        }
   

        public Dictionary<string, string[]> _Simple = new Dictionary<string, string[]>
        {
            {"tempo", new string[]{ "ancora","appena","domani","dopo","ecco","entro","ieri","immediato","improvviso","mai","minuto","mo'","oggi","onde","or","ora","poi","presto","quando","recente","sempre"} },
            {"quantità", new string[]{"assai","basso","breve","circa","corto","doppio","eccetera","lungo","meno","mezzo","molto","ne","niente","netto","pari","parecchio","parte","più","po'","poco","quasi","rado","raro","solo","spesso","subito","tardi","tardo"} },
            {"luogo", new string[]{ "davanti","dentro","dietro","dove","dritto","entro","fuori","giù","lì","onde","ove","presso","qua","qui","sopra","sotto","su","tanto","troppo" } },
            {"modo", new string[]{ "adagio,anche,ante,anzi,aperto,aulico,avanti,bene,caldo,caro,casual,chiuso,cioè,cola,come,contrario,contro,coperto,corrente,cosa,così,costa,crudo,diverso,distinto,dolce,donde,facile,fermo,fino,fitto,fondo,forte,già,giovane,gratis,gratuito,grosso,ibidem,idem,idest,indi,invece,issa,kappaò,kaputt,knock-out,k.o.,largo,leggero,lente,lento,libero,liscio,ma,magari,male,manco,max,migliore,mica,oltre,out,papale,peggio,piano,positivo,preciso,profondo,proprio,simile,stesso,tale,torto,tratto,tutto,uguale,vago,veloce,via,volentieri,propria" } },
            {"giudizio", new string[]{"certo","chente","chiaro","falso","forse","giusto","no","non","none","nulla","sì","sine","sino" } },
        };
        public Dictionary<string, string[]> _Composed = new Dictionary<string, string[]>
        {
            {"tempo", new string[]{ "allora","almeno","alquanto","altrieri","anzitempo","avantieri","domattina","dopodiché","dopodomani","dopopranzo","finora","immediato","improvviso","infine","infino","infra","minuto","oggidì","oggigiorno","oggimai","ognora","ormai","poc'anzi","posdomani","posdomattina","postieri","riecco","sinora","tuttodì","unquemai"} },
            {"quantità", new string[]{"abbastanza","altrettanto","assaissimo","cotanto","dappiù","dapprima","dimolto","dopotutto","frattanto","incirca","infrattanto","innanzitutto","intanto","intrattanto","neanche","nemmanco","nemmeno","neppure","nientedimanco","nientedimeno","nientemeno","nientepopodimeno","nullameno","oltremisura","parecchio","parimenti","peraltro","perlomeno","perlopiù","piuttosto","postutto","pressappoco","qualche","qualcosa","quantoché","quantomeno","quantunque","quasi","soltanto","sommesso","spessora","stamani","stamattina","stanotte","stasera","stavolta","talora","talotta","talvolta","tampoco","tuttavolta"} },
            {"luogo", new string[]{ "addentro","addietro","altrove","attraverso","colaggiù","colassù","costaggiù","costassù","dabbasso","daccapo","daccanto","dallato","dappertutto","dattorno","davvicino","didentro","didietro","difilato","difronte","difuori","dilungo","dintorno","diretro","disopra","disotto","distante","dove","dovunque","fuorivia","indentro","indietro","indosso","infuori","ingiù","insù","laddove","laggiù", "lassù", "ovunque", "quaggiù","quassù","quicentro","quiciritta","quinamonte","quinavalle","quincentro","quinciritta","sopraccoperta", "sopralluogo", "soprammano", "soprammisura", "soprammodo", "sopranimo", "soprannumero","soprapparto","soprappensiero","sopratterra","soprattetto","soprattutto","sopravvento","sossopra","sottaceto","sottacqua","sottecchi","sotterra","sottinsù","sottobanco","sottobordo","sottobraccio","sottocchio","sottochiave","sottocoperta","sottocosto","sottocute","sottofascia","sottogamba","sott'olio","sottomano","sottomercato","sottoporta","sottoprezzo","sottoritmo","sottosopra","sottoterra","sottotratto","sottovela","sottovento","sottovoce","sottovuoto","sottozero","suppergiù","tantosto","tuttafiata","tutt'al più" } },
            {"modo", new string[]{ "affondo","alfine","altrimenti","altrettale","ammodo","anzitutto","appieno","apposta","appresso","approposito","appunto","benanche","bentosto","caporiverso","caporovescio","caposotto","chissà","ciononostante","comecchessia","comunque","conforme","contropelo","contrassegno","controvento","controcorrente","controluce","controlume","contromano","controsole","controstomaco","controtempo","controvoglia","cotale","dappresso","dapprincipio","dassezzo","davvantaggio", "diverso","dianzi","dipoi","dipresso","diretto","diritto","eccome","fermoposta","finanche","fuorimisura","giammai","granché","grossomodo","immerito","improprio","impune","innante","innanzi","inclusive","incontrario","insino","insomma","magari","malvolentieri","oltracciò","oltremodo","perbene","perfino","persino","pressoché","tuttoché","vattelappesca","viceversa","viemeglio","volentieri" } },
            {"giudizio", new string[]{"addirittura","affatto","altresì", "altronde", "bensì", "davvero", "invero", "mainò", "maisì", "perché", "purtroppo", "putacaso", "se mai", "semmai", "senno", "se non che", "siccome", "signornò", "signorsì", "tuppertù", "tuttavia" } },
        };
        public bool EndWithmente(string word)
        {
            bool isaadv = false;
            if (word.EndsWith("mente")) isaadv = true;
            return isaadv;
        }
    }


}
