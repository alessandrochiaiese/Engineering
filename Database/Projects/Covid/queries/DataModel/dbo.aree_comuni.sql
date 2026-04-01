CREATE TABLE [dbo].[_AreaComune]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Comune] INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaComune_ToComune] FOREIGN KEY ([Id_Comune]) REFERENCES [Comune]([Id]),
    CONSTRAINT [FK_AreaComune_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaComune] ([Id_Comune], [Id_Area])
SELECT c.Id, a.Id
FROM Comuni AS c, Area AS a
WHERE a.Tipo='Comune';
	