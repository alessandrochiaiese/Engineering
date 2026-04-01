DROP TABLE tangenziali
CREATE TABLE tangenziali(
   Codice VARCHAR(10) NOT NULL
  ,Denominazione_it VARCHAR(44) NOT NULL
  ,Denominazione_en VARCHAR(44)
  ,Citta VARCHAR(34) NOT NULL
  , PRIMARY KEY(Codice, Denominazione_it)
);


BULK INSERT tangenziali
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\tangenziali.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);