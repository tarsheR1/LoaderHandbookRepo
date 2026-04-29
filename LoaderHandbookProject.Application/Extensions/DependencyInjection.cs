using Microsoft.Extensions.DependencyInjection;
using LoaderHandbookProject.Application.Services.Implementations;
using LoaderHandbookProject.Application.Services.Interfaces;

namespace LoaderHandbookProject.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ILoaderService, LoaderService>();
            services.AddScoped<ILoaderMalfunctionService, LoaderMalfunctionService>();

            return services;
        }
    }
}
