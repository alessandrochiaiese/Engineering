--Date
DROP TABLE IF EXISTS _Date
CREATE TABLE _Date
(
	_data DATE NOT NULL,
	CONSTRAINT Pk_Date PRIMARY KEY(_data)
);
INSERT INTO _Date
(
	_data
)
SELECT DISTINCT m._data
FROM _Master AS m;

--Coordinate
DROP TABLE IF EXISTS _Coordinate
CREATE TABLE _Coordinate
(
	_id INT IDENTITY NOT NULL,
	_lat FLOAT NOT NULL,
	_long FLOAT NOT NULL,
	CONSTRAINT Pk_Coordinate PRIMARY KEY(_id)
);
INSERT INTO _Coordinate
(
	_lat,
	_long
)
SELECT DISTINCT m._lat,m._long
FROM _Master AS m;

--Nazioni
DROP TABLE IF EXISTS _Nazioni
CREATE TABLE _Nazioni
(
	_denominazione_nazione NVARCHAR(30) NOT NULL,
	_sigla_nazione NVARCHAR(5) NOT NULL,
	CONSTRAINT Pk_Nazioni PRIMARY KEY(_sigla_nazione)
);
INSERT INTO _Nazioni
(
	_denominazione_nazione,
	_sigla_nazione
)
SELECT DISTINCT m._denominazione_nazione,_sigla_nazione
FROM _Master AS m;

--Bollettini
DROP TABLE IF EXISTS _Bollettini
CREATE TABLE _Bollettini
(
	_date DATE NOT NULL,
	_codice_regione NVARCHAR(50) NOT NULL,
	_coordinate INT NOT NULL,
	_ricoverati_con_sintomi INT NULL,
    _terapia_intensiva INT NULL,
    _totale_ospedalizzati INT NULL,
    _isolamento_domiciliare INT NULL,
    _totale_positivi INT NULL,
    _variazione_totale_positivi INT NULL,
    _nuovi_positivi INT NULL,
    _dimessi_guariti INT NULL,
    _deceduti INT NULL,
    _tamponi INT NULL,
    _casi_testati INT NULL,
	CONSTRAINT Pk_Bollettini PRIMARY KEY(_date,_codice_regione,_coordinate),
	CONSTRAINT Fk_Regione FOREIGN KEY(_codice_regione) REFERENCES _Regioni(_codice_regione),
	CONSTRAINT Fk_Coordinate FOREIGN KEY(_coordinate) REFERENCES _Coordinate(_id),

)
INSERT INTO _Bollettini
(
	_date,
	_codice_regione,
	_coordinate,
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
    _casi_testati
)
SELECT DISTINCT
	m._data,
	m._codice_regione,
	c._id, --need to take it from coordinate for pk
	m._ricoverati_con_sintomi,
    m._terapia_intensiva,
    m._totale_ospedalizzati,
    m._isolamento_domiciliare,
    m._totale_positivi,
    m._variazione_totale_positivi,
    m._nuovi_positivi,
    m._dimessi_guariti,
    m._deceduti,
    m._tamponi,
    m._casi_testati
FROM _Master AS m, _Coordinate AS c
WHERE m._lat=c._lat AND m._long=c._long;

--Pagamenti_Contratti_Forniture
DROP TABLE IF EXISTS _Pagamenti_Contratti_Forniture
CREATE TABLE _Pagamenti_Contratti_Forniture
(
	_protocollo_atto_negoziale NVARCHAR(20),
	_totale_fornitura FLOAT NULL,
	_totale_pagato FLOAT NULL,
	_pagato_donazioni NVARCHAR(10) NULL,
	_pagato_altri_fondi NVARCHAR(10) NULL,
	_fondo_pagamento NVARCHAR(10) NULL,
	_ceduti_commissario_straordinario NVARCHAR(10) NULL,
	CONSTRAINT Pk_Pagament_Contratti PRIMARY KEY(_protocollo_atto_negoziale)
);
INSERT INTO _Pagamenti_Contratti_Forniture
SELECT DISTINCT
	m._protocollo_atto_negoziale,
	m._totale_fornitura,
	m._totale_pagato,
	m._pagato_donazioni,
	m._pagato_altri_fondi,
	m._fondo_pagamento,
	m._ceduti_commissario_straordinario
FROM _Master AS m;

--Contratti_Forniture
DROP TABLE IF EXISTS _Contratti_Forniture
CREATE TABLE _Contratti_Forniture
(
	_id INT IDENTITY NOT NULL,
	_fornitore NVARCHAR(200) NULL,
	_stato_fornitore NVARCHAR(5) NULL,
	_gruppo_articoli NVARCHAR(200) NULL,
	_sottogruppo_articoli NVARCHAR(200) NULL,
	_categoria NVARCHAR(200) NULL,
	_sottocategoria NVARCHAR(200) NULL,
	_tipologia_fornitura NVARCHAR(200) NULL,
	_fornitura NVARCHAR(200) NULL,
	_protocollo_atto_negoziale NVARCHAR(20) NULL,
	_data_atto_negoziale DATE NULL,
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
	_stato_contratto NVARCHAR(200) NULL,
	CONSTRAINT Pk_Contratti_Forniture PRIMARY KEY(_id),
	CONSTRAINT Fk_Nazioni FOREIGN KEY(_stato_fornitore) REFERENCES _Nazioni(_sigla_nazione),
	CONSTRAINT Fk_Pagamenti FOREIGN KEY(_protocollo_atto_negoziale) REFERENCES _Pagamenti_Contratti_Forniture(_protocollo_atto_negoziale)
	--,CONSTRAINT Fk_Date FOREIGN KEY(_data_aggiornamento) REFERENCES _Date(_date),
);
INSERT INTO _Contratti_Forniture
(
	_fornitore,
	_stato_fornitore,
	_gruppo_articoli,
	_sottogruppo_articoli,
	_categoria,
	_sottocategoria,
	_tipologia_fornitura,
	_fornitura,
	_protocollo_atto_negoziale,
	_data_atto_negoziale,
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
	_stato_contratto
)
SELECT DISTINCT
	m._fornitore,
	(SELECT TOP(1) _sigla_nazione FROM _Nazioni),
	m._gruppo_articoli,
	m._sottogruppo_articoli,
	m._categoria,
	m._sottocategoria,
	m._tipologia_fornitura,
	m._fornitura,
	m._protocollo_atto_negoziale,
	m._data,
	m._file_atto_negoziale,
	m._integrazione_rettifica,
	m._protocollo_integrazione_rettifica,
	m._data_integrazione_rettifica,
	m._file_integrazione_rettifica,
	m._tipologia_cig,
	m._cig,
	m._quantita,
	m._prezzo_unitario,
	m._totale_articolo,
	m._stato_contratto
FROM _Master AS m;

--Regioni
DROP TABLE IF EXISTS _Regioni
CREATE TABLE _Regioni
(
	_codice_regione NVARCHAR(50) NOT NULL,
    _denominazione_regione NVARCHAR(50) NOT NULL,
    _sigla_regione NVARCHAR(5) NOT NULL,
    _popoloazione_residenti_regione INT NULL,
    _superficie_km2_regione FLOAT NULL,
    _densità_abitanti_km2_regione FLOAT NULL,
    _totale_casi_regione INT NULL,
    _numero_comuni_regione INT NULL,
    _numero_province_regione INT NULL,
    _numero_banche_regione INT NULL,
    _numero_scuole_regione INT NULL,
    _numero_ristoranti_regione INT NULL,
    _numero_ospedali_regione INT NULL,
    _numero_aereoporti_regione INT NULL,
    _numero_porti_regione INT NULL,
	CONSTRAINT Pk_Regioni PRIMARY KEY(_codice_regione)
);
INSERT INTO _Regioni
(
	_codice_regione,
    _denominazione_regione,
    _sigla_regione,
    _popoloazione_residenti_regione,
    _superficie_km2_regione,
    _densità_abitanti_km2_regione
)
SELECT DISTINCT 
	m._codice_regione,
    m._denominazione_regione,
    m._sigla_regione,
    m._popoloazione_residenti_regione,
    m._superficie_km2_regione,
    m._densità_abitanti_km2_regione
FROM _Master AS m;

--Province
DROP TABLE IF EXISTS _Province
CREATE TABLE _Province
(
	_codice_province NVARCHAR(50) NOT NULL,
	_denominazione_province NVARCHAR(50) NULL,
    _sigla_province NVARCHAR(5) NULL,
    _popolazione_residenti_province INT NULL,
    _superficie_km2_province FLOAT NULL,
    _densita_abitanti_km2_province FLOAT NULL,
    _totale_casi_province INT NULL,
    _numero_comuni_province INT NULL,
	CONSTRAINT Pk_Province PRIMARY KEY  (_codice_province)
);
INSERT INTO _Province
(
	_codice_province,
	_denominazione_province,
    _sigla_province,
    _popolazione_residenti_province,
    _superficie_km2_province,
    _densita_abitanti_km2_province,
    _totale_casi_province,
    _numero_comuni_province
)
SELECT DISTINCT m._codice_province,
	m._denominazione_province,
    m._sigla_province,
    m._popolazione_residenti_province,
    m._superficie_km2_province,
    m._densita_abitanti_km2_province,
    m._totale_casi_province,
    m._numero_comuni_province
FROM _Master AS m;

--Regioni_Province
DROP TABLE IF EXISTS _Regioni_Province
CREATE TABLE _Regioni_Province
(
	_codice_regione NVARCHAR(50) NOT NULL,
	_codice_province NVARCHAR(50) NOT NULL,
	CONSTRAINT Pk_Regioni_Province PRIMARY KEY(_codice_regione,_codice_province),
	CONSTRAINT Fk_Regioni FOREIGN KEY (_codice_regione) REFERENCES _Regioni(_codice_regione),
	CONSTRAINT Fk_Province FOREIGN KEY (_codice_province) REFERENCES _Province(_codice_province)
);
INSERT INTO _Regioni_Province
(
	_codice_regione,
	_codice_province
)
SELECT DISTINCT m._codice_regione,m._codice_province
FROM _Master AS m;

--Comuni
DROP TABLE IF EXISTS _Comuni
CREATE TABLE _Comuni
(
	_denominazione_comune NVARCHAR (100) NULL,
    _ripartizione_geografica NVARCHAR (50)  NULL,
    _sigla_automobilistica_comune NVARCHAR (20)  NULL,
    _codice_catastale_comune NVARCHAR (20)  NOT NULL,
    _popolazione_legale_comune_2011 NVARCHAR (20)  NULL
	CONSTRAINT Pk_Comuni PRIMARY KEY (_codice_catastale_comune)
);
INSERT INTO _Comuni
(
	_denominazione_comune,
    _ripartizione_geografica,
    _sigla_automobilistica_comune,
    _codice_catastale_comune,
    _popolazione_legale_comune_2011
)
SELECT DISTINCT 
	m._denominazione_comune,
    m._ripartizione_geografica,
    m._sigla_automobilistica_comune,
    m._codice_catastale_comune,
    m._popolazione_legale_comune_2011
FROM _Master AS m;

--Province_Comuni
DROP TABLE IF EXISTS _Province_Comuni
CREATE TABLE _Province_Comuni
(
	_codice_province NVARCHAR(50) NOT NULL,
    _codice_catastale_comune NVARCHAR (20) NOT NULL,
	CONSTRAINT Pk_Comuni PRIMARY KEY (_codice_catastale_comune),
	CONSTRAINT Fk_Province FOREIGN KEY (_codice_catastale_comune) REFERENCES _Province(_codice_province),
	CONSTRAINT Fk_Comuni FOREIGN KEY (_codice_catastale_comune) REFERENCES _Comuni(_codice_catastale_comune)
);
INSERT INTO _Province_Comuni
SELECT DISTINCT 
	m._codice_province,
    m._codice_catastale_comune
FROM _Master AS m;


SELECT DISTINCT 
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

_denominazione_comune,
_ripartizione_geografica,
_sigla_automobilistica_comune,
_codice_catastale_comune,
_popolazione_legale_comune_2011
FROM _Master



INSERT INTO _Master
(
_data,
_cl_eta,
_nr_m_morti,
_nr_f_morti
)
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
CL_ETA,
M_20,
F_20
FROM comuni_giornaliero_decessi,_Master
WHERE _denominazione_comune=NOME_COMUNE;

INSERT INTO _Master
(
_data,
_denominazione_regione,
_denominazione_province,
_denominazione_comune,
_cl_eta,
_nr_m_morti,
_nr_f_morti
)
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
NOME_REGIONE,
NOME_PROVINCIA,
NOME_COMUNE,
CL_ETA,
M_15,
F_15
FROM comuni_giornaliero_decessi
WHERE
UNION
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
NOME_REGIONE,
NOME_PROVINCIA,
NOME_COMUNE,
CL_ETA,
M_16,
F_16
FROM comuni_giornaliero_decessi
WHERE
UNION
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
NOME_REGIONE,
NOME_PROVINCIA,
NOME_COMUNE,
CL_ETA,
M_17,
F_17
FROM comuni_giornaliero_decessi
WHERE
UNION
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
NOME_REGIONE,
NOME_PROVINCIA,
NOME_COMUNE,
CL_ETA,
M_18,
F_18
FROM comuni_giornaliero_decessi
WHERE
UNION
SELECT
CONVERT(NVARCHAR(10), CONCAT(SUBSTRING(GE,1,2),'/',SUBSTRING(GE,3,4),'/','2020'), 101),
NOME_REGIONE,
NOME_PROVINCIA,
NOME_COMUNE,
CL_ETA,
M_19,
F_19
FROM comuni_giornaliero_decessi
WHERE
UNION
