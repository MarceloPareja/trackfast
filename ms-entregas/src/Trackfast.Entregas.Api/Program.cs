using System.Text;
using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.Configuration;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Data.Seed;
using ec.edu.espe.trackfast.Filters;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.OpenApi;

namespace ec.edu.espe.trackfast;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();

        builder.Services.AddControllers(options =>
            options.Filters.Add<TrackfastExceptionFilterAttribute>());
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
        builder.Services.AddDbContext<TrackfastEntregasDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(postgresConnection))
            {
                options.UseNpgsql(postgresConnection);
            }
        });

        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
        builder.Services.Configure<ServicesOptions>(builder.Configuration.GetSection("Services"));

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddTransient<CorrelationIdHandler>();
        builder.Services.AddTransient<AuthorizationForwardingHandler>();
        builder.Services.AddHttpClient<IInfoClient, InfoClient>((serviceProvider, http) =>
        {
            var services = serviceProvider
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<ServicesOptions>>().Value;
            http.BaseAddress = new Uri(services.Info.BaseUrl);
            http.Timeout = TimeSpan.FromSeconds(services.Info.TimeoutSeconds);
        })
        .AddHttpMessageHandler<CorrelationIdHandler>()
        .AddHttpMessageHandler<AuthorizationForwardingHandler>()
        .AddStandardResilienceHandler(options =>
        {
            options.Retry.MaxRetryAttempts = 2;
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(3);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(10);
        });

        builder.Services.AddScoped<IRecorridoRepository, RecorridoRepository>();
        builder.Services.AddScoped<IEntregaRepository, EntregaRepository>();
        builder.Services.AddScoped<IRecorridoService, RecorridoService>();
        builder.Services.AddScoped<IEntregaService, EntregaService>();
        builder.Services.AddScoped<IActorEntrega, ActorEntrega>();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = !string.IsNullOrWhiteSpace(jwt.Issuer),
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = !string.IsNullOrWhiteSpace(jwt.Audience),
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });
        builder.Services.AddAuthorization();

        builder.Services.AddCors(options =>
        {
            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            options.AddPolicy("Frontend", policy =>
            {
                if (origins.Length == 0)
                {
                    policy.AllowAnyOrigin();
                }
                else
                {
                    policy.WithOrigins(origins);
                }

                policy.AllowAnyHeader().AllowAnyMethod();
            });
        });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Trackfast - Entregas",
                Version = "v1",
                Description = "Recorridos, entregas, estados e incidencias. Integra datos maestros de ms-info por HTTP."
            });
        });
        builder.Services.AddHealthChecks();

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
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trackfast Entregas v1"));
        }

        app.UseCors("Frontend");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapGet("/health", () => Results.Ok(new { estado = "activo" }));
        await app.RunAsync();
    }
}
