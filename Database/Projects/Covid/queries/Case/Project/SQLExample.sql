BULK INSERT dati_demografici_provincia
FROM  'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
WITH 
(
	FIELDTERMINATOR = ',',
    ROWTERMINATOR ='\r\n'
)
GO
BULK INSERT dati_demografici_provincia
FROM  'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
WITH (
FORMATFILE='C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\ddp.fmt',
FIRSTROW=2)

declare @file sysname;
set @file = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
CREATE TABLE #tempfile (line varchar(8000))
DECLARE @bulk_cmd varchar(1000);
SET @bulk_cmd = 'BULK INSERT #tempfile
FROM ' + @file + '
WITH (ROWTERMINATOR = '''+CHAR(20)+''')';
EXEC(@bulk_cmd);
SELECT * FROM #tempfile
DROP TABLE #tempfile

declare @file sysname;
set @file = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
SET nocount ON
     CREATE TABLE #tempfile (line varchar(8000))
     EXEC('bulk INSERT #tempfile '+
		  'FROM "' + @file + '"' +
		  'WITH (ROWTERMINATOR = "'\r\n'")')
     SELECT * FROM #tempfile
     DROP TABLE #tempfile

DROP TABLE #tempfile
--CREATE TABLE #tempfile (line varchar(MAX))
CREATE TABLE #tempfile(
   Codice                  NUMERIC(5,0) NOT NULL PRIMARY KEY 
  ,Sigla                   VARCHAR(2) NOT NULL
  ,Denominazione_provincia VARCHAR(30) NOT NULL
  ,Reg                     VARCHAR(3) NOT NULL
  ,Popolazione_Residenti   INT NOT NULL
  ,Superficie_km2          FLOAT NOT NULL
  ,Densita_abitantikm2     INT NOT NULL
  ,Numero_comuni           INT NOT NULL
);
DECLARE @path sysname;
--SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
SET @path = ''

DECLARE @SQL_BULK VARCHAR(MAX)
SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' + @path + ''' WITH
        (
        CODEPAGE = ''ACP'',
        FIRSTROW = 0,
        FIELDTERMINATOR = '','',
        ROWTERMINATOR = ''0x0a'',
        KEEPNULLS
        )'

EXEC (@SQL_BULK)
SELECT * FROM #tempfile

--0x0a