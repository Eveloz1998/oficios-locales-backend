using OficiosLocales.Application.Interfaces;
using OficiosLocales.Application.Services;
using OficiosLocales.Domain.Interfaces;
using OficiosLocales.Infrastructure.Contexts;
using OficiosLocales.Infrastructure.Repositories;
using OficiosLocales.WebAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configuración de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registro del DB Context
builder.Services.AddDbContext<OficiosContext>();

// Registro de Repositorios 
builder.Services.AddScoped<IProfessionalRepository, ProfessionalRepository>();

// Registro de Servicios
builder.Services.AddScoped<IProfessionalService, ProfessionalService>();

// Construcción de la aplicación
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ErrorHandlerMiddleware>();

app.MapControllers();

app.Run();
