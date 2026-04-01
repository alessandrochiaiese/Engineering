CREATE TABLE [dbo].[_AreaProvince]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Id_Province]  NVARCHAR(10) NOT NULL,
	[Id_Area] INT NOT NULL,
	
    CONSTRAINT [FK_AreaProvince_ToProvince] FOREIGN KEY ([Id_Province]) REFERENCES [Province]([Codice]),
    CONSTRAINT [FK_AreaProvince_ToArea] FOREIGN KEY ([Id_Area]) REFERENCES [Area]([Id])
);

INSERT INTO [dbo].[_AreaProvince] ([Id_Province], [Id_Area])
SELECT p.Codice, a.Id
FROM Province AS p, Area AS a
WHERE a.Tipo='Province';
	