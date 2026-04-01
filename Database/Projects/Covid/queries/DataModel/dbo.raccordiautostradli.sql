CREATE TABLE [dbo].[_Raccordi_Autostrali]
(
	[Codice] NVARCHAR(10) NOT NULL PRIMARY KEY CHECK ([Codice] LIKE 'A%' OR [Codice] LIKE 'R%'),
	[Nome] NVARCHAR(50) NULL,
	[Km] FLOAT NULL,
	[Tratta] NVARCHAR(50) NULL,
	[Connessione] NVARCHAR(20)
);
INSERT INTO [dbo].[_Raccordi_Autostrali] ([Codice], [Nome], [km], [Tratta], [Connessione])
SELECT [Number], [Nome], [Lunghezza], [Tratta], NULL
FROM [dbo].[raccordi_autostradali_1]
UNION
SELECT [Simbolo], NULL, NULL, NULL, [Connessione]
FROM [dbo].[raccordi_autostradali_1];