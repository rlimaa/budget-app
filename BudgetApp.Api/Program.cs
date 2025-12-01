using Serilog;
using Serilog.Formatting.Compact;
using System.Reflection;
using FluentValidation;
using BudgetApp.Application;
using BudgetApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configure database connection string from environment variables
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       Environment.GetEnvironmentVariable("DATABASE_URL") ??
                       "Host=localhost;Database=budgetapp;Username=postgres;Password=postgres";
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
{
    ["ConnectionStrings:DefaultConnection"] = connectionString
});

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new CompactJsonFormatter())
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();

// Add Infrastructure services
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "BudgetApp API", Version = "v1" });
});

// Add MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(BudgetApp.Application.AssemblyReference).Assembly));

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(BudgetApp.Application.AssemblyReference).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add authentication middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Make the Program class public so it can be used by integration tests
public partial class Program { }
