using Application.Authentication;
using Domain.Interfaces;
using Domain.IRepository;
using Infrastructure.Authentication;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection service, string connectionString,IConfiguration configuration)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlServer(connectionString)
                      .LogTo(msg => Debug.WriteLine(msg), LogLevel.Information)
                      .EnableSensitiveDataLogging(true)
                      .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<IUserRepository,UserRepository>();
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
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                };
            }); // Registers JWT Bearer authentication scheme and token validation parameters
            return service;
        }
    }
}
