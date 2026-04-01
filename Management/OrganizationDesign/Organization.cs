
namespace Management.OrganizationDesign
{
    enum Organization_Structure
    {
        simple,
        profesional_burocrazy,
        mechanical_burocrazy,
        divisional,
        Adhocrazy
    }
    class Organization
    {
        string[] org_struct = new string[] {
        "simple",
        "profesional_burocrazy",
        "mechanical_burocrazy",
        "divisional",
        "Adhocrazy"
        };

        int[][] passing()
        {

            int[][] pass = new int[5][];
            pass[0] = new int[] { 2, 1, 1, 0, 1 };
            pass[1] = new int[] { 1, 2, 1, 0, 1 };
            pass[2] = new int[] { 1, 1, 2, 1, 1 };
            pass[3] = new int[] { 0, 0, 1, 2, 1 };
            pass[4] = new int[] { 1, 1, 1, 1, 2 };

            //                         s,    prof_b,  mec_b, div,   Adhoc
            //simple                   (1)   0.5      0.5     0     1 
            //profesional_burocrazy    0.5   (1)      0.5     0     0.5   
            //mechanical_burocrazy     0.5   0.5      (1)     0.5   0.5 
            //divisional               0     0        0.5     (1)   0.5 
            //Adhocrazy1               0.5   0.5      0.5     0.5   (1)  
            return pass;
        }
        string[][] contigenzy_passing()
        {
            string[][] pass = new string[5][];
            pass[0] = new string[] { "", "professionismo", "sviluppo, invecchiamento, controllo esterno, stabilità. sistema tecnico ad alto grado di regolazione", "", "complessità" };
            pass[1] = new string[] { "ostilità", "", "raggionalizzazione, conmtrollo esterno", "", "dinamismo, sperimentazione" };
            pass[2] = new string[] { "ostilità", "comlpessità", "", "crescita e diversificazione", "sofisticazione e automazione del sistema tecnico" };
            pass[3] = new string[] { "", "", "consolidamento controllo esterno, economie di scala", "", "eterogeneità ambiente, complessità e dinamismo interdipendenze divisionali" };
            pass[4] = new string[] { "ostilità", "età, successo", "successo con un programma o innavazione, controllo esterno","minori interdipendenze fra i diversi mercati", "" };
            return pass;
        }
    }
}
