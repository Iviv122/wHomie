using Microsoft.EntityFrameworkCore;
using wHomie.Contexts;
using wHomie.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

if (builder.Environment.IsDevelopment())
{

    app.MapOpenApi();
    builder.Services.AddDbContext<TaskContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("MvcTaskContext")));
    builder.Services.AddDbContext<CourseContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("MvcCourseContext")));
}
else
{
    builder.Services.AddDbContext<TaskContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("MvcTaskContextProduction")));
    builder.Services.AddDbContext<CourseContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("MvcCourseContextProduction")));
}

app.UseHttpsRedirection();

app.MapControllers();
app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
