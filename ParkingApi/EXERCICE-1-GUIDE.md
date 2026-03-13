# 🧪 EXERCICE 1 - Health Check du Taux d'Occupation

## 📋 Objectif

Créer un health check personnalisé qui surveille le taux d'occupation du parking et retourne différents statuts selon le niveau de remplissage.

## 🎯 Critères de succès

Le health check doit retourner :
- ✅ **Healthy** si le taux d'occupation est **< 80%**
- ⚠️ **Degraded** si le taux est **entre 80% et 95%**
- 🚨 **Unhealthy** si le taux est **≥ 95%**

## 📁 Fichiers créés

### 1. `ParkingApi/HealthChecks/OccupationRateHealthCheck.cs`

```csharp
public class OccupationRateHealthCheck : IHealthCheck
{
    // Seuils de surveillance
    private const double SEUIL_HEALTHY = 80.0;
    private const double SEUIL_DEGRADED = 95.0;
    
    public Task<HealthCheckResult> CheckHealthAsync(...)
    {
        double tauxOccupation = _placeService.ObtenirTauxOccupation();
        
        if (tauxOccupation < 80.0)
            return Healthy;
        else if (tauxOccupation < 95.0)
            return Degraded;
        else
            return Unhealthy;
    }
}
```

### 2. Enregistrement dans `Program.cs`

```csharp
builder.Services.AddHealthChecks()
    .AddCheck<PlaceRepositoryHealthCheck>(...)
    .AddCheck<OccupationRateHealthCheck>(
        "occupation_rate",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "capacity" }
    );
```

## 🧪 Comment tester

### Étape 1 : Redémarrer l'application

```powershell
# Arrêter l'application en cours
Stop-Process -Name "ParkingApi" -Force -ErrorAction SilentlyContinue

# Relancer
dotnet run --project ParkingApi/ParkingApi.csproj
```

Ou simplement appuyez sur **F5** dans Visual Studio.

### Étape 2 : Tester le health check détaillé

**Via le navigateur :**
```
http://localhost:5217/api/health
```

**Via PowerShell :**
```powershell
Invoke-RestMethod -Uri "http://localhost:5217/api/health" -Method Get | ConvertTo-Json -Depth 10
```

**Via le fichier .http :**
Ouvrez `tests-scenarios.http` et exécutez :
```http
### 15. Health check détaillé
GET {{baseUrl}}/api/health
```

### Étape 3 : Interpréter le résultat

#### Résultat attendu avec taux < 80% (Healthy)

```json
{
  "success": true,
  "message": "API en bonne santé",
  "data": {
    "status": "Healthy",
    "checks": [
      {
        "name": "place_repository",
        "status": "Healthy",
        "description": "12 places disponibles"
      },
      {
        "name": "occupation_rate",
        "status": "Healthy",
        "description": "Taux d'occupation optimal : 33.3% (4/12)",
        "data": {
          "taux_occupation": 33.3,
          "places_occupees": 4,
          "places_total": 12,
          "places_libres": 8,
          "seuil_healthy": 80.0,
          "seuil_degraded": 95.0
        }
      }
    ]
  }
}
```

#### Résultat avec taux entre 80% et 95% (Degraded)

```json
{
  "success": true,
  "message": "API en bonne santé",
  "data": {
    "status": "Healthy",
    "checks": [
      {
        "name": "occupation_rate",
        "status": "Degraded",
        "description": "⚠️ Taux d'occupation élevé : 85.0% (10/12) - Seuil critique approché",
        "data": {
          "taux_occupation": 85.0,
          "places_occupees": 10,
          "places_total": 12,
          "places_libres": 2
        }
      }
    ]
  }
}
```

#### Résultat avec taux ≥ 95% (Unhealthy)

```json
{
  "success": false,
  "message": "API dégradée ou non disponible",
  "data": {
    "status": "Unhealthy",
    "checks": [
      {
        "name": "occupation_rate",
        "status": "Unhealthy",
        "description": "🚨 ALERTE : Parking saturé ! Taux d'occupation critique : 100.0% (12/12)",
        "data": {
          "taux_occupation": 100.0,
          "places_occupees": 12,
          "places_total": 12,
          "places_libres": 0
        }
      }
    ]
  }
}
```

## 🎮 Scénarios de test

### Scénario 1 : Tester avec taux faible (Healthy)

1. **Libérer plusieurs places** pour obtenir un taux < 80%

```http
PUT {{baseUrl}}/api/place/1
Content-Type: application/json

{
  "estOccupee": false
}
```

2. **Vérifier le health check**
```http
GET {{baseUrl}}/api/health
```

**Résultat attendu :** Status `Healthy` pour `occupation_rate`

### Scénario 2 : Tester avec taux moyen (Degraded)

1. **Occuper des places** pour atteindre 80-95%

Calculer combien de places occuper :
- Si total = 12 places
- Pour 85% : Occuper 10 ou 11 places

```http
# Occuper la place 1
PUT {{baseUrl}}/api/place/1
Content-Type: application/json
{ "estOccupee": true }

# Occuper la place 2
PUT {{baseUrl}}/api/place/2
Content-Type: application/json
{ "estOccupee": true }

# ... répéter jusqu'à 10-11 places occupées
```

2. **Vérifier le health check**
```http
GET {{baseUrl}}/api/health
```

**Résultat attendu :** Status `Degraded` pour `occupation_rate`

### Scénario 3 : Tester avec taux critique (Unhealthy)

1. **Occuper toutes les places** (ou ≥ 95%)

```http
# Script PowerShell pour occuper toutes les places
1..12 | ForEach-Object {
    $body = @{ estOccupee = $true } | ConvertTo-Json
    Invoke-RestMethod -Uri "http://localhost:5217/api/place/$_" `
        -Method Put -Body $body -ContentType "application/json"
}
```

2. **Vérifier le health check**
```http
GET {{baseUrl}}/api/health
```

**Résultat attendu :** 
- Status `Unhealthy` pour `occupation_rate`
- HTTP 503 Service Unavailable (car un check est Unhealthy)

## 📊 Tableau de test

| Taux d'occupation | Places occupées (sur 12) | Statut attendu | Description |
|-------------------|-------------------------|----------------|-------------|
| 0% | 0 | Healthy | Parking vide |
| 25% | 3 | Healthy | Occupation normale |
| 50% | 6 | Healthy | Demi-plein |
| 75% | 9 | Healthy | Bon remplissage |
| 80% | 10 | Degraded | ⚠️ Seuil d'alerte atteint |
| 85% | 10 | Degraded | ⚠️ Occupation élevée |
| 90% | 11 | Degraded | ⚠️ Presque plein |
| 95% | 12 | Unhealthy | 🚨 Seuil critique |
| 100% | 12 | Unhealthy | 🚨 Parking saturé |

## 🔍 Vérification dans les logs

Lors du health check, vous verrez dans les logs :

**Healthy :**
```
info: ParkingApi.HealthChecks.OccupationRateHealthCheck[0]
      Health check occupation : Healthy - Taux à 33.3% (4/12)
```

**Degraded :**
```
warn: ParkingApi.HealthChecks.OccupationRateHealthCheck[0]
      Health check occupation : Degraded - Taux à 85.0% (10/12)
```

**Unhealthy :**
```
fail: ParkingApi.HealthChecks.OccupationRateHealthCheck[0]
      Health check occupation : Unhealthy - Taux à 100.0% (12/12)
```

## 📝 Script PowerShell complet de test

```powershell
# ==========================================
# Script de test du Health Check d'occupation
# ==========================================

$baseUrl = "http://localhost:5217"

Write-Host "🧪 Test du Health Check d'Occupation" -ForegroundColor Cyan
Write-Host ""

# Fonction pour afficher le health check
function Test-HealthCheck {
    Write-Host "📊 Vérification du health check..." -ForegroundColor Yellow
    $health = Invoke-RestMethod -Uri "$baseUrl/api/health" -Method Get
    
    $occupationCheck = $health.data.checks | Where-Object { $_.name -eq "occupation_rate" }
    
    Write-Host "Status: $($occupationCheck.status)" -ForegroundColor $(
        switch ($occupationCheck.status) {
            "Healthy" { "Green" }
            "Degraded" { "Yellow" }
            "Unhealthy" { "Red" }
        }
    )
    Write-Host "Description: $($occupationCheck.description)"
    Write-Host "Taux: $($occupationCheck.data.taux_occupation)%"
    Write-Host "Places occupées: $($occupationCheck.data.places_occupees)/$($occupationCheck.data.places_total)"
    Write-Host ""
}

# Test 1 : Libérer toutes les places (Healthy)
Write-Host "Test 1 : Libérer toutes les places" -ForegroundColor Cyan
1..12 | ForEach-Object {
    $body = @{ estOccupee = $false } | ConvertTo-Json
    Invoke-RestMethod -Uri "$baseUrl/api/place/$_" `
        -Method Put -Body $body -ContentType "application/json" | Out-Null
}
Test-HealthCheck

# Test 2 : Occuper 85% (Degraded)
Write-Host "Test 2 : Occuper 10 places (85%)" -ForegroundColor Cyan
1..10 | ForEach-Object {
    $body = @{ estOccupee = $true } | ConvertTo-Json
    Invoke-RestMethod -Uri "$baseUrl/api/place/$_" `
        -Method Put -Body $body -ContentType "application/json" | Out-Null
}
Test-HealthCheck

# Test 3 : Occuper 100% (Unhealthy)
Write-Host "Test 3 : Occuper toutes les places (100%)" -ForegroundColor Cyan
11..12 | ForEach-Object {
    $body = @{ estOccupee = $true } | ConvertTo-Json
    Invoke-RestMethod -Uri "$baseUrl/api/place/$_" `
        -Method Put -Body $body -ContentType "application/json" | Out-Null
}
Test-HealthCheck

Write-Host "✅ Tests terminés !" -ForegroundColor Green
```

## ✅ Critères de validation

- [ ] Le health check compile sans erreur
- [ ] L'application démarre sans erreur
- [ ] `/api/health` retourne les deux checks (place_repository + occupation_rate)
- [ ] Avec taux < 80% : occupation_rate est Healthy
- [ ] Avec taux 80-95% : occupation_rate est Degraded
- [ ] Avec taux ≥ 95% : occupation_rate est Unhealthy
- [ ] Les données (taux, places occupées, etc.) sont présentes
- [ ] Les logs affichent les bons niveaux (Info/Warning/Error)

## 🎓 Points clés à retenir

1. **Health Checks personnalisés** permettent de surveiller des métriques métier
2. **Trois niveaux de statut** : Healthy, Degraded, Unhealthy
3. **Tags** permettent de filtrer les checks (ready, capacity, db, etc.)
4. **Données supplémentaires** enrichissent le diagnostic
5. **Logging** aide à tracer l'historique des statuts

## 🚀 Aller plus loin

Améliorations possibles :
- Rendre les seuils configurables via `appsettings.json`
- Ajouter un health check par étage
- Envoyer des notifications (email, Slack) si Unhealthy
- Historiser les changements de statut
- Créer un dashboard de monitoring

---

**Bravo ! Vous avez créé un health check avancé pour surveiller le taux d'occupation ! 🎉**
