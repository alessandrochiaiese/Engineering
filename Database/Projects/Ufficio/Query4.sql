SELECT I.CodImp
FROM IMP I
WHERE I.Stipendio <= ALL
(
SELECT H.Stipendio
FROM IMP H
);