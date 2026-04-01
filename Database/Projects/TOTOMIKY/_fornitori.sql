SELECT DISTINCT fornitore
FROM dati_contratti_dpc_forniture

SELECT data_atto_negoziale, fornitore, categoria, fornitura, MAX(cost_tot)
FROM
(SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita)*AVG(prezzo_unitario) AS cost_tot
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura)

SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita)*AVG(prezzo_unitario)
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura

SELECT 
data_atto_negoziale, fornitore, categoria, fornitura, SUM(quantita),AVG(prezzo_unitario)
FROM dati_contratti_dpc_forniture
GROUP BY data_atto_negoziale, fornitore, categoria, fornitura