DROP TABLE dati_demografici_regione
CREATE TABLE dati_demografici_regione(
   Regione               VARCHAR(21) NOT NULL
  ,Popolazione_residenti INT  NULL
  ,Superficie_km2        FLOAT NULL
  ,Densita_abitantikm2   FLOAT NULL
  ,Numero_Comuni         INT   NULL
  ,Numero_Province       INT   NULL
  ,PRIMARY KEY (Regione)
);

BULK INSERT dati_demografici_regione
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\dati_demografici_regione.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);

