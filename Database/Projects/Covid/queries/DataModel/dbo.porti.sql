CREATE TABLE [dbo].[_Porti]
(
	[Codice] INT NULL IDENTITY(1,1), 
	[Citta] VARCHAR(30) NULL, 
	[Distanze_Medie_Dei_Porti_In_Km_Dalla_Stazione_Ferroviaria_Più_Vicina] REAL NULL,
	[Distanze_Medie_Dei_Porti_In_Km_Dall'aeroporto_Più_Vicino] REAL NULL,
	[Distanze_Medie_Dei_Porti_In_Km_Dal_Casello_Autostradale_Più_Vicino] REAL NULL,
	[Capitaneria] NVARCHAR(50) NULL,
	--[Lat] REAL NULL,
	--[Long] REAL NULL
);
INSERT INTO [_Porti]([Citta], [Distanze_Medie_Dei_Porti_In_Km_Dalla_Stazione_Ferroviaria_Più_Vicina], [Distanze_Medie_Dei_Porti_In_Km_Dall'aeroporto_Più_Vicino], [Distanze_Medie_Dei_Porti_In_Km_Dal_Casello_Autostradale_Più_Vicino],	[Capitaneria])
SELECT DISTINCT [Citta], [Distanze_Medie_Dei_Porti_In_Km_Dalla_Stazione_Ferroviaria_Più_Vicina], [Distanze_Medie_Dei_Porti_In_Km_Dall'aeroporto_Più_Vicino], [Distanze_Medie_Dei_Porti_In_Km_Dal_Casello_Autostradale_Più_Vicino],	[Capitaneria]
FROM [dbo].[porti]