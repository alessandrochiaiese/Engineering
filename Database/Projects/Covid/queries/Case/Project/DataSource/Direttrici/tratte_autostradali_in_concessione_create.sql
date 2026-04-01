CREATE TABLE tratte_autostradali_in_concessione(
   Numero_progressivo   INTEGER  NOT NULL PRIMARY KEY 
  ,Nome_tratta_stradale VARCHAR(80) NOT NULL
  ,Societa_di_gestione  VARCHAR(56) NOT NULL
  ,Km_in_esercizio      VARCHAR(5)
  ,Km_in_gestione       INTEGER 
  ,Stato_della_gestione VARCHAR(40) NOT NULL
  ,Tipo_di_gestione     VARCHAR(52) NOT NULL
  ,Ente_Concedente      VARCHAR(118) NOT NULL
);

