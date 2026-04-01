--PRINT('Seleziona la regione più colpita in un dato giorno');
SELECT c1, c2
FROM dbo.View1('03/07/2020')
WHERE c2 IN
(
	SELECT MAX(c2)
	FROM dbo.View1('03/07/2020')
);