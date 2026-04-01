--PRINT ('Trovare il fornitore che ha venduto più articoli nel 3 marzo');
SELECT TOP(1) _fornitore, SUM(_quantita) AS tot_quantity
FROM _Master
WHERE CONVERT(DATE,[_data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY _fornitore
ORDER BY tot_quantity;