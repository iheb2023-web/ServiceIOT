# 🚗 API Parking Intelligent - Documentation

API REST complète pour la gestion d'un parking intelligent avec IoT, développée en ASP.NET Core (.NET 10).

## 📋 Table des matières

- [Caractéristiques](#-caractéristiques)
- [Architecture](#-architecture)
- [Installation](#-installation)
- [Utilisation](#-utilisation)
- [Endpoints disponibles](#-endpoints-disponibles)
- [Tests](#-tests)
- [Documentation](#-documentation)

---

## ✨ Caractéristiques

### Fonctionnalités principales
- ✅ **CRUD complet** des places de parking
- ✅ **Pagination** des résultats
- ✅ **Validation automatique** des données
- ✅ **Gestion d'erreurs globale** avec middleware personnalisé
- ✅ **Health Checks** (basique + personnalisé)
- ✅ **Logging structuré** avec ILogger
- ✅ **Configuration centralisée** via appsettings.json
- ✅ **Documentation OpenAPI** avec Swagger
- ✅ **CORS** activé pour les clients web

### Fonctionnalités avancées
- 🔥 **Middleware de gestion d'erreurs** avec réponses JSON structurées
- 🔥 **Exceptions personnalisées** (`PlaceNotFoundException`, `PlaceAlreadyInStateException`)
- 🔥 **Health Check personnalisé** pour vérifier l'état du repository
- 🔥 **Scopes de logging** pour tracer les requêtes
- 🔥 **Seuil d'alerte** configurable pour le taux d'occupation

---

## 🏗️ Architecture

```
ParkingApi/
├── Controllers/
│   ├── PlaceController.cs       # CRUD des places
│   └── HealthController.cs      # Health checks détaillés
├── Middleware/
│   └── GlobalExceptionMiddleware.cs  # Gestion d'erreurs globale
├── Exceptions/
│   ├── PlaceNotFoundException.cs
│   └── PlaceAlreadyInStateException.cs
├── HealthChecks/
│   └── PlaceRepositoryHealthCheck.cs  # Vérifie l'état du repository
├── Models/
│   ├── ApiResponse.cs           # Réponse standard de l'API
│   ├── CreatePlaceRequest.cs    # DTO pour créer une place
│   ├── UpdatePlaceRequest.cs    # DTO pour modifier une place
│   ├── PagedResult.cs           # Résultat paginé
│   └── ValidationErrorResponse.cs
├── Configuration/
│   └── ParkingSettings.cs       # Configuration du parking
├── Program.cs                   # Point d'entrée + configuration
├── appsettings.json             # Configuration de production
└── appsettings.Development.json # Configuration de développement

ParkingConsole/
├── Models/                      # Entités métier (Place, Capteur, Evenement)
├── Repositories/                # Accès aux données (Pattern Repository)
├── Services/                    # Logique métier (PlaceService)
└── ListeChainee/               # Structure de données personnalisée
```

---

## 🚀 Installation

### Prérequis
- **.NET 10 SDK** ou supérieur
- **Visual Studio 2026** (ou VS Code avec extensions C#)
- **Git** (pour cloner le repository)

### Étapes d'installation

1. **Cloner le repository**
```bash
git clone https://github.com/iheb2023-web/ServiceIOT.git
cd ParkingIoT
```

2. **Restaurer les dépendances**
```bash
dotnet restore
```

3. **Compiler le projet**
```bash
dotnet build
```

4. **Lancer l'API**
```bash
cd ParkingApi
dotnet run
```

L'API sera accessible sur :
- HTTP : `http://localhost:5217`
- HTTPS : `https://localhost:7108`
- Swagger : `http://localhost:5217/swagger`

---

## 🎮 Utilisation

### Configuration

Modifiez `appsettings.json` pour personnaliser la configuration :

```json
{
  "ParkingConfiguration": {
    "NomParking": "Parking Central",
    "NombreEtages": 3,
    "NombrePlacesParEtage": 50,
    "SeuilAlerteOccupation": 90.0
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Démarrer l'application

**Via Visual Studio :**
- Appuyez sur **F5** pour lancer en mode Debug
- Ou **Ctrl+F5** pour lancer sans Debug

**Via la ligne de commande :**
```bash
dotnet run --project ParkingApi/ParkingApi.csproj
```

---

## 📡 Endpoints disponibles

### Places de parking

| Méthode | Endpoint | Description | Auth |
|---------|----------|-------------|------|
| GET | `/api/place` | Liste paginée des places | Non |
| GET | `/api/place/{id}` | Détails d'une place | Non |
| GET | `/api/place/libres` | Places disponibles | Non |
| GET | `/api/place/etage/{etage}` | Places d'un étage | Non |
| GET | `/api/place/resume` | Statistiques du parking | Non |
| GET | `/api/place/config` | Configuration | Non |
| POST | `/api/place` | Créer une place | Non |
| PUT | `/api/place/{id}` | Modifier une place | Non |
| DELETE | `/api/place/{id}` | Supprimer une place | Non |

### Health Checks

| Méthode | Endpoint | Description | Format |
|---------|----------|-------------|--------|
| GET | `/health` | Health check simple | Texte |
| GET | `/api/health` | Health check détaillé | JSON |
| GET | `/api/health/ping` | Liveness probe | JSON |

### Développement (DEV ONLY)

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/place/test-error` | Teste le middleware d'erreurs |

---

## 🧪 Tests

### Fichiers de test disponibles

1. **`ParkingApi.http`** - Tests de base (compatible Visual Studio / Rider / VS Code)
2. **`tests-scenarios.http`** - Scénarios complets (29 tests)
3. **`tests-curl.txt`** - Commandes curl et PowerShell

### Lancer les tests

#### Via Visual Studio
1. Ouvrez `ParkingApi/tests-scenarios.http`
2. Cliquez sur **"Send Request"** au-dessus de chaque test

#### Via PowerShell
```powershell
# Health check
Invoke-RestMethod -Uri "http://localhost:5217/health"

# Liste des places
Invoke-RestMethod -Uri "http://localhost:5217/api/place" | ConvertTo-Json -Depth 10

# Créer une place
$body = @{
    numero = 505
    etage = 5
    description = "Place de test"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5217/api/place" -Method Post -Body $body -ContentType "application/json"
```

#### Via curl
```bash
# Health check
curl http://localhost:5217/health

# Liste des places
curl http://localhost:5217/api/place

# Créer une place
curl -X POST http://localhost:5217/api/place \
  -H "Content-Type: application/json" \
  -d '{"numero": 505, "etage": 5, "description": "Place de test"}'
```

### Scénarios de test

Consultez le guide complet dans **`TESTS-SCENARIOS-GUIDE.md`** qui couvre :
- ✅ Scénarios de succès (3 tests)
- ❌ Erreurs de validation (4 tests)
- 🔍 Erreurs Not Found (3 tests)
- 🔒 Erreurs de logique métier (3 tests)
- 💚 Health Checks (3 tests)
- 📊 Statistiques et résumés (6 tests)
- 🔥 Test d'exception (1 test)
- 🎯 Scénario complet CRUD (6 étapes)

---

## 📚 Documentation

### Guides disponibles

1. **[GUIDE-TESTS.md](GUIDE-TESTS.md)**
   - Comment tester l'API
   - Résolution de problèmes
   - Vérification des logs

2. **[TESTS-SCENARIOS-GUIDE.md](TESTS-SCENARIOS-GUIDE.md)**
   - 29 scénarios de test détaillés
   - Résultats attendus
   - Codes HTTP et leur signification

### Swagger / OpenAPI

L'API expose une documentation interactive via Swagger :

**URL :** `http://localhost:5217/swagger`

Fonctionnalités Swagger :
- 📖 Documentation complète de tous les endpoints
- 🧪 Tests interactifs directement dans le navigateur
- 📋 Schémas JSON des modèles
- 🔍 Filtrage par tags

---

## 🔧 Configuration avancée

### Logging

Niveaux de log disponibles dans `appsettings.json` :

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "ParkingApi": "Debug"
    }
  }
}
```

Niveaux :
- **Trace** : Très détaillé (dev uniquement)
- **Debug** : Informations de débogage
- **Information** : Informations générales
- **Warning** : Avertissements
- **Error** : Erreurs
- **Critical** : Erreurs critiques

### CORS

Par défaut, CORS est configuré pour accepter toutes les origines (développement) :

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

⚠️ **En production**, limitez les origines autorisées :

```csharp
policy.WithOrigins("https://monsite.com")
      .AllowAnyMethod()
      .AllowAnyHeader();
```

### Health Check personnalisé

Le `PlaceRepositoryHealthCheck` vérifie l'état du repository :

- ✅ **Healthy** : Repository accessible et contient des places
- ⚠️ **Degraded** : Repository accessible mais vide
- ❌ **Unhealthy** : Erreur d'accès au repository

```csharp
builder.Services.AddHealthChecks()
    .AddCheck<PlaceRepositoryHealthCheck>(
        "place_repository",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "db" }
    );
```

---

## 🐛 Résolution de problèmes

### L'application ne démarre pas

**Erreur : "Port déjà utilisé"**
```powershell
# Trouver le processus qui utilise le port 5217
Get-NetTCPConnection -LocalPort 5217 | Select-Object OwningProcess
Get-Process -Id <PID>

# Arrêter tous les processus dotnet
Get-Process dotnet | Stop-Process -Force
```

**Erreur : "Fichier verrouillé"**
- Arrêtez l'application avec le bouton Stop (⏹️) dans Visual Studio
- Fermez toutes les fenêtres de terminal

### Health Check retourne "Degraded"

Le repository est vide. Ajoutez des places via l'API ou le code d'initialisation.

### Erreur 404 sur tous les endpoints

- Vérifiez que l'application est démarrée
- Vérifiez l'URL de base (`http://localhost:5217`)
- Consultez les logs dans la console Visual Studio

---

## 🤝 Contribution

Les contributions sont les bienvenues ! Pour contribuer :

1. **Fork** le repository
2. Créez une **branche** pour votre fonctionnalité (`git checkout -b feature/MaNouvelleFonctionnalite`)
3. **Commitez** vos changements (`git commit -m 'Ajout de MaNouvelleFonctionnalite'`)
4. **Pushez** vers la branche (`git push origin feature/MaNouvelleFonctionnalite`)
5. Ouvrez une **Pull Request**

---

## 📜 Licence

Ce projet est développé dans un cadre éducatif (ISET Mahdia - 1ère année IOT).

---

## 👥 Auteurs

- **Équipe de développement** - ISET Mahdia
- **Repository** : [ServiceIOT](https://github.com/iheb2023-web/ServiceIOT)

---

## 🙏 Remerciements

- ASP.NET Core Team pour le framework
- Communauté .NET pour les ressources et tutoriels
- ISET Mahdia pour l'encadrement pédagogique

---

## 📞 Support

Pour toute question ou problème :
- 📖 Consultez d'abord les guides dans le dossier `ParkingApi/`
- 🐛 Ouvrez une issue sur GitHub
- 📧 Contactez l'équipe de développement

---

**Bonne utilisation de l'API Parking Intelligent ! 🚗✨**
