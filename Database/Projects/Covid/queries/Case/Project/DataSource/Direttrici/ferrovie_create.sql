CREATE TABLE ferrovie(
   Partenza     VARCHAR(40) NOT NULL PRIMARY KEY
  ,Destinazione VARCHAR(68)
  ,Proprietario VARCHAR(24)
  ,Tipo         VARCHAR(13)
  ,Stato        VARCHAR(25)
  ,Tipo_Tratta  VARCHAR(20) NOT NULL
);