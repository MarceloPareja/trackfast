using Microsoft.OpenApi;

namespace ec.edu.espe.trackfast;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddValidation();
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
