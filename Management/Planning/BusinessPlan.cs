using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management
{
    class BusinessPlanSemplified
    {
        //1. IDEA IMPRENDITORIALE
        //1.1 Descrizione dell’idea imprenditoriale
        //1.2 Elementi di innovatività dell’idea imprenditoriale

        //2. GRUPPO PROPONENTE
        //2.2 Curricula dei soci e ruolo dei soggetti proponenti e di eventuali partner della start up.

        //3. PRODOTTI E/O SERVIZI OFFERTI
        //3.1 Descrizione, caratteristiche e vantaggi dei prodotti e/o servizi offerti
        //3.2 Modalità di offerta e tempi di realizzazione.

        //4. ANALISI/STIMA DELLA DOMANDA E DELL’OFFERTA DEL MERCATO
        //4.1 Analisi della domanda
        //4.2 Analisi dei potenziali clienti
        //4.3 Analisi della concorrenza.

        //5. PIANO DI MARKETING
        //5.1 Analisi punti di forza/debolezza e opportunità/minacce per l’iniziativa imprenditoriale
        //5.2 Politica di prodotto, di promozione, di distribuzione e di prezzo
        //5.3 Piano delle vendite

        //6. PIANI OPERATIVI
        //6.1 Il piano degli investimenti della start up
        //6.2 Le scelte di produzione e/o di erogazione dei servizi
        //6.4 Le scelte di approvvigionamento

        //7. STRUTTURA ORGANIZZATIVA E SOCIETARIA
        //7.1 Struttura organizzativa prescelta(organigramma)
        //7.5 Sede della società

        //8. PIANO ECONOMICO FINANZIARIO
        //8.1 Conto economico previsionale(triennale)
        //8.2 Prospetto previsionale fonti e impieghi(triennale)

    }
    class BusinessPlan
    {
        //1. IDEA IMPRENDITORIALE
        class BusinessIdea
        {
            //1.1 Descrizione dell’idea imprenditoriale
            //1.2 Elementi di innovatività dell’idea imprenditoriale
            List<string> InnovationElements = new List<string>() { };
            //1.3 Relazione tra il contenuto tecnologico dell’idea e l’Università di appartenenza
            Matrix correlation;
            //1.4 Collaborazioni attivate o da attivare per lo sviluppo dell’idea imprenditoriale
            //1.5 Missione e obiettivi della costituenda società
            List<string> Missions = new List<string>() { }; //MacroActivities
            List<string> Targets = new List<string>() { };
        }

        //2. GRUPPO PROPONENTE
        class Team
        {
            //2.1 Profili professionali e ruolo dei soggetti proponenti e di eventuali partner
            struct HumanResource
            {
                string name;
                string surname;
                string email;
                string telephone;
                List<string> qualification; //about topic explained at university
                string[] capabilities; //acquired with experience
                string[] kwnoledges; //acquired with studies about university appartenance
            }
            Dictionary<int, HumanResource> members = new Dictionary<int, HumanResource>() { };
            //2.2 Curricula dei soci e ruolo dei soggetti proponenti e di eventuali partner della start up
            //2.3 Persona di riferimento
        }
        
        //3. PRODOTTI E/O SERVIZI OFFERTI
        class ProductsServices
        {
            //3.1 Descrizione, caratteristiche e vantaggi dei prodotti e/o servizi offerti
            struct offering
            {
                string name;
                string description;
                List<string> characteristics;
                List<string> advantages;
            }
            List<offering> Products = new List<offering>() { };
            //3.2 Modalità di offerta e tempi di realizzazione.         //Gant Computational (WBS)
            //3.3 Patrimonio brevettuale disponibile.
        }
       
        //4. ANALISI/STIMA DELLA DOMANDA E DELL’OFFERTA DEL MERCATO
        class EstimationMarketOffer
        {
           //4.1 Analisi della domanda   
            //    Research automation (Analysies Sentiment?)
            //4.2 Analisi dei potenziali clienti
            List<string> customers;
            //4.3 Analisi della concorrenza.
            //    Search Concorrence
        }
        
        //5. PIANO DI MARKETING
        class MarketingPlan
        {   
            //5.1 Analisi punti di forza/debolezza e opportunità/minacce per l’iniziativa imprenditoriale (SWOT)
            List<string> Strenght;
            List<string> Weakness;
            List<string> Opprtunities;
            List<string> Threats;
            //5.2 Segmentazione del mercato e scelte di marketing 
            //    Segmentation Customer
            //5.3 Politica di prodotto, di promozione, di distribuzione e di prezzo
            //5.4 Piano delle vendite
            //5.5 Analisi economica delle commesse
        }
      
        //6. PIANI OPERATIVI.
        class OperativePlan
        {
            
            //6.1 Il piano degli investimenti della start up
            //6.2 Le scelte di produzione e/o di erogazione dei servizi
            //6.3 Il piano delle risorse umane
            //6.4 Le scelte di approvvigionamento
        }           
       
        //7. STRUTTURA ORGANIZZATIVA E SOCIETARIA
        class Organigramm
        {
            //7.1 Struttura organizzativa prescelta (organigramma)
            //7.2 Forma giuridica e capitale sociale
            //7.3 Compagine Societaria
            //7.4 Organi Societari 
            //7.5 Sede della società
        }
        
        //8. PIANO ECONOMICO FINANZIARIO
        class EconomyFinancePlan
        {
            //8.1 Conto economico previsionale (triennale)
            //8.2 Prospetto previsionale fonti e impieghi (triennale)
            //8.3 Analisi del Cash Flow
        }
    }
    class ExecutiveSummary
    {
        //Reasumize all point definied in the business plan in one page
    }
}
