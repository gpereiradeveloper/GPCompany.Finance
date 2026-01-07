using GPCompany.Finance.Application.Mapping;
using GPCompany.Finance.Application.Services.Users;
using GPCompany.Finance.Domain.Repositories;
using GPCompany.Finance.Infra.Persistence;
using GPCompany.Finance.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GPCompany.Finance.Api.Utils
{
    public static class ServiceConfiguration
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            ConfigureDbContext(services, configuration);
            ConfigureRepositories(services);
            ConfigureApplicationServices(services);
            ConfigureAutoMapper(services);
        }

        private static void ConfigureDbContext(IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<EFContext>(options =>
               //options.UseSqlite(configuration.GetConnectionString("DefaultConnection"))
               options.UseInMemoryDatabase("FinanceDb")
            );
        }

        private static void ConfigureRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
        }

        private static void ConfigureApplicationServices(IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
        }

        private static void ConfigureAutoMapper(IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<UserProfile>();
            });
        }

    }
}
