CREATE TABLE [dbo].[_DirettriceRaccordo]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Raccordo] NVARCHAR(10) NOT NULL,
	
    CONSTRAINT [FK_DirettriceRaccordo_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceRaccordo_ToRaccordo] FOREIGN KEY ([Id_Raccordo]) REFERENCES [Raccordo]([Codice])
);

INSERT INTO [dbo].[_DirettriceRaccordo] ([Id_Direttrice], [Id_Raccordo])
SELECT d.Id, r.Codice
FROM Direttrice AS d, Raccordo AS r
WHERE d.Tipo='Raccordo';
	