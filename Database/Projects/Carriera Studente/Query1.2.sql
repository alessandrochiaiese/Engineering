SELECT AVG(Voto)
FROM Studente, Sostiene 
WHERE Matricola=Matr
GROUP BY Matricola
