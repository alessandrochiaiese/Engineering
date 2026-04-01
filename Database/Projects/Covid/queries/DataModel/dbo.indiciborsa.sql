CREATE TABLE [dbo].[_IndiciBorsa]
(
	[Codice] INT NOT NULL IDENTITY(1,1),
    [Nome] NVARCHAR(50) NULL,
    [Prezzo] REAL NULL,
	[Apertura] REAL NULL,
	[Massimo] REAL NULL,
	[Minimo] REAL NULL,
	[Volume] NVARCHAR(50) NULL,
	[Cambio_Percent] NVARCHAR(50) NULL,
	[Data] DATA NULL,
    CONSTRAINT [FK_Indici_ToData] FOREIGN KEY ([Data]) REFERENCES [Data]([Anno],[Mese],[Giorno]) 
);

INSERT INTO [dbo].[_IndiciBorsa] ([Nome], [Prezzo], [Apertura], [Massimo], [Minimo], [Volume], [Cambio_Percent])
SELECT  'FTSE_Italy_Small_Cap', [Price], [Open_Price], [High_Price], [Low_Price], [Vol], [Change_Percent]
FROM [dbo].[FTSE_Italy_Small_Cap]
UNION
SELECT  'FTSE_MIB', [Price], [Open_Price], [High_Price], [Low_Price], [Vol], [Change_Percent]
FROM [dbo].[FTSE_MIB]
UNION
SELECT  'Italy 40', [Price], [Open_Price], [High_Price], [Low_Price], [Vol], [Change_Percent]
FROM [dbo].[Italy_40];

