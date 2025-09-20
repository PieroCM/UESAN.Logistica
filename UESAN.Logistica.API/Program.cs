using Microsoft.EntityFrameworkCore;
using UESAN.Logistica.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _config = builder.Configuration; // AQUI ACCEDO AL APPSETTINGS.JSON
var cnx = _config.GetConnectionString("DevConnection"); // VARIABLE DE CONEXION

builder.Services.AddDbContext<LogisticaDbContext>(options => options.UseSqlServer(cnx)); // CARGAR DB CONTEXT QUE TE DIO LA BD 



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
