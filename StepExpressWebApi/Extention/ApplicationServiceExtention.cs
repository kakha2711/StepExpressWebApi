using WebExpress.Application.Profiles;
using WebExpress.Application.Service.Implementations;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Infrastructure;
using WebExpress.Infrastructure.Repository;

namespace StepExpressWebApi.Extention
{
    public static class ApplicationServiceExtention
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<IDriverRepository, DriverRepository>();

            services.AddScoped<ITruckService, TruckService>();
            services.AddScoped<ITruckRepository, TruckRepository>();

            services.AddScoped<IRouteService, RouteService>();
            services.AddScoped<IRouteRepository, RouteRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddAutoMapper(am =>
            {
                am.AddProfile<DriverProfile>();
                am.AddProfile<TruckProfile>();
                am.AddProfile<RouteProfile>();
                am.AddProfile<UserProfile>();
            });
            return services;
        }
    }
}
