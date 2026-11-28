using MotoRegister.Application.Services;
using MotoRegister.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Connection string for the database
var connectionString = builder.Configuration.GetConnectionString("MotoRegister")
    ?? throw new InvalidOperationException("Connection string 'MotoRegister' saknas.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddScoped<IManufacturerService, ManufacturerService>();

builder.Services.AddScoped<IModelService, ModelService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
