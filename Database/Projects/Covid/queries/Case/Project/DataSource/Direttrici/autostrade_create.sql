CREATE TABLE autostrade(
   Codice            VARCHAR(3) NOT NULL PRIMARY KEY
  ,Partenza          VARCHAR(33) NOT NULL
  ,Destinazione      VARCHAR(33) NOT NULL
  ,Denominazione_ita VARCHAR(29)
  ,Denominazione_eng VARCHAR(35)
  ,Connessione       VARCHAR(11)
  ,Appartenenza      VARCHAR(2)
);