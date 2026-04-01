using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    class CustomRelationshipManagement
    {
        /// <summary>
        /// Lista flussi
        /// </summary>
        List<Flusso> flussi;
        void AggiungiFlusso(Flusso flusso) {
            flussi.Add(flusso);
        }
        /// <summary>
        /// Lsita attività
        /// </summary>
        List<Attivita> attivita;
        List<Identita> clienti;
        List<Team> gruppi_lavoro;
    }
    struct Flusso
    {
        string contatto;
        string opportunita;
        string email;
        string telefono;
        float ricavi_previsti;
    }
    class Attivita
    {
        string opportunita;
        string email;
        string telefono;
        string deadline;
        float ricavi_previsti;
        string fase;
        Attivita prossima_attivita;
    }
    class Team
    {
        string nome;
        Identita capo;
        List<Identita> membri;
    }
}
