Create table GIOCATORI
(
CodTessera varchar(10)
Nome varchar(50) NOT NULL,
Cognome varchar(50) NOT NULL
Ruolo varchar(15)CHECK(Ruolo=‘Portiere’or ... or Ruolo=‘Attaccante’),
Etàinteger Check( Età>0 AND Età<= 100),
Squadra varchar(50),
primary key (CodTessera),
foreign key(Squadra) references SQUADRE(Nome) on delete SET NULL
);

