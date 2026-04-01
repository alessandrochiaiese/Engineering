CREATE TABLE [dbo].[Passegero]
(
	[CF] VARCHAR(16) NOT NULL PRIMARY KEY, 
    [Nome] NCHAR(25) NULL, 
    [Cognome] NCHAR(25) NULL, 
    [nr_Prenotazione] INT NULL, 
    [Posto] INT NULL
)
