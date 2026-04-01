CREATE TABLE [dbo].[_DirettriceAereoporto]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Aereoporto]  INT NOT NULL,
	
    CONSTRAINT [FK_DirettriceAereoporto_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceAereoporto_ToAereoporto] FOREIGN KEY ([Id_Aereoporto]) REFERENCES [Aereoporto]([Codice])
);

INSERT INTO [dbo].[_DirettriceAereoporto] ([Id_Direttrice], [Id_Aereoporto])
SELECT d.Id, a.Codice
FROM Direttrice AS d, Aereoporto AS a
WHERE d.Tipo='Aereoporto';
	