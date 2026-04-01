CREATE TABLE [dbo].[_Area]
(
	[Id] INT NOT NULL IDENTITY(1,1),
	[Lat] FLOAT NOT NULL,
	[Long] FLOAT NOT NULL,
	[Tipo] NVARCHAR(30) NOT NULL CHECK ([Tipo]='Nazione' OR [Tipo]='Regione' OR [Tipo]='Provincia' OR [Tipo]='Comune' OR [Tipo]='Bollettino' OR [Tipo]='Porto' OR [Tipo]='Aereoporto'),
	
    CONSTRAINT [PK_Area] PRIMARY KEY ([Id])
    --CONSTRAINT [PK_Area] PRIMARY KEY ([Lat], [Long], [Tipo])
);

INSERT INTO [dbo].[_Area] ([Lat],[Long],[Tipo])
SELECT DISTINCT lat, lon, 'Porto'
FROM [dbo].[porti]
UNION
SELECT DISTINCT lat, lon, 'Aereoporto'
FROM [dbo].[aereoporti]
UNION
SELECT DISTINCT lat, long, 'Regione'
FROM [dbo].[andamento_regionale]
UNION
SELECT DISTINCT lat, long, 'Provincia'
FROM [dbo].[andamento_provincia];
