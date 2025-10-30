
using Serilog;
using SharedLib.Middlewares;
using SharedLib.Middlewares.Config;
using SharedLib.Middlewares.Handlers;
using Yarp.ReverseProxy.Transforms;


namespace APIGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            Log.Logger = LogConfig.GetConfig("GateWayAPI");

            builder.Host.UseSerilog();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<HeaderPropagationHandler>();

            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowBlazorClient", policy =>
                {
                    policy.AllowAnyOrigin()
                          //.WithOrigins("https://localhost:7246")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            /* https://localhost:7246 */

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Logging.AddSerilog();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.Use(async (context, next) => 
            {
                if(!context.Request.Headers.ContainsKey("X-GateWayRequest-ID"))
                {
                    context.Request.Headers["X-GateWayRequest-ID"] = context.TraceIdentifier;
                }

                await next();
            });
            app.UseMiddleware<RequestEnrichmentMiddleware>();

            app.UseHttpsRedirection();
            app.UseCors("AllowBlazorClient");
            app.UseAuthorization();

            app.MapReverseProxy();
            app.MapControllers();

            app.Run();
        }
    }
}
