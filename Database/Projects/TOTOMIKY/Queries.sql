--bollettino nazionele
SELECT 
data,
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
GROUP BY data

--bollettino regionale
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

--2020-07-06,Lombardia,16700
SELECT 
data, denominazione_regione, MAX(decessi)
FROM (SELECT data, denominazione_regione,SUM(deceduti) AS decessi
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione ) AS o
	
--2020-07-06,Lombardia,68335
SELECT 
data, denominazione_regione, MAX(dimessi)
FROM (SELECT data, denominazione_regione,SUM(dimessi_guariti) AS dimessi
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione ) AS b
	
--2020-03-21,Lombardia,3251
SELECT 
data, denominazione_regione, MAX(nuovi_pos)
FROM (SELECT data, denominazione_regione,SUM(nuovi_positivi) AS nuovi_pos
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione ) AS c

--2020-07-06,Lombardia,1088960
SELECT 
data, denominazione_regione, MAX(tamp)
FROM (SELECT data, denominazione_regione,SUM(tamponi) AS tamp
  	FROM ita_regioni
  	GROUP BY data, denominazione_regione ) AS d

SELECT DISTINCT fornitore
FROM dati_contratti_dpc_forniture;

SELECT data_atto_negoziale, fornitore, categoria, fornitura, MAX(cost_tot)
FROM
(SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita)*AVG(prezzo_unitario) AS cost_tot
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura) AS e

SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita)*AVG(prezzo_unitario)
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura;

SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita),AVG(prezzo_unitario)
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura;