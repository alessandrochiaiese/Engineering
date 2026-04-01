--PRINT('View bollettino grouping by ripartition s geography');
SELECT _ripartizione_geografica,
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
FROM dbo.BollettinoFromRipartion('03/03/2020')
GROUP BY _ripartizione_geografica;