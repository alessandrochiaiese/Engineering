CREATE TABLE [dbo].[Word] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [Lemma]       NVARCHAR (100) NULL,
    [Morpho]      NVARCHAR (100) NULL,
    [Description] NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
