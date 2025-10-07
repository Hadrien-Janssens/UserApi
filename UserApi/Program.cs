using Microsoft.EntityFrameworkCore;
using UserApi.Database;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add Serilog 
builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/api.log", rollingInterval: RollingInterval.Day)
);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// DbContext SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Database/database.db"));

var app = builder.Build();

//make seeders with command "dotnet -- --seed"
if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    Console.WriteLine("🌱 Seeding the database...");
    await DatabaseSeeder.Seed(dbContext, CancellationToken.None);
    Console.WriteLine("✅ Database seeded successfully!");
    return;
}    


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
