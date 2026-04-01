DROP TABLE traffico_aereo_2018
CREATE TABLE traffico_aereo_2018(
   Aeroporti                                                                                                VARCHAR(50) NOT NULL PRIMARY KEY
  ,Numero_Movimenti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    INT NULL
  ,Numero_passeggeri_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter   INT NULL
  ,Numero_Transiti_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter     INT NULL
  ,Tonnellate_Cargo_del_Traffico_aereo_commerciale_internazionale_e_nazionale_Servizi_di_linea_e_charter    FLOAT NULL
  ,Movimenti_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                           INT NULL
  ,Passeggeri_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                          INT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_internazionale_Servizi_di_linea_e_charter                    FLOAT NULL
  ,Movimenti_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                                INT  NULL
  ,Passeggeri_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                               INT NULL
  ,Tonnellate_Cargo_Traffico_aereo_commerciale_nazionale_Servizi_di_linea_e_charter                         FLOAT NULL
  ,lat                                                                                                      FLOAT NULL
  ,lon                                                                                                      FLOAT NULL
);
BULK INSERT traffico_aereo_2018
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\traffico_aereo_2018.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);