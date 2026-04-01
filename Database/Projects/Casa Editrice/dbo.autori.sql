CREATE TABLE [dbo].[Autori]
(
	[Codice_Fiscale] VARCHAR(16) NOT NULL PRIMARY KEY, 
    [Nome] VARCHAR(10) NULL, 
    [Cognome] VARCHAR(10) NULL, 
    [Data_Nascita] DATE NULL DEFAULT 01/01/1990, 
    [Codice_Indirizzo] INT NOT NULL, 
    CONSTRAINT [FK_Autori_To_Indirizzi] FOREIGN KEY ([Codice_Indirizzo]) REFERENCES [Indirizzi]([Codice_Indirizzo])
);