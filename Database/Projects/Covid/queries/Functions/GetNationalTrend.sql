CREATE FUNCTION [dbo].[GetNationalTrend]
(
)
RETURNS @returntable TABLE
(
	_ricoverati_con_sintomi INT,
	_terapia_intensiva INT,
	_totale_ospedalizzati INT,
	_isolamento_domiciliare INT,
	_totale_positivi INT,
	_variazione_totale_positivi INT,
	_nuovi_positivi INT,
	_dimessi_guariti INT,
	_deceduti INT,
	_tamponi INT,
	_casi_testati INT
)
AS
BEGIN
	INSERT @returntable
	SELECT 
		SUM(_ricoverati_con_sintomi),
		SUM(_terapia_intensiva),
		SUM(_totale_ospedalizzati),
		SUM(_isolamento_domiciliare),
		SUM(_totale_positivi),
		SUM(_variazione_totale_positivi),
		SUM(_nuovi_positivi),
		SUM(_dimessi_guariti),
		SUM(_deceduti),
		SUM(_tamponi),
		SUM(_casi_testati)
	FROM dbo.BollettinoFromData('03/03/2020')

	RETURN
END