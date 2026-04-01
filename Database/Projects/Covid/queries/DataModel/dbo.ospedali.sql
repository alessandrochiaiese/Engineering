CREATE TABLE [dbo].[_Ospedali]
(
	[Codice_ASL_Territoriale] INT NULL PRIMARY KEY,
	[Denominazione_ASL_Territoriale] NVARCHAR (50) NULL,
	[Codice_Azienda] INT NULL,
	[Codice_Struttura] INT NULL,
	[Denominazione_Struttura] NVARCHAR (50) NULL,
    [Partita_IVA] NVARCHAR(20) NULL,
	
	[Codice_Regione] INT NULL,
	--[Descrizione_Regione] NVARCHAR (50) NULL,
    [Indirizzo] NVARCHAR (50) NULL,
    [CAP] NVARCHAR (5) NULL,
    [Comune] NVARCHAR(20) NULL,
    [Sigla_Provincia] NVARCHAR (3) NULL,
    [Codice_Comune] INT NULL,

    [Telefono] NVARCHAR (10) NULL,
    [Sito_Web] NVARCHAR (50) NULL,
    [E-Mail] NVARCHAR (50) NULL,

    [Codice_Tipo_Struttura] NVARCHAR (3) NULL,
    [Descrizione_Tipo_Struttura] NVARCHAR (50) NULL,
    [Natura_Giuridica] NVARCHAR (10) NULL,
    --[Giorno_Apertura] INT NULL,
    --[Mese_Apertura] INT NULL,
    --[Anno_Apertura] INT NULL,
    [Subcodice_Struttura_Interna] INT NULL,
    [Denominazione_Struttura_Interna] NVARCHAR (50) NULL,
    [Partita_IVA_Struttura_Interna] INT NULL,

    [Indirizzo_Struttura_Interna] NVARCHAR (50) NULL,
    [CAP_Struttura_Interna] INT NULL,
    [Comune_Struttura_Interna] NVARCHAR(20) NULL,
    [Sigla_Provincia_Struttura_Interna] NVARCHAR (3) NULL,
    [Codice_Comune_Struttura_Interna] INT NULL,
    [Telefono_Struttura_Interna] NVARCHAR (10) NULL,

    [Sito_Web_Struttura_Interna] NVARCHAR (50) NULL,
    [E-Mail_Struttura_Interna] NVARCHAR(50) NULL,

    --[Giorno_Apertura_Struttura_Interna] INT NULL,
    --[Mese_Apertura_Struttura_Interna] INT NULL,
    [Struttura_Interna] INT NULL,
    --[Anno_Apertura_Struttura_Interna] INT NULL,
    [Subcodice_Struttura_Interna_1] INT NULL,
    [Denominazione_Struttura_Interna_1] NVARCHAR (20) NULL, 
	[Partita_IVA_Struttura_Interna_1] INT NULL,

    [Indirizzo_Struttura_Interna_1] NVARCHAR (50) NULL,
	[CAP_Struttura_Interna_1] INT NULL,
    [Comune_Struttura_Interna_1] NVARCHAR (20) NULL,
	[Sigla_Provincia_Struttura_Interna_1] NVARCHAR (3) NULL,
    [Comune_Struttura_Interna_1] NVARCHAR (20) NULL,

    [Telefono_Struttura_Interna_1] NVARCHAR (10) NULL,
    [Sito_Web_Struttura_Interna_1] NVARCHAR (50) NULL,
    [E-Mail_Struttura_Interna_1] NVARCHAR (50) NULL,

    --[Giorno_Apertura_Struttura_Interna_1] INT NULL,
    --[Mese_Apertura_Struttura_Interna_1] INT NULL,
    --[Anno_Apertura_Struttura_Interna_1] INT NULL,

);
INSERT INTO [dbo].[_Ospedali] ()
SELECT DISTINCT ''
FROM [dbo].[ospedali]