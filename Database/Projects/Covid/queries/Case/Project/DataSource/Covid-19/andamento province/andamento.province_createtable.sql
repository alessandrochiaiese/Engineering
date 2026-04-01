CREATE TABLE [dbo].[andamento_province] (
    [id]                      INT          IDENTITY (1, 1) NOT NULL,
    [data]                    DATETIME     NULL,
    [stato]                   NCHAR (3)    NULL,
    [codice_regione]          NCHAR (2)    NULL,
    [denominazione_regione]   VARCHAR (40) NULL,
    [codice_provincia]        NCHAR (3)    NULL,
    [denominazione_provincia] VARCHAR (40) NULL,
    [sigla_provincia]         NCHAR (2)    NULL,
    [lat]                     FLOAT		   NULL,
    [long]                    FLOAT		   NULL,
    [totale_casi]             INT          NULL,
    [note_it]                 NCHAR (10)   NULL,
    [note_en]                 NCHAR (10)   NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);

