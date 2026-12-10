using Microsoft.Extensions.DependencyInjection;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Interfaces;
using SalonPos_Backend.Logic.Services;

namespace SalonPos_Backend.Logic;

public static class DependencyInjection
{
    public static IServiceCollection AddSalonPosLogic(this IServiceCollection services)
    {
        services.AddScoped<AppointmentRules>();
        services.AddScoped<BillingRules>();
        services.AddScoped<CategoryRules>();
        services.AddScoped<ClientRules>();
        services.AddScoped<ScheduleRules>();
        services.AddScoped<ServiceRules>();
        services.AddScoped<StylistRules>();
        services.AddScoped<UserRules>();

        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<ICategory, CategoryService>();
        services.AddScoped<IClient, ClientService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IServiceItem, ItemService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IStylistService, StylistService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}