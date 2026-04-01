SELECT ST.Nome,ST.Cognome
FROM Studente ST JOIN Sostiene SO ON ST.Matricola = SO.Matr
WHERE ST.Matricola IN (SELECT SO.Matr
                                        FROM Sostiene SO
                                        GROUP BY SO.Matr
                                        HAVING (AVG(SO.Voto) >= 27) 
AND SO.Codesame IN (SELECT E.CodiceEsame
       FROM Esame E
                 WHERE E.Nome = ’TIS’)
