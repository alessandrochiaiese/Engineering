DROP TABLE [_Master]
--Start with andamento_province
CREATE TABLE [dbo].[_Master]
(
    --data
    [Anno] INT NULL CHECK ([Anno]>1900 AND [Anno]> 2100),
    [Mese] INT NULL CHECK ([Mese]>0 AND [Mese]> 12),
    [Giorno] INT NULL CHECK ([Giorno]>0 AND [Giorno]> 31),
	--nazione
	[Codice_Nazione] INT NULL,
    [Denominazione_Nazione] NVARCHAR(50) NULL,
    [Sigla_Nazione] NVARCHAR(5) NULL,
	--regione
    [Codice_Regione] NVARCHAR(10) NULL,
    [Denominazione_Regione] NVARCHAR(50) NULL,
    [Sigla_Regione] NVARCHAR(5) NULL,
    [Nr_Banche_Regione] INT NULL,
    [Nr_Scuole_Regione] INT NULL,
    [Popolazione_Residenti_Regione] INT NULL,
    [Superficie_Km2_Regione] FLOAT NULL,
    [Densita_Abitanti/Km2_Regione] FLOAT NULL,
    [Numero_Comuni_Regione] INT NULL,
    [Numero_Province_Regione] INT NULL,
	--provincia
    [Codice_Provincia] NVARCHAR(10) NULL,
    [Denominazione_Provincia] NVARCHAR(50) NULL,
    [Sigla_Provincia]         NVARCHAR (2)    NULL,
	[Sigla_Provincia] NVARCHAR(5) NULL,
    [Popoloazione_Residenti_Provincia] INT NULL,
    [Superficie_Km2_Provincia] FLOAT NULL,
    [Densità_Abitanti/Km2_Provincia] FLOAT NULL,
    [Numero_Comuni_Provincia] INT NULL,
	--comune
	[Codice_Comune] NVARCHAR(10) NULL,
    [Denominazione_Comune] NVARCHAR(50) NULL,
    [Sigla_Comune] NVARCHAR(5) NULL,
    [Progressivo_Comune] NVARCHAR(4) NULL, 
    [Ripartizione_Geografica_Comune] NVARCHAR(50) NULL,
    [Sigla_Automobilistica_Comune] NVARCHAR(3) NULL, 
    [Codice_Catastale_Comune] NVARCHAR(5) NULL,

	--coordinate
    [lat]                     FLOAT		    NULL,
    [long]                    FLOAT		    NULL,
	--bollettino
    [Ricoverati_Con_Sintomi] INT NULL,
    [Terapia_Intensiva] INT NULL,
    [Totale_Ospedalizzati] INT NULL,
    [Isolamento_Domiciliare] INT NULL,
    [Totale_Positivi] INT NULL,
    [Variazione_Totale_Positivi] INT NULL,
    [Nuovi_Positivi] INT NULL,
    [Dimessi_Guariti] INT NULL,
    [Deceduti] INT NULL,
    [Totale_Casi] INT NULL,
    [Tamponi] INT NULL,
    [Casi_Testati] INT NULL,
	--macrodati
    [Debito] INT NULL,
    [PIL] INT NULL,
    [DebitoPIL] REAL NULL,
    [DeficitPIL] REAL NULL,
    [Inflazione] REAL NULL,
    [PIL_Reale] REAL NULL,
    [Disoccupazione] REAL NULL,
    [Spesa_Per_Interessi] REAL NULL,
    [Governo] NVARCHAR(50) NULL,
	--indici
    [Nome_Indice] NVARCHAR(50) NULL,
    [Prezzo_Indice] REAL NULL,
    [Apertura_Indice] REAL NULL,
    [Massimo_Indice] REAL NULL,
    [Minimo_Indice] REAL NULL,
    [Volume_Indice] NVARCHAR(50) NULL,
    [Cambio_Percent_Indice] NVARCHAR(50) NULL,
	--aereoporto     
    [Codice_Aereoporto] INT NULL,
    [Codice_IATA_Aereoporto] NVARCHAR(20) NULL,
    [Codice_ICAO_Aereoporto] NVARCHAR(20) NULL, 
    [Certificazione_Aereoporto] NVARCHAR(20) NULL,
    [Tipo_Aereoporto] NVARCHAR(50) NULL,
	--porto
    [Codice_Porto] INT NULL, 
    [Distanze_Medie_Dei_Porti_In_Km_Dalla_Stazione_Ferroviaria_Più_Vicina_Porto] REAL NULL,
    [Distanze_Medie_Dei_Porti_In_Km_Dall'aeroporto_Più_Vicino_Porto] REAL NULL,
    [Distanze_Medie_Dei_Porti_In_Km_Dal_Casello_Autostradale_Più_Vicino_Porto] REAL NULL,    
	[Capitaneria_Di_Porto_Porto] NVARCHAR(50) NULL,
	--ferrovia
    [Codice_Ferrovia] INT NULL,
    [Partenza_Ferrovia] NVARCHAR(50) NULL,
    [Destinazione_Ferrovia] NVARCHAR(50) NULL,
    [Proprietario_Ferrovia] NVARCHAR(50) NULL,
    [Tipo_Ferrovia] NVARCHAR(50) NULL,
    [Stato_Struttura_Ferrovia] NVARCHAR(50) NULL,
	--autostrada
    [Codice_Autostrada] NVARCHAR(3) NULL CHECK ([Codice_Autostrada] LIKE 'A%'),
    [Partenza_Autostrada] NVARCHAR(50) NULL,
    [Destinazione_Autostrada] NVARCHAR(50) NULL,
    [Denominazione_It_Autostrada] NVARCHAR(50) NULL,
    [Denominazione_En_Autostrada] NVARCHAR(50) NULL,
    [Connessione_Autostrada] NVARCHAR(50),
    [Appartenenza_Autostrada] NVARCHAR(30) NULL CHECK ([Codice_Autostrada] LIKE 'A%'),
    [Societa_Gestore_Autostrada] NVARCHAR(50) NULL,
    [Km_In_Esercizio_Autostrada] FLOAT NULL,
    [Km_In_Gestione_Autostrada] FLOAT NULL,
    [Stato_Gestione_Autostrada] NVARCHAR(50) NULL,
    [Tipo_Gestione_Autostrada] NVARCHAR(50) NULL,
    [Ente_Concedente_Autostrada] NVARCHAR(50) NULL,
	--tangenziale
    [Codice_Tangenziale] NVARCHAR(5) NULL CHECK ([Codice_Tangenziale] LIKE 'A%' OR [Codice_Tangenziale] LIKE 'R%'),
    [Denominazione_It_Tangenziale] NVARCHAR(50) NULL,
    [Denominazione_En_Tangenziale] NVARCHAR(50) NULL,
	--raccordo autostradale
    [Codice_Raccordi_Autostradali] NVARCHAR(10) NULL CHECK ([Codice_Raccordi_Autostradali] LIKE 'A%'),
    [Nome_Raccordi_Autostradali] NVARCHAR(50) NULL,
    [Km_Raccordi_Autostradali] FLOAT NULL,
    [Tratta_Raccordi_Autostradali] NVARCHAR(50) NULL,
	--traforo
    [Codice_Trafori] NVARCHAR(4) NULL CHECK ([Codice_Trafori] LIKE 'T%'),
    [Nome_Trafori] NVARCHAR(50),
	--ristorante
    [Nominativo_Ristorante] NVARCHAR(50) NULL,
    [Telefono_Ristorante] INT NULL,
    [Provregione_Ristorante] INT NULL,
    [Città_Ristorante] INT NULL,
    [Indirizzo_Ristorante] INT NULL,
	--ospedale
    [Codice_Regione_Ospedale] INT NULL,
    [Descrizione_Regione_Ospedale] NVARCHAR (50) NULL,
    [Codice_ASL_Territoriale_Ospedale] INT NULL,
    [Denominazione_ASL_Territoriale_Ospedale] NVARCHAR (50) NULL,
    [Codice_Azienda_Ospedale] INT NULL,
    [Codice_Struttura_Ospedale] INT NULL,
    [Denominazione_Struttura_Ospedale] NVARCHAR (50) NULL,
    [Partita_IVA_Ospedale] NVARCHAR(20) NULL,
    [Indirizzo_Ospedale] NVARCHAR (50) NULL,
    [CAP_Ospedale] NVARCHAR (5) NULL,
    [Comune_Ospedale] NVARCHAR(20) NULL,
    [Sigla_Provincia_Ospedale] NVARCHAR (3) NULL,
    [Codice_Comune_Ospedale] INT NULL,
    [Telefono_Ospedale] NVARCHAR (10) NULL,
    [Sito_Web_Ospedale] NVARCHAR (50) NULL,
    [E-Mail_Ospedale] NVARCHAR (50) NULL,
    [Codice_Tipo_Struttura_Ospedale] NVARCHAR (3) NULL,
    [Descrizione_Tipo_Struttura_Ospedale] NVARCHAR (50) NULL,
    [Natura_Giuridica_Ospedale] NVARCHAR (10) NULL,
    --[Giorno_Apertura_Ospedale] INT NULL,
    --[Mese_Apertura_Ospedale] INT NULL,
    --[Anno_Apertura_Ospedale] INT NULL,
    [Subcodice_Struttura_Interna_Ospedale] INT NULL,
    [Denominazione__Struttura_Interna_Ospedale] NVARCHAR (50) NULL,
    [Partita_IVA_Struttura_Interna_Ospedale] INT NULL,
    [Indirizzo__Struttura_Interna_Ospedale] NVARCHAR (50) NULL,
    [CAP__Struttura_Interna_Ospedale] INT NULL,
    [Comune__Struttura_Interna_Ospedale] NVARCHAR(20) NULL,
    [Sigla_Provincia__Struttura_Interna_Ospedale] NVARCHAR (3) NULL,
    [Codice_Comune_Struttura_Interna_Ospedale] INT NULL,
    [Telefono__Struttura_Interna_Ospedale] NVARCHAR (10) NULL,
    [Sito_Web__Struttura_Interna_Ospedale] NVARCHAR (50) NULL,
    [E-Mail__Struttura_Interna_Ospedale] NVARCHAR(50) NULL,
    --[Giorno_Apertura__Struttura_Interna_Ospedale] INT NULL,
    --[Mese_Apertura_Struttura_Interna_Ospedale] INT NULL,
    [Struttura_Interna_Ospedale] INT NULL,
    --[Anno_Apertura__Struttura_Interna_Ospedale] INT NULL,
    [Subcodice_Struttura_Interna_1_Ospedale] INT NULL,
    [Denominazione_Struttura_Interna_1_Ospedale] NVARCHAR (20) NULL,
    [Partita_IVA__Struttura_Interna_1_Ospedale] INT NULL,
    [Indirizzo_Struttura_Interna_1_Ospedale] NVARCHAR (50) NULL,
    [CAP_Struttura_Interna_1_Ospedale] INT NULL,
    [Comune_Struttura_Interna_1_Ospedale] NVARCHAR (20) NULL, 
    [Sigla_Provincia_Struttura_Interna_1_Ospedale] NVARCHAR (3) NULL,
    [Comune_Struttura_Interna_1_Ospedale] NVARCHAR (20) NULL,
    [Telefono_Struttura_Interna_1_Ospedale] NVARCHAR (10) NULL,
    [Sito_Web__Struttura_Interna_1_Ospedale] NVARCHAR (50) NULL,
    [E-Mail__Struttura_Interna_1_Ospedale] NVARCHAR (50) NULL,
    --[Giorno_Apertura_Struttura_Interna_1_Ospedale] INT NULL,
    --[Mese_Apertura_Struttura_Interna_1_Ospedale] INT NULL,
    --[Anno_Apertura_Struttura_Interna_1_Ospedale] INT NULL,

	--medico
    [Cognome_Medico] NVARCHAR (20) NULL,
    [Nome_Medico] NVARCHAR(10) NULL,
    [Sesso_Medico] NVARCHAR(2) NULL,
    [Attivita_Medico] NVARCHAR(10) NULL,
    [Data_Inizio_Attivita_Medico] DATE NULL,  
    [Denominaz_Azienda_Medico] NVARCHAR(50) NULL,
    [Denominaz_Distretto_Medico] NVARCHAR(50) NULL,
    [Denominaz_Ambito_Medico] NVARCHAR(50) NULL,
    [Massimale_Medico] INT NULL,
    [Massimale_In_Deroga_Medico] INT NULL,
    [Denominaz_Ambulatorio_Medico] NVARCHAR(50) NULL,
    [Ambulatorio_Primario_Medico] NVARCHAR(10) NULL,
    [Indirizzo_Amb_Medico] NVARCHAR(50) NULL,
    [Numero_Civico_Amb_Medico] INT NULL,
    [Cap_Amb_Medico] INT NULL,
    [Istat_Comune_Amb_Medico] INT NULL,
    [Denominazione_Comune_Amb_Medico] NVARCHAR(50) NULL,
    [Telefono_Primario_Amb_Medico] NVARCHAR(10) NULL,
    [Telefono_Secondario_Amb_Medico] NVARCHAR(10) NULL,
    [Email_Amb_Medico] NVARCHAR(50) NULL,
    [Codice_Associazione_Medico] INT NULL,
    [Denominaz_Associazione_Medico] NVARCHAR(20) NULL,
    [Codice_Regionale_Medico] NVARCHAR(20) NULL,
	--contratto fornitura
	fornitore NVARCHAR(200) NULL,
	stato_fornitore NVARCHAR(200) NULL,
	gruppo_articoli NVARCHAR(200) NULL,
	sottogruppo_articoli NVARCHAR(200) NULL,
	categoria NVARCHAR(200) NULL,
	sottocategoria NVARCHAR(200) NULL,
	tipologia_fornitura NVARCHAR(200) NULL,
	fornitura NVARCHAR(200) NULL,
	protocollo_atto_negoziale NVARCHAR(20) NULL,
	data_atto_negoziale DATE NULL,
	file_atto_negoziale NVARCHAR(200) NULL,
	integrazione_rettifica NVARCHAR(200) NULL,
	protocollo_integrazione_rettifica NVARCHAR(200) NULL,
	data_integrazione_rettifica NVARCHAR(200) NULL,
	file_integrazione_rettifica NVARCHAR(200) NULL,
	tipologia_cig NVARCHAR(200) NULL,
	cig NVARCHAR(200) NULL,
	quantita INT NULL,
	prezzo_unitario FLOAT NULL,
	totale_articolo FLOAT NULL,
	stato_contratto NVARCHAR(200) NULL,
	ceduti_commissario_straordinario NVARCHAR(200) NULL,
	note NVARCHAR(200) NULL,
	data_aggiornamento DATE NULL,
	--pagamento contratto fornitura
	protocollo_atto_negoziale NVARCHAR(20) PRIMARY KEY,
	totale_fornitura FLOAT NULL,
	totale_pagato FLOAT NULL,
	pagato_donazioni NVARCHAR(10) NULL,
	pagato_altri_fondi NVARCHAR(10) NULL,
	fondo_pagamento NVARCHAR(10) NULL,
	ceduti_commissario_straordinario NVARCHAR(10) NULL,
	note NVARCHAR(10) NULL,
	data_aggiornamento DATE
);

INSERT INTO [_Master] 
(
	[denominazione_regione],[denominazione_provincia]
)
SELECT ae.Regione,ae.Citta
FROM --andamento_nazionale AS an,
	 andamento_regioni AS ar,
	 andamento_province AS ap,
	 --autostrade AS au,
	 contratti_forniture AS cf,
	 pagamenti_contratti_forniture AS pcf,
	 
	 dati_demografici_provincia AS ddp,
	 dati_demografici_regione AS ddr,
	 elenco_comuni_italiani AS eci,
	 nr_banche_scuole_regioni AS bsr,
	 
	 FTSE_MIB AS fm,
	 Italy_40 AS i4,
	 macroeconomia AS m,
	 
	 medici_piemontesi AS mp,
	 ospedali_italiani AS oi,
	 
	 aereoporti AS ae,
	 ferrovie AS f,
	 opere_infrastrutture_portuali AS oip,
	 tangenziali AS ta,
	 traffico_aereo_2017 AS ta7,
	 traffico_aereo_2018 AS ta8,
	 trafori AS tr,
	 tratte_autostradali_in_concessione AS taic
WHERE (
		ae.Regione LIKE ap.denominazione_regione --AND
		--ae.Citta=ap.denominazione_provincia AND
		
		--ae.Regione=ar.denominazione_regione AND

		--ae.Citta=ddp.Denominazione_provincia AND

		--ae.Regione=ddr.Regione
	 -- ) AND
	 -- (
		--ap.denominazione_regione=ar.denominazione_regione AND
		--ap.denominazione_provincia=ddp.Denominazione_provincia AND

		--ap.denominazione_regione=ddr.Regione AND

		--ap.denominazione_regione=eci.Denominazione_Regione AND

		--ap.denominazione_regione=oi.DENOMINAZIONE_REGIONE-- AND


	  ) 
	  --AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --() AND
	  --()
	
