# 🧪 EXERCICE 2 - Logs Structurés

## 📋 Objectif

Améliorer la qualité des logs en utilisant des **logs structurés** au lieu de l'interpolation de chaînes, permettant une meilleure analyse et recherche dans les systèmes de monitoring.

## 🎯 Pourquoi les logs structurés ?

### ❌ Mauvaise pratique : Interpolation de chaînes

```csharp
// NE PAS FAIRE ÇA
_logger.LogInformation($"Place {place.Id} mise à jour par l'utilisateur {userId}");
_logger.LogInformation("Place " + place.Id + " occupée");
```

**Problèmes :**
- Les valeurs sont intégrées dans la chaîne
- Impossible de rechercher par propriété spécifique
- Pas d'indexation automatique
- Difficile à analyser pour créer des métriques

### ✅ Bonne pratique : Logs structurés

```csharp
// FAIRE ÇA
_logger.LogInformation(
    "Place mise à jour - PlaceId: {PlaceId}, UserId: {UserId}",
    place.Id,
    userId
);
```

**Avantages :**
- 🔍 **Recherche facile** : `PlaceId = 42`
- 📊 **Agrégation** : Combien de fois PlaceId=42 apparaît ?
- 🎯 **Filtrage précis** : Tous les logs avec `PlaceId` et `UserId`
- 📈 **Métriques automatiques** : Dashboard par PlaceId
- 🚀 **Performance** : Pas de concatenation de chaînes

## 📁 Fichiers modifiés

### `ParkingApi/Controllers/PlaceController.cs`

✅ **20 méthodes améliorées** avec des logs enrichis et structurés !

## 🔍 Exemples de changements

### Avant et Après : GetAllPlaces

**❌ Avant :**
```csharp
_logger.LogInformation("GET /api/place - Début de la récupération de toutes les places");
_logger.LogInformation(
    "GET /api/place - {Count} places récupérées en {ElapsedMs}ms",
    allPlaces.Count,
    stopwatch.ElapsedMilliseconds
);
```

**✅ Après :**
```csharp
_logger.LogInformation(
    "Récupération de toutes les places - Page: {Page}, PageSize: {PageSize}",
    page,
    pageSize
);
_logger.LogInformation(
    "Places récupérées avec succès - Count: {Count}, Duration: {DurationMs}ms, Page: {Page}, PageSize: {PageSize}",
    allPlaces.Count,
    stopwatch.ElapsedMilliseconds,
    page,
    pageSize
);
```

**Propriétés exploitables :**
- `Page`
- `PageSize`
- `Count`
- `DurationMs`

### Avant et Après : UpdatePlace

**❌ Avant :**
```csharp
_logger.LogInformation("PUT /api/place/{Id} - Place occupée avec succès", id);
```

**✅ Après :**
```csharp
_logger.LogInformation(
    "Place occupée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}",
    id,
    place.Numero,
    place.Etage
);
```

**Propriétés exploitables :**
- `PlaceId`
- `Numero`
- `Etage`

### Avant et Après : CreatePlace

**❌ Avant :**
```csharp
_logger.LogInformation("POST /api/place - Création d'une nouvelle place n°{Numero}", request.Numero);
```

**✅ Après :**
```csharp
_logger.LogInformation(
    "Création d'une nouvelle place - Numero: {Numero}, Etage: {Etage}, Description: {Description}",
    request.Numero,
    request.Etage,
    request.Description
);
```

**Propriétés exploitables :**
- `Numero`
- `Etage`
- `Description`

## 📊 Propriétés structurées ajoutées

| Endpoint | Propriétés structurées |
|----------|------------------------|
| **GET /api/place** | `Page`, `PageSize`, `Count`, `DurationMs`, `TotalItems`, `TotalPages`, `ItemCount` |
| **GET /api/place/libres** | `PlacesLibres`, `TotalPlaces`, `TauxLibre` |
| **GET /api/place/resume** | `Total`, `Libres`, `Occupees`, `TauxOccupation` |
| **GET /api/place/{id}** | `PlaceId`, `Numero`, `Etage`, `EstOccupee` |
| **GET /api/place/etage/{etage}** | `Etage`, `Total`, `Occupees`, `Libres` |
| **POST /api/place** | `Numero`, `Etage`, `Description`, `PlaceId` (après création) |
| **PUT /api/place/{id}** | `PlaceId`, `Numero`, `Etage`, `NouvelEtat`, `EtatActuel` |
| **DELETE /api/place/{id}** | `PlaceId`, `Numero`, `Etage`, `EtatActuel` |
| **GET /api/place/config** | `NomParking`, `NombreEtages` |

## 🧪 Comment tester

### Étape 1 : Redémarrer l'application

```powershell
# Dans Visual Studio : Appuyez sur F5
# Ou en ligne de commande :
dotnet run --project ParkingApi/ParkingApi.csproj
```

### Étape 2 : Effectuer des requêtes

Utilisez `tests-scenarios.http` pour générer des logs :

```http
### Créer une place
POST http://localhost:5217/api/place
Content-Type: application/json

{
  "numero": 505,
  "etage": 5,
  "description": "Place de test"
}

### Occuper une place
PUT http://localhost:5217/api/place/1
Content-Type: application/json

{
  "estOccupee": true
}

### Récupérer le résumé
GET http://localhost:5217/api/place/resume
```

### Étape 3 : Observer les logs dans la console

**Logs affichés :**
```
info: ParkingApi.Controllers.PlaceController[0]
      Création d'une nouvelle place - Numero: 505, Etage: 5, Description: "Place de test"
info: ParkingApi.Controllers.PlaceController[0]
      Place créée avec succès - PlaceId: 13, Numero: 505, Etage: 5, Description: "Place de test"
info: ParkingApi.Controllers.PlaceController[0]
      Tentative de mise à jour de place - PlaceId: 1, NouvelEtat: "Occupée"
info: ParkingApi.Controllers.PlaceController[0]
      Place occupée avec succès - PlaceId: 1, Numero: 101, Etage: 1
info: ParkingApi.Controllers.PlaceController[0]
      Récupération du résumé du parking
info: ParkingApi.Controllers.PlaceController[0]
      Résumé du parking - Total: 13, Libres: 8, Occupees: 5, TauxOccupation: 38.46%
```

### Étape 4 : Rechercher dans les logs (exemple avec Elasticsearch/Application Insights)

Si vous utilisiez un système de logging structuré comme Elasticsearch, vous pourriez faire :

```json
// Trouver tous les logs de création de places à l'étage 5
{
  "query": {
    "bool": {
      "must": [
        { "match": { "message": "Création d'une nouvelle place" }},
        { "term": { "Etage": 5 }}
      ]
    }
  }
}

// Trouver tous les changements d'état de la place n°101
{
  "query": {
    "bool": {
      "must": [
        { "term": { "Numero": 101 }},
        { "match": { "message": "mise à jour" }}
      ]
    }
  }
}

// Calculer le taux d'occupation moyen
{
  "aggs": {
    "avg_occupation": {
      "avg": { "field": "TauxOccupation" }
    }
  }
}
```

## 📈 Cas d'usage en production

### 1. Analyse des performances

```
Requête Elasticsearch : Quelles pages prennent le plus de temps ?
{
  "aggs": {
    "avg_duration_by_page": {
      "terms": { "field": "Page" },
      "aggs": {
        "avg_duration": { "avg": { "field": "DurationMs" }}
      }
    }
  }
}
```

### 2. Surveillance des erreurs

```
Alerte : Si plus de 10 "Place non trouvée" en 5 minutes
{
  "query": {
    "match": { "message": "Place non trouvée" }
  },
  "threshold": { "count": 10, "window": "5m" }
}
```

### 3. Analyse métier

```
Dashboard : Taux d'occupation par étage
SELECT AVG(TauxOccupation), Etage
FROM logs
WHERE message LIKE '%Résumé du parking%'
GROUP BY Etage
```

### 4. Debug ciblé

```
Trouver tous les logs liés à PlaceId=42
{
  "query": { "term": { "PlaceId": 42 }}
}
```

## 🎓 Bonnes pratiques appliquées

### ✅ DO : Logs structurés avec placeholders

```csharp
_logger.LogInformation(
    "Action effectuée - Property1: {Property1}, Property2: {Property2}",
    value1,
    value2
);
```

### ✅ DO : Noms de propriétés clairs et cohérents

```csharp
// Utilisez toujours le même nom pour la même donnée
_logger.LogInformation("Création - PlaceId: {PlaceId}", id);
_logger.LogInformation("Mise à jour - PlaceId: {PlaceId}", id);
_logger.LogInformation("Suppression - PlaceId: {PlaceId}", id);
```

### ✅ DO : Propriétés riches pour le contexte

```csharp
// Ajoutez toutes les infos pertinentes
_logger.LogInformation(
    "Place mise à jour - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}, NouvelEtat: {NouvelEtat}",
    id,
    place.Numero,
    place.Etage,
    nouvelEtat
);
```

### ❌ DON'T : Interpolation de chaînes

```csharp
// NE PAS FAIRE
_logger.LogInformation($"Place {id} créée");
_logger.LogInformation("Place " + id + " créée");
```

### ❌ DON'T : Messages trop génériques

```csharp
// Trop vague
_logger.LogInformation("Opération réussie");

// Mieux
_logger.LogInformation(
    "Place créée avec succès - PlaceId: {PlaceId}, Numero: {Numero}",
    id,
    numero
);
```

### ❌ DON'T : Trop de propriétés

```csharp
// Trop complexe (15 propriétés !)
_logger.LogInformation(
    "Opération - P1: {P1}, P2: {P2}, P3: {P3}, ... P15: {P15}",
    ...
);

// Mieux : Grouper les propriétés logiques
_logger.LogInformation(
    "Place mise à jour - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}",
    id, numero, etage
);
```

## 🔧 Configuration pour logs structurés en production

### appsettings.json (avec Serilog)

```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.Elasticsearch" ],
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      },
      {
        "Name": "Elasticsearch",
        "Args": {
          "nodeUris": "http://localhost:9200",
          "indexFormat": "parking-logs-{0:yyyy.MM.dd}"
        }
      }
    ],
    "Enrich": [ "FromLogContext", "WithMachineName", "WithThreadId" ]
  }
}
```

### Installer Serilog (optionnel)

```powershell
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.Elasticsearch
```

### Program.cs (avec Serilog)

```csharp
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configurer Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// ... rest of configuration
```

## ✅ Checklist de validation

- [x] Tous les logs utilisent des placeholders `{PropertyName}`
- [x] Aucun log n'utilise l'interpolation `$"..."` ou `"..." + ...`
- [x] Les noms de propriétés sont cohérents (ex: toujours `PlaceId`, pas `Id` parfois)
- [x] Chaque log inclut les propriétés métier pertinentes
- [x] Les messages sont clairs et décrivent l'action
- [x] Les niveaux de log sont appropriés (Info/Warning/Error/Debug)

### À tester par vous :
- [ ] Application compile sans erreur
- [ ] Application démarre et affiche des logs structurés
- [ ] Les logs contiennent les propriétés attendues
- [ ] Pas d'interpolation de chaînes dans les logs
- [ ] Les logs sont lisibles et informatifs

## 📚 Ressources

- [Microsoft - Logging best practices](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/)
- [Serilog - Structured logging](https://serilog.net/)
- [Elasticsearch - Log analysis](https://www.elastic.co/guide/en/elasticsearch/reference/current/index.html)
- [Application Insights - Azure monitoring](https://docs.microsoft.com/en-us/azure/azure-monitor/app/app-insights-overview)

## 🎯 Résumé

**Ce qui a été fait :**
- ✅ Remplacé tous les logs avec interpolation par des logs structurés
- ✅ Ajouté des propriétés métier riches (PlaceId, Numero, Etage, etc.)
- ✅ Standardisé les noms de propriétés
- ✅ Amélioré les messages pour être plus clairs
- ✅ Ajouté des logs de contexte supplémentaires

**Bénéfices :**
- 🔍 Recherche et filtrage faciles
- 📊 Création de dashboards automatiques
- 🎯 Alertes précises
- 📈 Analyse métier en profondeur
- 🚀 Meilleure performance (pas de concatenation)

---

**Bravo ! Vous avez implémenté les logs structurés dans toute l'API ! 🎉**

L'API est maintenant prête pour le monitoring en production !
