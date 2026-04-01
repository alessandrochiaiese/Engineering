CREATE FUNCTION [dbo].[ViewNewPositive2]
(
	@data NVARCHAR(20)
)
RETURNS TABLE AS RETURN
(
	SELECT  _denominazione_regione, MAX(_nuovi_positivi) AS mx, _data
	FROM _Master
	WHERE _data=CONVERT(DATE, @data,101)
	GROUP BY _denominazione_regione, _data
)