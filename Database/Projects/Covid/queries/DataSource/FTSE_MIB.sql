DROP TABLE [dbo].[FTSE_MIB]
CREATE TABLE [dbo].[FTSE_MIB](
   Date     DATE  NOT NULL 
  ,Price    FLOAT NULL
  ,Open_Price    FLOAT NULL
  ,High_Price     FLOAT NULL
  ,Low_Price     FLOAT NULL
  ,Vol      FLOAT NULL
  ,Change_Percent  FLOAT NULL
  ,PRIMARY KEY(Date)

);


BULK INSERT [FTSE_MIB]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\FTSE_MIB.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
