//2020-07-06,Lombardia,1088960
SELECT 
data, denominazione_regione, MAX(tamp)
FROM (SELECT data, denominazione_regione,SUM(tamponi) AS tamp
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione )
