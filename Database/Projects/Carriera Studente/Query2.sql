SELECT Matricola, AVG(voto) AS Mediavoto
FROM Sostiene, Studente 
WHERE Matr=Matricola 
GROUP BY Matricola 
HAVING Mediavoto>27
