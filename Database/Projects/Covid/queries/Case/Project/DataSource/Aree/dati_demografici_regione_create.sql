CREATE TABLE dati_demografici_regione(
   Codice                VARCHAR(6) NOT NULL PRIMARY KEY
  ,Regione               VARCHAR(21)
  ,Popolazione_residenti INTEGER  NOT NULL
  ,Superficie_km2        NUMERIC(9,2) NOT NULL
  ,Densita_abitantikm2   INTEGER  NOT NULL
  ,Numero_Comuni         INTEGER  NOT NULL
  ,Numero_Province       INTEGER  NOT NULL
);