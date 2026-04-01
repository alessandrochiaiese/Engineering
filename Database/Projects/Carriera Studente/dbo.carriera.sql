Create table CARRIERE
(
MatStudente integer,
CodiceCorso varchar(10),
data date,
voto integer,
primary key(MatStudente,CodiceCorso),
foreign key(MatStudente) references STUDENTI(Matricola) on delete CASCADE,
foreign key(codiceCorso) references CORSI(Codice) on delete SET NULL
)
