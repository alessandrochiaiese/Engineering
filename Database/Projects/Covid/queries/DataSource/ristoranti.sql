DROP TABLE ristoranti
CREATE TABLE ristoranti(
   Nominativo  VARCHAR(48) NOT NULL PRIMARY KEY
  ,Telefono1   VARCHAR(20)
  ,Telefono2   VARCHAR(12)
  ,Citta       VARCHAR(51)
  ,Indirizzo   VARCHAR(46)
  ,ProvRegione VARCHAR(47)
);



BULK INSERT ristoranti
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\ristoranti.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);