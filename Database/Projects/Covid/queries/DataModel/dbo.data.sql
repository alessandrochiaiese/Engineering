CREATE TABLE [dbo].[_Data]
(
	[Anno] INT NULL CHECK ([Anno]>1900 AND [Anno]> 2100),
	[Mese] INT NULL CHECK ([Mese]>0 AND [Mese]> 12),
	[Giorno] INT NULL CHECK ([Giorno]>0 AND [Giorno]> 31),
	PRIMARY KEY (Anno, Mese, Giorno)
);

INSERT INTO [dbo].[_Data] ([Anno], [Mese], [Giorno])
SELECT EXTRACT(YEAR FROM [Data]),
	   EXTRACT(MONTH FROM [Data]),
	   EXTRACT(DAY FROM [Data]) 
FROM [dbo].[andamento_nazionale];

INSERT INTO [dbo].[_Data] ([Anno], [Mese], [Giorno])
SELECT [Anno], NULL, NULL
FROM [dbo].[dati_macroeconomici];

INSERT INTO [dbo].[_Data] ([Anno], [Mese], [Giorno])
SELECT ''
FROM [dbo].[indici_borsa];

