CREATE TABLE traffico_aereo_2018(
   Aeroporti                                                                                                VARCHAR(28) NOT NULL PRIMARY KEY
  ,Numero_Movimenti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    INTEGER  NOT NULL
  ,Numero_passeggeri_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter   INTEGER 
  ,Numero_Transiti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter     VARCHAR(6) NOT NULL
  ,Tonnellate_Cargo_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    VARCHAR(7) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                           VARCHAR(6) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                          VARCHAR(9) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                    VARCHAR(7) NOT NULL
  ,Movimenti_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                                VARCHAR(6) NOT NULL
  ,Passeggeri_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                               VARCHAR(8) NOT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                         VARCHAR(5) NOT NULL
  ,lat                                                                                                      NUMERIC(10,7)
  ,lon                                                                                                      NUMERIC(10,7)
);