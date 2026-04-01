SELECT nome, cognome, indirizzo
FROM clienti 
JOIN allocazioni ON clienti.codice_fiscale=allocazioni.codice_cliente
WHERE allocazione.durata>15