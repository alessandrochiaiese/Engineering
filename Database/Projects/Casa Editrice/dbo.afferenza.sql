CREATE TABLE [dbo].[Afferenza]
(
	[Codice_Libro] INT NOT NULL , 
    [Nome_Genere] VARCHAR(50) NOT NULL, 
    PRIMARY KEY ([Codice_Libro], [Nome_Genere]), 
    CONSTRAINT [FK_Afferenza_To_Libri] FOREIGN KEY ([Codice_Libro]) REFERENCES [Libri]([Codice_Libro]),
	CONSTRAINT [FK_Afferenza_To_Generi] FOREIGN KEY ([Nome_Genere]) REFERENCES [Generi]([Nome_Genere])
);