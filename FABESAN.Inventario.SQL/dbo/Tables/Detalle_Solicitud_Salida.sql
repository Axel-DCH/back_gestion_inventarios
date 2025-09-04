CREATE TABLE [dbo].[Detalle_Solicitud_Salida] (
    [Detalle_Solicitud_Salida_id] INT      IDENTITY (1, 1) NOT NULL,
    [Solicitud_Salida_id]         INT      NULL,
    [Material_id]                 INT      NULL,
    [DSS_cantidad_solicitada]     REAL     NULL,
    [DSS_cantidad_retornada]      REAL     NULL,
    [DSS_material_retornable]     BIT      NULL,
    [DSS_devolucion_estado]       BIT      NULL,
    [Fecha_Inicial]               DATETIME NULL,
    [Fecha_devolucion]            DATETIME NULL,
    [Dias_Prestamo]               INT      NULL,
    CONSTRAINT [PK__Detalle___E4405541D2756F9B] PRIMARY KEY CLUSTERED ([Detalle_Solicitud_Salida_id] ASC),
    CONSTRAINT [FK__Detalle_S__Mater__5070F446] FOREIGN KEY ([Material_id]) REFERENCES [dbo].[Material] ([Material_id]),
    CONSTRAINT [FK__Detalle_S__Solic__4F7CD00D] FOREIGN KEY ([Solicitud_Salida_id]) REFERENCES [dbo].[Solicitud_Salida] ([Solicitud_Salida_id])
);

