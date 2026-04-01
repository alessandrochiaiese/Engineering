CREATE TABLE A
(
	xx INT,
	yy INT,
	zz INT,
	a INT,
	b INT,
	c INT,
	PRIMARY KEY(xx,yy,zz),
)
CREATE TABLE B
(
	xx INT,
	ww INT,
	d INT,
	e INT,
	PRIMARY KEY(xx,ww)
)

ALTER TABLE A
ADD ww INT NULL,
	d INT NULL,
	e INT NULL,
	PRIMARY KEY(aa,bb,cc,xx,ww);



INSERT INTO A (xx,yy,zz,ww,a,b,c)
SELECT xx,yy,zz,ww,a,b,c
FROM A FULL OUTER JOIN B ON A.xx=B.xx;

DELETE FROM A WHERE ww=NULL AND d=NULL AND e=NULL;





























--Come avessi fatto il seguente create
--CREATE TABLE A
--(
--	xx INT,
--	yy INT,
--	zz INT,
--	a INT,
--	b INT,
--	c INT,

--	ww INT,
--	d INT,
--	e INT,
--	PRIMARY KEY(aa,bb,cc,xx,ww)
--);

USE YourDatabase;  
GO  
--DECLARE @cardinality_A INT;   
--DECLARE @cardinality_A INT=0;     
--SET @cardinality_A=
--(
--	SELECT COUNT(chiave_primaria_A)  
--	FROM A
--)

 

CREATE TABLE DICTIONARY
(	
	id INT IDENTITY(1,1) PRIMARY KEY,
	string NVARCHAR(30)
)

DECLARE @i INT =0;

WHILE i=(SELECT COUNT(chiave_primaria_B) FROM B)--WHILE (@i = @cardinality)
BEGIN
	INSERT INTO DICTIONARY (string) SELECT DISTINCT xx FROM B;	
	DECLARE @j=(SELECT COUNT(*) FROM DICTIONARY WHERE data);

	

	IF(SELECT COUNT(chiave_primaria_A) FROM A WHERE @data
	INSERT INTO A VALUES(ww,d,e)
	SELECT ww,d,e
	FROM B
	WHERE A.xx=B.xx;

	SET @i=@i+1;
END



UPDATE table_name
SET column1 = value1, column2 = value2
WHERE condition=0;
EXIT YourDatabase;

USE AdventureWorks2012;  
GO  
WHILE (SELECT AVG(ListPrice) FROM Production.Product) < $300  
BEGIN  
   UPDATE Production.Product  
      SET ListPrice = ListPrice * 2  
   SELECT MAX(ListPrice) FROM Production.Product  
   IF (SELECT MAX(ListPrice) FROM Production.Product) > $500  
      BREAK  
   ELSE  
      CONTINUE  
END  
PRINT 'Too much for the market to bear';  