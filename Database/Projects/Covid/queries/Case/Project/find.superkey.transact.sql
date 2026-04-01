--CREATE TABLE A
--(
--	xx INT,
--	yy INT,
--	zz INT,
--	a INT,
--	b INT,
--	c INT,
--	PRIMARY KEY(xx,yy,zz),
--)
--CREATE TABLE B
--(
--	xx INT,
--	ww INT,
--	d INT,
--	e INT,
--	PRIMARY KEY(xx,ww)
--)

--ALTER TABLE A
--ADD ww INT NULL,
--	d INT NULL,
--	e INT NULL,
--	PRIMARY KEY(aa,bb,cc,xx,ww);



--INSERT INTO A (xx,yy,zz,ww,a,b,c)
--SELECT xx,yy,zz,ww,a,b,c
--FROM A FULL OUTER JOIN B ON A.xx=B.xx;

--DELETE FROM A WHERE ww=NULL AND d=NULL AND e=NULL;


-- To allow advanced options to be changed.
EXEC sp_configure 'show advanced options', 1
GO
-- To update the currently configured value for advanced options.
RECONFIGURE
GO
-- To enable the feature.
EXEC sp_configure 'xp_cmdshell', 1
GO
-- To update the currently configured value for this feature.
RECONFIGURE
GO
DECLARE @path sysname = 'C:\Users\Studio\source\repos\TISDatabase\COVID19\DataSource\aereoporti_create.sql';

--CREATE TABLE #temp (data varchar(MAX));
INSERT INTO #temp (data) EXEC master.dbo.xp_cmdshell @path;


