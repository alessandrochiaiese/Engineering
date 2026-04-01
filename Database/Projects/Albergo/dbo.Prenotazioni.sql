CREATE TABLE [dbo].[Prenotazioni]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [CF] VARCHAR(16) NULL, 
    [Id_Camere] INT NULL, 
    [Tipo_Camera] NCHAR(10) NULL, 
    [Data_Prenotazione] DATE NULL DEFAULT 01/01/2020, 
    [Durata] INT NULL, 
    CONSTRAINT [FK_Prenotazioni_To_Clienti] FOREIGN KEY ([CF]) REFERENCES [Clienti]([CF]),
    CONSTRAINT [FK_Prenotazioni_To_Camere] FOREIGN KEY ([Id_Camere]) REFERENCES [Camere]([Id])
)
