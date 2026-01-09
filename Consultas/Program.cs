using Consultas.Models.Entities;
using Consultas.Repository;
using Consultas.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddDbContext<Alumnos2Context>();
builder.Services.AddScoped<ConsultasService>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));
var app = builder.Build();

app.MapControllers();
app.UseFileServer();
app.Run();

