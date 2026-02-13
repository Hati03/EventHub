using EventHub.Application.Interfaces;
using EventHub.Infrastructure;
using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;
using EventHub.Application.Interfaces;
using EventHub.Application.Services;
using EventHub.Application.Validators;
using EventHub.Infrastructure;
using EventHub.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog Setup (Логване)
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// 2. Configuration (Връзваме настройките от appsettings.json с класа MongoDbSettings)
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 3. Dependency Injection (Свързваме Интерфейсите с Реализациите)
// "Когато някой поиска IBookRepository, дай му BookRepository"
builder.Services.AddSingleton<IEventRepository, EventRepository>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITicketService, TicketService>();

// 4. Validators (FluentValidation)
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateEventRequestValidator>();

// 5. Health Checks (Проверка за здраве)
builder.Services.AddHealthChecks()
    .AddCheck("Self", () => HealthCheckResult.Healthy());

// 6. Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- PIPELINE (Редът на изпълнение на заявките) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging(); // Логва всяка заявка
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health"); // Ендпойнт за проверка дали работи

app.Run();