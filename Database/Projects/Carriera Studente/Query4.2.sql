SELECT s.matricola
FROM studente st
WHERE not exsist
( 
SELECT*
FROM sostiene AS so
WHERE so.voto<27 AND so.matricola=st.matricola
)
