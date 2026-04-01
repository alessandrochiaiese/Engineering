DROP TABLE autostrade
CREATE TABLE autostrade(
   Codice            VARCHAR(3) NOT NULL
  ,Partenza          VARCHAR(33) NOT NULL
  ,Destinazione      VARCHAR(33) NOT NULL
  ,Denominazione_ita VARCHAR(29)
  ,Denominazione_eng VARCHAR(35)
  ,Connessione       VARCHAR(11)
  ,Appartenenza      VARCHAR(2)
  ,PRIMARY KEY(Codice,Partenza,Destinazione)
);


BULK INSERT [autostrade]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\autostrade.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
