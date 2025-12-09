using microservices.Entities;
using Play.Common.MongoDB;  // Ez kell az AddMongo-hoz
using Play.Common.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. ServiceSettings beolvasása (ez maradhat, ha máshol kell, de a Mongo-hoz nem feltétel)
var serviceSettings = builder.Configuration
    .GetSection(nameof(ServiceSettings))
    .Get<ServiceSettings>();

builder.Services.AddSingleton(serviceSettings);

// 2. Swagger és Controller beállítások
builder.Services.AddControllers(options => 
{
    // Opcionális: Ez segít, hogy az Async metódusokból levágja a rendszer az "Async" végződést a route-okban
    options.SuppressAsyncSuffixInActionNames = false; 
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. A LÉNYEG: A kézi beállítások helyett csak ezt az egy sort használd!
// Ez beállítja a Serializereket (Guid, Date) és létrehozza a kapcsolatot is.
builder.Services.AddMongo()
                .AddMongoRepository<Item>("items");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();