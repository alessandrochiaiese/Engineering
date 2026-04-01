CREATE TABLE [dbo].[_AreaBollettino]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Bollettino] INT NOT NULL,
	--[Key_Area] [dbo].[Area] NULL,
	[Id_Area] INT NULL,
	
    CONSTRAINT [FK_AreaBollettino_ToBollettino] FOREIGN KEY ([Id_Bollettino]) REFERENCES [Bollettini]([Id]),
    CONSTRAINT [FK_AreaBollettino_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
    --CONSTRAINT [FK_AreaBollettino_ToArea] FOREIGN KEY ([Key_Area]) REFERENCES [Area]([Lat],[Long],[Tipo]),

);
INSERT INTO [dbo].[_AreaBollettino] ([Id_Bollettino], [Key_Area])
SELECT b.Id, a.Id
FROM Bollettini AS b, Area AS a
WHERE a.Tipo='Regione';

INSERT INTO [dbo].[_AreaBollettino] ([Id_Bollettino], [Key_Area])
SELECT b.Id, 
(
	SELECT Id
	FROM (Area JOIN AreaRegione ON []=[]) 
			   JOIN Regione ON []=[]
	WHERE Provincia='Roma'
)
FROM Bollettini AS b, Area AS a
WHERE a.Tipo='Nazione';

--INSERT INTO [dbo].[AreaBollettino] ([Id_Bollettino], [Key_Area])
--SELECT Id, Pk_Area
--FROM Bollettini, Area AS a
--WHERE a.Tipo='Regione';

--INSERT INTO [dbo].[AreaBollettino] ([Id_Bollettino], [Key_Area])
--SELECT Id, 
--(
--	SELECT Pk_Area
--	FROM (Area JOIN AreaRegione ON []=[]) 
--			   JOIN Regione ON []=[]
--	WHERE Provincia='Roma'
--)
--FROM Bollettini, Area AS a
--WHERE a.Tipo='Nazione';

