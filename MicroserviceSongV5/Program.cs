using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Repositories;
using MicroserviceSongV5.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddValidation();

// Cada solicitud recibe su propio contexto y repositorio.
builder.Services.AddDbContext<SongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Song")));
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5"));
}

app.UseHttpsRedirection();
app.MapSongEndpoints();
app.Run();
