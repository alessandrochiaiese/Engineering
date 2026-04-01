CREATE TABLE dati_demografici_provincia(
   Codice                  NUMERIC(5,0) NOT NULL PRIMARY KEY 
  ,Sigla                   VARCHAR(2) NOT NULL
  ,Denominazione_provincia VARCHAR(21) NOT NULL
  ,Reg                     VARCHAR(3) NOT NULL
  ,Popolazione_Residenti   INTEGER  NOT NULL
  ,Superficie_km2          NUMERIC(7,2) NOT NULL
  ,Densita_abitantikm2     INTEGER  NOT NULL
  ,Numero_comuni           INTEGER  NOT NULL
);