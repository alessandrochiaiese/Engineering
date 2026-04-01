SELECT CodImp 
FROM Imp
WHERE Stipendio IN
(
SELECT MIN(Stipendio)
FROM Imp
);