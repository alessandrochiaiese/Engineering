SELECT COUNT(codice_appartamento)
FROM appartamenti
JOIN allocazioni ON appartamenti.codice_appartamento=allocazioni.codice_appartamento
WHERE (data> 21/06/2020) AND (data< 22/11/2020)