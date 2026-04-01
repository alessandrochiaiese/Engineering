DROP TABLE porti
CREATE TABLE porti(
   Porto                                                                                                                      VARCHAR(35) NOT NULL PRIMARY KEY
  ,Distanze_medie_dei_porti_in_km_dalla_stazione_ferroviaria_più_vicina                                                       VARCHAR(4) NOT NULL
  ,Distanze_medie_dei_porti_in_km_dallaeroporto_più_vicino                                                                    VARCHAR(5) NOT NULL
  ,Distanze_medie_dei_porti_in_km_dal_casello_autostradale_più_vicino                                                         VARCHAR(4) NOT NULL
  ,Numero_Sale_dattesa_Aree_di_transito_passeggeri                                                                            VARCHAR(4) NOT NULL
  ,Superficie_complessiva_in_metri_quadrati_Sale_dattesa_Aree_di_transito_passeggeri                                          VARCHAR(5) NOT NULL
  ,Numero_Piazzali_parcheggio_Aree_di_transito_passeggeri                                                                     VARCHAR(4) NOT NULL
  ,Superficie_complessiva_in_metri_quadrati_Piazzali_parcheggio_Aree_di_transito_passeggeri                                   VARCHAR(6) NOT NULL
  ,Numero_Aree_commerciali_duty_free_Aree_di_transito_passeggeri                                                              INTEGER  NOT NULL
  ,Superficie_complessiva_in_metri_quadrati_Aree_commerciali_duty_free_Aree_di_transito_passeggeri                            VARCHAR(4) NOT NULL
  ,Numero_Biglietterie_Aree_di_transito_passeggeri                                                                            INTEGER  NOT NULL
  ,Superficie_complessiva_metri_quadrati_Biglietterie_Aree_di_transito_passeggeri                                             VARCHAR(4) NOT NULL
  ,Numero_Bus_Aree_di_raccordo_mezzi_di_trasporto                                                                             VARCHAR(4) NOT NULL
  ,Superficie_complessiva_metri_quadrati_Bus_Aree_di_raccordo_mezzi_di_trasporto                                              VARCHAR(5) NOT NULL
  ,Numero_Treno_Aree_di_raccordo_mezzi_di_trasporto                                                                           INTEGER  NOT NULL
  ,Superficie_complessiva_metri_quadrati_Treno_Aree_di_raccordo_mezzi_di_trasporto                                            VARCHAR(5) NOT NULL
  ,Numero_Taxi_Aree_di_raccordo_mezzi_di_trasporto                                                                            VARCHAR(4) NOT NULL
  ,Superficie_complessiva_metri_quadrati_Taxi_Aree_di_raccordo_mezzi_di_trasporto                                             VARCHAR(5) NOT NULL
  ,Numero_Pullman_turistici_Aree_di_raccordo_mezzi_di_trasporto                                                               VARCHAR(4) NOT NULL
  ,Superficie_complessiva_metri_quadrati_Pullman_turistici_Aree_di_raccordo_mezzi_di_trasporto                                VARCHAR(5) NOT NULL
  ,Capitaneria_di_Porto                                                                                                       VARCHAR(24) NOT NULL
  ,Numero_totale                                                                                                              VARCHAR(4) NOT NULL
  ,Superficie_complessiva_metri_quadrati                                                                                      VARCHAR(7) NOT NULL
  ,Numero_Serbatoi_Per_prodotti_petroliferi                                                                                   VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Serbatoi_Per_prodotti_petroliferi                                                                      VARCHAR(7) NOT NULL
  ,Presenza_Oleodotti_Per_prodotti_petroliferi                                                                                VARCHAR(4) NOT NULL
  ,Numero_Serbatoi_Per_altri_prodotti_liquidi                                                                                 INTEGER  NOT NULL
  ,Capacità_metri_cubi_Serbatoi_Per_altri_prodotti_liquidi                                                                    INTEGER  NOT NULL
  ,Presenza_Oleodotti_Per_altri_prodotti_liquidi                                                                              VARCHAR(4) NOT NULL
  ,Numero_Silos_Per_prodotti_alimentari                                                                                       VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Silos_Per_prodotti_alimentari                                                                          VARCHAR(6) NOT NULL
  ,Numero_Magazzini_a_temperatura_controllata_Per_prodotti_alimentari                                                         VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Magazzini_a_temperatura_controllata_Per_prodotti_alimentari                                            VARCHAR(6) NOT NULL
  ,Numero_Altri_magazzini_Per_prodotti_alimentari                                                                             VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Altri_magazzini_Per_prodotti_alimentari                                                                VARCHAR(6) NOT NULL
  ,Numero_Silos_Per_altri_prodotti                                                                                            VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Silos_Per_altri_prodotti                                                                               VARCHAR(5) NOT NULL
  ,Numero_Magazzini_a_temperatura_controllata_Per_altri_prodotti                                                              BIT  NOT NULL
  ,Capacità_metri_cubi_Magazzini_a_temperatura_controllata_Per_altri_prodotti                                                 INTEGER  NOT NULL
  ,Numero_Altri_magazzini_Per_altri_prodotti                                                                                  VARCHAR(4) NOT NULL
  ,Capacità_metri_cubi_Altri_magazzini_Per_altri_prodotti                                                                     VARCHAR(7) NOT NULL
  ,Numero_Impianti_di_gestione_e_smaltimento_degli_scarichi_e_dei_rifiuti_di_carico_delle_navi                                VARCHAR(4) NOT NULL
  ,Superficie_complessiva_metri_quadrati_Impianti_di_gestione_e_smaltimento_degli_scarichi_e_dei_rifiuti_di_carico_delle_navi VARCHAR(6) NOT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Portainer                                                            INTEGER  NOT NULL
  ,Numero_di_attrezzature_per_Transtainer_gommata                                                                             INTEGER  NOT NULL
  ,Numero_di_attrezzature_per_Transtainer_su_ferro                                                                            INTEGER  NOT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Ralla                                                                VARCHAR(4) NOT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Reachsteacker                                                        VARCHAR(4) NOT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Stradale_carrier                                                     INTEGER  NOT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Altro                                                                INTEGER  NOT NULL
  ,Numero_di_attrezzature_non_containerizzata_Gru_di_vario_genere                                                             INTEGER  NOT NULL
  ,Numero_di_attrezzature_non_containerizzata_Torri_di_aspirazione_torri_carica_sacchi_ecc                                    INTEGER  NOT NULL
  ,Numero_di_attrezzature_non_containerizzata_Motrici_per_posizionamento_semirimorchi                                         VARCHAR(4) NOT NULL
  ,Numero_di_attrezzature_non_containerizzata_Altro                                                                           VARCHAR(4) NOT NULL
  ,Numero_Accosti                                                                                                             VARCHAR(4) NOT NULL
  ,Lunghezza_complessiva_metri_Accosti                                                                                        VARCHAR(5) NOT NULL
  ,Superficie_totale_delle_banchine_metri_quadrati_Accosti                                                                    VARCHAR(7) NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_passeggeri                                                                    INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_prodotti_petroliferi                                                          INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_altre_merci_liquide                                                           INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_merci_secche_alla_rinfusa                                                     INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_merci_in_colli                                                                INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_container                                                                     INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_RORO                                                                          INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_altre_merci                                                                   INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_pescato                                                                       INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_diporto                                                                       INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_mezzi_di_servizio                                                             INTEGER  NOT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_ormeggio_navi_militari                                                        INTEGER  NOT NULL
  ,Numero_di_accosti_dotati_di_binari_collegati_alla_rete_ferroviaria                                                         INTEGER  NOT NULL
  ,Numero_di_accosti_dotati_di_binari_non_collegati_alla_rete_ferroviaria                                                     INTEGER  NOT NULL
  ,lat                                                                                                                        NUMERIC(10,7) NOT NULL
  ,lon                                                                                                                        NUMERIC(10,7) NOT NULL
);


BULK INSERT porti
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\porti.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);