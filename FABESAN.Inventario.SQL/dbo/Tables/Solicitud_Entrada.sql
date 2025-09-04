CREATE TABLE [dbo].[Solicitud_Entrada] (
    [Solicitud_Entrada_id] INT           IDENTITY (1, 1) NOT NULL,
    [Usuario_id]           INT           NULL,
    [SE_descripcion]       VARCHAR (100) NULL,
    [SE_estado]            BIT           NULL,
    [Fecha_Registro]       DATETIME      CONSTRAINT [DF_Solicitud_Entrada_Fecha_Registro] DEFAULT (getdate()) NULL,
    [Fecha_Actualizacion]  DATETIME      NOT NULL,
    CONSTRAINT [PK__Solicitu__18847D52261FDD99] PRIMARY KEY CLUSTERED ([Solicitud_Entrada_id] ASC),
    CONSTRAINT [FK__Solicitud__Usuar__534D60F1] FOREIGN KEY ([Usuario_id]) REFERENCES [dbo].[Usuario] ([Usuario_id])
);

