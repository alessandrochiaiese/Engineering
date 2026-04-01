SELECT matricola
FROM studente
WHERE NOT EXIST
(
SELECT codesame
FROM esame
WHERE NOT EXIST (
SELECT *
FROM sostiene
WHERE sostiene.matricola = studente.matricola AND
esame.codesame=sostiene.codesame AND
codesame IN
(
SELECT codesame
FROM sostiene
WHERE matricola='X'
)
)
