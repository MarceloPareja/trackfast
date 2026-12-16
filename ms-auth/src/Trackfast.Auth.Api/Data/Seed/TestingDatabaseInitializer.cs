using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Utils.Security;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Data.Seed;

/// <summary>
/// Carga datos mínimos para el perfil Testing. El script SQL embebido describe
/// el esquema esperado; esta carga usa EF Core para no depender de psql.
/// </summary>
public static class TestingDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TrackfastAuthDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await context.Database.EnsureCreatedAsync();

        if (await context.Cuentas.AnyAsync())
        {
            logger.LogInformation("La base de autenticación ya contiene cuentas; no se vuelve a sembrar.");
            return;
        }

        var rolAdministrador = new Rol
        {
            Id = Guid.NewGuid(),
            Nombre = "Administrador",
            Descripcion = "Gestiona la plataforma y los datos maestros."
        };
        var rolRepartidor = new Rol
        {
            Id = Guid.NewGuid(),
            Nombre = "Repartidor",
            Descripcion = "Opera sus recorridos y confirma entregas."
        };

        var permisoClientes = new Permiso { Id = Guid.NewGuid(), Codigo = "informacion.clientes", Descripcion = "Gestionar clientes." };
        var permisoPaquetes = new Permiso { Id = Guid.NewGuid(), Codigo = "informacion.paquetes", Descripcion = "Gestionar paquetes." };
        var permisoEntregas = new Permiso { Id = Guid.NewGuid(), Codigo = "entregas.operar", Descripcion = "Operar entregas y recorridos." };
        var permisoConfirmar = new Permiso { Id = Guid.NewGuid(), Codigo = "entregas.confirmar", Descripcion = "Confirmar entregas." };

        context.Roles.AddRange(rolAdministrador, rolRepartidor);
        context.Permisos.AddRange(permisoClientes, permisoPaquetes, permisoEntregas, permisoConfirmar);
        context.RolesPermisos.AddRange(
            new RolPermiso { IdRol = rolAdministrador.Id, IdPermiso = permisoClientes.Id },
            new RolPermiso { IdRol = rolAdministrador.Id, IdPermiso = permisoPaquetes.Id },
            new RolPermiso { IdRol = rolAdministrador.Id, IdPermiso = permisoEntregas.Id },
            new RolPermiso { IdRol = rolRepartidor.Id, IdPermiso = permisoEntregas.Id },
            new RolPermiso { IdRol = rolRepartidor.Id, IdPermiso = permisoConfirmar.Id });

        context.Cuentas.AddRange(
            new Cuenta
            {
                Id = Guid.NewGuid(),
                Usuario = "admin",
                HashClave = hasher.Hash("Admin123!"),
                Correo = "admin@trackfast.local",
                IdRol = rolAdministrador.Id,
                Activa = true
            },
            new Cuenta
            {
                Id = Guid.NewGuid(),
                Usuario = "repartidor",
                HashClave = hasher.Hash("Repartidor123!"),
                Correo = "repartidor@trackfast.local",
                IdRol = rolRepartidor.Id,
                Activa = true,
                CodigoEmpleadoRef = "EMP-1001"
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Datos de prueba de autenticación cargados.");
    }
}
