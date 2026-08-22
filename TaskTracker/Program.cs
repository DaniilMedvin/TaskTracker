
using Microsoft.EntityFrameworkCore;
using TaskTracker.Converters;
using TaskTracker.Data;
using TaskTracker.Repositories;
using TaskTracker.Services;

namespace TaskTracker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Строка подключения из User Secrets
            var connectionString = builder.Configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException("Нет ConnectionString");

            // Регистрация БД
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            // Все даты в JSON приводятся к UTC
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter()));

            // Репозитории
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            // Сервисы
            builder.Services.AddScoped<ITaskService, TaskService>();

            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "TaskTracker v1"));
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            app.Run();
        }
    }
}
