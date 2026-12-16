using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Cada solicitud recibe su propio contexto y repositorio.
builder.Services.AddDbContext<SongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Song")));
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5"));
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
