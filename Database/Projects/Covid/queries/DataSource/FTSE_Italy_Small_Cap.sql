DROP TABLE FTSE_Italy_Small_Cap
CREATE TABLE FTSE_Italy_Small_Cap(
   Date     DATE  NOT NULL 
  ,Price    FLOAT NULL
  ,Open_Price    FLOAT NULL
  ,High_Price     FLOAT NULL
  ,Low_Price     FLOAT NULL
  ,Vol      FLOAT NULL
  ,Change_Percent  FLOAT NULL
  ,PRIMARY KEY(Date)

);


BULK INSERT FTSE_Italy_Small_Cap
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\FTSE_Italy_Small_Cap.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
