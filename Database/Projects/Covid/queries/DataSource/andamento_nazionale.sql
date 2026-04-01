DROP TABLE [andamento_nazionale]
CREATE TABLE [andamento_nazionale]
(
	[data] DATETIME NOT NULL, 
    [stato] NVARCHAR(3) NULL, 
    [ricoverati_con_sintomi] INT NULL, 
    [terapia_intensiva] INT NULL, 
    [totale_ospedalizzati] INT NULL, 
    [isolamento_domiciliare] INT NULL, 
    [totale_positivi] INT NULL, 
    [variazione_totale_positivi] INT NULL, 
    [nuovi_positivi] INT NULL, 
    [dimessi_guariti] INT NULL, 
    [deceduti] INT NULL, 
    [totale_casi] INT NULL, 
    [tamponi] INT NULL, 
    [note_it] NVARCHAR(40) NULL, 
    [note_en] NVARCHAR(40) NULL,

	PRIMARY KEY([Data])
)

BULK INSERT [andamento_nazionale]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\andamento_nazionale.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
