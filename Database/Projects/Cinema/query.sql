--Regista(CF, nome, Cognome, Genere)
--Dirige(CF,titolo,anno)
--Film(titolo, durata,genere, incasso, budget)
--Recita(CF,titolo,anno,compenso)
--Attore(CF,nome,cognome, genere)

--per ogni film il numero di attori che vi ahanno recitato
SELECT F.Titolo, COUNT(Rec.CF)
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
GROUP BY F.Titolo

--attori che hanno lavorato sempre con lo stesso regista
SELECT Rec.CF, F.Titolo
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
GROUP BY F.Titolo
HAVING COUNT(D.CF)=1

SELECT Rec.CF, F.Titolo
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo AND
D.CF=
(
	SELECT COUNT(D.CF)
	FROM Dirige D, Film F, Recita Rec
	WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
)
GROUP BY F.Titolo


--attori che hanno lavorato esattamente con tre registi

--tutti i film in cui hanno recitato almeno tre attori
SELECT F.Titolo
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
GROUP BY F.Titolo
HAVING COUNT(Rec.CF)>=3

--attori che hanno recitato con tutti i registi
SELECT Rec.CF
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
GROUP BY Rec.CF
HAVING COUNT(D.CF)=(SELECT COUNT(D.CF) FROM Dirige D)

--attori che hanno recitato esattamente con tre registi
SELECT Rec.CF
FROM Dirige D, Film F, Recita Rec
WHERE D.Titolo=F.Titolo AND F.Titolo=Rec.Titolo
GROUP BY Rec.CF
HAVING COUNT(D.CF)=3

--attori che hahnno recitato col maggior numero di registi
SELECT A.CF
FROM Dirige D, Film F, Recita Rec
WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
GROUP BY A.CF
HAVING COUNT(D.CF)>=(
	SELECT COUNT(D.CF)
	FROM Dirige D, Film F, Recita Rec
	WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
	GROUP BY A.CF
)

--attori che hahnno recitato col maggior numero di registi
SELECT A.CF, MAX(Cont)
FROM (
	SELECT COUNT(D.CF) AS Cont
	FROM Dirige D, Film F, Recita Rec
	WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
	GROUP BY A.CF
)

--per ogni attore con quanti registri ha lavorato
SELECT Rec.CF, COUNT(D.CF)
FROM Dirige D, Film F, Recita Rec
WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
GROUP BY A.CF

--per ogni attore quanto hanno incasso i suoi film
SELECT A.CF, F.Titolo, F.incasso
FROM Attore A, Recita R, Film F
WHERE F.Titolo=Rec.Titolo AND Rec.CF=A.CF

SELECT A.CF, SUM(F.incasso)
FROM Attore A, Recita R, Film F
WHERE F.Titolo=Rec.Titolo AND Rec.CF=A.CF
GROUP BY A.CF


--registi che hanno lavorato con maggior numero di attore 
SELECT D.CF
FROM Dirige D, Film F, Recita Rec
WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
GROUP BY D.CF
HAVING COUNT(Rec.CF)>=ALL
(
	SELECT COUNT(Rec.CF)
	FROM Dirige D, Film F, Recita Rec
	WHERE D.CF=F.CF AND F.Titolo=Rec.Titolo
	GROUP BY D.CF
)
--registi che hanno lavorato soltanto con attori dello stesso genere
SELECT CF
FROM
(
SELECT CF, genere
FROM Regista Reg, Dirige D, Film F, Recita Rec, Attore A
WHERE Reg.CF=D.CF AND D.CF=F.CF AND F.Titolo=Rec.Titolo AND Rec.CF=A.CF
)
WHERE genere
GROUP BY CF

--regista con la media incassi piou alta
SELECT CF
FROM Dirige D, Film F
WHERE D.Titolo=F.Titolo
HAVING AVG(incasso)>=
(
	SELECT AVG(incasso)
	FROM Film
	GROUP BY CF
)


Antonio Gianluca Giulivo M62001587
Giuseppe Porcellano M62001784

Migliaccio Simonsossio M62002063
Gianmarco Giordano M62001949

Salvatore Capasso M62002047

Salvatore Esposito M62001830
--Simona Venturini M62001670

Raffaele Tucci M62001717
DAuria Assunta M62001684
Esposito Marianna M62001614
Della pia ivana M62001777
Elena Orlo M62001582
Maria Valeria Vitale M62001641
Alessandro Famoso M662001584
Ciro Del Gaudio M62001729
Andrea Pastore M62001985
Alessandro Malinconico provvisoria
Sergio Caputo M62001667
Maria Di Gregorio M62001654
Pietro Acunzo M62001796
Syran Bachtouti M62001809
Giannattasio Giuseppe M62001629
Di Leo Luca Raffaele M62001753
Filippo Pandico M62001760
Battaglia Ciro M62002060
Fauci Antonio M62001842
Giovanni Officioso M62001579
Valentina Pace M62001866
--Pasquale Russo M62001699
--Alessandro Aria M62001839
--Mara Russo M62001816
Maria Venosa M62002056
Chiara Visconti M62002038
Valeria Lamb 
Ilenia Mancini M62001738
India Canfora M62001653
Vincenzo Maione M62/1676
Gianluca Salvo M62001833
Silvio Napolano M62001782
Francesca Romano M62001831
Gelsomina Russo M62002028
Giulia Martello M62001743
Giovanni Pezzella M62001832
--Francesco Pagano M62001658
Marco Di Febbraro M62001822
--Dionisio Fremis M62001811
Roberta Motta M62001714
Viviana Russo M62001840
Angelo belardo M62001761
Angelo belardo M62001799