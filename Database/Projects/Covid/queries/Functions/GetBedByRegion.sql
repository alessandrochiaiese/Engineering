CREATE FUNCTION [dbo].[GetBedByDistrect]
(
)
RETURNS @returntable TABLE
(
	regione NVARCHAR(30),
	comune NVARCHAR(30),
	posti_letto INT
)
AS
BEGIN
	INSERT @returntable
	SELECT LOWER(Descrizione_Regione),LOWER(Comune), SUM(CAST(Totale_posti_letto AS INT)) AS tot
	FROM ospedali
	WHERE Totale_posti_letto<>'N.D.'
	GROUP BY Descrizione_Regione, Comune
	ORDER BY Descrizione_Regione
	RETURN
END