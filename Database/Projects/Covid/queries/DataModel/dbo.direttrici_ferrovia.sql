CREATE TABLE [dbo].[_DirettriceFerrovia]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Ferrovia]  INT NOT NULL,
	
    CONSTRAINT [FK_DirettriceFerrovia_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceFerrovia_ToFerrovia] FOREIGN KEY ([Id_Ferrovia]) REFERENCES [Ferrovia]([Codice])
);

INSERT INTO [dbo].[_DirettriceFerrovia] ([Id_Direttrice], [Id_Ferrovia])
SELECT d.Id, f.Codice
FROM Direttrice AS d, Ferrovia AS f
WHERE d.Tipo='Ferrovia';
	