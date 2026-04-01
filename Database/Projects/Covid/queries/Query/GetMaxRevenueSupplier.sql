--PRINT ('Trovare il fornitore che ha fatturato più di tutti');
SELECT DISTINCT TOP(1) _fornitore, SUM(_totale_articolo) AS somma
FROM _Master 
GROUP BY _fornitore
ORDER BY somma;