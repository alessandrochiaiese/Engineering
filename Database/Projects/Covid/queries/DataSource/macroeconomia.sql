DROP TABLE macroeconomia
CREATE TABLE macroeconomia(
   Anno                INTEGER  NOT NULL PRIMARY KEY 
  ,Debito              FLOAT NULL
  ,PIL                 FLOAT NULL
  ,DebitoPIL           FLOAT NULL
  ,DeficitPIL          FLOAT NULL
  ,Inflazione          FLOAT NULL
  ,PIL_Reale          FLOAT NULL
  ,Disoccupazione      FLOAT NULL
  ,Spesa_per_interessi FLOAT NULL
  ,Governo             VARCHAR(50)
);

BULK INSERT macroeconomia
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\macroeconomia.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
