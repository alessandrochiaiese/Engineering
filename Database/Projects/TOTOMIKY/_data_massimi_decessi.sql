//2020-07-06,Lombardia,16700
SELECT 
data, denominazione_regione, MAX(decessi)
FROM (SELECT data, denominazione_regione,SUM(deceduti) AS decessi
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione )
