CREATE PROCEDURE [dbo].[BulkInsertCsv]
	@table_name sysname,
	@path sysname
AS RETURN 
	BULK INSERT N@table_name
	FROM N@path
	WITH
	(		
		CODEPAGE = 'ACP',
		FIRSTROW = 0,
		FIELDTERMINATOR = ',',
		ROWTERMINATOR = '0x0a',
		KEEPNULLS
	);
RETURN 0