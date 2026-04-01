DROP TABLE opere_infrastrutture_portuali
CREATE TABLE opere_infrastrutture_portuali(
   Porto                                                                                                                      VARCHAR(50) NOT NULL PRIMARY KEY
  ,Distanze_medie_dei_porti_in_km_dalla_stazione_ferroviaria_più_vicina                                                       INT NULL
  ,Distanze_medie_dei_porti_in_km_dallaeroporto_più_vicino                                                                    INT NULL
  ,Distanze_medie_dei_porti_in_km_dal_casello_autostradale_più_vicino                                                         INT NULL
  ,Numero_Sale_dattesa_Aree_di_transito_passeggeri                                                                            INT NULL
  ,Superficie_complessiva_in_metri_quadrati_Sale_dattesa_Aree_di_transito_passeggeri                                          FLOAT NULL
  ,Numero_Piazzali_parcheggio_Aree_di_transito_passeggeri                                                                     INT NULL
  ,Superficie_complessiva_in_metri_quadrati_Piazzali_parcheggio_Aree_di_transito_passeggeri                                   FLOAT NULL
  ,Numero_Aree_commerciali_duty_free_Aree_di_transito_passeggeri                                                              INT NULL
  ,Superficie_complessiva_in_metri_quadrati_Aree_commerciali_duty_free_Aree_di_transito_passeggeri                            FLOAT NULL
  ,Numero_Biglietterie_Aree_di_transito_passeggeri                                                                            INT NULL
  ,Superficie_complessiva_metri_quadrati_Biglietterie_Aree_di_transito_passeggeri                                             FLOAT NULL
  ,Numero_Bus_Aree_di_raccordo_mezzi_di_trasporto                                                                             INT NULL
  ,Superficie_complessiva_metri_quadrati_Bus_Aree_di_raccordo_mezzi_di_trasporto                                              FLOAT NULL
  ,Numero_Treno_Aree_di_raccordo_mezzi_di_trasporto                                                                           INT NULL
  ,Superficie_complessiva_metri_quadrati_Treno_Aree_di_raccordo_mezzi_di_trasporto                                            FLOAT NULL
  ,Numero_Taxi_Aree_di_raccordo_mezzi_di_trasporto                                                                            INT NULL
  ,Superficie_complessiva_metri_quadrati_Taxi_Aree_di_raccordo_mezzi_di_trasporto                                             FLOAT NULL
  ,Numero_Pullman_turistici_Aree_di_raccordo_mezzi_di_trasporto                                                               INT NULL
  ,Superficie_complessiva_metri_quadrati_Pullman_turistici_Aree_di_raccordo_mezzi_di_trasporto                                FLOAT NULL
  ,Capitaneria_di_Porto                                                                                                       VARCHAR(24) NULL
  ,Numero_totale                                                                                                              FLOAT NULL
  ,Superficie_complessiva_metri_quadrati                                                                                      FLOAT NULL
  ,Numero_Serbatoi_Per_prodotti_petroliferi                                                                                   FLOAT NULL
  ,Capacità_metri_cubi_Serbatoi_Per_prodotti_petroliferi                                                                      FLOAT NULL
  ,Presenza_Oleodotti_Per_prodotti_petroliferi                                                                                VARCHAR(4) NULL
  ,Numero_Serbatoi_Per_altri_prodotti_liquidi                                                                                 INT NULL
  ,Capacità_metri_cubi_Serbatoi_Per_altri_prodotti_liquidi                                                                    FLOAT NULL
  ,Presenza_Oleodotti_Per_altri_prodotti_liquidi                                                                              INT NULL
  ,Numero_Silos_Per_prodotti_alimentari                                                                                       INT NULL
  ,Capacità_metri_cubi_Silos_Per_prodotti_alimentari                                                                          FLOAT NULL
  ,Numero_Magazzini_a_temperatura_controllata_Per_prodotti_alimentari                                                         INT NULL
  ,Capacità_metri_cubi_Magazzini_a_temperatura_controllata_Per_prodotti_alimentari                                            FLOAT NULL
  ,Numero_Altri_magazzini_Per_prodotti_alimentari                                                                             INT NULL
  ,Capacità_metri_cubi_Altri_magazzini_Per_prodotti_alimentari                                                                FLOAT NULL
  ,Numero_Silos_Per_altri_prodotti                                                                                            INT NULL
  ,Capacità_metri_cubi_Silos_Per_altri_prodotti                                                                               FLOAT NULL
  ,Numero_Magazzini_a_temperatura_controllata_Per_altri_prodotti                                                              INT NULL
  ,Capacità_metri_cubi_Magazzini_a_temperatura_controllata_Per_altri_prodotti                                                 FLOAT NULL
  ,Numero_Altri_magazzini_Per_altri_prodotti                                                                                  INT NULL
  ,Capacità_metri_cubi_Altri_magazzini_Per_altri_prodotti                                                                     FLOAT NULL
  ,Numero_Impianti_di_gestione_e_smaltimento_degli_scarichi_e_dei_rifiuti_di_carico_delle_navi                                INT NULL
  ,Superficie_complessiva_metri_quadrati_Impianti_di_gestione_e_smaltimento_degli_scarichi_e_dei_rifiuti_di_carico_delle_navi FLOAT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Portainer                                                            INT NULL
  ,Numero_di_attrezzature_per_Transtainer_gommata                                                                             INT NULL
  ,Numero_di_attrezzature_per_Transtainer_su_ferro                                                                            INT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Ralla                                                                INT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Reachsteacker                                                        INT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Stradale_carrier                                                     INT NULL
  ,Numero_di_attrezzature_per_carico_e_scarico_container_Altro                                                                INT NULL
  ,Numero_di_attrezzature_non_containerizzata_Gru_di_vario_genere                                                             FLOAT NULL
  ,Numero_di_attrezzature_non_containerizzata_Torri_di_aspirazione_torri_carica_sacchi_ecc                                    INT NULL
  ,Numero_di_attrezzature_non_containerizzata_Motrici_per_posizionamento_semirimorchi                                         INT NULL
  ,Numero_di_attrezzature_non_containerizzata_Altro                                                                           INT NULL
  ,Numero_Accosti                                                                                                             INT  NULL
  ,Lunghezza_complessiva_metri_Accosti                                                                                        FLOAT NULL
  ,Superficie_totale_delle_banchine_metri_quadrati_Accosti                                                                    FLOAT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_passeggeri                                                                    INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_prodotti_petroliferi                                                          INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_altre_merci_liquide                                                           INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_merci_secche_alla_rinfusa                                                     INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_merci_in_colli                                                                INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_container                                                                     INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_RORO                                                                          INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_altre_merci                                                                   INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_pescato                                                                       INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_diporto                                                                       INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_mezzi_di_servizio                                                             INT NULL
  ,Numero_di_accosti_che_effettuano_servizio_di_ormeggio_navi_militari                                                        INT NULL
  ,Numero_di_accosti_dotati_di_binari_collegati_alla_rete_ferroviaria                                                         INT NULL
  ,Numero_di_accosti_dotati_di_binari_non_collegati_alla_rete_ferroviaria                                                     INT NULL
);

BULK INSERT opere_infrastrutture_portuali
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\opere_infrastrutture_portuali_2017.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
