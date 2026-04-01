using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Infrastructure.Adapters;
using FinanceTracker.Api.Infrastructure.Data;
using FinanceTracker.Api.Infrastructure.Repositories;
using FinanceTracker.Api.Services;
using FinanceTracker.Api.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.AllowAnyOrigin()   // Allow all origins in development
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("FinanceTrackerDb"));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

builder.Services.AddScoped<INotificationAdapter, EmailNotificationAdapter>();

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<BudgetService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    if (!context.Users.Any())
    {
        context.Users.Add(new User { Name = "Admin User", Email = "admin@example.com" });
        context.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Finance Tracker API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

// HttpsRedirection disabled for local development to prevent CORS redirect issues
// app.UseHttpsRedirection();
app.UseRouting();           // Must come before UseCors
app.UseCors("AllowAngular"); // Named policy — applied before endpoint execution
app.UseAuthorization();
app.MapControllers();

app.Run();
