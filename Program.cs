using MedicinaFamilieMetrici.Data;
using MedicinaFamilieMetrici.Repositories;
using MedicinaFamilieMetrici.Services;
using Microsoft.EntityFrameworkCore;
using MedicinaFamilieMetrici.Middleware;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=medic.db"));

// DI registrations
builder.Services.AddScoped<IPacientRepository, PacientRepository>();
builder.Services.AddScoped<IPacientService, PacientService>();
builder.Services.AddHostedService<OutboxPublisherHostedService>();

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

// Seed database (applies migrations and inserts sample data)
SeedData.EnsureSeedData(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapGet("/api/v1/pacienti/ping", () => Results.Ok(new { ok = true }));

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();