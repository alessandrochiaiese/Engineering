CREATE TABLE macroeconomia(
   Anno                INTEGER  NOT NULL PRIMARY KEY 
  ,Debito              VARCHAR(17) NOT NULL
  ,PIL                 VARCHAR(18)
  ,DebitoPIL          NUMERIC(6,2)
  ,DeficitPIL         NUMERIC(6,2)
  ,Inflazione         NUMERIC(4,2)
  ,PIL_reale1          NUMERIC(5,2)
  ,Disoccupazione     NUMERIC(4,1)
  ,Spesa_per_interessi NUMERIC(4,1)
  ,Governo             VARCHAR(29)
);