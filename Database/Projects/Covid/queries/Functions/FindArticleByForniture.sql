--Trovare tutti gli articoli di un dato fornitore
CREATE FUNCTION [dbo].[FindArticleByFornitore]
(
	@fornitore NVARCHAR(30)
)
RETURNS TABLE AS RETURN
(
	SELECT DISTINCT _fornitore,_categoria, _fornitura
	FROM _Master
	WHERE _fornitore=@fornitore
)