CREATE TABLE [dbo].[_AreaRegione]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Regione]  NVARCHAR(10) NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaRegione_ToRegione] FOREIGN KEY ([Id_Regione]) REFERENCES [Regione]([Codice]),
    CONSTRAINT [FK_AreaRegione_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaRegione] ([Id_Regione], [Id_Area])
SELECT r.Codice, a.Id
FROM Regione AS r, Area AS a
WHERE a.Tipo='Regione';
	