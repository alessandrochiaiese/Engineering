CREATE TABLE [dbo].[Indirizzi]
(
	[Codice_Indirizzo] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Citta] NCHAR(20) NULL, 
    [Provincia] NCHAR(20) NULL, 
    [Via] NCHAR(10) NULL, 
    [NumeroCivico] VARCHAR(10) NULL, 
    [Cap] NUMERIC(5) NULL
);
