CREATE TABLE [dbo].[Tipo_Usuario] (
    [Tipo_Usuario_id] INT           IDENTITY (1, 1) NOT NULL,
    [TU_descripcion]  VARCHAR (100) NULL,
    PRIMARY KEY CLUSTERED ([Tipo_Usuario_id] ASC)
);

