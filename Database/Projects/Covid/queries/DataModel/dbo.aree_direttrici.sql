CREATE TABLE [dbo].[_AreaDirettrice]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Direttrice]  INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaDirettrice_ToDirettrice] FOREIGN KEY ([Id_Direttrice]) REFERENCES [Direttrice]([Id]),
    CONSTRAINT [FK_AreaDirettrice_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);
-- mettere in relazione le diverse direttric con le aree di interesse. Anche se potrebbero andare tutte in nazione
	