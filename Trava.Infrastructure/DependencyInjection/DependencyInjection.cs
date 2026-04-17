using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Trava.Core.Interfaces.Repositories;
using Trava.Core.Interfaces.Services;
using Trava.Infrastructure.Data;
using Trava.Domain.Interfaces;
using Trava.Infrastructure.Repositories;
using Trava.Application.Services;

namespace Trava.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        }
        //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        //services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        //services.AddScoped<ITripRepository, TripRepository>();

        services.AddScoped<ITravelRepository, TravelRepository>();
        services.AddScoped<IItinerarySectionRepository, ItinerarySectionRepository>();
        services.AddScoped<IItineraryActivityRepository, ItineraryActivityRepository>();


        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }


    public static IServiceCollection AddServiceDependency(this IServiceCollection services)
    {
        services.AddScoped<ITravelService, TravelService>();
        services.AddScoped<IItinerarySectionsService, ItinerarySectionsService>();
        services.AddScoped<IItineraryActivityService, ItineraryActivityService>();

        //services.AddControllersWithViews();
        //services.AddHttpClient();
        return services;
    }
}
