CREATE ROLE giornalista;
GRANT connect, update ON CAMPIOANTO.* TO giornalista; CREATE tifoso;
GRANT connect, select ON CAMPIOANTO.GIOCATORI TO tifoso;
CREATE USER paola IDENTIFIED BY delgeni;
CREATE USER carla IDENTIFIED BY aldino; 
CREATE USER vinni IDENTIFIED BY moscato; 
CREATE USER antonio IDENTIFIED BY picariello; 
CREATE USER giornalista IDENTIFIED BY paola; 
GRANT giornalista TO Carla; 
GRANT tifoso TO vinni; 
GRANT tifoso TO antonio;


