using MowlamBackend.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Mowlam Backend API",
        Version = "v1",
        Description = "Backend API for Mowlam application with user authentication and management",
        Contact = new OpenApiContact
        {
            Name = "Mowlam Team"
        }
    });
});

// Register UserService as singleton
builder.Services.AddSingleton<UserService>();

// Configure CORS - Allow all origins for API access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mowlam Backend API v1");
    c.RoutePrefix = "swagger"; // Swagger UI at /swagger
});

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Redirect root to Swagger
app.MapGet("/", () => Results.Redirect("/swagger/index.html"));

app.Run();


