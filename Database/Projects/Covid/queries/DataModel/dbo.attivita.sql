CREATE TABLE [dbo].[_Attivita]
(
	[Id] INT NOT NULL IDENTITY(1,1),
	[Tipo] NVARCHAR(30) NOT NULL CHECK ([Tipo]='Ospedale' OR [Tipo]='Ristorante'),
	
    CONSTRAINT [PK_Attivita] PRIMARY KEY ([Id])
);

INSERT INTO [dbo].[_Attivita] ([Tipo])
VALUES ('Ospedale');
INSERT INTO [dbo].[_Attivita] ([Tipo])
VALUES ('Ristorante');