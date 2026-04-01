CREATE TABLE [dbo].[_DirettriceTangenziale]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Tangenziale] NVARCHAR(5) NOT NULL,
	
    CONSTRAINT [FK_DirettriceTangenziale_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_DirettriceTangenziale_ToTangenziale] FOREIGN KEY ([Id_Tangenziale]) REFERENCES [Tangenziale]([Codice])
);

INSERT INTO [dbo].[_DirettriceTangenziale] ([Id_Direttrice], [Id_Tangenziale])
SELECT d.Id, t.Codice
FROM Direttrice AS d, Tangenziale AS t
WHERE d.Tipo='Tangenziale';
	