using System;
using System.Collections.Generic;
using FABESAN.Inventario.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FABESAN.Inventario.Infrastructure.Data;

public partial class FabLabInventarioContext : DbContext
{
    public FabLabInventarioContext()
    {
    }

    public FabLabInventarioContext(DbContextOptions<FabLabInventarioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<DetalleSolicitudActualizacion> DetalleSolicitudActualizacion { get; set; }

    public virtual DbSet<DetalleSolicitudEntrada> DetalleSolicitudEntrada { get; set; }

    public virtual DbSet<DetalleSolicitudSalida> DetalleSolicitudSalida { get; set; }

    public virtual DbSet<Marca> Marca { get; set; }

    public virtual DbSet<Material> Material { get; set; }

    public virtual DbSet<Modelo> Modelo { get; set; }

    public virtual DbSet<SolicitudActualizacion> SolicitudActualizacion { get; set; }

    public virtual DbSet<SolicitudEntrada> SolicitudEntrada { get; set; }

    public virtual DbSet<SolicitudSalida> SolicitudSalida { get; set; }

    public virtual DbSet<TipoGrado> TipoGrado { get; set; }

    public virtual DbSet<TipoProyecto> TipoProyecto { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuario { get; set; }

    public virtual DbSet<Unidad> Unidad { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=FabLabInventario;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.CategoriaId).HasName("PK__Categori__C928AD522BE205A3");

            entity.Property(e => e.CategoriaId).HasColumnName("Categoria_id");
            entity.Property(e => e.CategoriaDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Categoria_descripcion");
        });

        modelBuilder.Entity<DetalleSolicitudActualizacion>(entity =>
        {
            entity.HasKey(e => e.DetalleSolicitudActualizacionId).HasName("PK__Detalle___60CB5A607521DE1F");

            entity.ToTable("Detalle_Solicitud_Actualizacion");

            entity.Property(e => e.DetalleSolicitudActualizacionId).HasColumnName("Detalle_Solicitud_Actualizacion_id");
            entity.Property(e => e.DsaValorAnterior).HasColumnName("DSA_Valor_Anterior");
            entity.Property(e => e.DsaValorEntrante).HasColumnName("DSA_Valor_Entrante");
            entity.Property(e => e.MaterialId).HasColumnName("Material_id");
            entity.Property(e => e.SolicitudActualizacionId).HasColumnName("Solicitud_Actualizacion_id");

            entity.HasOne(d => d.Material).WithMany(p => p.DetalleSolicitudActualizacion)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK__Detalle_S__Mater__5DCAEF64");

            entity.HasOne(d => d.SolicitudActualizacion).WithMany(p => p.DetalleSolicitudActualizacion)
                .HasForeignKey(d => d.SolicitudActualizacionId)
                .HasConstraintName("FK__Detalle_S__Solic__5CD6CB2B");
        });

        modelBuilder.Entity<DetalleSolicitudEntrada>(entity =>
        {
            entity.HasKey(e => e.DetalleSolicitudEntradaId).HasName("PK__Detalle___28A35F7EEB0A5AD1");

            entity.ToTable("Detalle_Solicitud_Entrada");

            entity.Property(e => e.DetalleSolicitudEntradaId).HasColumnName("Detalle_Solicitud_Entrada_id");
            entity.Property(e => e.DseCantidadEntrante).HasColumnName("DSE_cantidad_entrante");
            entity.Property(e => e.MaterialId).HasColumnName("Material_id");
            entity.Property(e => e.SolicitudEntradaId).HasColumnName("Solicitud_Entrada_id");

            entity.HasOne(d => d.Material).WithMany(p => p.DetalleSolicitudEntrada)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK__Detalle_S__Mater__571DF1D5");

            entity.HasOne(d => d.SolicitudEntrada).WithMany(p => p.DetalleSolicitudEntrada)
                .HasForeignKey(d => d.SolicitudEntradaId)
                .HasConstraintName("FK__Detalle_S__Solic__5629CD9C");
        });

        modelBuilder.Entity<DetalleSolicitudSalida>(entity =>
        {
            entity.HasKey(e => e.DetalleSolicitudSalidaId).HasName("PK__Detalle___E4405541D2756F9B");

            entity.ToTable("Detalle_Solicitud_Salida");

            entity.Property(e => e.DetalleSolicitudSalidaId).HasColumnName("Detalle_Solicitud_Salida_id");
            entity.Property(e => e.DiasPrestamo).HasColumnName("Dias_Prestamo");
            entity.Property(e => e.DssCantidadRetornada).HasColumnName("DSS_cantidad_retornada");
            entity.Property(e => e.DssCantidadSolicitada).HasColumnName("DSS_cantidad_solicitada");
            entity.Property(e => e.DssDevolucionEstado).HasColumnName("DSS_devolucion_estado");
            entity.Property(e => e.DssMaterialRetornable).HasColumnName("DSS_material_retornable");
            entity.Property(e => e.FechaDevolucion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_devolucion");
            entity.Property(e => e.FechaInicial)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Inicial");
            entity.Property(e => e.MaterialId).HasColumnName("Material_id");
            entity.Property(e => e.SolicitudSalidaId).HasColumnName("Solicitud_Salida_id");

            entity.HasOne(d => d.Material).WithMany(p => p.DetalleSolicitudSalida)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK__Detalle_S__Mater__5070F446");

            entity.HasOne(d => d.SolicitudSalida).WithMany(p => p.DetalleSolicitudSalida)
                .HasForeignKey(d => d.SolicitudSalidaId)
                .HasConstraintName("FK__Detalle_S__Solic__4F7CD00D");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.MarcaId).HasName("PK__Marca__5546B22C6B7F54A2");

            entity.Property(e => e.MarcaId).HasColumnName("Marca_id");
            entity.Property(e => e.MarcaDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Marca_descripcion");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("PK__Material__3A0EACE5E45210A0");

            entity.Property(e => e.MaterialId).HasColumnName("Material_id");
            entity.Property(e => e.CategoriaId).HasColumnName("Categoria_id");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.ImagenMaterial).HasColumnName("Imagen_Material");
            entity.Property(e => e.MCantidadOriginal).HasColumnName("M_cantidad_original");
            entity.Property(e => e.MCantidadStock).HasColumnName("M_cantidad_stock");
            entity.Property(e => e.MDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("M_descripcion");
            entity.Property(e => e.MEstado).HasColumnName("M_estado");
            entity.Property(e => e.MLimitePeticion).HasColumnName("M_limite_peticion");
            entity.Property(e => e.MarcaId).HasColumnName("Marca_id");
            entity.Property(e => e.ModeloId).HasColumnName("Modelo_id");
            entity.Property(e => e.UnidadId).HasColumnName("Unidad_Id");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Material)
                .HasForeignKey(d => d.CategoriaId)
                .HasConstraintName("FK__Material__Catego__44FF419A");

            entity.HasOne(d => d.Marca).WithMany(p => p.Material)
                .HasForeignKey(d => d.MarcaId)
                .HasConstraintName("FK__Material__Marca___45F365D3");

            entity.HasOne(d => d.Modelo).WithMany(p => p.Material)
                .HasForeignKey(d => d.ModeloId)
                .HasConstraintName("FK__Material__Modelo__46E78A0C");

            entity.HasOne(d => d.Unidad).WithMany(p => p.Material)
                .HasForeignKey(d => d.UnidadId)
                .HasConstraintName("FK_Material_Unidad");
        });

        modelBuilder.Entity<Modelo>(entity =>
        {
            entity.HasKey(e => e.ModeloId).HasName("PK__Modelo__5ED8E126C30EAA61");

            entity.Property(e => e.ModeloId).HasColumnName("Modelo_id");
            entity.Property(e => e.ModeloDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Modelo_descripcion");
        });

        modelBuilder.Entity<SolicitudActualizacion>(entity =>
        {
            entity.HasKey(e => e.SolicitudActualizacionId).HasName("PK__Solicitu__58A7A3CDCFAC102C");

            entity.ToTable("Solicitud_Actualizacion");

            entity.Property(e => e.SolicitudActualizacionId).HasColumnName("Solicitud_Actualizacion_id");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.SaDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SA_descripcion");
            entity.Property(e => e.SaEstado).HasColumnName("SA_estado");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.SolicitudActualizacion)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Solicitud__Usuar__59FA5E80");
        });

        modelBuilder.Entity<SolicitudEntrada>(entity =>
        {
            entity.HasKey(e => e.SolicitudEntradaId).HasName("PK__Solicitu__18847D52261FDD99");

            entity.ToTable("Solicitud_Entrada");

            entity.Property(e => e.SolicitudEntradaId).HasColumnName("Solicitud_Entrada_id");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.SeDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SE_descripcion");
            entity.Property(e => e.SeEstado).HasColumnName("SE_estado");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.SolicitudEntrada)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Solicitud__Usuar__534D60F1");
        });

        modelBuilder.Entity<SolicitudSalida>(entity =>
        {
            entity.HasKey(e => e.SolicitudSalidaId).HasName("PK__Solicitu__6A5920C987D66139");

            entity.ToTable("Solicitud_Salida");

            entity.Property(e => e.SolicitudSalidaId).HasColumnName("Solicitud_Salida_id");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.SsDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SS_descripcion");
            entity.Property(e => e.SsEstado).HasColumnName("SS_estado");
            entity.Property(e => e.SsResolucionEstado).HasColumnName("SS_resolucion_estado");
            entity.Property(e => e.SsResolucionRespuesta)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SS_resolucion_respuesta");
            entity.Property(e => e.TipoProyectoId).HasColumnName("Tipo_Proyecto_id");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");

            entity.HasOne(d => d.TipoProyecto).WithMany(p => p.SolicitudSalida)
                .HasForeignKey(d => d.TipoProyectoId)
                .HasConstraintName("FK__Solicitud__Tipo___4CA06362");

            entity.HasOne(d => d.Usuario).WithMany(p => p.SolicitudSalida)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Solicitud__Usuar__4BAC3F29");
        });

        modelBuilder.Entity<TipoGrado>(entity =>
        {
            entity.HasKey(e => e.TipoGradoId).HasName("PK__Tipo_Gra__53193A0EAA3DF3BB");

            entity.ToTable("Tipo_Grado");

            entity.Property(e => e.TipoGradoId).HasColumnName("Tipo_Grado_id");
            entity.Property(e => e.TgDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TG_descripcion");
        });

        modelBuilder.Entity<TipoProyecto>(entity =>
        {
            entity.HasKey(e => e.TipoProyectoId).HasName("PK__Tipo_Pro__4793B6654EA04025");

            entity.ToTable("Tipo_Proyecto");

            entity.Property(e => e.TipoProyectoId).HasColumnName("Tipo_Proyecto_id");
            entity.Property(e => e.TpDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TP_descripcion");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.TipoUsuarioId).HasName("PK__Tipo_Usu__5E86A28A4898AB65");

            entity.ToTable("Tipo_Usuario");

            entity.Property(e => e.TipoUsuarioId).HasColumnName("Tipo_Usuario_id");
            entity.Property(e => e.TuDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TU_descripcion");
        });

        modelBuilder.Entity<Unidad>(entity =>
        {
            entity.Property(e => e.UnidadId).HasColumnName("Unidad_id");
            entity.Property(e => e.DescripcionUnidad)
                .HasMaxLength(200)
                .IsFixedLength()
                .HasColumnName("Descripcion_Unidad");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuario__77101CFD89B2A91A");

            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.TipoGradoId).HasColumnName("Tipo_Grado_id");
            entity.Property(e => e.TipoUsuarioId).HasColumnName("Tipo_Usuario_id");
            entity.Property(e => e.UApellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("U_apellido");
            entity.Property(e => e.UContraseña)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("U_contraseña");
            entity.Property(e => e.UCorreo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("U_correo");
            entity.Property(e => e.UEstado).HasColumnName("U_estado");
            entity.Property(e => e.UNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("U_nombre");

            entity.HasOne(d => d.TipoGrado).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.TipoGradoId)
                .HasConstraintName("FK__Usuario__Tipo_Gr__3C69FB99");

            entity.HasOne(d => d.TipoUsuario).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.TipoUsuarioId)
                .HasConstraintName("FK__Usuario__Tipo_Us__3B75D760");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
