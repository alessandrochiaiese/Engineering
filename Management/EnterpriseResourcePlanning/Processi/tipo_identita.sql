CREATE TYPE tipo_identita AS TABLE   
(
	id_tipo_identita INTEGER IDENTITY(1,1) NOT NULL,
	persona BIT NOT NULL CHECK (persona=0 OR persona=1),
	azienda BIT NOT NULL CHECK (azienda=0 OR azienda=1)
);  