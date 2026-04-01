CREATE TABLE [dbo].[_Email]
(
	[Indirizzo] NVARCHAR(20) NOT NULL PRIMARY KEY
);

INSERT INTO [dbo].[_Email] ([Indirizzo])
SELECT DISTINCT Email_amb
FROM [dbo].[medici]
UNION
SELECT DISTINCT E-mail
FROM [dbo].[ospedali]
UNION--due trattini tra email e struttua
SELECT DISTINCT E-mail__struttura_interna
FROM [dbo].[ospedali]
UNION--due trattini tra email e struttua
SELECT DISTINCT E-mail__struttura_interna_1
FROM [dbo].[ospedali]