CREATE TABLE [dbo].[_Ferrovie]
(
	[Codice] INT NOT NULL IDENTITY(1,1),
    [Partenza] NVARCHAR(50) NULL,
    [Destinazione] NVARCHAR(50) NULL,
    [Proprietario] NVARCHAR(50) NULL,
    [Tipo] NVARCHAR(50) NULL,
    [Stato_Struttura] NVARCHAR(50) NULL,
    [Tipo_Tratta] NVARCHAR(50) NULL
);
INSERT INTO [_Ferrovie]([Partenza], [Destinazione], [Proprietario], [Tipo,Stato], [Tipo_Tratta])
SELECT f.Partenza, f.Destinazione, f.Proprietario, f.Tipo, f.Stato, f.Tipo_Tratta
FROM [dbo].[ferrovie] AS f