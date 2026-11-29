
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Converters;
using TaskTracker.Data;
using TaskTracker.Repositories;
using TaskTracker.Services;
using TaskTracker.Validators;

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

            // Конверторы
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter())) // Все даты в JSON приводятся к UTC
                .ConfigureApiBehaviorOptions(options =>
                    {
                        options.InvalidModelStateResponseFactory = context =>
                            new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState)
                            {
                                Title = "Ошибка валидации"
                            });
                    });

            // Валидаторы
            builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskRequestValidator>();

            // Регистрация БД
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

            // Репозитории
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<ITagRepository, TagRepository>();

            // Сервисы
            builder.Services.AddScoped<ITaskService, TaskService>();
            builder.Services.AddScoped<ITagService, TagService>();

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
