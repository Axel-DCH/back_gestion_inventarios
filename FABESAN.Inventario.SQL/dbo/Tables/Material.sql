CREATE TABLE [dbo].[Material] (
    [Material_id]         INT            IDENTITY (1, 1) NOT NULL,
    [Categoria_id]        INT            NULL,
    [Marca_id]            INT            NULL,
    [Modelo_id]           INT            NULL,
    [M_descripcion]       VARCHAR (100)  NULL,
    [M_estado]            BIT            NULL,
    [M_cantidad_original] REAL           NULL,
    [M_cantidad_stock]    REAL           NULL,
    [M_limite_peticion]   REAL           NULL,
    [Fecha_Registro]      DATETIME       CONSTRAINT [DF_Material_Fecha_Registro] DEFAULT (getdate()) NULL,
    [Fecha_Actualizacion] DATETIME       NULL,
    [Observacion]         NVARCHAR (MAX) NULL,
    [Imagen_Material]     NVARCHAR (MAX) NULL,
    [Unidad_Id]           INT            NULL,
    CONSTRAINT [PK__Material__3A0EACE5E45210A0] PRIMARY KEY CLUSTERED ([Material_id] ASC),
    CONSTRAINT [FK__Material__Catego__44FF419A] FOREIGN KEY ([Categoria_id]) REFERENCES [dbo].[Categoria] ([Categoria_id]),
    CONSTRAINT [FK__Material__Marca___45F365D3] FOREIGN KEY ([Marca_id]) REFERENCES [dbo].[Marca] ([Marca_id]),
    CONSTRAINT [FK__Material__Modelo__46E78A0C] FOREIGN KEY ([Modelo_id]) REFERENCES [dbo].[Modelo] ([Modelo_id]),
    CONSTRAINT [FK_Material_Unidad] FOREIGN KEY ([Unidad_Id]) REFERENCES [dbo].[Unidad] ([Unidad_id])
);

