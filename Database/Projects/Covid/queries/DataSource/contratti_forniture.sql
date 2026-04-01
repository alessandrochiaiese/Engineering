DROP TABLE contratti_forniture
CREATE TABLE contratti_forniture(
	id INT NOT NULL PRIMARY KEY,
	fornitore NVARCHAR(200) NULL,
	stato_fornitore NVARCHAR(200) NULL,
	gruppo_articoli NVARCHAR(200) NULL,
	sottogruppo_articoli NVARCHAR(200) NULL,
	categoria NVARCHAR(200) NULL,
	sottocategoria NVARCHAR(200) NULL,
	tipologia_fornitura NVARCHAR(200) NULL,
	fornitura NVARCHAR(200) NULL,
	protocollo_atto_negoziale NVARCHAR(20) NULL,
	data_atto_negoziale DATE NULL,
	file_atto_negoziale NVARCHAR(200) NULL,
	integrazione_rettifica NVARCHAR(200) NULL,
	protocollo_integrazione_rettifica NVARCHAR(200) NULL,
	data_integrazione_rettifica NVARCHAR(200) NULL,
	file_integrazione_rettifica NVARCHAR(200) NULL,
	tipologia_cig NVARCHAR(200) NULL,
	cig NVARCHAR(200) NULL,
	quantita INT NULL,
	prezzo_unitario FLOAT NULL,
	totale_articolo FLOAT NULL,
	stato_contratto NVARCHAR(200) NULL,
	ceduti_commissario_straordinario NVARCHAR(200) NULL,
	note NVARCHAR(200) NULL,
	data_aggiornamento DATE NULL

);

BULK INSERT contratti_forniture
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\contratti_forniture.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
