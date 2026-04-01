CREATE TABLE [dbo].[Volo_Ingresso]
(
	[nr_Volo] INT NOT NULL PRIMARY KEY, 
    [Destinazione] NCHAR(10) NOT NULL, 
    [Data_Ora_Decollo] DATETIME NULL DEFAULT 01/01/2020-00/00/00, 
    [Codice_Compagnia] INT NOT NULL
    CONSTRAINT [FK_Volo_Ingresso_To_Compagnia] FOREIGN KEY ([Codice_Compagnia]) REFERENCES [Compagnia]([Codice])
)
