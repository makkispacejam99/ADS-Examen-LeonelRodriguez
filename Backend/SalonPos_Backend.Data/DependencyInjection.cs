using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SalonPos_Backend.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddSalonPosData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontro la cadena de conexion 'DefaultConnection' en la configuracion o User Secrets.");

        services.AddDbContext<DbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(DbContext).Assembly.GetName().Name)));

        return services;
    }
}