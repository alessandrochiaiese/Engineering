DROP TABLE raccordi_autostradali_1
CREATE TABLE raccordi_autostradali_1
(
   Simbolo     VARCHAR(4) NOT NULL 
  ,Connessione VARCHAR(20) NOT NULL
  ,PRIMARY KEY(Simbolo, Connessione)
);


BULK INSERT raccordi_autostradali_1
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\raccordi_autostradali_1.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);