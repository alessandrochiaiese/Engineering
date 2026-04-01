CREATE FUNCTION [dbo].[View1]
(
	@data NVARCHAR(20)
)
RETURNS @returntable TABLE
(
	c1 NVARCHAR(30),
	c2 int,
	c3 date
)
AS
BEGIN
	INSERT @returntable
	SELECT  _denominazione_regione AS c1,
			MAX(_nuovi_positivi) AS c2,
			_data AS c3
	FROM _Master
	WHERE _data=CONVERT(DATE, @data,101)
	GROUP BY _denominazione_regione, _data
	RETURN
END