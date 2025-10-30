
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SharedLib.Middlewares;
using SharedLib.Middlewares.Config;
using SharedLib.Middlewares.Handlers;
using StockService.Data;
using StockService.Services;
using StockService.Services.HttpClients;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SharedLib;

namespace StockService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            Log.Logger = LogConfig.GetConfig("StockService");

            builder.Host.UseSerilog();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<HeaderPropagationHandler>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Logging.AddSerilog();

            // DAL
            builder.Services.AddDbContext<StockDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<IStockRepository, StockRepository>();                     

            // Domain Services
            builder.Services.AddHttpClient<IStockApiClient, StockApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:7000");
            })
                .AddHttpMessageHandler<HeaderPropagationHandler>();

            builder.Services.AddScoped<IStockAppService, StockAppService>();
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = "IdentityService",
                        ValidAudience = "client",

                        IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]!))
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .RequireRole(AppRoles.Admin)
                    .Build();

                options.AddPolicy(AppRoles.Customer, p => p.RequireRole(AppRoles.Customer));
                options.AddPolicy(AppRoles.Admin, p => p.RequireRole(AppRoles.Admin));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<RequestEnrichmentMiddleware>();

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
