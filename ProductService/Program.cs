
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
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            
            CheckArticleNumber();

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

        private static void CheckArticleNumber()
        {
            var list = new List<ArticleNumber>();
            var listOrder = new List<OrderNumber>();

            /*for (int i = 0; i < 100000; i++)
            {
                var article = ArticleNumber.Create("test");
                list.Add(article);
                Console.WriteLine(article);                
            }*/
            for (int i = 0; i < 100000; i++)
            {
                var order = OrderNumber.Create();
                listOrder.Add(order);
                Console.WriteLine(order);                
            }

            // Hitta dubbletter baserat på Value
            var duplicates = listOrder
                .GroupBy(a => a.Value)
                .Where(g => g.Count() > 1)
                .Select(g => new { ArticleNumber = g.Key, Count = g.Count() })
                .ToList();

            if (duplicates.Any())
            {
                Console.WriteLine("Dubbletter hittade:");
                foreach (var d in duplicates)
                    Console.WriteLine($"{d.ArticleNumber} förekommer {d.Count} gånger");
            }
            else
            {
                Console.WriteLine("Inga dubbletter hittades");
            }
        }
    }
}
