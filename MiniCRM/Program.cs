using Microsoft.EntityFrameworkCore;
using MiniCRM.Data;

var builder = WebApplication.CreateBuilder(args); // Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build(); 

// Настройка пайплайна HTTP-запросов

if (app.Environment.IsDevelopment())
{ 
    app.UseSwagger();
    app.UseSwaggerUI(); 
} 

app.UseHttpsRedirection(); 
app.UseAuthorization(); 
app.MapControllers();

// миграции и исходные данные

using (var scope = app.Services.CreateScope()) 
{ 
    var services = scope.ServiceProvider;
    try 
    { 
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
    } 
    catch (Exception ex) 
    { 
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "При переносе базы данных произошла ошибка.");
    }
} app.Run();