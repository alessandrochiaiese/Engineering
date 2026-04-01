PRINT('Function to populate all tables created');
DECLARE @path NVARCHAR(200) ='C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\';
DROP TABLE IF EXISTS buff;
CREATE TABLE buff
(
	id INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
	name_csv NVARCHAR(128) NOT NULL,
	path_csv NVARCHAR(500) NULL
)
INSERT INTO buff(name_csv) VALUES('aereoporti');
INSERT INTO buff(name_csv) VALUES('autostrade');
DECLARE @i INT=0;
WHILE (@i<=(SELECT COUNT(*) FROM buff))
BEGIN
	INSERT buff(path_csv) VALUES (CONCAT(@path, (SELECT TOP(1) name_csv FROM buff WHERE id=@i)));
	SET @i=@i+1;
END

SET @i=0;
WHILE (@i<=(SELECT COUNT(*) FROM buff))
BEGIN
	IF ((SELECT COUNT(name_csv) FROM buff WHERE id=@i AND name_csv IN (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES) HAVING COUNT(name_csv)=1)=1)
	BEGIN
		DECLARE @tabl NVARCHAR(128)=(SELECT TOP(1) TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE (SELECT TOP(1) name_csv FROM buff WHERE id=@i))
		DECLARE @pathh NVARCHAR(128)= (SELECT TOP(1) path_csv FROM buff WHERE id=@i)
		
		DECLARE @SQL NVARHCAR(MAX) =
		'BULK INSERT '+N@tabl+
		'FROM '+N@pathh+'
		WITH
		(		
			CODEPAGE = ''ACP'',
			FIRSTROW = 0,
			FIELDTERMINATOR = '','',
			ROWTERMINATOR = ''0x0a'',
			KEEPNULLS
		);'
		EXEC(@SQL);
	END;
	SET @i=@i+1;
END;
