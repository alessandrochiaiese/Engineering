CREATE TABLE [dbo].[_DirettriceTraforo]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Traforo] NVARCHAR(4) NOT NULL,
	
    CONSTRAINT [FK_DirettriceTraforo_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceTraforo_ToTraforo] FOREIGN KEY ([Id_Traforo]) REFERENCES [Traforo]([Codice])
);

INSERT INTO [dbo].[_DirettriceTraforo] ([Id_Direttrice], [Id_Traforo])
SELECT d.Id, t.Codice
FROM Direttrice AS d, Traforo AS t
WHERE d.Tipo='Traforo';
	