using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection
{
    public static class ApplicationService
    {
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            var appAssembly = typeof(ApplicationService).Assembly;

            services.AddAutoMapper(typeof(ApplicationService).Assembly);


            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(appAssembly); // Scan for mapping configurations
            // MediatR
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(appAssembly));

            // Validators
            services.AddValidatorsFromAssembly(appAssembly);


            return services;
        }
    }
}
