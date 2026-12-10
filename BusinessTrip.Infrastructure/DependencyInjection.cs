using BusinessTrip.Application.Interfaces.Repositories;
using BusinessTrip.Infrastructure.Persistence;
using BusinessTrip.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;


namespace BusinessTrip.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
             bool enableSqlLogging)
        {
            services.AddDbContext<BusinessTripDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("BusinessTripConnection"));

                if (enableSqlLogging)
                {
                    options.LogTo(Console.WriteLine, LogLevel.Information);
                }
            });



           

            services.AddScoped<IDestinationRepository,DestinationRepository>();
            return services;

        }
    }
}
