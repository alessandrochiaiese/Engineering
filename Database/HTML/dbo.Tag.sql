CREATE TABLE [dbo].[Tags] (
    [IdTag]   INT        IDENTITY (1, 1) NOT NULL,
    [NameTag] NCHAR (15) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTag] ASC)
);

