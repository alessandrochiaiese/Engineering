CREATE TABLE [dbo].[_Ristoranti]
(
	[Nominativo] NVARCHAR(50) NULL,
	[Telefono1] NVARCHAR(20) NULL,
	[Telefono2] NVARCHAR(20) NULL,
	[Citta] NVARCHAR(20) NULL,
	[Indirizzo] NVARCHAR(40) NULL,
	[Provincia] NVARCHAR(20) NULL,
	[Regione] NVARCHAR(20) NULL
);
INSERT INTO [dbo].[_Ristoranti] ([Nominativo],[Telefono1],[Telefono2], [Citta], [Indirizzo], [Provincia], [Regione])
SELECT DISTINCT 
	SUBSTRING(r.[Nominativo],CHARINDEX(' ', r.[Nominativo]),LEN(r.[Nominativo])),
	[Telefono1],
	[Telefono2], 
	[Citta], 
	[Indirizzo],
	SUBSTRING(r.[ProvRegione],1,2),
	SUBSTRING(r.[ProvRegione],4,LEN(r.[ProvRegione]))--PO Campania
FROM [dbo].[ristoranti] AS r
--Need to separate Prov regione in Provincia, Regione in Ex