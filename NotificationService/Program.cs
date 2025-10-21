
using NotificationService.Hubs;
using NotificationService.Services;
using NotificationService.Services.HttpClients;

namespace NotificationService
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

            builder.Services.AddScoped<INotificationAppService, NotificationAppService>();
            builder.Services.AddHttpClient<INotificationApiClient, NotificationApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:7000/");
            });

            builder.Services.AddSignalR();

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
            app.MapHub<NotificationHub>("hub/notifications");

            app.Run();
        }
    }
}
