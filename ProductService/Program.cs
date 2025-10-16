
using ProductService.Data;
using ProductService.Services;
using ProductService.Services.HttpClients;
using SharedLib;

namespace ProductService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DAL
            builder.Services.AddDbContext<ProductDbContext>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

            // Domain services
            builder.Services.AddScoped<IProductAppService, ProductAppService>();
            builder.Services.AddHttpClient<ProductApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7000/");
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
