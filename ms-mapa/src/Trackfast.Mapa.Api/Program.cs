using System.Text;
using ec.edu.espe.trackfast.Mapa;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

namespace ec.edu.espe.trackfast;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IMongoDatabase>(_ =>
        {
            var connection = builder.Configuration["Mongo:ConnectionString"];
            var settings = string.IsNullOrWhiteSpace(connection) ? new MongoClientSettings
            {
                Server = MongoServerAddress.Parse(builder.Configuration["Mongo:Server"] ?? "localhost:27017"),
                Credential = string.IsNullOrEmpty(builder.Configuration["Mongo:Username"]) ? null : MongoCredential.CreateCredential(
                    "admin", builder.Configuration["Mongo:Username"], builder.Configuration["Mongo:Password"])
            } : MongoClientSettings.FromConnectionString(connection);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
            return new MongoClient(settings).GetDatabase(builder.Configuration["Mongo:Database"] ?? "trackfast_mapa");
        });
        builder.Services.AddSingleton<IUbicacionRepository, MongoUbicacionRepository>();
        builder.Services.AddScoped<SeguimientoService>();
        builder.Services.AddHttpClient<IRutaService, RutaService>(http =>
        {
            http.BaseAddress = new Uri(builder.Configuration["Services:Osrm:BaseUrl"] ?? "http://localhost:5000/");
            http.Timeout = TimeSpan.FromSeconds(2);
        });
        builder.Services.AddHttpClient<IContextoEntregaClient, EntregaContextClient>(http =>
        {
            http.BaseAddress = new Uri(builder.Configuration["Services:Entregas:BaseUrl"] ?? "http://localhost:5082/");
            http.Timeout = TimeSpan.FromSeconds(5);
        });
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "trackfast",
                ValidateAudience = true, ValidAudience = builder.Configuration["Jwt:Audience"] ?? "trackfast-clients",
                ValidateLifetime = true, ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt__Key."))),
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        });
        builder.Services.AddAuthorization();
        var app = builder.Build();
        app.Use(async (context, next) =>
        {
            try { await next(context); }
            catch (Exception error) when (error is MapaException or MongoException or TimeoutException)
            {
                var estado = error is MapaException conocido ? conocido.Estado : 503;
                context.Response.StatusCode = estado;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = estado, Title = "Error de ubicación",
                    Detail = error is MapaException ? error.Message : "La persistencia de ubicación no está disponible."
                }, options: (System.Text.Json.JsonSerializerOptions?)null,
                    contentType: "application/problem+json", cancellationToken: context.RequestAborted);
            }
        });
        if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
        app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        app.MapGet("/health", () => Results.Ok(new { estado = "activo" }));
        app.MapGet("/health/ready", async (IUbicacionRepository repository, CancellationToken ct) =>
        { await repository.ComprobarAsync(ct); return Results.Ok(new { estado = "listo" }); });
        await app.RunAsync();
    }
}
