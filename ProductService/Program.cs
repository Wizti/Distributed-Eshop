
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Services;
using ProductService.Services.HttpClients;
using Serilog;
using Serilog.Events;
using Serilog.Filters;
using SharedLib;
using SharedLib.Middlewares;
using SharedLib.Middlewares.Config;
using SharedLib.Middlewares.Handlers;
using System;

namespace ProductService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            Log.Logger = LogConfig.GetConfig("ProductService");

            builder.Host.UseSerilog();

            // Add services to the container.

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<HeaderPropagationHandler>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Logging.AddSerilog();

            // DAL
            builder.Services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

            // Domain services
            builder.Services.AddScoped<IProductAppService, ProductAppService>();
            builder.Services.AddHttpClient<IProductApiClient, ProductApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:7000/");
            })
                .AddHttpMessageHandler<HeaderPropagationHandler>();

            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
                SeedData.GetSeedData(context);
            }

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
