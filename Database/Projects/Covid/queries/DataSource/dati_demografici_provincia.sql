DROP TABLE dati_demografici_provincia
CREATE TABLE dati_demografici_provincia(
   Sigla                   VARCHAR(3) NOT NULL
  ,Denominazione_provincia VARCHAR(30) NULL
  ,Reg                     VARCHAR(5) NULL
  ,Popolazione_Residenti   INT NOT NULL
  ,Superficie_km2          FLOAT NULL
  ,Densita_abitantikm2     FLOAT NULL
  ,Numero_comuni           INT NOT NULL
  , PRIMARY KEY (Sigla)
);


BULK INSERT dati_demografici_provincia
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\dati_demografici_provincia.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
