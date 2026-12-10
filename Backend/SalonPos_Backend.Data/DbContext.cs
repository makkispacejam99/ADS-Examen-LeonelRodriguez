using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data;

public class DbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public const string CurrencySymbol = "L.";
    public const decimal StandardTaxRate = 0.15m;

    public DbContext(DbContextOptions<DbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Stylist> Stylists => Set<Stylist>();
    public DbSet<Category> ServiceCategories => Set<Category>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentDetail> AppointmentDetails => Set<AppointmentDetail>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<RestockRequest> RestockRequests => Set<RestockRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.Property(a => a.CancellationReason).HasMaxLength(50);
            entity.Property(a => a.CancellationNotes).HasMaxLength(500);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.Property(s => s.PaymentMethod).IsRequired().HasMaxLength(30);
            entity.Property(s => s.PaymentReference).HasMaxLength(100);
            entity.Property(s => s.Notes).HasMaxLength(500);
            entity.Property(s => s.SubtotalAmount).HasPrecision(18, 2);
            entity.Property(s => s.TaxAmount).HasPrecision(18, 2);
            entity.Property(s => s.TotalAmount).HasPrecision(18, 2);
            entity.Property(s => s.AmountReceived).HasPrecision(18, 2);
            entity.Property(s => s.ChangeAmount).HasPrecision(18, 2);

            entity.HasOne(s => s.Appointment)
                .WithMany()
                .HasForeignKey(s => s.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Client)
                .WithMany()
                .HasForeignKey(s => s.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<SaleDetail>(entity =>
        {
            entity.Property(d => d.UnitPrice).HasPrecision(18, 2);
            entity.Property(d => d.Subtotal).HasPrecision(18, 2);

            entity.HasOne(d => d.Sale)
                .WithMany(s => s.Details)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Service)
                .WithMany()
                .HasForeignKey(d => d.ServiceId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(s => s.Name).IsRequired().HasMaxLength(120);
            entity.Property(s => s.ContactName).HasMaxLength(120);
            entity.Property(s => s.Phone).HasMaxLength(30);
            entity.Property(s => s.Email).HasMaxLength(120);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Category).IsRequired().HasMaxLength(30);
            entity.Property(p => p.UnitCost).HasPrecision(18, 2);
            entity.Property(p => p.SalePrice).HasPrecision(18, 2);

            entity.HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RestockRequest>(entity =>
        {
            entity.Property(r => r.Status).IsRequired().HasMaxLength(30);
            entity.Property(r => r.Notes).HasMaxLength(500);

            entity.HasOne(r => r.Product)
                .WithMany(p => p.RestockRequests)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Supplier)
                .WithMany(s => s.RestockRequests)
                .HasForeignKey(r => r.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(120);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DbContext).Assembly);
        SeedInitialData(modelBuilder);
    }

    private static void SeedInitialData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Administrador", Description = "Acceso total al sistema y configuracion" },
            new Role { Id = 2, Name = "Recepcion", Description = "Gestion de citas, clientes y cobros POS" },
            new Role { Id = 3, Name = "Estilista", Description = "Consulta de agenda y servicios asignados" },
            new Role { Id = 4, Name = "Gerente", Description = "Acceso alto al salon, sin gestion avanzada de usuarios" }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "Carlos Rivera",
                Email = "admin@salonpos.hn",
                PasswordHash = "31CDxzEb0/dM+++dMj2NYw==:ouyAMZKPlpBvDmme82k5pGOU21LR0to7bsdqhpW1DD4=",
                RoleId = 1,
                IsActive = true
            },
            new User
            {
                Id = 2,
                FullName = "Maria Lopez",
                Email = "recepcion@salonpos.hn",
                PasswordHash = "turh+KAY3I+TPgZFHjBtPA==:4uclDeqhmc5AxJTS8AfCP+GPUJn4YOFMNH9rNK5BG+Y=",
                RoleId = 2,
                IsActive = true
            },
            new User
            {
                Id = 4,
                FullName = "Daniela Castro",
                Email = "gerente@salonpos.hn",
                PasswordHash = "31CDxzEb0/dM+++dMj2NYw==:ouyAMZKPlpBvDmme82k5pGOU21LR0to7bsdqhpW1DD4=",
                RoleId = 4,
                IsActive = true
            },
            new User
            {
                Id = 3,
                FullName = "Yesenia Orellana",
                Email = "estilista@salonpos.hn",
                PasswordHash = "5cUbE6g8jrgG+lkwAkSTrQ==:XJPxJxY2/okbesx0J//jJrpODVB0ogBgiLfEv3Ez6dg=",
                RoleId = 3,
                StylistId = 1,
                IsActive = true
            }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Cortes y Peinados", Description = "Cortes de cabello, cepillado y peinados de evento" },
            new Category { Id = 2, Name = "Colorimetria", Description = "Tintes completos, retoques, balayage y luces" },
            new Category { Id = 3, Name = "Manicure y Pedicure", Description = "Cuidado de unas, acrilico, semipermanente y spa de pies" },
            new Category { Id = 4, Name = "Cuidado Facial", Description = "Limpieza profunda, hidratacion y mascarillas" },
            new Category { Id = 5, Name = "Tratamientos Capilares", Description = "Keratina, botox capilar y nutricion intensiva" }
        );

        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, FullName = "Mariela Castellanos", Phone = "9741-2210", Email = "mariela.castellanos@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 2, FullName = "Keyla Moncada", Phone = "9852-4418", Email = "keyla.moncada@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 3, FullName = "Astrid Lemus", Phone = "3210-8834", Email = "astrid.lemus@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 4, FullName = "Jocelyn Pineda", Phone = "9619-5507", Email = "jocelyn.pineda@correo.hn", CreatedAt = seedDate, IsActive = true },
            new Client { Id = 5, FullName = "scarleth Mejia", Phone = "8874-1923", Email = "scarleth.mejia@correo.hn", CreatedAt = seedDate, IsActive = true }
        );

        modelBuilder.Entity<Stylist>().HasData(
            new Stylist { Id = 1, FullName = "Yesenia Orellana", Specialty = "Especialista en color y balayage", Phone = "9511-3044", IsActive = true },
            new Stylist { Id = 2, FullName = "Brenda Alvarado", Specialty = "Estilista de cortes y peinados", Phone = "9820-6172", IsActive = true },
            new Stylist { Id = 3, FullName = "Suyapa Dubon", Specialty = "Tecnica en unas y pedicure", Phone = "3314-9081", IsActive = true },
            new Stylist { Id = 4, FullName = "Mirian Galeano", Specialty = "Cosmetologa facial", Phone = "9788-4319", IsActive = true },
            new Stylist { Id = 5, FullName = "Kenia Argueta", Specialty = "Especialista en tratamientos capilares", Phone = "8902-7756", IsActive = true }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Corte y Secado", Description = "Lavado, corte estilizado y secado", Price = 280.00m, DurationMinutes = 45, ServiceCategoryId = 1, IsActive = true },
            new Service { Id = 2, Name = "Balayage Completo", Description = "Decoloracion degradada, matiz y sellado", Price = 1850.00m, DurationMinutes = 150, ServiceCategoryId = 2, IsActive = true },
            new Service { Id = 3, Name = "Uñas Acrilicas Esculpidas", Description = "Aplicacion con esmalte en gel y brillo", Price = 750.00m, DurationMinutes = 90, ServiceCategoryId = 3, IsActive = true },
            new Service { Id = 4, Name = "Limpieza Facial Profunda", Description = "Exfoliacion, extraccion suave e hidratacion", Price = 650.00m, DurationMinutes = 60, ServiceCategoryId = 4, IsActive = true },
            new Service { Id = 5, Name = "Alisado de Keratina", Description = "Tratamiento antifrizz con brillo prolongado", Price = 1600.00m, DurationMinutes = 120, ServiceCategoryId = 5, IsActive = true }
        );
    }
}