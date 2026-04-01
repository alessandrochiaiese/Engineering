using System.Collections.Generic;
using System.Linq;

namespace Language.NaturalProcessinglanguage.Languages.it_IT.Grammer
{
    public class Conjuction
    {
        public List<string> before = new List<string>() { "cong" };
        public List<string> after = new List<string>() { "cong" };
        public string _Conjuction { get; set; }
        public Conjuction() { }
        public Conjuction(string conj) { }
  

        static string simple = "adesso,anche,ancora,anzi,avanti,che,come,comunque,cioè,così,donde,dopo,dove,e,ebbene,eccetto,ed,eo,ergo,ma,magari,meno,mentre,o,od,ora,ove,però,poi,poscia,prima,pure,quando,quare,quasi,quindi,ratto,salvo,se,seconda,senza,sia,solo,subito";
        static string composed = "abbenché,acché,accio,acciocché,adunque,affinché,affine,allora,allorché,allorquando,ancorché,ancorquando,anziché,appena,avvegnaché,basta,benché,beninteso,bensì,casomai,comecché,conciofosseché,conciofossecosaché,conciossiacosaché,conciossiaché,conforme,contuttoché,contuttociò,cosicché,cotalché,dacché,dappoiché,difatti,dopoché,dunque,epperò,eppure,essendoché,finattantoché,finché,fintantoché,fuorché,giacché,imperché,imperciò,imperciocché,impero,imperocché,innanzi,infatti,inoltre,intanto,laddove,laonde,lorché,malgrado,neanche,nemmanco,nemmeno,neppure,nientedimeno,nientemeno,nonché,nondimanco,nondimeno,nonostante,nonpertanto,nulladimanco,nulladimeno,ogniqualvolta,oltreché,onde,oppure,orbene,ossia,ovvero,perché,perciò,perciocché,perloché,perocché,pertanto,piuttosto,poiché,purché,qualora,qualvolta,quandunque,quantoché,quantunque,quasiché,sebbene,seconda,secondoché,se mai,sempre che,sennonché,se non che,seppure,sibbene,sicché,siccome,sinattantoché,sinché,sintantoché,soltanto,stanteché,talché,talmente,talmenteché,tanto,tosto,tranne,tuttafiata,tuttavia,tuttavolta,tuttoché, viceversa";
        public List<string> _Simple = simple.Split(',').ToList();
        public List<string> _Composed = composed.Split(',').ToList();

        public Dictionary<string, string[]> Coordinant = new Dictionary<string, string[]>
        {
            {"copulativa_postiva", new string[]{"a","anche", "pure","inoltre","ancora", "perfino", "altresì"} },
            {"copulativa_negativa", new string[]{"nè","neanche", "neppure", "nemmeno"} },
            {"disgiuntive", new string[]{ "o", "oppure", "altrimenti", "ovvero", "ossia" } },
            {"avversative", new string[]{ "invece", "mentre", "se non che", "al contrario", "per altro", "ma", "tuttavia", "però", "pure", "eppure", "anzì", "sì", "nonostante", "nondimeno", "bensì", "piuttosto", "ciò nonostante" } },
            {"conclusive", new string[]{"dunque","perciò", "quindi", "pertanto", "allora", "per cui", "cosicchè", "inoltre", "eppure", "insomma", "così" } },
            {"dichiarative", new string[]{"infatti","difatti", "invero","cioè","ossia","ovvero","vale a dire", "in effetti", "in realtà"} },
            {"correlative_iterate", new string[]{"e","o","nè","sia","ora", "sia che"} },
            {"correllativa_variabile", new string[]{"non solo ... ma anche","tanto ... quanto", "tale ... quale", "così ... come", "come ... così"} }
        };
        public Dictionary<string, string[]> Subordinant = new Dictionary<string, string[]>
        {
            {"casuali", new string[]{"siccome","poichè", "perchè", "in quanto che", "giacchè", "dacchè", "dal momento che", "per via che", "visto che", "dato che", "come"} },
            {"finali", new string[]{"affinchè", "perchè", "acciocchè"} },
            {"consecutive", new string[]{"cosicchè","tanto che", "in modo che", "così ... che", "tanto ... che"} },
            {"temporali", new string[]{"quando","finchè", "fin quando", "fintantoche", "da che", "da quando", "dopo che", "prima che", "intanto che", "(non) appena", "ogni qual volta", "ogni volta che", "ora che", "mentre" } },
            {"dichiarative", new string[]{"anche se", "anche quando", "qualora","nonostante","benche", "sebbene", "quantunque"} },
            {"condizionali", new string[]{"che","come" } },
            {"modali", new string[]{"se","qualora", "purchè", "a condizione che", "a patto che", "laddove" } },
            {"avversative", new string[]{"mentre","quando"} },
            {"eccettuative", new string[]{"come","come se", "nel modo che"} },
            {"interrogative_dirette", new string[]{"come","come se", "nel modo che"} },
            {"comparative", new string[]{"come","come se", "nel modo che"} },
            {"relative", new string[]{"il quale","la quale", "i quali", " le quali", "cui", "che", "chi"} }
        };
        
        public static List<string> GetAllConjunction(Dictionary<string, string[]> linker)
        {

            List<string> result = new List<string>() { };

            foreach (KeyValuePair<string, string[]> t in linker)
            {
                foreach (string e in t.Value)
                {
                    result.Add(e);
                }
            }
            return result;
        }
        public static string GetKey(Dictionary<string, string[]> linker, string cong)
        {
            string result = null;
            foreach (string[] value in linker.Values)
                if (value.Contains(cong) == true)
                { }
            return result;
        }


    }

}
