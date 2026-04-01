PRINT ('Trovare tutti gli articoli di un dato fornitore');
SELECT * FROM FindArticleByFornitore ('Apogeo S.r.l.'); 

PRINT ('Trovare il fornitore che ha fatturato più di tutti');
SELECT DISTINCT TOP(1) _fornitore, SUM(_totale_articolo) AS s
FROM _Master 
GROUP BY _fornitore
ORDER BY s

PRINT ('Trovare il fornitore che ha venduto più mascherine nel 3 marzo');
SELECT DISTINCT TOP(1) _fornitore, SUM(_quantita) AS a
FROM _Master
WHERE _categoria='Maschere' AND CONVERT(DATE,[_data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY _fornitore
ORDER BY a

PRINT ('Trovare il fornitore che ha venduto più articoli nel 3 marzo');
SELECT TOP(1) _fornitore, SUM(_quantita) AS a
FROM _Master
WHERE CONVERT(DATE,[_data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY _fornitore
ORDER BY a

PRINT('Seleziona nuovi positivi nelle regioni in un dato giorno');
SELECT * FROM dbo.ViewNewPositive('03/03/2020')

PRINT('Seleziona la regione più colpita in un dato giorno');
SELECT c1, c2
FROM dbo.View1('03/07/2020')
WHERE c2 IN
(
SELECT MAX(c2)
FROM dbo.View1('03/07/2020')
)

PRINT('Visualizza bollettino nazionale');
SELECT 
		[data],
		denominazione_regione
		ricoverati_con_sintomi,
		terapia_intensiva,
		totale_ospedalizzati,
		isolamento_domiciliare,
		totale_positivi,
		variazione_totale_positivi,
		nuovi_positivi,
		dimessi_guariti,
		deceduti,
		tamponi,
		casi_testati
FROM andamento_regioni
WHERE CONVERT(DATE,[data],101)=CONVERT(DATE, '03/03/2020',101)
GROUP BY [data],
		[denominazione_regione]

SELECT DISTINCT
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
		_tamponi,
		_casi_testati
FROM _Master
WHERE CONVERT(DATE,[_data],101)=CONVERT(DATE, '03/04/2020',101)
GROUP BY    _data,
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
		_tamponi,
		_casi_testati


SELECT m._ripartizione_geografica,
		SUM(m._ricoverati_con_sintomi) AS aa,
		SUM(m._terapia_intensiva) AS ab,
		SUM(m._totale_ospedalizzati) AS ac,
		SUM(m._isolamento_domiciliare) AS ad,
		SUM(m._totale_positivi) AS ae,
		SUM(m._variazione_totale_positivi) AS af,
		SUM(m._nuovi_positivi) AS ag,
		SUM(m._dimessi_guariti) AS ah,
		SUM(m._deceduti) AS ai,
		SUM(m._tamponi) AS al,
		SUM(m._casi_testati) AS am
FROM dbo.BollettinoFromData('03/03/2020') AS b, _Master AS m
WHERE b._denominazione_regione=m._denominazione_regione
GROUP BY m._ripartizione_geografica
,aa,ab,ac,ad,ae,af,ah,ai,al


PRINT('VIEW BOLLETTINO GROUPING BY RIPARTION S GEOGRAPHY');
SELECT _ripartizione_geografica,
		SUM(_ricoverati_con_sintomi),
		SUM(_terapia_intensiva),
		SUM(_totale_ospedalizzati),
		SUM(_isolamento_domiciliare),
		SUM(_totale_positivi),
		SUM(_variazione_totale_positivi),
		SUM(_nuovi_positivi),
		SUM(_dimessi_guariti),
		SUM(_deceduti),
		SUM(_tamponi),
		SUM(_casi_testati)
FROM dbo.BollettinoFromRipartion('03/03/2020')
GROUP BY _ripartizione_geografica

PRINT('Ricavare regione più colpita per densità abitativa');
SELECT DISTINCT 
		m._denominazione_regione,
		m._ricoverati_con_sintomi,
		m._terapia_intensiva,
		m._totale_ospedalizzati,
		m._isolamento_domiciliare,
		m._totale_positivi,
		m._variazione_totale_positivi,
		m._nuovi_positivi,
		m._dimessi_guariti,
		m._deceduti,
		m._tamponi,
		m._casi_testati
FROM BollettinoFromData('03/03/2020') AS m
WHERE m._denominazione_regione  IN
(
	SELECT DISTINCT _denominazione_regione
	FROM _Master 
	WHERE _densità_abitanti_km2_regione IN 
	(
		SELECT MAX(_densità_abitanti_km2_regione/424)
		FROM _Master
	)
	GROUP BY _denominazione_regione
)


PRINT('Ricavare per regione numero tamponi negativi');


PRINT('Ricavare per regione numero tamponi non somministrati');--popolazione-ospedalizzati-domiciliari-tamponi negativi=nr tamponi non somministrati


PRINT('Numero morti reali per regione?');
SELECT NOME_REGIONE, [DATA], SUM(T_20) AS MORTI_TOTALI
FROM comuni_giornaliero_decessi_20
WHERE [Data]='03/03/2020'
GROUP BY NOME_REGIONE, [DATA]
ORDER BY [DATA];

PRINT('morti per corona virus e senza con e relative percentuali');
SELECT _denominazione_regione, MORTI_TOTALI, _deceduti, MORTI_TOTALI-_deceduti AS MORTISENZACOVID, CAST(_deceduti AS FLOAT)/CAST(MORTI_TOTALI AS FLOAT) AS PERCENTUALCOVID, CAST(MORTI_TOTALI-_deceduti AS FLOAT)/CAST(MORTI_TOTALI AS FLOAT) AS PERCENTUALSENZACOVID
FROM BollettinoFromData('03/04/2020'), MortiPerRegioneInData('03/04/2020')
WHERE NOME_REGIONE = _denominazione_regione

PRINT('Error: morti per corona virus e senza con');
SELECT NOME_REGIONE, [DATA], SUM(T_20), SUM(T_20)-m._deceduti
FROM comuni_giornaliero_decessi_20 AS c, BollettinoFromData('03/03/2020')  AS m
WHERE NOME_REGIONE LIKE _denominazione_regione AND [Data]='03/03/2020'
GROUP BY c.NOME_REGIONE, c.[DATA]
ORDER BY c.[DATA];

PRINT('Error: R_0');
SELECT _denominazione_regione, _nuovi_positivi/_popoloazione_residenti_regione AS R0
FROM BollettinoFromData('03/03/2020')
GROUP BY _denominazione_regione

SELECT *
FROM BollettinoFromData('03/03/2020')

PRINT('Function Error');
SELECT *
FROM PercentualiMortiConESenzaCovid('03/03/2020')

CREATE TABLE Ospedali_letti_regione
(
	_denominazione_regione NVARHCAR(50) NOT NULL PRIMARY KEY,
	_posti_letto INT NOT NULL
)
INSERT INTO Ospedali_letti_regione (_denominaizone_regione,_posti_letto);

CREATE TABLE ospedali_letti
(
	regione NVARCHAR(50) PRIMARY KEY NOT NULL,
	posti INT
)
INSERT INTO ospedali_letti
SELECT LOWER(Descrizione_Regione),SUM(CAST(Totale_posti_letto AS INT))
FROM ospedali
WHERE Totale_posti_letto<>'N.D.'
GROUP BY Descrizione_Regione
ORDER BY Descrizione_Regione

SELECT DISTINCT _denominazione_regione,
		_totale_ospedalizzati-posti AS aggiunti,
		posti-_totale_ospedalizzati AS disponibili
FROM _Master, ospedali_letti 
WHERE SUBSTRING(UPPER(_denominazione_regione),1,2)=SUBSTRING(UPPER(regione),1,2)
AND CONVERT(NVARCHAR(10),[_data],101)='03/22/2020'

SELECT LOWER(Descrizione_Regione),
_totale_ospedalizzati-SUM(CAST(Totale_posti_letto AS INT)) AS posti_aggiunti,
SUM(CAST(Totale_posti_letto AS INT)-_totale_ospedalizzati) AS posti_disponibili
FROM ospedali JOIN _Master ON UPPER(Descrizione_Regione)=UPPER(_denominazione_regione)
WHERE Totale_posti_letto<>'N.D.'
GROUP BY Descrizione_Regione, _totale_ospedalizzati
ORDER BY Descrizione_Regione

SELECT regione, SUM(posti_letto)
FROM GetBedByDistrect()
GROUP BY regione

DECLARE @path NVARCHAR(200) ='C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\';
DROP TABLE IF EXISTS buff;
CREATE TABLE buff
(
	id INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
	name_csv NVARCHAR(128) NOT NULL,
	path_csv NVARCHAR(500) NULL
)
INSERT INTO buff(name_csv) VALUES('aereoporti');
INSERT INTO buff(name_csv) VALUES('autostrade');
DECLARE @i INT=0;
WHILE (@i<=(SELECT COUNT(*) FROM buff))
BEGIN
	INSERT buff(path_csv) VALUES (CONCAT(@path, (SELECT TOP(1) name_csv FROM buff WHERE id=@i)));
	SET @i=@i+1;
END

SET @i=0;
WHILE (@i<=(SELECT COUNT(*) FROM buff))
BEGIN
	IF ((SELECT COUNT(name_csv) FROM buff WHERE id=@i AND name_csv IN (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES) HAVING COUNT(name_csv)=1)=1)
	BEGIN
		DECLARE @tabl NVARCHAR(128)=(SELECT TOP(1) TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE (SELECT TOP(1) name_csv FROM buff WHERE id=@i))
		DECLARE @pathh NVARCHAR(128)= (SELECT TOP(1) path_csv FROM buff WHERE id=@i)
		BULK INSERT N@tabl
		FROM N@pathh
		WITH
		(		
			CODEPAGE = 'ACP',
			FIRSTROW = 0,
			FIELDTERMINATOR = ',',
			ROWTERMINATOR = '0x0a',
			KEEPNULLS
		);
	END
		SET @i=@i+1;
END;
