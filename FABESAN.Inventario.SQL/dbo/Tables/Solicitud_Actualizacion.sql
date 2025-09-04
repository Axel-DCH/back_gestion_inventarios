CREATE TABLE [dbo].[Solicitud_Actualizacion] (
    [Solicitud_Actualizacion_id] INT           IDENTITY (1, 1) NOT NULL,
    [Usuario_id]                 INT           NULL,
    [SA_descripcion]             VARCHAR (100) NULL,
    [SA_estado]                  BIT           NULL,
    [Fecha_Registro]             DATETIME      CONSTRAINT [DF_Solicitud_Actualizacion_Fecha_Registro] DEFAULT (getdate()) NULL,
    [Fecha_Actualizacion]        DATETIME      NOT NULL,
    CONSTRAINT [PK__Solicitu__58A7A3CDCFAC102C] PRIMARY KEY CLUSTERED ([Solicitud_Actualizacion_id] ASC),
    CONSTRAINT [FK__Solicitud__Usuar__59FA5E80] FOREIGN KEY ([Usuario_id]) REFERENCES [dbo].[Usuario] ([Usuario_id])
);

