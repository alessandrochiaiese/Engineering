CREATE TYPE tipo_etichetta AS TABLE   
(
	id_tipo_identita INTEGER IDENTITY(1,1) NOT NULL,
	nome NVARCHAR(MAX) NOT NULL,
	attivo BIT NOT NULL CHECK (attivo=0 OR attivo=1),
	categoria_madre INTEGER NOT NULL
);  
INSERT INTO tipo_etichetta VALUES (0, 'Root', 0);