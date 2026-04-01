CREATE TABLE [dbo].[_Medici]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Cognome] NVARCHAR (20) NULL,
    [Nome] NVARCHAR(10) NULL,
    [Sesso] NVARCHAR(2) NULL,
    [Attivita] NVARCHAR(10) NULL,
    --[Data_Inizio_Attivita] DATE NULL,--Inserire data nella entità data
    [Data_Inizio_Attivita] [dbo].[Data] NULL,
	[Denominaz_Azienda] NVARCHAR(50) NULL,
    [Denominaz_Distretto] NVARCHAR(50) NULL,
    [Denominaz_Ambito] NVARCHAR(50) NULL,
    [Massimale] INT NULL,
    [Massimale_In_Deroga] INT NULL,
    [Denominaz_Ambulatorio] NVARCHAR(50) NULL,
    [Ambulatorio_Primario] NVARCHAR(10) NULL,

    --[Indirizzo_Amb] NVARCHAR(50) NULL,
    --[Numero_Civico_Amb] INT NULL,
    --[Cap_Amb] INT NULL,
	[Indirizzo_Amb] [dbo].[Indirizzo] NULL,
    [Istat_Comune_Amb] INT NULL,
    [Denominazione_Comune_Amb] NVARCHAR(50) NULL,

    --[Telefono_Primario_Amb] NVARCHAR(10) NULL,
    --[Telefono_Secondario_Amb] NVARCHAR(10) NULL,
    --[Email_Amb] NVARCHAR(50) NULL,
    [Telefoni_Amb] NVARCHAR(10) NULL IDENTITY(1,1),
    [Email_Amb] NVARCHAR(50) NULL IDENTITY(1,1),
    [Codice_Associazione] INT NULL,
    [Denominaz_Associazione] NVARCHAR(20) NULL,
    [Codice_Regionale] NVARCHAR(20) NULL,
	
    CONSTRAINT [FK_Medici_ToData] FOREIGN KEY ([Data_Inizio_attivita]) REFERENCES [Data]([Anno],[Mese],[Giorno]),
	CONSTRAINT [FK_Medici_ToIndirizzo] FOREIGN KEY ([Indirizzo_Amb]) REFERENCES [Indirizzo](Id),
	--CONSTRAINT [FK_Medici_ToIndirizzo] FOREIGN KEY ([Indirizzo_Amb]) REFERENCES [Indirizzo](Indirizzo, Numero_Civico, CAP),
	CONSTRAINT [FK_Medici_ToEmail] FOREIGN KEY ([Telefoni_Amb]) REFERENCES [Telefoni]([Numero]),
	CONSTRAINT [FK_Medici_ToTelefono] FOREIGN KEY ([Email_Amb]) REFERENCES [Email]([Indirizzo])
);
INSERT INTO [dbo].[_Medici] 
(
	[Cognome],
	[Nome],
	[Sesso],
	[Attivita],
	[Data_Inizio_Attivita],
	[Denominaz_Azienda],
	[Denominaz_Distretto],
	[Denominaz_Ambito],
	[Massimale],
	[Massimale_In_Deroga],
	[Denominaz_Ambulatorio],
	[Ambulatorio_Primario], 
	[Indirizzo_Amb],
	[Istat_Comune_Amb],
	[Denominazione_Comune_Amb],
	[Codice_Associazione],
	[Denominaz_Associazione],
	[Codice_Regionale]
)
SELECT DISTINCT 
[Cognome], [Nome],[Sesso],[Attivita], [Data_Inizio_Attivita], [Denominaz_Azienda], [Denominaz_Distretto], [Denominaz_Ambito], [Massimale],
[Massimale_In_Deroga], [Denominaz_Ambulatorio],[Ambulatorio_Primario],  [Indirizzo_Amb], [Istat_Comune_Amb], [Denominazione_Comune_Amb], 
[Codice_Associazione], [Denominaz_Associazione], [Codice_Regionale]
FROM [dbo].[medici];

--DECLARE
--	@indix INT;
--SET @indix=1;
--BEGIN
--	INSERT INTO [dbo].[Medici] 
--	(
--		[Cognome],
--		[Nome],
--		[Sesso],
--		[Attivita],
--		[Data_Inizio_Attivita],
--		[Denominaz_Azienda],
--		[Denominaz_Distretto],
--		[Denominaz_Ambito],
--		[Massimale],
--		[Massimale_In_Deroga],
--		[Denominaz_Ambulatorio],
--		[Ambulatorio_Primario], 
--		[Indirizzo_Amb],
--		[Istat_Comune_Amb],
--		[Denominazione_Comune_Amb],
--		[Telefoni_Amb],
--		[Email_Amb],
--		[Codice_Associazione],
--		[Denominaz_Associazione],
--		[Codice_Regionale]
--	)
--	--SELECT DISTINCT 
--	--[Cognome], [Nome],[Sesso],[Attivita], [Data_Inizio_Attivita], [Denominaz_Azienda], [Denominaz_Distretto], [Denominaz_Ambito], [Massimale],
--	--[Massimale_In_Deroga], [Denominaz_Ambulatorio],[Ambulatorio_Primario],  [Indirizzo_Amb], [Istat_Comune_Amb], [Denominazione_Comune_Amb], 
--	--[Telefoni_Amb], [Email_Amb], [Codice_Associazione], [Denominaz_Associazione], [Codice_Regionale]
--	SELECT DISTINCT 
--	[Cognome], [Nome],[Sesso],[Attivita], [Data_Inizio_Attivita], [Denominaz_Azienda], [Denominaz_Distretto], [Denominaz_Ambito], [Massimale],
--	[Massimale_In_Deroga], [Denominaz_Ambulatorio],[Ambulatorio_Primario],  [Indirizzo_Amb], [Istat_Comune_Amb], [Denominazione_Comune_Amb], 
--	@indix, @indix, [Codice_Associazione], [Denominaz_Associazione], [Codice_Regionale]
--	FROM [dbo].[medici];
--	SET @indix=indix+1;
--	COMMIT;
--END
