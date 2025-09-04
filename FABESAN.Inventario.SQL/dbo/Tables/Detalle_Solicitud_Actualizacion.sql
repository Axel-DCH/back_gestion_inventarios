CREATE TABLE [dbo].[Detalle_Solicitud_Actualizacion] (
    [Detalle_Solicitud_Actualizacion_id] INT  IDENTITY (1, 1) NOT NULL,
    [Solicitud_Actualizacion_id]         INT  NULL,
    [Material_id]                        INT  NULL,
    [DSA_Valor_Anterior]                 REAL NULL,
    [DSA_Valor_Entrante]                 REAL NULL,
    CONSTRAINT [PK__Detalle___60CB5A607521DE1F] PRIMARY KEY CLUSTERED ([Detalle_Solicitud_Actualizacion_id] ASC),
    CONSTRAINT [FK__Detalle_S__Mater__5DCAEF64] FOREIGN KEY ([Material_id]) REFERENCES [dbo].[Material] ([Material_id]),
    CONSTRAINT [FK__Detalle_S__Solic__5CD6CB2B] FOREIGN KEY ([Solicitud_Actualizacion_id]) REFERENCES [dbo].[Solicitud_Actualizacion] ([Solicitud_Actualizacion_id])
);

