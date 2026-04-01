--USE project;  
--GO 
DROP TABLE ALL_TABLE_NAME
CREATE TABLE ALL_TABLE_NAME
(
	_id INT PRIMARY KEY,
	_name sysname
);
--SELECT _name FROM ALL_TABLE_NAME WHERE _id=2;
--------------------------------------------------------------------------------------
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(1,'exec_pretraining');
INSERT INTO ALL_TABLE_NAME (_id, _name) VALUES(2,'exec_training');

DECLARE @path sysname;
SET @path = 'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data_Modelling\';

DECLARE @index INTEGER =1;
WHILE @index=3
BEGIN

	
	DROP TABLE #tempfile
	CREATE TABLE #tempfile (line varchar(MAX))
	INSERT INTO #tempfile(Email)
		SELECT * FROM OPENROWSET(
		BULK N'C:\Users\Studio\source\repos\TISDatabase\TIS\Case\Project\Data Modelling\exec_pretraining.sql'
		, SINGLE_BLOB) AS x;
	--DECLARE @SQL_BULK VARCHAR(MAX)
	--SET @SQL_BULK = 'BULK INSERT #tempfile FROM ''' +
	--	@path + (SELECT _name FROM ALL_TABLE_NAME WHERE _id=@index) + '.sql' +
	--	''' WITH
	--		(
	--		CODEPAGE = ''ACP'',
	--		FIRSTROW = 0,
	--		FIELDTERMINATOR = '','',
	--		ROWTERMINATOR = ''0x0a'',
	--		KEEPNULLS
	--		)'
	--EXEC(@SQL_BULK)
	DECLARE @SQL NVARCHAR(MAX) =(SELECT line FROM #tempfile)
	EXECUTE sp_executesql @SQL
	SET @index=@index+1
END;
