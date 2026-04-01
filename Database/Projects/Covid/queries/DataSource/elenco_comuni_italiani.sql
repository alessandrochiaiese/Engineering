DROP TABLE elenco_comuni_italiani
CREATE TABLE elenco_comuni_italiani(
	Codice_Regione																	INT NOT NULL,
	Codice_Unita_territoriale_sovracomunale											INT NULL,
	Codice_Provincia_Storico														INT NOT NULL,
	Progressivo_Comune																INT NOT NULL,
	Codice_Comune_formato_alfanumerico												INT NULL,
	Denominazione_it_en																VARCHAR(100) NULL,
	Denominazione_it																VARCHAR(100) NULL,
	Denominazione_en																VARCHAR(100) NULL,
	Codice_Ripartizione_Geografica													INT NULL,
	Ripartizione_geografica															VARCHAR(50) NULL,
	Denominazione_Regione															VARCHAR(50) NULL,
	Denominazione_Unita_territoriale_sovracomunale									VARCHAR(50) NULL,
	Flag_Comune_capoluogoprovincia_cittametropolitana_liberoconsorzio				INT NULL,
	Sigla_automobilistica															VARCHAR(20) NULL,
	Codice_Comune_formato_numerico													INT NULL,
	Codice_Comune_numerico_con_110_province											INT NULL, --(dal 2010 al 2016)
	Codice_Comune_numerico_con_107_province											INT NULL, --(dal 2006 al 2009)
	Codice_Comune_numerico_con_103_province											INT NULL, --(dal 1995 al 2005)
	Codice_Catastale_comune															VARCHAR(20) NULL,
	Popolazione_legale_2011															VARCHAR(20) NULL,--(09/10/2011)
	NUTS1																			VARCHAR(20) NULL,
	NUTS2																			VARCHAR(20) NULL,
	NUTS3																			VARCHAR(20) NULL
	PRIMARY KEY(Codice_Regione,Codice_Provincia_Storico,Progressivo_Comune)
);


BULK INSERT elenco_comuni_italiani
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\elenco_comuni_italiani.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
