CREATE TABLE [dbo].[clienti]
(
	[codice_fiscale] NCHAR(16) NOT NULL PRIMARY KEY, 
    [come] NCHAR(10) NOT NULL, 
    [cognome] NCHAR(10) NOT NULL, 
    [data_nascita] DATE NOT NULL, 
    [indirizzo] NCHAR(30) NULL
)
