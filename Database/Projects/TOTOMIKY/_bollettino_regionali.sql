SELECT 
data,
denominazione_regione,
SUM(ricoverati_con_sintomi),
SUM(terapia_intensiva),
SUM(totale_ospedalizzati),
SUM(isolamento_domiciliare),
SUM(totale_positivi),
SUM(dimessi_guariti),
SUM(deceduti),
SUM(casi_da_sospetto_diagnostico),
SUM(casi_da_screening),
SUM(casi_testati)
FROM ita_regioni
GROUP BY data, denominazione_regione