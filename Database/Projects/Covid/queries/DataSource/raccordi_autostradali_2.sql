DROP TABLE raccordi_autostradali_2
CREATE TABLE raccordi_autostradali_2(
   Number    VARCHAR(10) NOT NULL 
  ,Nome      VARCHAR(44) NOT NULL
  ,Lunghezza FLOAT
  ,Tratta    VARCHAR(34) NOT NULL
  ,PRIMARY KEY(Number, Nome)
);

BULK INSERT raccordi_autostradali_2
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\raccordi_autostradali_2.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);