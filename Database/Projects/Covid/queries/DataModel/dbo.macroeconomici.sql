CREATE TABLE [dbo].[_Macroeconomici]
(
	[Codice] INT NOT NULL IDENTITY(1,1),
	[Debito] INT NULL,
	[PIL] INT NULL,
	[Debito/PIL] REAL NULL,
	[Deficit/PIL] REAL NULL,
	[Inflazione] REAL NULL,
	[PIL_(Reale)] REAL NULL,
	[Disoccupazione] REAL NULL,
	[Spesa_Per_Interessi] REAL NULL,
	[Governo] NVARCHAR(50) NULL,
	[Anno] INT NULL,

    CONSTRAINT [FK_Marcoeconomici_ToData] FOREIGN KEY ([Anno]) REFERENCES [Data]([Anno]) 
);

INSERT INTO [dbo].[_Macroeconomici] ([Debito], [PIL], [DebitoPIL], [DeficitPIL], [Inflazione], [PIL_reale1], [Disoccupazione], [Spesa_per_interessi], [Governo])
SELECT Debito,PIL,DebitoPIL,DeficitPIL,Inflazione,PIL_reale1,Disoccupazione,Spesa_per_interessi,Governo
FROM [dbo].[macroeconomia]