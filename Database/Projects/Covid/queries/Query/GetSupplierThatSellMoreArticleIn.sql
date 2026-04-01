--PRINT ('Trovare il fornitore che ha venduto più mascherine nel 3 marzo');
SELECT DISTINCT TOP(1) _fornitore, SUM(_quantita) AS tot_quantity
FROM _Master
WHERE _categoria='Maschere' AND CONVERT(DATE,[_data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY _fornitore
ORDER BY tot_quantity;