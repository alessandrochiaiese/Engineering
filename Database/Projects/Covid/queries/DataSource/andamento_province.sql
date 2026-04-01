DROP TABLE [andamento_province]
CREATE TABLE [dbo].[andamento_province] (
    [data]                    DATETIME     NOT NULL,
    [stato]                   NVARCHAR (3)    NULL,
    [codice_regione]          NVARCHAR (3)    NOT NULL,
    [denominazione_regione]   NVARCHAR (40) NULL,
    [codice_provincia]        NVARCHAR (3)    NOT NULL,
    [denominazione_provincia] NVARCHAR (40) NULL,
    [sigla_provincia]         NVARCHAR (2)    NULL,
    [lat]                     FLOAT		   NOT NULL,
    [long]                    FLOAT		   NOT NULL,
    [totale_casi]             INT          NULL,
    [note_it]                 NVARCHAR (40)   NULL,
    [note_en]                 NVARCHAR (40)   NULL,
    PRIMARY KEY CLUSTERED ([data], codice_regione, [codice_provincia])
);


BULK INSERT [andamento_province]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\andamento_province.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
