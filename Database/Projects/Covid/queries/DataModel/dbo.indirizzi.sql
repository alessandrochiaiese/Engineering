CREATE TABLE [dbo].[_Indirizzi]
(	
	--[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nazione] NVARCHAR(50) NULL,
    [Regione] NVARCHAR(50) NULL,
	[Provincia] NVARCHAR(50) NULL,
	[Sigla_Provincia] NVARCHAR(5) NULL,
	[Comune] NVARCHAR(50) NULL,
	[Tipo_Indirizzo] NVARCHAR(50) NULL CHECK ([Tipo_indirizzo]='Via' OR[Tipo_indirizzo]='Viale' OR[Tipo_indirizzo]='Piazza' OR[Tipo_indirizzo]='Piazzale' OR[Tipo_indirizzo]='Corso'),
	[Indirizzo] NVARCHAR(50) NULL,
    [Numero_Civico] INT NULL,
    [Cap] INT NULL,

	--PRIMARY KEY(Indirzzo, Numero_civico, Cap)
)

-- inserire indirizzi da medici e ospedali
INSERT INTO _Indirizzi (
	Nazione,Regione,Provincia,Comune,Tipo_indirizzo,Indirizzo,Numero_civico,Cap
)
SELECT 'Italia',
		a.[Regione],
		a.[Citta], 
		re.sigla_provincia

FROM aereoporti AS a, --Abruzzo,Pescara
	 andamento_regioni AS re, --Abruzzo
	 andamento_province AS pr,
	 ristoranti AS ri,
	 ospedali_italiani AS o,
	 porti AS po
WHERE a.Regione=re.denominazione_regione AND
	  a.Citta=re.denominazione_provincia
	