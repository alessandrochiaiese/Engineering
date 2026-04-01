//2020-03-21,Lombardia,3251
SELECT 
data, denominazione_regione, MAX(nuovi_pos)
FROM (SELECT data, denominazione_regione,SUM(nuovi_positivi) AS nuovi_pos
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione )