CREATE TABLE [dbo].[_Bollettini]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY,
	[Ricoverati_Con_Sintomi] INT NULL,
	[Terapia_Intensiva] INT NULL,
	[Totale_Ospedalizzati] INT NULL,
	[Isolamento_Domiciliare] INT NULL,
	[Totale_Positivi] INT NULL,
	[Variazione_Totale_Positivi] INT NULL,
	[Nuovi_Positivi] INT NULL,
	[Dimessi_Guariti] INT NULL,
	[Deceduti] INT NULL,
	[Totale_Casi] INT NULL,
	[Tamponi] INT NULL,
	[Casi_Testati] INT NULL,
	[Data] [dbo].[Data] NOT NULL,
    CONSTRAINT [FK_Bollettino_ToData] FOREIGN KEY ([Data]) REFERENCES [Data]([Anno],[Mese],[Giorno]) 
);

INSERT INTO [dbo].[_Bollettini]
(
    [Ricoverati_Con_Sintomi],
    [Terapia_Intensiva],
    [Totale_Ospedalizzati],
    [Isolamento_Domiciliare],
    [Totale_Positivi],
    [Variazione_Totale_Positivi],
    [Nuovi_Positivi],
    [Dimessi_Guariti],
    [Deceduti],
    [Totale_Casi],
    [Tamponi],
    [Casi_Testati]
)
SELECT [ricoverati_con_sintomi],[terapia_intensiva],[totale_ospedalizzati],[isolamento_domiciliare],[totale_positivi],[variazione_totale_positivi],[nuovi_positivi],[dimessi_guariti],[deceduti],[totale_casi],[tamponi]
FROM [dbo].[andamento_regionale]

--INSERT INTO [dbo].[Data]
--(
--    [Anno],
--    [Mese],
--    [Giorno]
--)
--SELECT EXTRACT(YEAR FROM [Data]),
--	   EXTRACT(MONTH FROM [Data]),
--	   EXTRACT(DAY FROM [Data]) 
--FROM [dbo].[andamento_regionale];

--VALUES
--(   0, -- Anno - int
--    0, -- Mese - int
--    0  -- Giorno - int
--    );