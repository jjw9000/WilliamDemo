using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;
using ParkingGarage.Infrastructure.Data;
using ParkingGarage.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=ParkingGarage;User=root;Password=password";

builder.Services.AddDbContext<ParkingGarageDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<ISpotRepository, SpotRepository>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ISpotService, SpotService>();
builder.Services.AddScoped<ICarService, CarService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();