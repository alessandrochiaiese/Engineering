CREATE TABLE [dbo].[_AreaAttivita]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Attivita]  INT NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaAttivita_ToAttivita] FOREIGN KEY ([Id_Attivita]) REFERENCES [Attivita]([Id]),
    CONSTRAINT [FK_AreaAttivita_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);
-- mettere in relazione le diverse attivita con le aree di interesse. Anche se potrebbero andare tutte in nazione
	