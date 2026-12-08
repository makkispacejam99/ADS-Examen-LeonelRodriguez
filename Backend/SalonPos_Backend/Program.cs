using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Interfaces;
using SalonPos_Backend.Logic.Services;
using SalonPos_Backend.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontro la cadena de conexion 'DefaultConnection'.");

builder.Services.AddDbContext<SalonPos_Backend.Data.DbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.MigrationsAssembly(typeof(SalonPos_Backend.Data.DbContext).Assembly.GetName().Name)));

builder.Services.AddScoped<BillingRules>();
builder.Services.AddScoped<ScheduleRules>();
builder.Services.AddScoped<ClientRules>();
builder.Services.AddScoped<ServiceRules>();
builder.Services.AddScoped<CategoryRules>();
builder.Services.AddScoped<StylistRules>();
builder.Services.AddScoped<ScheduleRules>();
builder.Services.AddScoped<AppointmentRules>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IStylistService, StylistService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ICategory, CategoryService>();
builder.Services.AddScoped<IClient, ClientService>();
builder.Services.AddScoped<IServiceItem, ItemService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();