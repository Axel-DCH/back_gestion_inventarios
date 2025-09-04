
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using FABESAN.Inventario.Core.Services;
using FABESAN.Inventario.Infrastructure.Data;
using FABESAN.Inventario.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _config = builder.Configuration;
var cnx = _config.GetConnectionString("DevConnection");
builder
    .Services
    .AddDbContext<FabLabInventarioContext>
    (options => options.UseSqlServer(cnx));


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle


builder.Services.AddTransient<ISolicitudActualizacionRepository, SolicitudActualizacionRepository>();
builder.Services.AddTransient<ISolicitudActualizacionService, SolicitudActualizacionService>();
builder.Services.AddTransient<IDetalleSolicitudActualizacionRepository, DetalleSolicitudActualizacionRepository>();
builder.Services.AddTransient<IDetalleSolicitudActualizacionService, DetalleSolicitudActualizacionService>();
builder.Services.AddTransient<ITipoProyectoRepository, TipoProyectoRepository>();
builder.Services.AddTransient<ITipoProyectoService, TipoProyectoService>();
builder.Services.AddTransient<ITipoGradoRepository, TipoGradoRepository>();
builder.Services.AddTransient<ITipoGradoService, TipoGradoService>();
builder.Services.AddTransient<IDetalleSolicitudSalidaRepository, DetalleSolicitudSalidaRepository>();
builder.Services.AddTransient<IDetalleSolicitudSalidaService, DetalleSolicitudSalidaService>();
builder.Services.AddTransient<ISolicitudSalidaRepository, SolicitudSalidaRepository>();
builder.Services.AddTransient<ISolicitudSalidaService, SolicitudSalidaService>();
builder.Services.AddTransient<ITipoUsuarioRepository, TipoUsuarioRepository>();
builder.Services.AddTransient<ITipoUsuarioService, TipoUsuarioService>();
builder.Services.AddTransient<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddTransient<IUsuarioService , UsuarioService>();
builder.Services.AddTransient<ISolicitudEntradaService,  SolicitudEntradaService>();
builder.Services.AddTransient<ISolicitudEntradaRepository,  SolicitudEntradaRepository>();
builder.Services.AddTransient<IDetalleSolicitudEntradaService, DetalleSolicitudEntradaService>();
builder.Services.AddTransient<IDetalleSolicitudEntradaRepository, DetalleSolicitudEntradaRepository>();
builder.Services.AddTransient<IMarcaRepository, MarcaRepository>();
builder.Services.AddTransient<IMarcaService, MarcaService>();
builder.Services.AddTransient<IModeloRepository, ModeloRepository>();
builder.Services.AddTransient<IModeloService, ModeloService>();
builder.Services.AddTransient<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddTransient<ICategoriaService, CategoriaService>();
builder.Services.AddTransient<IMaterialRepository, MaterialRepository>();
builder.Services.AddTransient<IMaterialService, MaterialService>();
builder.Services.AddTransient<IUnidadRepository, UnidadRepository>();
builder.Services.AddTransient<IUnidadService, UnidadService>();


// Configurar servicios
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            //.WithOrigins("http://localhost:5041", "https://4c31-2001-1388-ae0-d743-219d-6e88-4e18-d051.ngrok-free.app") // Especifica dominios permitidos
            .AllowAnyOrigin() // Permite cualquier origen (solo para desarrollo)
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware de CORS (antes de `UseRouting`)
app.UseCors(); // Aplica la política predeterminada de CORS

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();