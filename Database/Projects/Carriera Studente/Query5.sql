SELECT Matricola, AVG(Voto)
FROM Studente, Sostiene
WHERE Matricola=Matr AND AVG(Voto) >= ALL
(
SELECT AVG(Voto)
FROM Sostiene 
GROUP BY Matr
)
