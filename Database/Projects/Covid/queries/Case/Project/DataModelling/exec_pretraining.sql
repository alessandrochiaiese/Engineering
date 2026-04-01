DROP TABLE ALL_CSV_TABLE_NAME
CREATE TABLE ALL_CSV_TABLE_NAME
(
	_id INT PRIMARY KEY,
	_name NVARCHAR(30)
);

--SELECT _name FROM ALL_TABLE_NAME WHERE _id=2;
--------------------------------------------------------------------------------------
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(1,'dati_demografici_provincia');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(2,'dati_demografici_regione');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(3,'elenco_comuni_italiani');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(4,'nr_banche_scuole_regione');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(5,'andamento_nazionale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(6,'andamento_regionale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(7,'andamento_provinciale'); --provincia

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(8,'aereoporti');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(9,'autostrade');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(10,'ferrovie');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(11,'porti');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(12,'raccordi_sutostradali');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(13,'tangenziale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(14,'trafori');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(15,'tratte_autostradali_in_connessione');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(16,'FTSE_Italy_Small_Cap');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(17,'FTSE_MIB');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(18,'Italy_40');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(19,'macroeconomia');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(20,'medici_piemontesi');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(21,'opedali_italiani');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(22,'ristorante');

DECLARE @path sysname;
SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Modelling\DataPretraining\';

DECLARE @index INT =1;
WHILE @index=23
BEGIN

	DROP TABLE #tempfile
	CREATE TABLE #tempfile (line varchar(MAX))
	DECLARE @SQL_BULK VARCHAR(MAX)
	SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' +
		@path + (SELECT _name FROM ALL_CSV_TABLE_NAME WHERE _id=@index) + '_create.sql' +
		''' WITH
			(
			CODEPAGE = ''ACP'',
			FIRSTROW = 0,
			FIELDTERMINATOR = '','',
			ROWTERMINATOR = ''0x0a'',
			KEEPNULLS
			)'
	EXEC(@SQL_BULK)
	--DECLARE @SQL NVARCHAR(MAX) =(SELECT line FROM #tempfile)
	--EXEC(@SQL)
	EXECUTE sp_executesql (SELECT line FROM #tempfile)

	DROP TABLE #tempfile
	CREATE TABLE #tempfile (line varchar(MAX))
	DECLARE @SQL_BULK VARCHAR(MAX)
	SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' +
		@path + (SELECT _name FROM ALL_CSV_TABLE_NAME WHERE _id=@index) + '_insert.sql' +
		''' WITH
			(
			CODEPAGE = ''ACP'',
			FIRSTROW = 0,
			FIELDTERMINATOR = '','',
			ROWTERMINATOR = ''0x0a'',
			KEEPNULLS
			)'
	--DECLARE @SQL NVARCHAR(MAX) =(SELECT line FROM #tempfile)
	--EXEC(@SQL)
	EXECUTE sp_executesql (SELECT line FROM #tempfile)
	
	SET @index=@index+1
END;

--DROP TABLE #tempfile
----CREATE TABLE #tempfile (line varchar(MAX))
--CREATE TABLE #tempfile(
--   Codice                  NUMERIC(5,0) NOT NULL PRIMARY KEY 
--  ,Sigla                   VARCHAR(2) NOT NULL
--  ,Denominazione_provincia VARCHAR(30) NOT NULL
--  ,Reg                     VARCHAR(3) NOT NULL
--  ,Popolazione_Residenti   INT NOT NULL
--  ,Superficie_km2          FLOAT NOT NULL
--  ,Densita_abitantikm2     INT NOT NULL
--  ,Numero_comuni           INT NOT NULL
--);
--DECLARE @path sysname;
----SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
--SET @path = ''

--DECLARE @SQL_BULK VARCHAR(MAX)
--SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' + @path + ''' WITH
--        (
--        CODEPAGE = ''ACP'',
--        FIRSTROW = 0,
--        FIELDTERMINATOR = '','',
--        ROWTERMINATOR = ''0x0a'',
--        KEEPNULLS
--        )'

--EXEC (@SQL_BULK)
--SELECT * FROM #tempfile
