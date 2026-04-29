using LoaderHandbookProject.Domain.Interfaces;
using LoaderHandbookProject.Infrastructure.PostgreSql.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LoaderHandbookProject.Infrastructure.PostgreSql.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ILoaderRepository, LoaderRepository>();
            services.AddScoped<ILoaderMalfunctionRepository, LoaderMalfunctionRepository>();

            return services;
        }
    }
}
