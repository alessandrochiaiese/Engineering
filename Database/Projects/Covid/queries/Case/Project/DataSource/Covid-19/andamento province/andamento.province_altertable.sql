
ALTER TABLE [dbo].[evento]
ADD numero_morti INT,
	numero_ricoverati_ospedale INT,
	numero_ricoverati_terapia_intensiva INT,

	numero_abitanti_regione INT,
	densita_abitativa_regione FLOAT,
	superficie_km2_regione FLOAT,
	numero_autostrade_regione INT,
	numero_strade_statali_regione INT,
	numero_aereoporti_regione INT,
	numero_stazioni_regione INT,

	numero_abitanti_provincia INT,
	densita_abitativa_provincia FLOAT,
	numero_scuola_provincia INT,
	numero_alberghi_provincia INT,
	numero_ospedali_provincia INT,
	numero_spostamenti_intra_extra_provincia INT;

ALTER TABLE [dbo].[province]
ADD numero_morti INT,
	numero_ricoverati_ospedale INT,
	numero_ricoverati_terapia_intensiva INT,
	numero_abitanti INT,
	densita_abitativa FLOAT,
	numero_scuola INT,
	numero_alberghi INT,
	numero_ospedali INT,
	numero_spostamenti_intra_extra_provincia INT;

ALTER TABLE [dbo].[regioni]
ADD numero_abitanti INT,
	densita_abitativa FLOAT,
	superficie_km2 FLOAT,
	numero_autostrade INT,
	numero_strade_statali INT,
	numero_aereoporti INT,
	numero_stazioni INT;