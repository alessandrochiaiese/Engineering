--PRINT('Morti per corona virus e senza con e relative percentuali');
SELECT _denominazione_regione, MORTI_TOTALI, _deceduti, MORTI_TOTALI-_deceduti AS MORTISENZACOVID, CAST(_deceduti AS FLOAT)/CAST(MORTI_TOTALI AS FLOAT) AS PERCENTUALCOVID, CAST(MORTI_TOTALI-_deceduti AS FLOAT)/CAST(MORTI_TOTALI AS FLOAT) AS PERCENTUALSENZACOVID
FROM BollettinoFromData('03/04/2020'), MortiPerRegioneInData('03/04/2020')
WHERE NOME_REGIONE = _denominazione_regione;

--SELECT *
--FROM PercentualiMortiConESenzaCovid('03/03/2020')
