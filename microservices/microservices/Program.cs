using microservices.Entities;
using Play.Common.MongoDB;
using Play.Common.Settings;
using Play.Common.MassTransit; // Ez fontos az új metódushoz
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SZOLGÁLTATÁSOK REGISZTRÁLÁSA ---

// ServiceSettings beolvasása
var serviceSettings = builder.Configuration
    .GetSection(nameof(ServiceSettings))
    .Get<ServiceSettings>();

builder.Services.AddSingleton(serviceSettings);

// MongoDB és MassTransit beállítása (Play.Common-ból)
// Figyeld meg: Nincs pontosvessző az AddMongoRepository után, így láncolhatjuk!
builder.Services.AddMongo()
                .AddMongoRepository<Item>("items")
                .AddMassTransitWithRabbitMq(); // Ez helyettesíti a régi hosszú blokkot

// Controller és Swagger beállítások
builder.Services.AddControllers(options => 
{
    options.SuppressAsyncSuffixInActionNames = false; 
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- 2. AZ ALKALMAZÁS FELÉPÍTÉSE ---
var app = builder.Build();

// --- 3. MIDDLEWARE ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();