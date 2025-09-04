CREATE TABLE [dbo].[Detalle_Solicitud_Entrada] (
    [Detalle_Solicitud_Entrada_id] INT  IDENTITY (1, 1) NOT NULL,
    [Solicitud_Entrada_id]         INT  NULL,
    [Material_id]                  INT  NULL,
    [DSE_cantidad_entrante]        REAL NULL,
    CONSTRAINT [PK__Detalle___28A35F7EEB0A5AD1] PRIMARY KEY CLUSTERED ([Detalle_Solicitud_Entrada_id] ASC),
    CONSTRAINT [FK__Detalle_S__Mater__571DF1D5] FOREIGN KEY ([Material_id]) REFERENCES [dbo].[Material] ([Material_id]),
    CONSTRAINT [FK__Detalle_S__Solic__5629CD9C] FOREIGN KEY ([Solicitud_Entrada_id]) REFERENCES [dbo].[Solicitud_Entrada] ([Solicitud_Entrada_id])
);

