DROP TABLE [andamento_regioni]
CREATE TABLE [dbo].[andamento_regioni] (
    [data]                       DATETIME        NOT NULL,
    [stato]                      NVARCHAR (4)       NULL,
    [codice_regione]             NVARCHAR (3)       NOT NULL,
    [denominazione_regione]      NVARCHAR (21)    NULL,
    [lat]                        FLOAT			 NOT NULL,
    [long]                       FLOAT			 NOT NULL,
    [ricoverati_con_sintomi]     INT             NULL,
    [terapia_intensiva]          INT             NULL,
    [totale_ospedalizzati]       INT             NULL,
    [isolamento_domiciliare]     INT             NULL,
    [totale_positivi]            INT             NULL,
    [variazione_totale_positivi] INT             NULL,
    [nuovi_positivi]             INT             NULL,
    [dimessi_guariti]            INT             NULL,
    [deceduti]                   INT             NULL,
    [totale_casi]                INT             NULL,
    [tamponi]                    INT             NULL,
	[casi_testati]               INT             NULL,
    [note_it]                    NVARCHAR (30)    NULL,
    [note_en]                    NVARCHAR (30)    NULL,
    PRIMARY KEY CLUSTERED ([data], [Codice_regione], lat, long)
);


BULK INSERT [andamento_regioni]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\andamento_regioni.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
