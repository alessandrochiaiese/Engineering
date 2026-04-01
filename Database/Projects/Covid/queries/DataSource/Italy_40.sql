DROP TABLE [dbo].[Italy_40]
CREATE TABLE [dbo].[Italy_40] (
   Date     DATE  NOT NULL 
  ,Price    FLOAT NULL
  ,Open_Price    FLOAT NULL
  ,High_Price     FLOAT NULL
  ,Low_Price     FLOAT NULL
  ,Vol      FLOAT NULL
  ,Change_Percent  FLOAT NULL
  ,PRIMARY KEY(Date)

);


BULK INSERT [Italy_40]
FROM 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\Csv\Italy_40.csv'
WITH
(
	CODEPAGE = 'ACP',
	FIRSTROW = 0,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	KEEPNULLS
);
