--PRINT('Numero morti reali per regione?');
SELECT NOME_REGIONE, SUM(T_20) AS MORTI_TOTALI
FROM comuni_giornaliero_decessi_20
WHERE [Data]='03/03/2020'
GROUP BY NOME_REGIONE, [DATA]
ORDER BY [DATA];