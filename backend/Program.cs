using Microsoft.EntityFrameworkCore;
using wHomie.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<ContentContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MvcContentContext")));

var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ContentContext>().Database.EnsureCreated();
}

app.MapControllers();
app.Run();
