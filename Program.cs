using Carter;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Application.Validators;
using TecnomBoxesApi.Infrastructure.Configuration;
using TecnomBoxesApi.Infrastructure.Services;
using System.Text.Json;
using TecnomBoxesApi.Api.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar JSON para aceptar tanto camelCase como snake_case
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddCarter();
builder.Services.AddMemoryCache();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAppointmentRequestValidator>(ServiceLifetime.Scoped);

builder.Services.AddSingleton<IMemoryRepository, InMemoryRepository>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IWorkshopService, WorkshopService>();

builder.Services.AddTecnomHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tecnom Boxes API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapCarter();

app.Run();