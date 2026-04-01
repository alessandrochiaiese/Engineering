CREATE TABLE [dbo].[allocazione] (
    [codice_cliente]      NCHAR (16) NOT NULL,
    [codice_appartamento] INT        NOT NULL,
    [data_inizio]         DATE NOT NULL DEFAULT 01/01/2020,
    [durata]              INT        NULL,
    PRIMARY KEY CLUSTERED ([codice_cliente] ASC),
    CONSTRAINT [FK_allocazione_clienti] FOREIGN KEY ([codice_cliente]) REFERENCES [dbo].[clienti] ([codice_fiscale]),
    CONSTRAINT [FK_allocazione_appartamenti] FOREIGN KEY ([codice_appartamento]) REFERENCES [dbo].[appartamenti] ([codice_appartamento])
);

