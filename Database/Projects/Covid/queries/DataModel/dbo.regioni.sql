CREATE TABLE [dbo].[_Regioni]
(
	[Codice] NVARCHAR(10) NOT NULL PRIMARY KEY,
    [Denominazione] NVARCHAR(50) NULL,
    [Sigla] NVARCHAR(5) NULL,
    [Nr_Banche] INT NULL,
    [Nr_Scuole] INT NULL,
    [Popolazione_Residenti] INT NULL,
    [Superficie_Km2] FLOAT NULL,
    [Densita_AbitantiKm2] FLOAT NULL,
    [Numero_Comuni] INT NULL,
    [Numero_Province] INT NULL,
);

INSERT INTO [dbo].[_Regioni] ([Codice], [Denominazione], [Nr_Banche], [Nr_Scuole], [Popolazione_Residenti], [Superficie_Km2], [Densita_AbitantiKm2], [Numero_Comuni], [Numero_Province])
SELECT DISTINCT ar.[codice_regione], ar.[denominazione_regione], ddr.[Nr_Banche], ddr.[Nr_Scuole], ddr.[Popolazione_Residenti], ddr.[Superficie_Km2], ddr.[Densita_AbitantiKm2], ddr.[Numero_Comuni], ddr.[Numero_Province]
FROM [dbo].[andamento_regioni] AS ar,[dbo].[dati_demografici_regione] AS ddr
WHERE ar.[denominazione_regione]=ddr.[denominazione_regione]