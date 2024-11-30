using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Service.Services;
using Service.Services.Interfaces;
using System.Reflection;

namespace Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServicelayer(this IServiceCollection services)
        {
            services.AddControllers().AddFluentValidation(v => { v.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly()); });
            services.AddScoped<IRegionService, RegionService>();
            services.AddScoped<ICountryService, CountryService>();
            services.AddScoped<ICityService, CityService>();
            return services;
        }

    }
}
