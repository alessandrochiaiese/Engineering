CREATE TABLE [dbo].[_Comuni]
(
	[Codice] INT NOT NULL IDENTITY (1,1),
    [Denominazione] NVARCHAR(50) NULL,
    --[Sigla] NVARCHAR(5) NULL,
    [Ripartizione_Geografica] NVARCHAR(50) NULL,
    [Sigla_Automobilistica] NVARCHAR(3) NULL, 
    [Codice_Catastale] NVARCHAR(5) NULL,
    [Popolazione] INT NULL,
	[Regione] NVARCHAR(40) NULL,
	[Provincia] NVARCHAR(40) NULL
);
INSERT INTO [_Comuni]([Denominazione], [Ripartizione_Geografica],[Sigla_Automobilistica], [Codice_Catastale],[Popolazione],[Regione],[Provincia])
SELECT DISTINCT [Denominazione], [Ripartizione_Geografica],[Sigla_Automobilistica], [Codice_Catastale],[Popolazione],[Denominazione_regione],[Denominazione_dellUnita_territoriale_sovracomunale]
FROM [dbo].[elenco_comuni]
