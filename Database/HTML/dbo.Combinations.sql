CREATE TABLE [dbo].[CombinationTA] (
    [IdCombinationTA] INT IDENTITY (1, 1) NOT NULL,
    [IdTag]           INT NULL,
    [IdAttribute]     INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IdCombinationTA] ASC),
    CONSTRAINT [FK_CombinationTA_Attribute] FOREIGN KEY ([IdAttribute]) REFERENCES [dbo].[Attributes] ([IdAttribute]),
    CONSTRAINT [FK_CombinationTA_Tags] FOREIGN KEY ([IdTag]) REFERENCES [dbo].[Tags] ([IdTag])
);
