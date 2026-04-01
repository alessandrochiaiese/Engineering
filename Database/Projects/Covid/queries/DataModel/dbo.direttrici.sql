CREATE TABLE [dbo].[_Direttrici]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Tipo] NVARCHAR(30) NOT NULL CHECK ([Tipo]='Aereoporto' OR[Tipo]='Porto' OR[Tipo]='Ferrovia' OR[Tipo]='Autostrade' OR[Tipo]='Tangenziale' OR[Tipo]='Raccordo' OR[Tipo]='Traforo'),
	[Area] [dbo].[Area] NULL,
	
    CONSTRAINT [FK_Direttrici_ToArea] FOREIGN KEY ([Area]) REFERENCES [Area]([Lat],[Long],[Tipo]) 
);

INSERT INTO [dbo].[_Direttrici] ([Tipo])
SELECT 'Aereoporto'
FROM  [traffico_aereo_2017] AS t, [Area] AS a
WHERE t.lon=a.Long AND t.lat=a.Lat 
UNION
SELECT 'Porto'
FROM  [porti] AS p, [Area] AS a
WHERE p.lon=a.Long AND p.lat=a.Lat 
UNION
--SELECT 'Ferrovia'
--FROM 
--WHERE
--UNION
SELECT 'Autostrada'
FROM [Area]
WHERE [Tipo]='Nazione'
UNION
SELECT 'Tangenziale'
FROM [Area]
WHERE [Tipo]='Provincia'
--UNION
--SELECT 'Raccordo'
--FROM 
--WHERE
--UNION
--SELECT 'Traforo'
--FROM 
--WHERE
;

INSERT INTO [dbo].[_Direttrici] ([Tipo])
VALUES ('Ferrovia');
INSERT INTO [dbo].[_Direttrici] ([Tipo])
VALUES ('Raccordo');
INSERT INTO [dbo].[_Direttrici] ([Tipo])
VALUES ('Traforo');