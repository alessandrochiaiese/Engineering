CREATE TABLE [dbo].[_Nazioni]
(
	[Codice] INT NOT NULL IDENTITY(1,1),
    [Denominazione] NVARCHAR(50) NULL,
    [Sigla] NVARCHAR(5) NULL
);
INSERT INTO [dbo].[_Nazioni] ([Denominazione], [Sigla])
SELECT DISTINCT 'Italia',stato
FROM [dbo].[andamento_province]