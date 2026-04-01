CREATE TABLE Identita
(
	id_identita INTEGER IDENTITY(1,1) NOT NULL,
	nome NVARCHAR(MAX),
	tipo_identita tipo_identita,
    indirizzo tipo_indirizzo,
    partita_iva NVARCHAR,
    telefono NVARCHAR,
    cellulare NVARCHAR,
    email NVARCHAR,
	sito_web NVARCHAR,
    etichette tipo_etichetta,
    pec_email NVARCHAR,
    codice_fiscale NVARCHAR,
    pa_index NVARCHAR(MAX),

    opportunita INTEGER,
    appuntamenti INTEGER,
    vendite INTEGER,
    acquisti INTEGER
)