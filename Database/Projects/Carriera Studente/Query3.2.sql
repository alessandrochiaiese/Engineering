SELECT Matricola, AVG(voto) AS Mediavoto
FROM Sostiene, Studente, Esame
WHERE Matr=Matricola AND Codesame=CodiceEsame AND Codesame IN 
(
	SELECT CodiceEsame
	FROM Esame
	WHERE Nome= ‘TIS’
)
GROUP BY Matricola 
HAVING Mediavoto>27
