using ParkingConsole.Repositories;
using ParkingConsole.Services;
using ParkingApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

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

// =============================================
// CONSTRUCTION DE L'APPLICATION
// =============================================
var app = builder.Build();

// =============================================
// CONFIGURATION DU PIPELINE MIDDLEWARE
// =============================================

// Activer Swagger uniquement en développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware de gestion globale des erreurs (DOIT être avant les autres middlewares)
app.UseMiddleware<ErrorHandlingMiddleware>();

// Activer CORS
app.UseCors();

// Redirection automatique HTTPS
app.UseHttpsRedirection();

// Activer l'autorisation (pour l'instant pas d'authentification)
app.UseAuthorization();

// Mapper les contrôleurs (routes /api/...)
app.MapControllers();

// =============================================
// DÉMARRAGE DE L'APPLICATION
// =============================================
Console.WriteLine("?? API Parking Intelligent démarrée !");
Console.WriteLine("?? Documentation Swagger : https://localhost:7XXX/swagger");

app.Run();
