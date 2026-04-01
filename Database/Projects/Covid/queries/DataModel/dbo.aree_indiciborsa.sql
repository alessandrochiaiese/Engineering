CREATE TABLE [dbo].[_AreaIndiciborsa]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Indiciborsa]  INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaIndiciborsa_ToIndiciborsa] FOREIGN KEY ([Id_Indiciborsa]) REFERENCES [Indiciborsa]([Codice]),
    CONSTRAINT [FK_AreaIndiciborsa_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaIndiciborsa] ([Id_Indiciborsa], [Id_Area])
SELECT ib.Codice, a.Id
FROM [dbo].[Indici_Borsa] AS ib, Area AS a
WHERE a.Tipo='Nazione';
	