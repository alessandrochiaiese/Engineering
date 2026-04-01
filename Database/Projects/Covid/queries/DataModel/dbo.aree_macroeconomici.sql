CREATE TABLE [dbo].[_AreaMacroeconomici]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Macroeconomici]  INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaMacroeconomici_ToMacroeconomici] FOREIGN KEY ([Id_Macroeconomici]) REFERENCES [Macroeconomici]([Codice]),
    CONSTRAINT [FK_AreaMacroeconomici_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaMacroeconomici] ([Id_Macroeconomici], [Id_Area])
SELECT m.Codice, a.Id
FROM Dati_Macroeconomici AS m, Area AS a
WHERE a.Tipo='Nazione';
	