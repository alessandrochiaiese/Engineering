CREATE TABLE [dbo].[_Telefoni]
(
	[Numero] NVARCHAR(20) NOT NULL PRIMARY KEY
);

INSERT INTO [dbo].[_Telefoni] ([Numero])
SELECT DISTINCT Telefono_secondario_amb
FROM [dbo].[medici]
UNION
SELECT DISTINCT Telefono_primario_amb
FROM [dbo].[medici]
UNION
SELECT DISTINCT Telefono
FROM [dbo].[ospedali]
UNION
SELECT DISTINCT Telefono_struttura_interna
FROM [dbo].[ospedali]
UNION
SELECT DISTINCT Telefono_struttura_interna_1
FROM [dbo].[ospedali]
UNION
SELECT DISTINCT Telefono1
FROM [dbo].[ristoranti]
UNION
SELECT DISTINCT Telefono2
FROM [dbo].[ristoranti]