using Application.Common.User;
using Application.DependencyInjection;
using FoodApplication.Middlewares;
using Hangfire;
using Infrastructure.DependencyInjection;
using Serilog;
using SurveyBasket.API.Middlewares;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddService();
builder.Services.AddScoped<UserState>();

builder.Services.AddInfrastructureService(connectionString, builder.Configuration);
builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});



var app = builder.Build();
app.UseExceptionMiddleware();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<UserStateInitializerMiddleware>();


app.MapControllers();
app.UseHangfireDashboard("/hangfire");

app.Run();
