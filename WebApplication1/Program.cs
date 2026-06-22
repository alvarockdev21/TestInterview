using Microsoft.Extensions.Caching.Memory;
using WebApplication1.Abstraction;
using WebApplication1.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificHeaders", policy =>
    {
        policy.AllowAnyOrigin()// Replace with specific origin or "*" for development
              .AllowAnyMethod() // Covers GET, POST, PUT, DELETE
              .AllowAnyHeader(); // Covers Content-Type, Authorization
    });
});


// Add services to the container.

builder.Logging.AddLog4Net();



builder.Services.AddTransient<IBicycleRepository, BicycleRepository>();

builder.Services.AddControllers();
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

app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Swagger"));

app.UseCors("AllowSpecificHeaders");

app.Run();
