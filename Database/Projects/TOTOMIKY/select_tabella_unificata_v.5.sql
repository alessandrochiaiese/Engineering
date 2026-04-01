DROP TABLE IF EXISTS tabella_unificata;
CREATE TABLE tabella_unificata
(
_id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
_data DATE NOT NULL,
_denominazione_regione NVARCHAR(100) NOT NULL,
_ricoverati_con_sintomi INT NULL,
_terapia_intensiva INT NULL,
_totale_ospedalizzati INT NULL,
_isolamento_domiciliare INT NULL,
_totale_positivi INT NULL,
_variazione_totale_positivi INT NULL,
_nuovi_positivi INT NULL,
_dimessi_guariti INT NULL,
_deceduti INT NULL,
_casi_da_sospetto_diagnostico INT NULL,
_casi_da_screening INT NULL,
_totale_casi INT NULL,
_tamponi INT NULL,
--_casi_testati INT NULL,
_fornitore NVARCHAR(100) NULL,
_categoria NVARCHAR(100) NULL,
_sottogruppo_articoli NVARCHAR(100) NULL,
_fornitura NVARCHAR(100) NULL,
_protocollo_atto_negoziale NVARCHAR(100) NULL,
_quantita INT NULL,
_prezzo_unitario FLOAT NULL,
_totale_articolo INT NULL,
_stato_contratto NVARCHAR(100) NULL,
_totale_fornitura INT NULL,
_totale_pagato FLOAT NULL,
_pagato_donazioni FLOAT NULL,
_pagato_altri_fondi FLOAT NULL,
_fondo_pagamento FLOAT NULL,
_visitatori_picco_ore_18_desktop INT NULL,
_totale_visitatori_giorno_desktop INT NULL,
_totale_visitatori_progressivo_desktop INT NULL,
_visitatori_picco_ore_18_mobile INT NULL,
_totale_visitatori_giorno_mobile  INT NULL,
_totale_visitatori_progressivo_mobile INT NULL
)
INSERT INTO tabella_unificata
(
_data,
_denominazione_regione,
_ricoverati_con_sintomi,
_terapia_intensiva,
_totale_ospedalizzati,
_isolamento_domiciliare,
_totale_positivi,
_variazione_totale_positivi,
_nuovi_positivi,
_dimessi_guariti,
_deceduti,
_casi_da_sospetto_diagnostico,
_casi_da_screening,/*
_totale_casi,*/
_tamponi,/*
_casi_testati,*/
_fornitore,
_categoria,
_sottogruppo_articoli,
_fornitura,
_protocollo_atto_negoziale,
_quantita,
_prezzo_unitario,
_totale_articolo,
_stato_contratto,
_totale_fornitura,
_totale_pagato,
_pagato_donazioni,
_pagato_altri_fondi,
_fondo_pagamento,
_visitatori_picco_ore_18_desktop,
_totale_visitatori_giorno_desktop,
_totale_visitatori_progressivo_desktop,
_visitatori_picco_ore_18_mobile,
_totale_visitatori_giorno_mobile,
_totale_visitatori_progressivo_mobile
)
SELECT
reg.data,
reg.denominazione_regione,
reg.ricoverati_con_sintomi,
reg.terapia_intensiva,
reg.totale_ospedalizzati,
reg.isolamento_domiciliare,
reg.totale_positivi,
reg.variazione_totale_positivi,
reg.nuovi_positivi,
reg.dimessi_guariti,
reg.deceduti,
reg.casi_da_sospetto_diagnostico,
reg.casi_da_screening,/*
reg.totale_casi,*/
reg.tamponi,/*
reg.casi_testati,*/
contr.fornitore,
contr.categoria,
contr.sottogruppo_articoli,
contr.fornitura,
contr.protocollo_atto_negoziale,
contr.quantita,
contr.prezzo_unitario,
contr.totale_articolo,
contr.stato_contratto,
pag.totale_fornitura,
pag.totale_pagato,
pag.pagato_donazioni,
pag.pagato_altri_fondi,
pag.fondo_pagamento,
desk.visitatori_picco_ore_18,
desk.totale_visitatori_giorno,
desk.totale_visitatori_progressivo,
mob.visitatori_picco_ore_18,
mob.totale_visitatori_giorno,
mob.totale_visitatori_progressivo
FROM 
ita_regioni AS reg,
dati_contratti_dpc_forniture AS contr,
dati_pagamenti_contratti_dpc_forniture AS pag,
ita_metriche_dashboard_desktop AS desk,
ita_metriche_dashboard_mobile AS mob
WHERE 
reg.data=contr.data_atto_negoziale AND
contr.protocollo_atto_negoziale=pag.protocollo_atto_negoziale  AND
reg.data=desk.data AND
reg.data=mob.data
