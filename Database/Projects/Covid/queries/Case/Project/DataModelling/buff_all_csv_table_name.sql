CREATE TABLE ALL_CSV_TABLE_NAME
(
	_id INT PRIMARY KEY,
	_name NVARCHAR(30)
);
SELECT _name FROM ALL_TABLE_NAME WHERE _id=2;
--------------------------------------------------------------------------------------
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(1,'csv_dati_demografici_provincia');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(2,'csv_dati_demografici_regione');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(3,'csv_elenco_comuni_italiani');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(4,'csv_nr_banche_scuole_regione');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(5,'csv_andamento_nazionale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(6,'csv_andamento_regionale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(7,'csv_andamento_provinciale'); --provincia

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(8,'csv_aereoporti');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(9,'csv_autostrade');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(10,'csv_ferrovie');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(11,'csv_porti');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(12,'csv_raccordi_sutostradali');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(13,'csv_tangenziale');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(14,'csv_trafori');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(15,'csv_tratte_autostradali_in_connessione');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(16,'csv_FTSE_Italy_Small_Cap');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(17,'csv_FTSE_MIB');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(18,'csv_Italy_40');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(19,'csv_macroeconomia');

INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(20,'csv_medici_piemontesi');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(21,'csv_opedali_italiani');
INSERT INTO ALL_CSV_TABLE_NAME (_id, _name) VALUES(22,'csv_ristorante');

CREATE TABLE ALL_TABLE_NAME
(
	_id INT PRIMARY KEY,
	_name NVARCHAR(30)
);
--SELECT _name FROM ALL_TABLE_NAME WHERE _id=2;
--------------------------------------------------------------------------------------
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(1,'exec_pretraining');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(2,'exec_training');

DECLARE @path sysname;
SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Modelling\';

DECLARE @index INT =1;
WHILE @index=3
BEGIN

	DROP TABLE #tempfile
	CREATE TABLE #tempfile (line varchar(MAX))
	DECLARE @SQL_BULK VARCHAR(MAX)
	SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' +
		@path + (SELECT _name FROM ALL_TABLE_NAME WHERE _id=@index) + '.sql' +
		''' WITH
			(
			CODEPAGE = ''ACP'',
			FIRSTROW = 0,
			FIELDTERMINATOR = '','',
			ROWTERMINATOR = ''0x0a'',
			KEEPNULLS
			)'
	EXEC(@SQL_BULK)
	DECLARE @SQL NVARCHAR(MAX) =(SELECT line FROM #tempfile)
	EXEC(@SQL)

END;