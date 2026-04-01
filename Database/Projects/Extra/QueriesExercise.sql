CREATE TABLE ATTORI
(
	CodAttore INT PRIMARY KEY NOT NULL,
	Nome NVARCHAR(30) NULL,
	AnnoNascita NVARCHAR(30) NULL,
	Nazionalita NVARCHAR(30) NULL
)
CREATE TABLE RECITA
(
	CodAttore INT NOT NULL,
	CodFilm INT NOT NULL,
	PRIMARY KEY(CodAttore, CodFilm),
	FOREIGN KEY (CodAttore) REFERENCES ATTORI.CodAttore,
	FOREIGN KEY (CodFilm) REFERENCES FILM.CodFilm
)
CREATE TABLE FILM
(
	CodFilm INT NOT NULL PRIMARY KEY,
	Titolo NVARCHAR(30) NULL,
	AnnoProduzione NVARCHAR(30) NULL,
	Nazionalita NVARCHAR(30) NULL,
	Regista NVARCHAR(30) NULL,
	Genere NVARCHAR(30) NULL
)
CREATE TABLE PROIEZIONI
(
	CodProiezione INT NOT NULL PRIMARY KEY,
	CodFilm INT NOT NULL,
	AnnoProduzione NVARCHAR(30) NULL,
	Nazionalita NVARCHAR(30) NULL,
	Regista NVARCHAR(30) NULL,
	Genere NVARCHAR(30) NULL,
	FOREIGN KEY (CodFilm) REFERENCES FILM.CodFilm,
	FOREIGN KEY (CodSala) REFERENCES SALA.CodSala
)
CREATE TABLE SALE
(
	CodSala INT NOT NULL PRIMARY KEY,
	Posti INT,
	Nome NVARCHAR(30) NULL,
	Citta NVARCHAR(30) NULL
)

--Nome di tutte le sale di Pisa
SELECT DISTINCT Nome
FROM SALE
WHERE Citta='Pisa'

--Titolo dei film di F.Fellini prodotti dopo il 1960
SELECT Titolo
FROM FILM
WHERE Regista='F.Fellini' AND CONVERT(NVARCHAR(10), AnnoProduzione, 101)>'31/12/1990'

--Titolo e durata dei film fantascientifici giapponesi o francesi prodotti dopo il 1990
SELECT Titolo
FROM FILM
WHERE Genere='Fantascienza'
AND (Nazionalita='Giappone' OR Nazionalita='Francia')
AND CONVERT(NVARCHAR(10), AnnoProduzione, 101)>'31/12/1990'

--titolo films del regista di casablanca
SELECT Titolo
FROM FILM
WHERE Regista = (
SELECT Regista
FROM FILM
WHERE Titolo='Casablanca'
)

--titolo e genere film proiettati il giorno di natale 2004
SELECT Titolo, Genere
FROM FILM F, PROIEZIONI P
WHERE F.CodFilm=P.CodFilm AND CONVERT(NVARCHAR(10),DataProiezione, 101)='25/11/2004'





--Gli attori che hanno recitato in film di Fellini solo prima del 1960
SELECT NOME
FROM ATTORI
WHERE CONVERT(NVARCHAR(10), AnnoProduzione, 101)<'31/12/1959' AND
NOME IN
(
SELECT NOME
FROM ATTORI A, RECITA R, FILM F
WHERE A.CodAttore=R.CodAttore AND R.CodFilm=F.CodFilm 
AND Regista='Fellini'
)
