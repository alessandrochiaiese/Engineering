--ALTER DATABASE CURRENT
--ADD FILE
--(
--NAME = covid19
--, FILENAME = N'C:\Users\Studio\source\repos\TISDatabase\COVID19\covid19.mdf'
--, SIZE = 3MB
--, MAXSIZE = UNLIMITED
--, FILEGROWTH = 100MB
--) TO FILEGROUP [PRIMARY]

--ALTER DATABASE CURRENT
--ADD LOG FILE
--(
--NAME = covid19_log
--, FILENAME = N'C:\Users\Studio\source\repos\TISDatabase\COVID19\covid19_log.ldf'
--, SIZE = 3MB
--, MAXSIZE = UNLIMITED
--, FILEGROWTH = 100MB
--)
DROP TABLE [_Master]
----Start with andamento_province
--CREATE TABLE [dbo].[_Master] (
--    [data]                    DATETIME     NOT NULL,
--    [stato]                   NVARCHAR (3)    NULL,
--    [codice_regione]          NVARCHAR (3)    NOT NULL,
--    [denominazione_regione]   NVARCHAR (40) NULL,
--    [codice_provincia]        NVARCHAR (3)    NOT NULL,
--    [denominazione_provincia] NVARCHAR (40) NULL,
--    [sigla_provincia]         NVARCHAR (2)    NULL,
--    [lat]                     FLOAT		   NOT NULL,
--    [long]                    FLOAT		   NOT NULL,
--    [totale_casi]             INT          NULL,
--    CONSTRAINT Pk_Master PRIMARY KEY ([data], [codice_provincia], [lat],[long])
--);
----ALTER TABLE [dbo].[_Master]
----DROP CONSTRAINT Pk_Master;
----Delete all attribute
--ALTER TABLE [dbo].[_Master]
--DROP [data],[stato],[codice_regione],[denominazione_regione],[codice_provincia],[denominazione_provincia],[sigla_provincia],[lat],[long],[totale_casi];
---------------------------------------------------------------------------------------------------

--pagamenti contratti forniture
--Adding First candidate superkey
CREATE TABLE [dbo].[_Master]
(
	[_id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[_data] DATE,
	--[_Anno] INT NULL CHECK ([Anno]>1900 AND [Anno]> 2100),
	--[_Mese] INT NULL CHECK ([Mese]>0 AND [Mese]> 12),
    --[_Giorno] INT NULL CHECK ([Giorno]>0 AND [Giorno]> 31),
	[_lat] FLOAT,
	[_long] FLOAT,
);
--Adding andamento regione//bollettino
ALTER TABLE [_Master]
ADD 
    [_ricoverati_con_sintomi]     INT             NULL,
    [_terapia_intensiva]          INT             NULL,
    [_totale_ospedalizzati]       INT             NULL,
    [_isolamento_domiciliare]     INT             NULL,
    [_totale_positivi]            INT             NULL,
    [_variazione_totale_positivi] INT             NULL,
    [_nuovi_positivi]             INT             NULL,
    [_dimessi_guariti]            INT             NULL,
    [_deceduti]                   INT             NULL,
    [_tamponi]                    INT             NULL,
    [_casi_testati]               INT             NULL;

-- adding attribute about nation
ALTER TABLE [dbo].[_Master]
ADD --CONSTRAINT Pk_Master PRIMARY KEY([data], [lat], [long]),
	
	[_denominazione_nazione] NVARCHAR(50) NULL,
    [_sigla_nazione] NVARCHAR(5) NULL--,
    --[_numero_autostrade] INT NULL,
    --[_numero_ferrovie] INT NULL,
    --[_numero_raccordi_autostradali] INT NULL,
    --[_numero_tangenziali] INT NULL,
    --[_numero_trafori] INT NULL,
;
-- adding attribute about region
ALTER TABLE [dbo].[_Master]
ADD --CONSTRAINT Pk_Master PRIMARY KEY([data], [lat], [long]),
	
	[_codice_regione] NVARCHAR(50) NULL,
    [_denominazione_regione] NVARCHAR(50) NULL,
    [_sigla_regione] NVARCHAR(5) NULL,
    [_popoloazione_residenti_regione] INT NULL,
    [_superficie_km2_regione] FLOAT NULL,
    [_densità_abitanti_km2_regione] FLOAT NULL,
    [_totale_casi_regione] INT NULL,
    [_numero_comuni_regione] INT NULL,
    [_numero_province_regione] INT NULL,
    [_numero_banche_regione] INT NULL,
    [_numero_scuole_regione] INT NULL,
    [_numero_ristoranti_regione] INT NULL,
    [_numero_ospedali_regione] INT NULL,
    [_numero_aereoporti_regione] INT NULL,
    [_numero_porti_regione] INT NULL
;
-- adding attribute about province
ALTER TABLE [dbo].[_Master]
ADD --CONSTRAINT Pk_Master PRIMARY KEY([data], [lat], [long]),
	
	[_codice_province] NVARCHAR(50) NULL,
	[_denominazione_province] NVARCHAR(50) NULL,
    [_sigla_province] NVARCHAR(5) NULL,
    [_popolazione_residenti_province] INT NULL,
    [_superficie_km2_province] FLOAT NULL,
    [_densita_abitanti_km2_province] FLOAT NULL,
    [_totale_casi_province] INT NULL,
    [_numero_comuni_province] INT NULL
;
-- adding attribute about comune
ALTER TABLE [dbo].[_Master]
ADD
    [_denominazione_comune] NVARCHAR (100) NULL,
    [_ripartizione_geografica] NVARCHAR (50)  NULL,
    [_sigla_automobilistica_comune] NVARCHAR (20)  NULL,
    [_codice_catastale_comune] NVARCHAR (20)  NULL,
    [_popolazione_legale_comune_2011] NVARCHAR (20)  NULL
;

-- adding attribute about pagamenti contratti forniture
ALTER TABLE [dbo].[_Master]
ADD --CONSTRAINT Pk_Master PRIMARY KEY([data], [lat], [long]),
	_protocollo_atto_negoziale NVARCHAR(20),
	_totale_fornitura FLOAT NULL,
	_totale_pagato FLOAT NULL,
	_pagato_donazioni NVARCHAR(10) NULL,
	_pagato_altri_fondi NVARCHAR(10) NULL,
	_fondo_pagamento NVARCHAR(10) NULL,
	_ceduti_commissario_straordinario NVARCHAR(10) NULL,
	_note NVARCHAR(10) NULL--,
	--_data_aggiornamento DATE
;
-- adding attribute about contratti forniture
ALTER TABLE [dbo].[_Master]
ADD
	_fornitore NVARCHAR(200) NULL,
	--_stato_fornitore NVARCHAR(200) NULL,
	_gruppo_articoli NVARCHAR(200) NULL,
	_sottogruppo_articoli NVARCHAR(200) NULL,
	_categoria NVARCHAR(200) NULL,
	_sottocategoria NVARCHAR(200) NULL,
	_tipologia_fornitura NVARCHAR(200) NULL,
	_fornitura NVARCHAR(200) NULL,
	--_protocollo_atto_negoziale NVARCHAR(20) NULL,
	--_data_atto_negoziale DATE NULL,
	_file_atto_negoziale NVARCHAR(200) NULL,
	_integrazione_rettifica NVARCHAR(200) NULL,
	_protocollo_integrazione_rettifica NVARCHAR(200) NULL,
	_data_integrazione_rettifica NVARCHAR(200) NULL,
	_file_integrazione_rettifica NVARCHAR(200) NULL,
	_tipologia_cig NVARCHAR(200) NULL,
	_cig NVARCHAR(200) NULL,
	_quantita INT NULL,
	_prezzo_unitario FLOAT NULL,
	_totale_articolo FLOAT NULL,
	_stato_contratto NVARCHAR(200) NULL--,
	--_ceduti_commissario_straordinario NVARCHAR(200) NULL,
	--_note NVARCHAR(200) NULL,
	--_data_aggiornamento DATE NULL
;
-- adding attribute about ospedali
ALTER TABLE [dbo].[_Master]
ADD
  --Anno                            INTEGER  NOT NULL 
  --_codice_regione                  INTEGER  NOT NULL,
  --_descrizione_regione             VARCHAR(21) NOT NULL,
   _codice_azienda                  INTEGER  NULL
  ,_tipo_azienda                    INTEGER  NULL
  ,_codice_struttura                INTEGER  NULL
  ,_denominazione_struttura         VARCHAR(40) NULL
  ,_indirizzo                       VARCHAR(40) NULL
  --,_codice_comune                   INTEGER  NOT NULL
  --,_comune                          VARCHAR(27) NOT NULL
  --,_sigla_provincia                 VARCHAR(2) NOT NULL
  ,_codice_tipo_struttura           NUMERIC(3,1) NULL
  ,_descrizione_tipo_struttura      VARCHAR(88) NULL
  ,_tipo_di_disciplina              VARCHAR(14) NULL
  --,_posti_letto_degenza_ordinaria   INT NOT NULL
  --,_posti_letto_degenza_a_pagamento INT NOT NULL
  --,_posti_letto_day_hospital        INT NOT NULL
  --,_posti_letto_day_surgery         INT NOT NULL
  ,_totale_posti_letto              INT NULL

;
-- adding attribute about MORTI PER REGIONI (SOMMANDO DA COMUNI)
ALTER TABLE [dbo].[_Master]
ADD
   _cl_eta NVARCHAR(30) 
		--_cl_eta: eta in classi
		--0= 0
		--1=1-4
		--2=5-9
		--3=10-14
		--4=15-19
		--5=20-24
		--6=25-29
		--7=30-34
		--8=35-39
		--9=40-44
		--10=45-49
		--11=50-54
		--12=55-59
		--13=60-64
		--14=65-69
		--15=70-74
		--16=75-79
		--17=80-84
		--18=85-89
		--19=90-94
		--20=95-99
		--21=100+
  ,_nr_m_morti INT
  ,_nr_f_morti INT
  ,_nr_t_morti INT
;
----Insert data andamento province
--INSERT INTO [_Master] (_data,_lat,_long,_sigla_nazione,_codice_regione,_denominazione_regione,_codice_province,_denominazione_province,_sigla_province,_totale_casi)
--SELECT
--ap.[data],ap.[lat],ap.[long],ap.[stato],ap.[codice_regione],ap.[denominazione_regione],ap.[codice_provincia],ap.[denominazione_provincia],ap.[sigla_provincia],ap.[totale_casi]
--FROM [andamento_province] AS ap;

----Insert data andamento_province & andamento_regioni
INSERT INTO [_Master] (

_data,

_lat,
_long,

_ricoverati_con_sintomi,
_terapia_intensiva,
_totale_ospedalizzati,
_isolamento_domiciliare,
_totale_positivi,
_variazione_totale_positivi,
_nuovi_positivi,
_dimessi_guariti,
_deceduti,
_tamponi,
_casi_testati,

_denominazione_nazione,
_sigla_nazione,

_codice_regione,
_denominazione_regione,
_sigla_regione,
_popoloazione_residenti_regione,
_superficie_km2_regione,
_densità_abitanti_km2_regione,

_codice_province,
_denominazione_province,
_sigla_province,
_popolazione_residenti_province,
_superficie_km2_province,
_densita_abitanti_km2_province,

_protocollo_atto_negoziale,
_totale_fornitura,
_totale_pagato,
_pagato_donazioni,
_pagato_altri_fondi,
_fondo_pagamento,

_fornitore,
_gruppo_articoli,
_sottogruppo_articoli,
_categoria,
_sottocategoria,
_tipologia_fornitura,
_fornitura,
_file_atto_negoziale,
_integrazione_rettifica,
_protocollo_integrazione_rettifica,
_data_integrazione_rettifica,
_file_integrazione_rettifica,
_tipologia_cig,
_cig,
_quantita,
_prezzo_unitario,
_totale_articolo,
_stato_contratto,

_denominazione_comune,
_ripartizione_geografica,
_sigla_automobilistica_comune,
_codice_catastale_comune,
_popolazione_legale_comune_2011/*,

_totale_posti_letto,

_cl_eta,_nr_m_totali,_nr_f_totali,_nr_t_totali*/
)
SELECT

CONVERT(NVARCHAR(10), ar.[data], 101),

ar.lat,
ar.long,

ar.ricoverati_con_sintomi,
ar.terapia_intensiva,
ar.totale_ospedalizzati,
ar.isolamento_domiciliare,
ar.totale_positivi,
ar.variazione_totale_positivi,
ar.nuovi_positivi,
ar.dimessi_guariti,
ar.deceduti,
ar.tamponi,
ar.casi_testati,

N'Italia',
ar.stato,

ar.codice_regione,
ar.denominazione_regione,
ddp.Reg,
ddr.Popolazione_residenti,
ddr.Superficie_km2,
ddr.Densita_abitantikm2,

ap.codice_provincia,
ap.denominazione_provincia,
ap.sigla_provincia,
ddp.Popolazione_Residenti,
ddp.Superficie_km2,
ddp.Densita_abitantikm2,

pcf.protocollo_atto_negoziale,
pcf.totale_fornitura,
pcf.totale_pagato,
pcf.pagato_donazioni,
pcf.pagato_altri_fondi,
pcf.fondo_pagamento,

cf.fornitore,
cf.gruppo_articoli,
cf.sottogruppo_articoli,
cf.categoria,
cf.sottocategoria,
cf.tipologia_fornitura,
cf.fornitura,
cf.file_atto_negoziale,
cf.integrazione_rettifica,
cf.protocollo_integrazione_rettifica,
cf.data_integrazione_rettifica,
cf.file_integrazione_rettifica,
cf.tipologia_cig,
cf.cig,
cf.quantita,
cf.prezzo_unitario,
cf.totale_articolo,
cf.stato_contratto,

eci.Denominazione_it,
eci.Ripartizione_geografica,
eci.Sigla_automobilistica,
eci.Codice_Catastale_comune,
eci.Popolazione_legale_2011
/*,
SUM(o.Totale_posti_letto),

AVG(cgd.CL_ETA),SUM(cgd.M_20),SUM(cgd.F_20),SUM(cgd.T_20)
*/
FROM
((((((([andamento_province]AS ap
 JOIN [andamento_regioni] AS ar ON ap.codice_regione=ar.codice_regione AND CONVERT(NVARCHAR(10), ap.[data], 101)=CONVERT(NVARCHAR(10), ar.[data], 101)) 
 JOIN [contratti_forniture] AS cf ON CONVERT(NVARCHAR(10), ap.[data], 101)=CONVERT(NVARCHAR(10), cf.data_atto_negoziale, 101) AND ap.stato=cf.stato_fornitore)
 JOIN [pagamenti_contratti_forniture] AS pcf ON cf.protocollo_atto_negoziale=pcf.protocollo_atto_negoziale)
 JOIN [dati_demografici_provincia] AS ddp ON ap.denominazione_provincia=ddp.Denominazione_provincia)
 JOIN [dati_demografici_regione] AS ddr ON ap.denominazione_regione=ddr.Regione)
 JOIN [elenco_comuni_italiani] AS eci ON ap.denominazione_regione=eci.Denominazione_Regione AND ap.denominazione_provincia=eci.Denominazione_Unita_territoriale_sovracomunale)
/* JOIN [ospedali] AS o ON SUBSTRING(LOWER(o.Comune),0,5) LIKE eci.Denominazione_it
 JOIN [comuni_giornaliero_decessi_20] AS cgd ON SUBSTRING(LOWER(cgd.NOME_COMUNE),0,5) LIKE eci.Denominazione_it AND CONVERT(NVARCHAR(10), ap.[data], 101)=CONVERT(NVARCHAR(10), cgd.[DATA], 101)
*/)/*
WHERE o.Totale_posti_letto<>'N.D.'
GROUP BY  eci.Denominazione_it*/



--WHERE (ap.[Data]=ar.[Data] AND ap.stato=ar.stato AND codice_regione=ar.codice_regione AND denominazione_regione=ar.denominazione_regione);


--INSERT INTO [_Master]
--([Data],[lat],[long],[ricoverati_con_sintomi],[terapia_intensiva],[totale_ospedalizzati],[isolamento_domiciliare],[totale_positivi],[variazione_totale_positivi], [nuovi_positivi],[dimessi_guariti],[deceduti],[tamponi],[casi_testati],[Denominazione_Nazione],[Sigla_Nazione],[Numero_autostrade],[Numero_ferrovie],[Numero_raccordi_autostradali],[Numero_tangenziali], [Numero_trafori],[Denominazione_Regione],[Sigla_Regione],[Popoloazione_Residenti_Regione],[Superficie_Km2_Regione],[Densità_Abitanti_Km2_Regione],[Numero_Comuni_Regione],    [Numero_Province_Regione],    [Numero_Banche_Regione],    [Numero_Scuole_Regione],    [Numero_Ristoranti_Regione] ,    [Numero_Ospedali_Regione] ,    [Numero_Aereoporti_Regione],    [Numero_Porti_Regione],	[Denominazione_Province],    [Sigla_Province],    [Popolazione_Residenti_Province],    [Superficie_Km2_Province],[Densita_Abitanti_Km2_Province],[Numero_Comuni_Province],	protocollo_atto_negoziale,	totale_fornitura,	totale_pagato,	pagato_donazioni,	pagato_altri_fondi,	fondo_pagamento,	ceduti_commissario_straordinario,	note,	data_aggiornamento,	fornitore,	stato_fornitore,	gruppo_articoli,	sottogruppo_articoli,	categoria,	sottocategoria,	tipologia_fornitura,	fornitura,	protocollo_atto_negoziale,	data_atto_negoziale,	file_atto_negoziale,	integrazione_rettifica,	protocollo_integrazione_rettifica,	data_integrazione_rettifica,	file_integrazione_rettifica,	tipologia_cig,	cig,	quantita,	prezzo_unitario,	totale_articolo,	stato_contratto,	ceduti_commissario_straordinario,	note,	data_aggiornamento)
--SELECT
--M.[data],M.stato,M.codice_regione,M.denominazione_regione,M.codice_provincia,M.denominazione_provincia,M.sigla_provincia,M.lat,M.long,A.ricoverati_con_sintomi,A.terapia_intensiva,A.totale_ospedalizzati,A.isolamento_domiciliare,A.totale_positivi,A.variazione_totale_positivi,A.nuovi_positivi,A.dimessi_guariti,A.deceduti,A.totale_casi,A.tamponi
--FROM [_Master] AS M JOIN [dbo].[andamento_regioni] AS A
--ON	M.[data]=A.[data] AND
--	M.[codice_regione]=A.[codice_regione];

--DELETE FROM [_Master]
--WHERE[ricoverati_con_sintomi]=NULL AND
--    [terapia_intensiva]=NULL AND
--    [totale_ospedalizzati]=NULL AND
--    [isolamento_domiciliare]=NULL AND
--    [totale_positivi]=NULL AND
--    [variazione_totale_positivi]=NULL AND
--    [nuovi_positivi]=NULL AND
--    [dimessi_guariti]=NULL AND
--    [deceduti]=NULL AND
--    [tamponi]=NULL;
