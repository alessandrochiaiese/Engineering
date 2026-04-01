//2020-07-06,Lombardia,68335
SELECT 
data, denominazione_regione, MAX(dimessi)
FROM (SELECT data, denominazione_regione,SUM(dimessi_guariti) AS dimessi
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione )