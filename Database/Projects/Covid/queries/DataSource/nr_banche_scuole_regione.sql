DROP TABLE nr_banche_scuole_regioni
CREATE TABLE nr_banche_scuole_regioni(
   Regione       VARCHAR(21) NOT NULL PRIMARY KEY
  ,Numero_banche INTEGER  NOT NULL
  ,Numero_scuole INTEGER  NOT NULL
);

BULK INSERT nr_banche_scuole_regioni
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\nr_banche_scuole_regioni.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
