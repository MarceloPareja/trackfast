using Microsoft.OpenApi;
using Microsoft.EntityFrameworkCore;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddValidation();
        var postgresConnection = builder.Configuration.GetConnectionString("Postgres");
        builder.Services.AddDbContext<TrackfastInfoDbContext>(options =>
        {
            // En Staging y Production la cadena se inyecta por variable de
            // entorno (ConnectionStrings__Postgres). Si no está definida, el
            // contexto queda sin proveedor y la API puede iniciar sin BD.
            if (!string.IsNullOrWhiteSpace(postgresConnection))
            {
                options.UseNpgsql(postgresConnection);
            }
        });
        builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
        builder.Services.AddScoped<IClienteService, ClienteService>();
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

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trackfast Información v1"));
        }

        app.UseHttpsRedirection();
        app.MapControllers();
        app.Run();
    }
}
