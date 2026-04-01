DROP TABLE [dbo].[trafori]
CREATE TABLE [dbo].[trafori](
   [Codice] VARCHAR(2) NOT NULL PRIMARY KEY
  ,[Nome]   VARCHAR(29) NOT NULL
);
BULK INSERT [trafori]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\trafori.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);