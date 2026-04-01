--PRINT('Visualizza bollettino nazionale');
SELECT 
		[data],
		denominazione_regione
		ricoverati_con_sintomi,
		terapia_intensiva,
		totale_ospedalizzati,
		isolamento_domiciliare,
		totale_positivi,
		variazione_totale_positivi,
		nuovi_positivi,
		dimessi_guariti,
		deceduti,
		tamponi,
		casi_testati
FROM andamento_regioni
WHERE CONVERT(DATE,[data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY [data], denominazione_regione;