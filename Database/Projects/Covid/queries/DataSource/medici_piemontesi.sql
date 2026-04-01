DROP TABLE medici_piemontesi
CREATE TABLE medici_piemontesi(
	Cognome						VARCHAR(80) NOT NULL,
	Nome						VARCHAR(40) NOT NULL,
	Sesso						CHAR(5) NOT NULL,
	Attivita					VARCHAR(40) NOT NULL,
	Data_inizio_attivita		VARCHAR(30) NOT NULL,
	Denominaz_azienda			VARCHAR(100) NOT NULL,
	Denominaz_distretto			VARCHAR(100) NULL,
	Denominaz_ambito			VARCHAR(100) NULL,
	Massimale					VARCHAR(100) NULL,
	Massimale_in_deroga			VARCHAR(100) NULL,
	Denominaz_ambulatorio		VARCHAR(100) NULL,
	Ambulatorio_primario		VARCHAR(100) NULL,
	Indirizzo_amb				VARCHAR(100) NULL,
	Numero_civico_amb			VARCHAR(100) NULL,
	Cap_amb						VARCHAR(10) NULL,
	Istat_comune_amb			VARCHAR(20) NULL,
	Denominazione_comune_amb	VARCHAR(100) NULL,
	Telefono_primario_amb		VARCHAR(40) NULL,
	Telefono_secondario_amb		VARCHAR(40) NULL,
	Email_amb					VARCHAR(100) NULL,
	Codice_associazione			VARCHAR(100) NULL,
	Denominaz_associazione		VARCHAR(100) NULL,
	Codice_regionale			VARCHAR(50) NULL,
	PRIMARY KEY(Cognome, Nome, Sesso, Attivita,Data_inizio_attivita, Denominaz_azienda)
);



BULK INSERT medici_piemontesi
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\medici_piemontesi.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
