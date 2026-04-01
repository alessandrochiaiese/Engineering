CREATE TABLE [dbo].[Volo_Uscita]
(
	[nr_Volo] INT NOT NULL PRIMARY KEY, 
    [Partenza] NCHAR(10) NOT NULL, 
    [Data_Ora_Atterraggio] DATETIME NULL DEFAULT 01/01/2020-00/00/00, 
    [Codice_Compagnia] INT NOT NULL
    CONSTRAINT [FK_Volo_Uscita_To_Compagnia] FOREIGN KEY ([Codice_Compagnia]) REFERENCES [Compagnia]([Codice])
)
