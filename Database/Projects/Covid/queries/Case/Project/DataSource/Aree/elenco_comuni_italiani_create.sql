CREATE TABLE elenco_comuni_italiani(
   Codice_Regione           INTEGER  NOT NULL PRIMARY KEY 
  ,Codice_dellUnita_territo INTEGER  NOT NULL
  ,Codice_Provincia_Storico INTEGER  NOT NULL
  ,Progressivo_del_Comune_2 INTEGER  NOT NULL
  ,Codice_Comune_formato_al INTEGER  NOT NULL
  ,Denominazione_Italiana_e VARCHAR(59) NOT NULL
  ,Denominazione_in_italian VARCHAR(34) NOT NULL
  ,Denominazione_altra_ling VARCHAR(36)
  ,Codice_Ripartizione_Geog INTEGER  NOT NULL
  ,Ripartizione_geografica  VARCHAR(10) NOT NULL
  ,Denominazione_regione    VARCHAR(28) NOT NULL
  ,Denominazione_dellUnita_ VARCHAR(28) NOT NULL
  ,Flag_Comune_capoluogo_di BIT  NOT NULL
  ,Sigla_automobilistica    VARCHAR(2) NOT NULL
  ,Codice_Comune_formato_nu INTEGER  NOT NULL
  ,Codice_Comune_numerico_c INTEGER  NOT NULL
  ,Codice_Comune_numerico_c INTEGER  NOT NULL
  ,Codice_Comune_numerico_c INTEGER  NOT NULL
  ,Codice_Catastale_del_com VARCHAR(4) NOT NULL
  ,Popolazione_legale_2011_ VARCHAR(9) NOT NULL
  ,NUTS1                    VARCHAR(3) NOT NULL
  ,NUTS23                   VARCHAR(4) NOT NULL
  ,NUTS3                    VARCHAR(5) NOT NULL
);