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

builder.Services.AddCarter();

var app = builder.Build();

app.MapCarter();

app.Run();