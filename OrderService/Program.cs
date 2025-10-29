
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Services;
using OrderService.Services.HttpClients;
using Serilog;
using Serilog.Events;
using Serilog.Filters;
using Serilog.Formatting.Json;
using SharedLib.Middlewares;
using SharedLib.Middlewares.Handlers;

namespace OrderService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .MinimumLevel.Override("System", LogEventLevel.Information)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Filter.ByExcluding(Matching.WithProperty<string>("RequestPath", p => 
                    p.StartsWith("/swagger") || p.StartsWith("/_framework") || p.StartsWith("/_vs")))
                .WriteTo.File
                (
                    "Logs/order-log-.json",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] (Req:{RequestId} Sess:{SessionId} User:{UserId}) {Message:lj}{NewLine}{Exception}"
                )
                .WriteTo.Console
                (
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] (Req:{RequestId} Sess:{SessionId} User:{UserId}) {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
            builder.Host.UseSerilog();

            // Add services to the container.

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<HeaderPropagationHandler>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DAL
            builder.Services.AddDbContext<OrderDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Logging.AddConsole();

            // Domain Services
            builder.Services.AddHttpClient<IOrderApiClient, OrderApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:7000");
            })
                .AddHttpMessageHandler<HeaderPropagationHandler>();

            builder.Services.AddScoped<IOrderAppService, OrderAppService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<RequestEnrichmentMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
