CREATE TABLE [dbo].[_DirettriceAutostrade]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Autostrade]  NVARCHAR(3) NOT NULL,
	
    CONSTRAINT [FK_DirettriceAutostrade_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceAutostrade_ToAutostrade] FOREIGN KEY ([Id_Autostrade]) REFERENCES [Autostrade]([Codice])
);

INSERT INTO [dbo].[_DirettriceAutostrade] ([Id_Direttrice], [Id_Autostrade])
SELECT d.Id, a.Codice
FROM Direttrice AS d, Autostrade AS a
WHERE d.Tipo='Autostrade';
	