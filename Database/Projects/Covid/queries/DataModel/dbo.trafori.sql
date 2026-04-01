--CREATE TABLE [dbo].[_Trafori]
--(
--[Codice] NVARCHAR(4) NULL CHECK ([Codice] LIKE 'T%'),
--[Nome] NVARCHAR(50)
--);
INSERT INTO [_Trafori]([Codice], [Nome])
SELECT t.Codice, t.Nome
FROM [dbo].[trafori] AS t