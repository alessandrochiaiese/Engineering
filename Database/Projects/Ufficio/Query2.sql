SELECT CodImp
FROM Imp
WHERE Sede=’S02’ OR Sede=’S03’ AND (ruolo, stipendio) IN 
(
SELECT ruolo, stipendio
FROM Imp
WHERE Sede=’S01’
);