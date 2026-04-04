using Application.Authentication;
using Application.Interfaces;
using Domain.Interfaces;
using Domain.IRepository;
using FoodApplication.Common.Interfaces;
using Hangfire;
using Infrastructure.Authentication;
using Infrastructure.BackgroundJobs;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Repositories.GenericRepository;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Restaurants.Domain.Repositories.GenericRepository;
using System.Diagnostics;
using System.Text;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection service, string connectionString, IConfiguration configuration)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlServer(connectionString)
                      .LogTo(msg => Debug.WriteLine(msg), LogLevel.Information)
                      .EnableSensitiveDataLogging(true)
                      .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            service.AddHangfire(config =>
                config.UseSqlServerStorage(connectionString));

            service.AddHttpContextAccessor();

            service.AddScoped<ICurrentUserService, CurrentUserService>();

            service.AddScoped<IBackgroundJobService, HangfireBackgroundJobService>();

            service.AddHangfireServer();


            service.AddScoped<IUserRepository, UserRepository>();

            service.Configure<JwtOptions>(configuration.GetSection("Jwt"));
            service.AddSignalR();

            service.AddScoped<INotificationService, NotificationService>();
            var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>();
            service.AddScoped<ICurrentUserService, CurrentUserService>();
            service.AddSingleton<IJwtProvider, JwtProvider>();
            service.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.SaveToken = true;
                o.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateAudience = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:key"]!)),
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                };
            }); // Registers JWT Bearer authentication scheme and token validation parameters
            return service;
        }
    }
}
