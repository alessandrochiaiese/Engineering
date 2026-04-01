CREATE TABLE [dbo].[_AreaNazione]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Nazione] INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaNazione_ToNazione] FOREIGN KEY ([Id_Nazione]) REFERENCES [Nazione]([Codice]),
    CONSTRAINT [FK_AreaNazione_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaNazione] ([Id_Nazione], [Id_Area])
SELECT n.Codice, a.Id
FROM Nazioni AS n, Area AS a
WHERE a.Tipo='Nazione';
	