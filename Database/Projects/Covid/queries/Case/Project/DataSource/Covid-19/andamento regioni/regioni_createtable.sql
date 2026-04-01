CREATE TABLE [dbo].[andamento_regione] (
    [id]                         INT             IDENTITY (1, 1) NOT NULL,
    [data]                       DATETIME        NULL,
    [stato]                      NCHAR (4)       NULL,
    [codice_regione]             NCHAR (3)       NULL,
    [denominazione_regione]      VARCHAR (21)    NULL,
    [lat]                        FLOAT NULL,
    [long]                       FLOAT NOT NULL,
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
    [note_it]                    VARCHAR (10)    NULL,
    [note_en]                    VARCHAR (10)    NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);

