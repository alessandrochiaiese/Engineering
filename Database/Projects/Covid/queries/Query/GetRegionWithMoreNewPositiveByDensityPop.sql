--PRINT('Ricavare regione più colpita per densità abitativa');
SELECT DISTINCT 
		m._denominazione_regione,
		m._ricoverati_con_sintomi,
		m._terapia_intensiva,
		m._totale_ospedalizzati,
		m._isolamento_domiciliare,
		m._totale_positivi,
		m._variazione_totale_positivi,
		m._nuovi_positivi,
		m._dimessi_guariti,
		m._deceduti,
		m._tamponi,
		m._casi_testati
FROM BollettinoFromData('03/03/2020') AS m
WHERE m._denominazione_regione  IN
(
	SELECT DISTINCT _denominazione_regione
	FROM _Master 
	WHERE _densità_abitanti_km2_regione IN 
	(
		SELECT MAX(_densità_abitanti_km2_regione/424)
		FROM _Master
	)
	GROUP BY _denominazione_regione
);