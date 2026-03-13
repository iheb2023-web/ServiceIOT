using ParkingConsole.Repositories;
using ParkingConsole.Services;
using ParkingApi.Middleware;
using ParkingApi.Configuration;
using ParkingApi.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// CONFIGURATION
// =============================================

// Lier la section ParkingConfiguration à la classe ParkingSettings
builder.Services.Configure<ParkingSettings>(
    builder.Configuration.GetSection(ParkingSettings.SectionName)
);

// =============================================
// CONFIGURATION DES SERVICES
// =============================================

// Ajouter les contrôleurs
builder.Services.AddControllers();

// Ajouter Swagger pour la documentation de l'API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Ajouter CORS pour permettre les requêtes depuis le navigateur
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Enregistrer les repositories (Singleton = une seule instance partagée)
builder.Services.AddSingleton<IPlaceRepository, PlaceRepository>();
builder.Services.AddSingleton<ICapteurRepository, CapteurRepository>();
builder.Services.AddSingleton<IEvenementRepository, EvenementRepository>();

// Enregistrer les services métier (Scoped = une instance par requête HTTP)
builder.Services.AddScoped<IPlaceService, PlaceService>();

// Ajouter les health checks avec vérifications personnalisées
builder.Services.AddHealthChecks()
    .AddCheck<PlaceRepositoryHealthCheck>(
        "place_repository",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "db" }
    )
    .AddCheck<OccupationRateHealthCheck>(
        "occupation_rate",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "capacity" }
    );

// =============================================
// CONSTRUCTION DE L'APPLICATION
// =============================================
var app = builder.Build();

// =============================================
// CONFIGURATION DU PIPELINE MIDDLEWARE
// =============================================

// Middleware de gestion d'erreurs global (en premier)
app.UseMiddleware<GlobalExceptionMiddleware>();

// Activer Swagger uniquement en développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Activer CORS
app.UseCors();

// Redirection automatique HTTPS
app.UseHttpsRedirection();

// Activer l'autorisation (pour l'instant pas d'authentification)
app.UseAuthorization();

// Mapper les contrôleurs (routes /api/...)
app.MapControllers();

// Mapper le endpoint de health checks
app.MapHealthChecks("/health");

// =============================================
// DÉMARRAGE DE L'APPLICATION
// =============================================
Console.WriteLine("?? API Parking Intelligent démarrée !");
Console.WriteLine("?? Documentation Swagger : https://localhost:7XXX/swagger");
Console.WriteLine("?? Health Check disponible : /health");

app.Run();
