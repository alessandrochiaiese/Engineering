--PRINT ('Get Data with more infected');

SELECT DISTINCT _denominazione_regione, _data, MAX(_nuovi_positivi)
FROM _Master
WHERE _nuovi_positivi IN
(
	SELECT MAX(_nuovi_positivi)
	FROM _Master
	GROUP BY _data
)
GROUP BY _denominazione_regione, _data
ORDER BY _data