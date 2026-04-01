--DROP DATABASE IF EXISTS GestisciAcuisti

--CREATE DATABASE GestisciAcuisti

DROP TABLE IF EXISTS Clienti 
DROP TABLE IF EXISTS Fornisce
DROP TABLE IF EXISTS Fornitori
DROP TABLE IF EXISTS Merci

DROP TABLE IF EXISTS FORNITORE
CREATE TABLE FORNITORE 
(
	PIVA char(10),
	RAGIONE_SOCIALE varchar(30),
	SEDE varchar(15),
	ANNO_DI_FONDAZIONE char(10),
	PRIMARY KEY (PIVA) 
);
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324433','s.p.a','napoli','01/01/2020');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324434','s.n.c','roma','06/03/2018');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324435','s.a.s','benevento','08/05/2000');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324436','s.s','milano','10/10/2005');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324437','s.s','napoli','14/11/2015');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324438','s.n.c','napoli','28/12/2014');
INSERT INTO FORNITORE (PIVA, RAGIONE_SOCIALE, SEDE, ANNO_DI_FONDAZIONE) VALUES ('1254324439','s.p.a','napoli','01/09/2007');

DROP TABLE IF EXISTS MERCE
CREATE TABLE MERCE 
(
	CODICE char(8),
	NOME varchar(20),
	TIPO varchar(15),
	COLORE varchar(9),
	PRIMARY KEY (CODICE)
);
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('01','prodottoA','tipo1','bianco');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('02','prodottoB','tipo2','blu');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('03','prodottoC','tipo1','blu');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('04','prodottoD','tipo3','rosso');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('05','prodottoE','tipo4','bianco');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('06','prodottoF','tipo6','giallo');
INSERT INTO MERCE (CODICE, NOME, TIPO, COLORE) VALUES ('07','prodottoG','tipo1','bianco');

DROP TABLE IF EXISTS FORNISCE
CREATE TABLE FORNISCE
(
	IDFORNITORE char(10),
	IDMERCE char(8),
	DATA char(10),
	QUANTITA INT,
	PRIMARY KEY (IDFORNITORE,IDMERCE),
	FOREIGN KEY (IDFORNITORE) REFERENCES FORNITORE(PIVA),
	FOREIGN KEY (IDMERCE) REFERENCES MERCE(CODICE) 
);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324433','01','04/05/2020',5);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324434','02','03/04/2020',2);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324435','03','05/04/2020',3);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324434','04','20/04/2020',10);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324434','01','04/04/2020',9);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324435','05','19/03/2020',7);
INSERT INTO FORNISCE (IDFORNITORE, IDMERCE, DATA, QUANTITA) VALUES ('1254324438','06','20/02/2020',12);



SELECT PIVA, RAGIONE_SOCIALE
FROM FORNITORE, FORNISCE
WHERE PIVA=IDFORNITORE AND PIVA NOT IN 
(
	SELECT IDFORNITORE
	FROM FORNISCE,MERCE
	WHERE CODICE=IDMERCE AND COLORE<>LOWER('ROSSO')
)

SELECT M.TIPO
FROM MERCE M, FORNISCE FO
WHERE FO.IDMERCE = M.CODICE AND 
FO.QUANTITA >= ALL 
(
	SELECT QUANTITA
	FROM FORNISCE FO, MERCE M 
	WHERE M.CODICE = FO.IDMERCE
)

SELECT CODICE, NOME
FROM MERCE,FORNISCE,FORNITORE
WHERE IDMERCE=CODICE AND
IDFORNITORE=PIVA
AND RAGIONE_SOCIALE='s.p.a'
AND CODICE NOT IN
(
	SELECT IDMERCE
	FROM FORNISCE, FORNITORE
	WHERE IDFORNITORE=PIVA
	AND RAGIONE_SOCIALE <> 's.p.a'
)


SELECT M.TIPO
FROM MERCE M , FORNITURE FO
WHERE M.CODICE= FO.IDMERCE AND FO.PREZZO > = ALL
(
	SELECT PREZZO
	FROM FORNISCE FO, MERCE M
	WHERE M.CODICE=FO.IDMERCE
)

SELECT M.CODICE
FROM MERCE M, FORNISCE F 
WHERE M.CODICE=F.IDMERCE
GROUP BY M.CODICE
HAVING COUNT (COLORE) > 2

SELECT M.TIPO 
FROM MERCE M, FORNISCE FO, FORNITORE F
WHERE F.PIVA = FO.IDFORNITORE AND FO.IDMERCE = M.CODICE AND F.SEDE=LOWER('NAPOLI') AND M.TIPO NOT IN 
(
SELECT DISTINCT M.TIPO 
FROM MERCE M, FORNISCE FO, FORNITORE F 
WHERE F.SEDE <>LOWER('NAPOLI')
)

--CREATE TABLE Fornitori (
--    piva VARCHAR(5),
--    luogo VARCHAR(10),
--    ragione_sociale VARCHAR(10),
--    PRIMARY KEY (piva)
--);
----INSERT INTO Fornitori VALUES ();


--CREATE TABLE Merci (
--    idmerce VARCHAR(5),
--    colore VARCHAR(15),
--    tipo VARCHAR(15),
--    PRIMARY KEY(idmerce)
--);
--INSERT INTO Merci VALUES ('M0001','Rosso','Maglietta');
--INSERT INTO Merci VALUES ('M0002','Bianco','Mutanda');
--INSERT INTO Merci VALUES ('M0003','Palissandro','Tavolo');
--INSERT INTO Merci VALUES ('M0004','Verde','Tappeto');
--INSERT INTO Merci VALUES ('M0005','Azzurro','Pallone');


--CREATE TABLE Fornisce (
--    idfornitore VARCHAR(5),
--    idmerce VARCHAR(5),
--    data DATE,
--    quantità INTEGER,
--    prezzo INTEGER,
--    PRIMARY KEY(idfornitore, idmerce),
--    FOREIGN KEY (idfornitore) REFERENCES Fornitori(piva),
--    FOREIGN KEY (idmerce) REFERENCES Merci(idmerce)
--);
----INSERT INTO Fornisce VALUES ();


--CREATE TABLE Clienti (
--    CF VARCHAR(7),
--    nome VARCHAR(15),
--    cognome VARCHAR(15),
--    regione VARCHAR(15),
--    PRIMARY KEY(CF)
--);
--INSERT INTO Clienti VALUES ('CF00001','Elio','Masciari','Calabria');
--INSERT INTO Clienti VALUES ('CF00002','Vincenzo','Maione','Campania');
--INSERT INTO Clienti VALUES ('CF00003','Daniele','Pollastro','Abruzzo');
--INSERT INTO Clienti VALUES ('CF00004','Sara','Russo','Abruzzo');
--INSERT INTO Clienti VALUES ('CF00005','Amedeo','Maglietta','Olanda');
--INSERT INTO Clienti VALUES ('CF00006','Roberto','Monaco','Olanda');

--DROP TABLE IF EXISTS Acquista
--CREATE TABLE Acquista (
--    idcliente VARCHAR(7),
--    idmerce VARCHAR(5),
--    data DATE,
--    quantità INTEGER,
--    prezzo INTEGER,
--    PRIMARY KEY (idcliente, idmerce,data),
--    FOREIGN KEY(idcliente) REFERENCES Clienti(CF),
--    FOREIGN KEY(idmerce) REFERENCES Merci(idmerce)
--);

----//acquisti di Elio - merci di colore (=bianco OR <>bianco)
--INSERT INTO Acquista VALUES ('CF00001','M0001','04-Jun-2020','3','10');
--INSERT INTO Acquista VALUES ('CF00001','M0002','01-Jun-2020','1','3');
--INSERT INTO Acquista VALUES ('CF00001','M0003','05-May-2020','1','50');

----//acquisti di Vincenzo - merci di colore <>bianco
--INSERT INTO Acquista VALUES ('CF00002','M0003','03-May-2020','1','50');
--INSERT INTO Acquista VALUES ('CF00002','M0004','05-Jan-2020','2','4');
--INSERT INTO Acquista VALUES ('CF00002','M0005','05-02-2020','7','1');

----//acquisti di Daniele - merci di colore (=bianco OR <>bianco)
--INSERT INTO Acquista VALUES ('CF00003','M0002','03-May-2020','1','3');
--INSERT INTO Acquista VALUES ('CF00003','M0003','09-May-2020','1','45');
--INSERT INTO Acquista VALUES ('CF00003','M0005','03-May-2020','50','1');

----//acquisti di Sara - merci di colore =bianco
--INSERT INTO Acquista VALUES ('CF00004','M0002','08-Jun-2020','1','7');
--INSERT INTO Acquista VALUES ('CF00004','M0002','09-Jun-2020','1','7');


----//selezionare clienti che hanno acquistato solo merci di colore bianco

----//con la seguente vedo chi ha comprato merce di colore bianco
--SELECT *
--FROM (Acquista A JOIN Merci M ON A.idmerce=M.idmerce) JOIN Clienti C ON A.idcliente=C.CF
--WHERE M.colore='Bianco';

----//con la seguente vedo cosa hanno acquistato i diversi clienti
--SELECT *
--FROM (Acquista A JOIN Merci M ON A.idmerce=M.idmerce) JOIN Clienti C ON A.idcliente=C.CF
--ORDER BY idcliente;

----//e mi convinco che l unico cliente da acquistare solo merci di colore bianco è la signorina Russo
----//di codice fiscale che termina in 03



----//tentativo 3 - FUNZIONA SE la traccia è Selezionare i clienti che hanno acquistato merci di colore bianco
----//la query interna mi deve restituire le merci di colore bianco acquistate dal cliente
--SELECT C.CF, C.nome, C.cognome
--FROM Clienti C
--WHERE EXISTS (
--    SELECT *
--    FROM Acquista A JOIN Merci M ON A.idmerce=M.idmerce
--    WHERE A.idcliente=C.CF AND M.colore='Bianco'
--);


----tentativo 4 - FUNZIONA SE la traccia è Selezionare i clienti che NON hanno acquistato merci di colore bianco
--SELECT C.CF, C.nome, C.cognome
--FROM Clienti C
--WHERE NOT EXISTS (
--    SELECT *
--    FROM Acquista A
--    WHERE A.idcliente=C.CF AND A.idmerce IN (
--        SELECT M.idmerce
--        FROM Merci M
--        WHERE M.colore='Bianco'
--        )
--    )
--;

----tentativo 5 - FUNZIONA
--SELECT C.CF, C.nome, C.cognome, M.colore, M.tipo
--FROM Clienti C, Acquista A, Merci M
--WHERE A.idcliente=C.CF AND A.idmerce=M.idmerce
--AND NOT EXISTS (
--    SELECT *
--    FROM Acquista A
--    WHERE A.idcliente=C.CF AND A.idmerce NOT IN (
--        SELECT M.idmerce
--        FROM Merci M
--        WHERE M.colore='Bianco'
--        )
--    )
--EXCEPT
--SELECT C.CF, C.nome, C.cognome, M.colore, M.tipo
--FROM Clienti C, Acquista A, Merci M
--WHERE A.idcliente=C.CF AND A.idmerce=M.idmerce AND CF NOT IN (
--    SELECT DISTINCT idcliente
--    FROM Acquista
--    )
--;

--SELECT DISTINCT c.cf 
--FROM Clienti c, Acquista a
--WHERE c.cf = a.idcliente AND a.idmerce IN (
--SELECT m.idmerce
--FROM Merci m
--WHERE m.colore = 'bianco')

--EXCEPT

--SELECT DISTINCT c.cf 
--FROM Clienti c, Acquista a
--WHERE c.cf = a.idcliente AND a.idmerce NOT IN (
--SELECT m.idmerce
--FROM Merci m
--WHERE m.colore = 'bianco')

----soluzione di Rosario Iaquino, che va bene secondo il prof, ma io non mi trovo
----devo escludere il codice fiscale di quelli che non hanno comprato nulla
----aggiungo pertanto l except a fine codice
--SELECT CF
--FROM Clienti
--WHERE NOT EXISTS (
--    SELECT idcliente
--    FROM Acquista
--    WHERE Clienti.CF=Acquista.idcliente AND idmerce IN
--          (SELECT idmerce
--          FROM Merci
--          WHERE colore <> 'Bianco'
--          )
--    )
--EXCEPT
--SELECT CF
--FROM Clienti
--WHERE CF NOT IN (
--    SELECT DISTINCT idcliente
--    FROM Acquista
--    )
--;



----query n°2 - selezionare la merce che ha il prezzo più alto
--SELECT M.Idmerce, M.colore, M.tipo, A.prezzo
--FROM Merci M, Acquista A
--WHERE M.idmerce=A.idmerce AND prezzo=
--                              (SELECT MAX(Prezzo) AS Massimo
--                              FROM Acquista A)


