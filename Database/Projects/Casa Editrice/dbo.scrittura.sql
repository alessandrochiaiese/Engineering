CREATE TABLE [dbo].[Scrittura]
(
    [Codice_Fiscale] VARCHAR(16) NOT NULL, 
    [Codice_Libro] INT NOT NULL, 
	PRIMARY KEY ([Codice_Fiscale], [Codice_Libro]),
    CONSTRAINT [FK_Scrittura_To_Autori] FOREIGN KEY ([Codice_Fiscale]) REFERENCES [Autori]([Codice_Fiscale]),
    CONSTRAINT [FK_Scrittura_To_Libri] FOREIGN KEY ([Codice_Libro]) REFERENCES [Libri]([Codice_Libro])
);