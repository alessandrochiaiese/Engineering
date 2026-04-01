CREATE TABLE [dbo].[_Province]
(
	[Codice] NVARCHAR(10) NULL,
    [Denominazione] NVARCHAR(50) NULL,
    [Sigla] NVARCHAR(5) NULL,
    [Popoloazione_Residenti] INT NULL,
    [Superficie_Km2] FLOAT NULL,
    [Densità_AbitantiKm2] FLOAT NULL,
    [Numero_Comuni] INT NULL,
    --[Totale_Casi] INT NULL,
    --[Lat] REAL NULL,
    --[Long] REAL NULL
);
INSERT INTO [_Province]([Codice], [Denominazione], [Sigla], [Popolazione_Residenti], [Superficie_km2], [Densita_abitantikm2], [Numero_comuni])
SELECT [codice_provincia], [denominazione_provincia], [sigla_provincia], [Popolazione_Residenti], [Superficie_km2], [Densita_abitantikm2], [Numero_comuni]
FROM [dbo].[andamento_province] AS ap, [dbo].[dati_demografici_provincia] AS ddp
WHERE ap.[Sigla]=ddp.[sigla_provincia]
