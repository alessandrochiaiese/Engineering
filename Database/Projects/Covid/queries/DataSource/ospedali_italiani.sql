DROP TABLE [dbo].[ospedali_italiani]
CREATE TABLE [dbo].[ospedali_italiani](
   [ANNO]                  INT  NOT NULL  
  ,[CODICE_REGIONE]        INT  NOT NULL
  ,[DENOMINAZIONE_REGIONE] VARCHAR(50) NULL
  ,[CODICE_AZIENDA]        INT NOT NULL
  ,[DENOMINAZIONE_AZIENDA] VARCHAR(50) NULL
  ,[INDIRIZZO]             VARCHAR(50) NULL
  ,[CAP]                   VARCHAR(6) NULL
  ,[COMUNE]                VARCHAR(50) NULL
  ,[SIGLA_PROVINCIA]       NCHAR(20) NULL
  ,[TELEFONO]              VARCHAR(50) NULL
  ,[FAX]                   VARCHAR(50) NULL
  ,[EMAIL]                 VARCHAR(150) NULL
  ,[SITO_WEB]              VARCHAR(200) NULL
  ,[PARTITA_IVA]           VARCHAR(50)  NULL
  ,PRIMARY KEY (ANNO,CODICE_REGIONE,CODICE_AZIENDA)
);

BULK INSERT [ospedali_italiani]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\ospedali_italiani_2.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
