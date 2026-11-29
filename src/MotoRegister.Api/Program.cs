using MotoRegister.Api.ExceptionHandling;
using MotoRegister.Application.Services;
using MotoRegister.Infrastructure;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Connection string for the database
var connectionString = builder.Configuration.GetConnectionString("MotoRegister")
    ?? throw new InvalidOperationException("Connection string 'MotoRegister' saknas.");

// Register infrastructure services
builder.Services.AddInfrastructure(connectionString);

// Register application services
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IModelService, ModelService>();
builder.Services.AddScoped<IVariantService, VariantService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add exception handling middleware
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Configure CORS
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
