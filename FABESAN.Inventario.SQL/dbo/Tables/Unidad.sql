CREATE TABLE [dbo].[Unidad] (
    [Unidad_id]          INT         IDENTITY (1, 1) NOT NULL,
    [Descripcion_Unidad] NCHAR (200) NULL,
    CONSTRAINT [PK_Unidad] PRIMARY KEY CLUSTERED ([Unidad_id] ASC)
);

