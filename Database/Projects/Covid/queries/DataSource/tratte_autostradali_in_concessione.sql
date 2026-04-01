DROP TABLE tratte_autostradali_in_concessione
CREATE TABLE tratte_autostradali_in_concessione(
   Numero_progressivo   INT NOT NULL PRIMARY KEY 
  ,Nome_tratta_stradale VARCHAR(100) NULL
  ,Societa_di_gestione  VARCHAR(100) NULL
  ,Km_in_esercizio      FLOAT NULL
  ,Km_in_gestione       FLOAT NULL
  ,Stato_della_gestione VARCHAR(100) NULL
  ,Tipo_di_gestione     VARCHAR(100) NULL
  ,Ente_Concedente      VARCHAR(200) NULL
);
BULK INSERT tratte_autostradali_in_concessione
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\tratte_autostradali_in_concessione.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
