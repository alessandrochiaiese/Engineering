SELECT AVG(Voto)
FROM Studente JOIN Sostiene ON Matricola=Matr
GROUP BY Matricola
