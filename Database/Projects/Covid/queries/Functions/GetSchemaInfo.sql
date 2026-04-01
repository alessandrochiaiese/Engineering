CREATE FUNCTION [dbo].[GetSchemaInfo]
(
	@table_name sysname
)
RETURNS TABLE AS RETURN
(
	SELECT OBJECT_SCHEMA_NAME (c.object_id) SchemaName,
			o.Name AS Table_Name, 
			c.Name AS Field_Name,
			t.Name AS Data_Type,
			t.max_length AS Length_Size,
			t.precision AS Precision
	FROM sys.columns AS c 
		 INNER JOIN sys.objects o ON o.object_id = c.object_id
		 LEFT JOIN  sys.types t ON t.user_type_id  = c.user_type_id   
	WHERE o.type = 'U'and o.Name = @table_name
	--ORDER BY o.Name, c.Name
)
