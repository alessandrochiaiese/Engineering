using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    class Etichetta
    {
        string nome;
        bool attivato;
        Etichetta categoria_madre;
    }
    enum Titolo
    {
        Dottore, Dottoressa, Professore, Professoressa, Studente, Studentessa,
        Signore,Signora
    }
    class QualificaContatto {
        Identita identita;
        Titolo titolo;
        QualificaContatto(Identita identita, Titolo titolo)
        {
            this.identita = identita;
            this.titolo= titolo;
        }
    }
    enum tipo_identita { persona, azienda}
    class Indirizzo  //recuperare l'albero completo mondiale
    {
        string via;
        string citta;
        string provincia;
        string cap; //VARCHAR diversi formati diverse nazioni
        string nazione;        
    }


    partial class Identita
    {

        public string nome;
        tipo_identita tipo_Identita;
        Indirizzo indirizzo;
        string partita_iva;
        string telefono;
        string cellulare;
        public string email;
        string sito_web;
        List<Etichetta> etichette;
        string pec_email;
        string codice_fiscale;
        string pa_index;

        /// <summary>
        /// breve report
        /// </summary>
        int opportunita { get { return 0; } set { } }
        int appuntamenti{ get { return 0; } set { } }
        int vendite{ get { return 0; } set { } }
        int acquisti{ get { return 0; } set { } }
        ///costruttore persona
        Identita(string nome, tipo_identita tipo_Identita, Indirizzo indirizzo, string telefono,  string cellulare,  string email,  List<Etichetta> etichette, string codice_fiscale)
        { }
        ///costruttore azienda 
        Identita(string nome, tipo_identita tipo_Identita,  Indirizzo indirizzo, string partita_iva, string telefono, string cellulare, string email,  string sito_web, List<Etichetta> etichette,  string pec_email, string codice_fiscale, string pa_index)
        { }
    }
    class Contatti
    {
        List<Identita> contatti;
        Contatti()
        {
            this.contatti = new List<Identita>();
        }
        Contatti(List<Identita> contatti)
        {
            this.contatti = contatti;
        }

    }
  
    
    #region Vendite&Acquisti
    enum TerminiPagamento {
        immediato,
        quindici_gg,
        ventuno_gg,
        trenta_gg,
        quarantacinque_gg,
        sessanta_gg,
        da_fatturare_fine_mese
    }
    partial class Vendite
    {
        Identita addetto_vendita;
        TerminiPagamento terminiPagamento;
    }
    partial class Acquisti
    {
        bool promemoria_ricezione;
        TerminiPagamento terminiPagamento;
    }
    partial class PuntoVendita
    {
        string codidice_a_barra;
        float punti_fedeltà;
    }
    enum PosizioneFiscale
    {
        Italia,
        RegimeIntraComunitarioPrivato,
        RegimeIntraComunitario,
        RegimeExtraComunitario
    } 
   
    partial class Identita {
        PosizioneFiscale posizione_fiscale;
        int index_settore;
        string settore;
        
        public static Dictionary<int, string> RecuperaSettori()
    { ​
        Dictionary<int,string> settori = new Dictionary<int, string>();
        settori.Add(1,"AGRICOLTURA, SILVICOLTURA E PESCA"​);
        settori.Add(2,"SERVIZI DI ALLOGGIO E RISTORAZIONE"​);
        settori.Add(3,"COMMERCIO ALL'INGROSSO E AL DETTAGLIO, RIPARAZIONE DI AUTOVEICOLI E MOTOCICLI");
        settori.Add(4,"ALTRE ATTIVITÀ DI SERVIZIO");
        settori.Add(5,"ATTIVITÀ DI SERVIZI AMMINISTRATIVI E DI SUPPORTO");
        settori.Add(6,"FORNITURA DI ENERGIA ELETTRICITÀ, GAS, VAPORE E ARIA CONDIZIONATA");
        settori.Add(7,"ATTIVITÀ DI APPROVVIGIONAMENTO IDRICO, FOGNATURE, GESTIONE DEI RIFIUTI E BONIFICA");
        settori.Add(8,"ATTIVITÀ MINERARIA E CAVE");
        settori.Add(9,"COSTRUZIONI");
        settori.Add(10,"ARTE, DIVERTIMENTI E PASSATEMPI");
        settori.Add(11,"ATTIVITÀ DELLE ORGANIZZAZIONI E ORGANISMI EXTRATERRITORIALI");
        settori.Add(12,"ATTIVITÀ DELLE FAMIGLIE COME DATORI DI LAVORO; ATTIVITÀ NON DIFFERENZIATE DI PRODUZIONE DI BENI E DI SERVIZI DELLE FAMIGLIE PER USO PROPRIO");
        settori.Add(13,"ATTIVITÀ FINANZIARIE E DI ASSICURAZIONE");
        settori.Add(14,"ATTIVITÀ IMMOBILIARI");
        settori.Add(15,"INFORMAZIONE E COMUNICAZIONE");
        settori.Add(16,"EDUCAZIONE");
        settori.Add(17,"INDUSTRIA MANIFATTURIERA");
        settori.Add(18,"PUBBLICA AMMINISTRAZIONE E DIFESA; PREVIDENZA SOCIALE OBBLIGATORIA");
        settori.Add(19,"ATTIVITÀ RELATIVE ALLA SALUTE UMANA E AL LAVORO SOCIALE");
        settori.Add(20,"ATTIVITÀ PROFESSIONALI, SCIENTIFICHE E TECNICHE");
        settori.Add(21,"TRASPORTI E STOCCAGGIO");
        return settori; }}
    #endregion

    #region Contabilità
    partial class Contabilita
    {
        void AggiungiContoBancario()
        {

        }
    }
    class ContoBancario
    {
        string numero_conto;
        string nome_titolare_conto { get { return titolare.nome; } }
        Identita titolare;
        string tipo;
        Banca banca;
    }
    class Banca
    {
        string nome;
        string codice_identificativo_banc_BIC_SWIFT;
        Indirizzo indirizzo_banca;
        string telefono;
        string email;
    }
    partial class Identita
    {
        List<ContoBancario> conti_bancari;
        void AggiungiContoBancario(ContoBancario conto_banc)
        {
            conti_bancari.Add(conto_banc);
        }
    }
    #endregion
}
