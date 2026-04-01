DROP TABLE pagamenti_contratti_forniture
CREATE TABLE pagamenti_contratti_forniture(
	protocollo_atto_negoziale NVARCHAR(20) PRIMARY KEY,
	totale_fornitura FLOAT NULL,
	totale_pagato FLOAT NULL,
	pagato_donazioni NVARCHAR(10) NULL,
	pagato_altri_fondi NVARCHAR(10) NULL,
	fondo_pagamento NVARCHAR(10) NULL,
	ceduti_commissario_straordinario NVARCHAR(10) NULL,
	note NVARCHAR(10) NULL,
	data_aggiornamento DATE
);

BULK INSERT pagamenti_contratti_forniture
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\pagamenti_contratti_forniture.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
