DROP TABLE ferrovie
CREATE TABLE ferrovie(
   Partenza     VARCHAR(200) NOT NULL
  ,Destinazione VARCHAR(200) NOT NULL
  ,Proprietario VARCHAR(200) NULL
  ,Tipo         VARCHAR(200) NULL
  ,Stato        VARCHAR(200) NULL
  ,Tipo_Tratta  VARCHAR(200) NULL
  ,PRIMARY KEY CLUSTERED (Partenza, Destinazione)
);


BULK INSERT ferrovie
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\ferrovie.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '\n',
	KEEPNULLS
);
