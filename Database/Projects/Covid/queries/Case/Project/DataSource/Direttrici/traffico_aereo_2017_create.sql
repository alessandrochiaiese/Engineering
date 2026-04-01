CREATE TABLE traffico_aereo_2017(
   Aeroporti                                                                                                VARCHAR(28) NOT NULL PRIMARY KEY
  ,Numero_Movimenti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    VARCHAR(6) NOT NULL
  ,Numero_passeggeri_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter   VARCHAR(8) NOT NULL
  ,Numero_Transiti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter     VARCHAR(6) NOT NULL
  ,Tonnellate_Cargo_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    VARCHAR(6) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charte                            VARCHAR(6) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charte                           VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charte                     VARCHAR(6) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                                VARCHAR(5) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                               VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                         VARCHAR(5) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_di_linea_internazionale_e_nazionale                                 VARCHAR(6) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_di_linea_internazionale_e_nazionale                                VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_di_linea_internazionale_e_nazionale                          VARCHAR(6) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_di_linea_internazionale                                             VARCHAR(6) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_di_linea_internazionale                                            VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_di_linea_internazionale                                      VARCHAR(6) NOT NULL
  ,Movimenti_Traffico_aereo_di_linea_nazionale                                                              VARCHAR(5) NOT NULL
  ,Passeggeri_Traffico_aereo_di_linea_nazionale                                                             VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_di_linea_nazionale                                                       VARCHAR(4) NOT NULL
  ,Movimenti_Traffico_aereo_charter_complessivo_internazionale_e_nazionale                                  VARCHAR(4) NOT NULL
  ,Passeggeri_Traffico_aereo_charter_complessivo_internazionale_e_nazionale                                 VARCHAR(6) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_charter_complessivo_internazionale_e_nazionale                           VARCHAR(5) NOT NULL
  ,Movimenti_Traffico_aereo_charter_internazionale                                                          VARCHAR(4) NOT NULL
  ,Passeggeri_Traffico_aereo_charter_internazionale                                                         VARCHAR(6) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_charter_internazionale                                                   VARCHAR(5) NOT NULL
  ,Movimenti_Traffico_aereo_charter_nazionale                                                               VARCHAR(4) NOT NULL
  ,Passeggeri_Traffico_aereo_charter_nazionale                                                              VARCHAR(5) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_charter_nazionale                                                        VARCHAR(5) NOT NULL
  ,lat                                                                                                      NUMERIC(10,7) NOT NULL
  ,lon                                                                                                      NUMERIC(10,7) NOT NULL
);