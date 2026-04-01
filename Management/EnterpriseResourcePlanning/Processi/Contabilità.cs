using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    enum MetodoPagamento
    {
        carta_di_debito,
        carta_di_credito,
        conto_digitale,
        paypal
    }
    enum StatoPagamento
    {
        in_pagamento,
        non_pagato,
        riversato,
        versato
    }
    enum Stato
    {
        confermata,
        annullata,
        bozza            
    }
    enum StatoSollecito
    {
        con_fatture_scadute,
        non_richiede_azione,
        richiede_azione
    }
    enum LivelloSollecito
    {
        in_massa,
        integer_vitae
    }
    struct Fattura {
        string numero;
        Identita cliente;
        data data_fattura;
        data scadenza;
        Attivita prossima_attivita;
        float imponibile;
        float totale;
        Stato stato;
        StatoPagamento statoPagamento;
        object documento_origine;
        string riferimento;
        Identita addetto_vendite;
        float imposta;
        float importo_dovuto;
    }
    struct Pagamenti
    {
        data data;
        string numero;
        Identita registro;
        MetodoPagamento metodoPagamento;
        Identita cliente;
        PagamentiRaggruppati pagamentiRaggruppati;
        float importo;
        Stato stato;

    }
    struct PagamentiRaggruppati
    {
        string riferimento;
        Banca banca;
        data data;
        float importo;
        Stato stato;
    }
    struct RecosontoSollecito
    {
        string nome;
        float totale_dovuto;
        float totale_inritardo;
        StatoSollecito statoSollecito;
        LivelloSollecito livelloSollecito;
    }
    class Contabilità
    {
        List<Fattura> fatture_clienti;
        List<Fattura> fatture_fornitori;
        List<Fattura> rimborsi;
        List<Fattura> note_credito;
        List<Pagamenti> pagamenti;
        List<PagamentiRaggruppati> pagamenti_raggruppati;
        List<Prodotti> prodotti;
        List<Identita> fornitori;
    }
}
