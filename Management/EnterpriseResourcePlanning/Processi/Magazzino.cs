using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    enum Stato
    {
        Annullato,
        NonPartito,
        AppenaPartito,
        Bozza,
        Meta,
        QuasiCompletato,
        Completato
    }
    struct RettificaInventario
    {
        string riferimento;
        data data;         
        Stato stato;
        List<Prodotto> prodotti;
    }
    struct Riferimenti
    {
        string prodotto;
        float a_disposizione;
        float previsione;
        data data_programmata;
        string percorso_preferito;
        float quantita_min;
        float quantita_max;
        float da_ordinare;

        Stato stato;
    }
    struct Trasferiemento
    {
        string riferimento;
        Identita contatto;
        data data_programmata;
        object documento_origine;
        Stato stato;
    }
    class Magazzino
    {
        int ricezioni { get { return -1; } }
        int ordini_consegna { get { return -1; } }

    }
    class Prodotti
    {
        string riferimento_interno;
        string nome;
        float prezzo_al_pubblico;
        object imposte;
        object imposte_fornitore;
        List<Prodotto> prodotti;
    }
    enum TipoProdotto
    {
        Consumabile,
        Servizio,
        Stoccabile
    }
    enum CategoriaProdotto
    {
        Tutti,
        Costoso,
        Scontabile
    }
    class Prodotto
    {
        string nome_prodotto;
        bool puo_essere_venduto;
        bool puo_essere_acquistato;
        TipoProdotto tipo_prodotto;
        CategoriaProdotto categoria_prodotto;
        string riferimento_interno;
        int codice_a_barre;
        float prezzo;
        float imposte;
        float costo;
        
        #region Acquisti
        float imposte_fornitore;
        #endregion
        
        #region Magazzino
        #region Logistica
        Identita responsabile;
        float peso;
        float voume;
        int tempo_risposta_al_cliente;
        #endregion

        string descrizione_per_ordini_di_consegna;
        string descrizione_per_ricezioni;
        #endregion

        #region Contabilita
        ContoDiRicavo condo_di_ricavo;
        ContoDiCosto condo_di_costo;
        #endregion
    }
    enum ContoDiRicavo { }
    enum ContoDiCosto { }
    struct OrdiniScarti
    {
        string riferimento;
        data data;
        Prodotto prodotto;
        float quantita;
        Stato stato;        
    }
}
