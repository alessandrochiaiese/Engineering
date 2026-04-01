DROP TABLE ALL_TABLE_NAME
CREATE TABLE ALL_TABLE_NAME
(
	_id INT PRIMARY KEY,
	_name NVARCHAR(40)
);
--SELECT _name FROM ALL_TABLE_NAME WHERE _id=2;
--------------------------------------------------------------------------------------
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(1,'data');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(2,'area');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(3,'direttrici');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(4,'attivita');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(5,'bollettino');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(6,'dati_macroeconomici');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(7,'indici_borsa');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(8,'nazioni');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(9,'regioni');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(10,'province');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(11,'comuni');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(12,'aereoporti');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(13,'autostrade');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(14,'ferrovie');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(15,'porti');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(16,'raccordi_autostradali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(17,'tangenziali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(18,'trafori');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(19,'ospedali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(20,'medici');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(21,'email');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(22,'indirizzi');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(23,'telefoni');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(24,'aree_attivita');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(25,'aree_bollettini');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(26,'aree_comuni');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(27,'aree_direttrici');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(28,'aree_indiciborsa');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(29,'aree_macroeconomici');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(30,'aree_nazioni');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(31,'aree_provincie');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(32,'aree_regioni');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(33,'attivita_ospedali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(34,'attivita_ospedali_medici');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(35,'attivita_ristoranti');

INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(36,'direttrici_aereoporti');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(37,'direttrici_autostrade');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(38,'direttrici_ferrovie');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(39,'direttrici_porti');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(40,'direttrici_raccordiautostradali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(41,'direttrici_tangenziali');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(42,'direttrici_trafori');


INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(43,'recapitiemail');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(44,'recapititelefono');

DECLARE @path sysname;
SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Modelling\DataTraining\';

DECLARE @index INT =1;
WHILE @index=45
BEGIN

	DROP TABLE #tempfile
	CREATE TABLE #tempfile (line varchar(MAX))
	DECLARE @SQL_BULK VARCHAR(MAX)
	SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' +
		@path +'dbo.'+ (SELECT _name FROM ALL_CSV_TABLE_NAME WHERE _id=@index) + '.sql' +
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
--SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Source\Aree\DatiDemografiiciProvince.txt'
----SET @path = ''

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