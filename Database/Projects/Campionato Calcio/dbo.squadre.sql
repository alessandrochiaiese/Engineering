Create table SQUADRE
(
Nome varchar(50) Check(Nome=‘Ascoli’OR ...OR Nome=‘Udinese’) ,
ColoriSociali varchar(30),
AnnoDiFondazione integer Check (AnnoDiFondazione >= 1800 AND AnnoDiFondazione <= 2005),
Stadio varchar(100)
primary key (Nome)
);

