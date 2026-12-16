using Microsoft.OpenApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ec.edu.espe.trackfast.Configuration;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Data.Seed;
using ec.edu.espe.trackfast.Filters;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter());
            options.Filters.Add<TrackfastExceptionFilterAttribute>();
        });
        builder.Services.AddInfoAuthentication(builder.Configuration);
        builder.Services.AddValidation();
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var problem = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Datos inválidos"
                };
                problem.Extensions["codigo"] = "solicitud.invalida";

                return new BadRequestObjectResult(problem)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };
        });

        var postgresConnection = PostgresConnectionFactory.Resolve(builder.Configuration);
        builder.Services.AddDbContext<TrackfastInfoDbContext>(options =>
        {
            // En Staging y Production la cadena se inyecta por variable de
            // entorno (ConnectionStrings__Postgres) o con las variables POSTGRES_*.
            // Si no está definida, el contexto queda sin proveedor y la API puede
            // iniciar sin BD.
            if (!string.IsNullOrWhiteSpace(postgresConnection))
            {
                options.UseNpgsql(postgresConnection);
            }
        });
        builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
        builder.Services.AddScoped<IClienteService, ClienteService>();
        builder.Services.AddScoped(typeof(IDatosMaestrosRepository<>), typeof(DatosMaestrosRepository<>));
        builder.Services.AddScoped<RepartidorService>();
        builder.Services.AddScoped<PaqueteService>();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Trackfast - Gestión de Información",
                Version = "v1",
                Description = "Microservicio de información de clientes, paquetes y repartidores."
            });
        });

        var app = builder.Build();

        if (app.Environment.IsEnvironment("Testing")
            && app.Configuration.GetValue<bool>("SeedTestingData"))
        {
            await TestingDatabaseInitializer.InitializeAsync(app.Services, app.Logger);
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trackfast Información v1"));
        }

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapGet("/health", () => Results.Ok(new { estado = "activo" }));
        await app.RunAsync();
    }
}
