CREATE FUNCTION [dbo].[BollettinoFromRipartion]
(
	@data DATE
)
RETURNS @returntable TABLE
(
	_data DATE,
	_ripartizione_geografica NVARCHAR(20),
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
	SELECT DISTINCT
		_data,
		_ripartizione_geografica,
		_ricoverati_con_sintomi,
		_terapia_intensiva,
		_totale_ospedalizzati,
		_isolamento_domiciliare,
		_totale_positivi,
		_variazione_totale_positivi,
		_nuovi_positivi,
		_dimessi_guariti,
		_deceduti,
		_tamponi,
		_casi_testati
	FROM _Master
	WHERE CONVERT(DATE,[_data],101)=CONVERT(DATE, @data,101)
	GROUP BY    _data,
		_ripartizione_geografica,
		_ricoverati_con_sintomi,
		_terapia_intensiva,
		_totale_ospedalizzati,
		_isolamento_domiciliare,
		_totale_positivi,
		_variazione_totale_positivi,
		_nuovi_positivi,
		_dimessi_guariti,
		_deceduti,
		_tamponi,
		_casi_testati

	RETURN
END