/*PRINT('Get All Bad into hospital by region');
CREATE TABLE Ospedali_letti_regione
(
	_denominazione_regione NVARHCAR(50) NOT NULL PRIMARY KEY,
	_posti_letto INT NOT NULL
)
INSERT INTO Ospedali_letti_regione (_denominaizone_regione,_posti_letto)
*/
SELECT LOWER(Descrizione_Regione) AS Regione, SUM(CAST(Totale_posti_letto AS INT)) AS posti_letto
FROM ospedali
WHERE Totale_posti_letto<>'N.D.'
GROUP BY Descrizione_Regione
ORDER BY Descrizione_Regione;

/*SELECT LOWER(Descrizione_Regione) AS Regione,LOWER(Comune) AS Comune, SUM(CAST(Totale_posti_letto AS INT)) AS posti_letto
FROM ospedali
WHERE Totale_posti_letto<>'N.D.'
GROUP BY Descrizione_Regione, Comune
ORDER BY Descrizione_Regione;
*/
/*SELECT regione, SUM(posti_letto)
FROM GetBedByDistrect()
GROUP BY regione;*/
