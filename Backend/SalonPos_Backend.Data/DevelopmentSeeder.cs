using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data;

public static class DevelopmentSeeder
{
    private const string AdminPasswordHash = "31CDxzEb0/dM+++dMj2NYw==:ouyAMZKPlpBvDmme82k5pGOU21LR0to7bsdqhpW1DD4=";
    private const string ReceptionPasswordHash = "turh+KAY3I+TPgZFHjBtPA==:4uclDeqhmc5AxJTS8AfCP+GPUJn4YOFMNH9rNK5BG+Y=";
    private const string StylistPasswordHash = "5cUbE6g8jrgG+lkwAkSTrQ==:XJPxJxY2/okbesx0J//jJrpODVB0ogBgiLfEv3Ez6dg=";

    public static async Task SeedAsync(DbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        var seedDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        await AddIfMissingAsync(context.Roles,
            new Role { Id = 1, Name = "Administrador", Description = "Acceso total al sistema y configuracion" },
            new Role { Id = 2, Name = "Recepcion", Description = "Gestion de citas, clientes y cobros POS" },
            new Role { Id = 3, Name = "Estilista", Description = "Consulta de agenda y servicios asignados" },
            new Role { Id = 4, Name = "Gerente", Description = "Acceso alto al salon, sin gestion avanzada de usuarios" });

        await AddIfMissingAsync(context.Users,
            new User { Id = 1, FullName = "Carlos Rivera", Email = "admin@salonpos.hn", PasswordHash = AdminPasswordHash, RoleId = 1, IsActive = true },
            new User { Id = 2, FullName = "Maria Lopez", Email = "recepcion@salonpos.hn", PasswordHash = ReceptionPasswordHash, RoleId = 2, IsActive = true },
            new User { Id = 4, FullName = "Daniela Castro", Email = "gerente@salonpos.hn", PasswordHash = AdminPasswordHash, RoleId = 4, IsActive = true },
            new User { Id = 3, FullName = "Yesenia Orellana", Email = "estilista@salonpos.hn", PasswordHash = StylistPasswordHash, RoleId = 3, StylistId = 1, IsActive = true });

        await AddIfMissingAsync(context.ServiceCategories,
            new Category { Id = 1, Name = "Cortes y Peinados", Description = "Cortes de cabello, cepillado y peinados de evento" },
            new Category { Id = 2, Name = "Colorimetria", Description = "Tintes completos, retoques, balayage y luces" },
            new Category { Id = 3, Name = "Manicure y Pedicure", Description = "Cuidado de unas, acrilico, semipermanente y spa de pies" },
            new Category { Id = 4, Name = "Cuidado Facial", Description = "Limpieza profunda, hidratacion y mascarillas" },
            new Category { Id = 5, Name = "Tratamientos Capilares", Description = "Keratina, botox capilar y nutricion intensiva" });

        await AddIfMissingAsync(context.Clients,
            new Client { Id = 1, FullName = "Mariela Castellanos", Phone = "9741-2210", Email = "mariela.castellanos@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 2, FullName = "Keyla Moncada", Phone = "9852-4418", Email = "keyla.moncada@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 3, FullName = "Astrid Lemus", Phone = "3210-8834", Email = "astrid.lemus@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 4, FullName = "Jocelyn Pineda", Phone = "9619-5507", Email = "jocelyn.pineda@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 5, FullName = "scarleth Mejia", Phone = "8874-1923", Email = "scarleth.mejia@correo.hn", CreatedAt = seedDate, IsActive = true });

        await AddIfMissingAsync(context.Stylists,
            new Stylist { Id = 1, FullName = "Yesenia Orellana", Specialty = "Especialista en color y balayage", Phone = "9511-3044", IsActive = true },
            new Stylist { Id = 2, FullName = "Brenda Alvarado", Specialty = "Estilista de cortes y peinados", Phone = "9820-6172", IsActive = true },
            new Stylist { Id = 3, FullName = "Suyapa Dubon", Specialty = "Tecnica en unas y pedicure", Phone = "3314-9081", IsActive = true },
            new Stylist { Id = 4, FullName = "Mirian Galeano", Specialty = "Cosmetologa facial", Phone = "9788-4319", IsActive = true },
            new Stylist { Id = 5, FullName = "Kenia Argueta", Specialty = "Especialista en tratamientos capilares", Phone = "8902-7756", IsActive = true });

        await AddIfMissingAsync(context.Services,
            new Service { Id = 1, Name = "Corte y Secado", Description = "Lavado, corte estilizado y secado", Price = 280.00m, DurationMinutes = 45, ServiceCategoryId = 1, IsActive = true },
            new Service { Id = 2, Name = "Balayage Completo", Description = "Decoloracion degradada, matiz y sellado", Price = 1850.00m, DurationMinutes = 150, ServiceCategoryId = 2, IsActive = true },
            new Service { Id = 3, Name = "Uñas Acrilicas Esculpidas", Description = "Aplicacion con esmalte en gel y brillo", Price = 750.00m, DurationMinutes = 90, ServiceCategoryId = 3, IsActive = true },
            new Service { Id = 4, Name = "Limpieza Facial Profunda", Description = "Exfoliacion, extraccion suave e hidratacion", Price = 650.00m, DurationMinutes = 60, ServiceCategoryId = 4, IsActive = true },
            new Service { Id = 5, Name = "Alisado de Keratina", Description = "Tratamiento antifrizz con brillo prolongado", Price = 1600.00m, DurationMinutes = 120, ServiceCategoryId = 5, IsActive = true });

        var saved = await context.SaveChangesAsync(cancellationToken);
        if (saved > 0)
        {
            logger.LogInformation("Datos de desarrollo sembrados: {Count} filas.", saved);
        }
    }

    private static async Task AddIfMissingAsync<TEntity>(DbSet<TEntity> set, params TEntity[] items)
        where TEntity : class, ISeedEntity
    {
        foreach (var item in items)
        {
            if (!await set.AnyAsync(e => e.Id == item.Id))
            {
                await set.AddAsync(item);
            }
        }
    }
}
