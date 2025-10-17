
using Microsoft.EntityFrameworkCore;
using SharedLib;
using StockService.Data;
using StockService.Services;
using StockService.Services.HttpClients;

namespace StockService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DAL
            builder.Services.AddDbContext<StockDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<IStockRepository, StockRepository>();            

            /*for (int i = 0; i < 10; i++)
            {                
                Console.WriteLine(new Stock(ArticleNumber.CreateNew("ABC"), Quantity.Create(i)).ArticleNumber);
            }*/           

            // Domain Services
            builder.Services.AddHttpClient<IStockApiClient, StockApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7000");
            });
            builder.Services.AddScoped<IStockAppService, StockAppService>();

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
