SELECT CodImp
FROM Imp
WHERE Sede IN
(
SELECT Sede
FROM Sedi
WHERE Città=’Milano’
);
