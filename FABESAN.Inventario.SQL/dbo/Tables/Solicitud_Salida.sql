CREATE TABLE [dbo].[Solicitud_Salida] (
    [Solicitud_Salida_id]     INT           IDENTITY (1, 1) NOT NULL,
    [Usuario_id]              INT           NULL,
    [Tipo_Proyecto_id]        INT           NULL,
    [SS_descripcion]          VARCHAR (100) NULL,
    [SS_resolucion_estado]    INT           NULL,
    [SS_resolucion_respuesta] VARCHAR (100) NULL,
    [SS_estado]               BIT           NULL,
    [Fecha_Registro]          DATETIME      CONSTRAINT [DF_Solicitud_Salida_Fecha_Registro] DEFAULT (getdate()) NULL,
    [Fecha_Actualizacion]     DATETIME      NOT NULL,
    CONSTRAINT [PK__Solicitu__6A5920C987D66139] PRIMARY KEY CLUSTERED ([Solicitud_Salida_id] ASC),
    CONSTRAINT [FK__Solicitud__Tipo___4CA06362] FOREIGN KEY ([Tipo_Proyecto_id]) REFERENCES [dbo].[Tipo_Proyecto] ([Tipo_Proyecto_id]),
    CONSTRAINT [FK__Solicitud__Usuar__4BAC3F29] FOREIGN KEY ([Usuario_id]) REFERENCES [dbo].[Usuario] ([Usuario_id])
);

