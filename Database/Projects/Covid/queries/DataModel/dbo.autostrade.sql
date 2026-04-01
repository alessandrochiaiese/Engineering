CREATE TABLE [dbo].[_Autostrade]
(
	[Codice] NVARCHAR(3) NULL CHECK ([Codice] LIKE 'A%'),
    [Partenza] NVARCHAR(50) NULL,
    [Destinazione] NVARCHAR(50) NULL,
    [Denominazione_it] NVARCHAR(50) NULL,
    [Denominazione_en] NVARCHAR(50) NULL,
    [Connessione] NVARCHAR(50),
    [Appartenenza] NVARCHAR(30) NULL CHECK ([Appartenenza] LIKE 'A%'),
   
    [Societa_Gestore] NVARCHAR(50) NULL,
    [Km_In_Esercizio] FLOAT NULL,
    [Km_In_Gestione] FLOAT NULL,
    [Stato_Gestione] NVARCHAR(50) NULL,
    [Tipo_Gestione] NVARCHAR(50) NULL,
    [Ente_Concedente] NVARCHAR(50) NULL
);

INSERT INTO [dbo].[_Autostrade] ([Codice],[Partenza],[Destinazione],[Denominazione_it],[Denominazione_en],[Connessione],[Appartenenza])
SELECT [Codice],[Partenza],[Destinazione],[Denominazione_it],[Denominazione_en],[Connessione],[Appartenenza]
FROM [dbo].[autostrade];

INSERT INTO [dbo].[_Autostrade] ([Societa_Gestore], [Km_In_Esercizio], [Km_In_Gestione], [Stato_Gestione], [Tipo_Gestione], [Ente_Concedente])
SELECT [Societa_di_gestione], [Km_in_Esercizio], [Km_in_Gestione], [Stato_della_Gestione], [Tipo_di_gestione], [Ente_Concedente]
FROM  [dbo].[tratte_autostradali_in_concessione]
WHERE [Nome_tratta_stradale] LIKE 'A%' AND 
SUBSTRING([Autostrade],0, CHARINDEX(' ',[Autostrade])) IN
(
	SELECT [Codice]
	FROM [dbo].[Autostrade]
);