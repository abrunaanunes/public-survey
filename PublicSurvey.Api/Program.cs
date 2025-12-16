using Microsoft.EntityFrameworkCore;
using PublicSurvey.Application.Services;
using PublicSurvey.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração de CORS para permitir requisições do frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5091",
                "https://localhost:7257",
                "http://localhost:5000",
                "https://localhost:5001"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default");
    opt.UseSqlite(cs);
});

builder.Services.AddScoped<ISurveyService, SurveyService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Habilitar CORS
app.UseCors("AllowWebApp");

app.MapControllers();

app.Run();

// Classe parcial para permitir testes
public partial class Program { }
