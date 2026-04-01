DROP TABLE aereoporti
CREATE TABLE aereoporti(
   Regione        VARCHAR(30) NOT NULL
  ,Citta          VARCHAR(30) NOT NULL
  ,Codice_IATA    VARCHAR(30) NULL
  ,Codice_ICAO    VARCHAR(20) NULL
  ,Certificazione VARCHAR(20) NULL
  ,Tipo           VARCHAR(20) NULL
  ,PRIMARY KEY(Regione, Citta)
);

BULK INSERT aereoporti
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\aereoporti.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
