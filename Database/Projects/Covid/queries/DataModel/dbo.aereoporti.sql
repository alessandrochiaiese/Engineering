DROP TABLE [dbo].[_Aereoporti]
CREATE TABLE [dbo].[_Aereoporti]
(
	[Codice] INT NULL IDENTITY (1,1),
	[Regione] NVARCHAR(20),
	[Citta] NVARCHAR(20),
    [Codice_IATA] NVARCHAR(20) NULL,
    [Codice_ICAO] NVARCHAR(20) NULL, 
    [Certificazione] NVARCHAR(20) NULL,
    [Tipo] NVARCHAR(50) NULL,
    --[Lat] REAL NULL, 
    --[Long] REAL NULL
);

SET IDENTITY_INSERT [dbo].[_Aereoporti] ON;  

INSERT INTO [dbo].[_Aereoporti] ([Regione],[Citta], [Codice_IATA], [Codice_ICAO], [Certificazione], [Tipo])
SELECT DISTINCT Regione,Citta,Codice_IATA,Codice_ICAO,Certificazione,Tipo
FROM [dbo].[aereoporti]

SET IDENTITY_INSERT [dbo].[_Aereoporti] OFF;  