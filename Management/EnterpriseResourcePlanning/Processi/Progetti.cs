using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    class Progetti
    {
        string nome_progetto;
        Identita resposnabile;
        string email { get { return resposnabile.email; } }
    }
    enum StatoKanban
    {
        Rosso, Giallo, Bianco
    }
    enum Fase
    {
         
    }
    struct lavoro
    {
        string titolo;
        string progetto;
        Identita assegnato_a;
        Attivita pèrossima_attivita;
        List<Etichetta> etichette;
        data scadenza;
        StatoKanban statokanban;
        Fase fase;
    }
    class Lavori
    {
        string nome_progetto;
        Identita resposnabile;
        string email { get { return resposnabile.email; } }
    }
}
