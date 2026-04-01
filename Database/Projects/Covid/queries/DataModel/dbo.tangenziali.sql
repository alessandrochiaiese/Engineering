CREATE TABLE [dbo].[_Tangenziali]
(
	[Codice] NVARCHAR(5) NULL CHECK ([Codice] LIKE 'A%' OR [Codice] LIKE 'R%'),
	[Denominazione_It] NVARCHAR(50) NULL,
	[Denominazione_En] NVARCHAR(50) NULL,
	[Citta] NVARCHAR(50),
	--[Lunghezzakm] FLOAT NULL,
	--[Tratta] NVARCHAR(30)
);
INSERT INTO [_Tangenziali]([Codice], [Denominazione_it], [Denominazione_en], [Citta])
SELECT [Codice], [Denominazione_it], [Denominazione_en], [Citta]
FROM [dbo].[tangenziali]