CREATE TABLE [dbo].[Usuario] (
    [Usuario_id]          INT           IDENTITY (1, 1) NOT NULL,
    [Tipo_Usuario_id]     INT           NULL,
    [Tipo_Grado_id]       INT           NULL,
    [U_nombre]            VARCHAR (100) NULL,
    [U_apellido]          VARCHAR (100) NULL,
    [U_contraseña]        VARCHAR (100) NULL,
    [U_correo]            VARCHAR (100) NULL,
    [U_estado]            BIT           NULL,
    [Fecha_Registro]      DATETIME      CONSTRAINT [DF_Usuario_Fecha_Registro] DEFAULT (getdate()) NULL,
    [Fecha_Actualizacion] DATETIME      CONSTRAINT [DF_Usuario_Fecha_Actualizacion] DEFAULT (NULL) NOT NULL,
    CONSTRAINT [PK__Usuario__77101CFD89B2A91A] PRIMARY KEY CLUSTERED ([Usuario_id] ASC),
    CONSTRAINT [FK__Usuario__Tipo_Gr__3C69FB99] FOREIGN KEY ([Tipo_Grado_id]) REFERENCES [dbo].[Tipo_Grado] ([Tipo_Grado_id]),
    CONSTRAINT [FK__Usuario__Tipo_Us__3B75D760] FOREIGN KEY ([Tipo_Usuario_id]) REFERENCES [dbo].[Tipo_Usuario] ([Tipo_Usuario_id])
);

