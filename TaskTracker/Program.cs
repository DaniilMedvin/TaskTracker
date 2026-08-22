
using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;

namespace TaskTracker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Строка подключения из User Secrets
            var connectionString = builder.Configuration.GetConnectionString("Postgres")
                ?? throw new Exception("Нет ConnectionString");

            // Регистрация БД
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            app.Run();
        }
    }
}
