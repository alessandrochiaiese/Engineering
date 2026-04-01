CREATE TABLE [dbo].[_DirettricePorto]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Porto]  INT NOT NULL,
	
    CONSTRAINT [FK_DirettricePorto_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettricePorto_ToPorto] FOREIGN KEY ([Id_Porto]) REFERENCES [Porto]([Codice])
);

INSERT INTO [dbo].[_DirettricePorto] ([Id_Direttrice], [Id_Porto])
SELECT d.Id, p.Codice
FROM Direttrice AS d, Porto AS p
WHERE d.Tipo='Porto';
	