using Application.Behaviors;
using FluentValidation;
using Mapster;
using MediatR;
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
            config.Scan(appAssembly);


            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(appAssembly));


            services.AddValidatorsFromAssembly(appAssembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

            return services;
        }
    }
}
