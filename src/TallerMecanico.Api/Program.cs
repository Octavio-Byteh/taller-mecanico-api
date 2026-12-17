using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.Middleware;
using TallerMecanico.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<TallerDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("Taller")));

// Servicios de la aplicación (inyección de dependencias)
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();
builder.Services.AddScoped<IOrdenService, OrdenService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

// Controladores: los enums viajan como texto ("EnReparacion") en lugar de números
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Swagger con los comentarios XML de los controladores
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Taller Mecánico",
        Version = "v1",
        Description = "Gestión de clientes, vehículos y órdenes de servicio para un taller automotriz."
    });
    var archivoXml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    c.IncludeXmlComments(archivoXml);
});

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Permite usar WebApplicationFactory<Program> en pruebas de integración
public partial class Program { }
