CREATE TABLE [dbo].[andamento_nazionale]
(
	[data] DATETIME2 NOT NULL PRIMARY KEY, 
    [stato] NCHAR(3) NULL, 
    [ricoverati_con_sintomi] INTEGER NULL, 
    [terapia_intensiva] INTEGER NULL, 
    [totale_ospedalizzati] INTEGER NULL, 
    [isolamento_domiciliare] INTEGER NULL, 
    [totale_positivi ] INTEGER NULL, 
    [variazione_totale_positivi] INTEGER NULL, 
    [nuovi_positivi  ] INTEGER NULL, 
    [dimessi_guariti  ] INTEGER NULL, 
    [deceduti ] INTEGER NULL, 
    [totale_casi   ] INTEGER NULL, 
    [tamponi ] INTEGER NULL, 
    [note_it ] NCHAR(21) NULL, 
    [note_en  ] NCHAR(21) NULL
)