using Microsoft.EntityFrameworkCore;
using MottuChallenge.API.Middleware;
using MottuChallenge.Application.Features.Motorcycles.Commands.CreateMotorcycle;
using MottuChallenge.Domain.Interfaces;
using MottuChallenge.Infrastructure.Data;
using MottuChallenge.Infrastructure.Messaging;
using MottuChallenge.Infrastructure.Repositories;
using MottuChallenge.Infrastructure.Storage;
using Serilog;
using Serilog.Formatting.Compact;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithProcessId()
    .Enrich.WithEnvironmentName()
    .WriteTo.Console(new CompactJsonFormatter())
    .WriteTo.File(new CompactJsonFormatter(), "logs/mottu-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    Log.Information("Starting Mottu Challenge API");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });

    // Add Entity Framework
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Add MediatR
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateMotorcycleCommand).Assembly));

    // Add repositories
    builder.Services.AddScoped<IMotorcycleRepository, MotorcycleRepository>();
    builder.Services.AddScoped<IDeliveryDriverRepository, DeliveryDriverRepository>();
    builder.Services.AddScoped<IRentalRepository, RentalRepository>();

    // Add services
    builder.Services.AddScoped<IEventPublisher, RabbitMqEventPublisher>();
    builder.Services.AddScoped<IStorageService, LocalStorageService>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors();
    
    // Add request logging middleware
    app.UseRequestLogging();
    
    app.UseAuthorization();
    app.MapControllers();

    // Ensure database is created
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        Log.Information("Database ensured created");
    }

    //app.Run("http://0.0.0.0:5000");
    Log.Information("Mottu Challenge API started successfully");
    app.Run();

}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
