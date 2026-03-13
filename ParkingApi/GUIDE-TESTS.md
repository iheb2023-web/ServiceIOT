# 🧪 GUIDE DE TEST - Health Checks & Middleware

## ✅ Étapes pour tester votre API

### 1. Redémarrer l'application
Dans Visual Studio :
- Appuyez sur **F5** ou cliquez sur le bouton ▶️ (Démarrer)
- Attendez que la console affiche :
  ```
  🚗 API Parking Intelligent démarrée !
  📚 Documentation Swagger : https://localhost:7XXX/swagger
  💚 Health Check disponible : /health
  ```

### 2. Tester les Health Checks

#### A. Health Check Simple (`/health`)
**Via le navigateur :**
Ouvrez : `http://localhost:5217/health`
**Résultat attendu :** `Healthy`

#### B. Health Check Détaillé (`/api/health`)
**Via le navigateur :**
Ouvrez : `http://localhost:5217/api/health`

**Résultat attendu (JSON) :**
```json
{
  "success": true,
  "message": "API en bonne santé",
  "data": {
    "status": "Healthy",
    "duration": 5.2345,
    "checks": [
      {
        "name": "place_repository",
        "status": "Healthy",
        "description": "12 places disponibles",
        "duration": 2.1234,
        "exception": null,
        "data": {}
      }
    ],
    "timestamp": "2026-03-04T23:30:00.000Z"
  }
}
```

#### C. Ping (`/api/health/ping`)
**Via le navigateur :**
Ouvrez : `http://localhost:5217/api/health/ping`

**Résultat attendu :**
```json
{
  "success": true,
  "message": "API opérationnelle",
  "data": {
    "message": "pong",
    "timestamp": "2026-03-04T23:30:00.000Z"
  }
}
```

#### Via ParkingApi.http
1. Ouvrez le fichier `ParkingApi/ParkingApi.http`
2. Trouvez la section "HEALTH CHECKS - Surveillance de l'API"
3. Testez les trois endpoints :
   - `GET {{baseUrl}}/health` - Health check simple
   - `GET {{baseUrl}}/api/health` - Health check détaillé
   - `GET {{baseUrl}}/api/health/ping` - Liveness check

### 3. Tester le Middleware d'erreurs

#### Via ParkingApi.http
1. Trouvez la section "TEST MIDDLEWARE - Déclencher une exception"
2. Cliquez sur **"Send Request"** au-dessus de :
   ```
   ### TEST - Déclencher une exception volontaire (HTTP 500)
   GET {{baseUrl}}/api/place/test-error
   ```

#### Résultat attendu (HTTP 500) :
```json
{
  "success": false,
  "message": "Ceci est une exception de test !",
  "errors": ["InvalidOperationException"],
  "timestamp": "2026-03-04T23:00:00.000Z",
  "details": "Ceci est une exception de test !",
  "stackTrace": "   at ParkingApi.Controllers.PlaceController.TestError()..."
}
```

### 4. Tester les autres endpoints

#### GET toutes les places
```
GET {{baseUrl}}/api/place
```

#### GET résumé du parking
```
GET {{baseUrl}}/api/place/resume
```

#### GET configuration
```
GET {{baseUrl}}/api/place/config
```

## 🔍 Vérification des logs

Dans Visual Studio, ouvrez la fenêtre **Output** (Ctrl+Alt+O) et sélectionnez :
- Source : **"Show output from: Debug"**
- Vous verrez les logs structurés de votre API

### Logs attendus pour /health :
```
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'Health checks'
dbug: Microsoft.Extensions.Diagnostics.HealthChecks.DefaultHealthCheckService[100]
      Running health checks
dbug: Microsoft.Extensions.Diagnostics.HealthChecks.DefaultHealthCheckService[101]
      Health check processing with combined status Healthy completed after 1.79ms
```

### Logs attendus pour /api/place/test-error :
```
fail: ParkingApi.Middleware.GlobalExceptionMiddleware[0]
      Une exception non gérée s'est produite : Ceci est une exception de test !
```

## 🚨 Résolution de problèmes

### Si vous obtenez une erreur 404
- L'application n'a pas démarré ou a crashé
- Vérifiez la console Visual Studio pour les erreurs
- Redémarrez avec F5

### Si le port est déjà utilisé
```powershell
# Trouver le processus qui utilise le port 5217
Get-Process -Id (Get-NetTCPConnection -LocalPort 5217).OwningProcess

# Arrêter tous les processus dotnet
Get-Process dotnet | Stop-Process -Force
```

### Si vous obtenez une erreur de certificat HTTPS
- Utilisez `http://localhost:5217` au lieu de `https://`
- Ou acceptez le certificat auto-signé dans votre navigateur

## 📊 Endpoints disponibles

| Méthode | Endpoint | Description | Status |
|---------|----------|-------------|--------|
| GET | `/health` | Health check simple | ✅ |
| GET | `/api/health` | Health check détaillé | ✅ Nouveau |
| GET | `/api/health/ping` | Liveness check (ping) | ✅ Nouveau |
| GET | `/api/place` | Toutes les places (avec pagination) | ✅ |
| GET | `/api/place/{id}` | Place par ID | ✅ |
| GET | `/api/place/libres` | Places libres | ✅ |
| GET | `/api/place/etage/{etage}` | Places par étage | ✅ |
| GET | `/api/place/resume` | Résumé du parking | ✅ |
| GET | `/api/place/config` | Configuration | ✅ |
| GET | `/api/place/test-error` | Test exception | ✅ |
| POST | `/api/place` | Créer une place | ✅ |
| PUT | `/api/place/{id}` | Modifier une place | ✅ |
| DELETE | `/api/place/{id}` | Supprimer une place | ✅ |

## 🎯 Checklist de validation

- [ ] Application démarre sans erreur (F5)
- [ ] `/health` retourne "Healthy" (HTTP 200)
- [ ] `/api/health` retourne un rapport détaillé avec le check "place_repository"
- [ ] `/api/health/ping` retourne "pong"
- [ ] `/api/place/test-error` retourne une erreur structurée (HTTP 500)
- [ ] Les logs affichent les informations correctes
- [ ] `/api/place` retourne la liste des places
- [ ] `/api/place/resume` retourne les statistiques
- [ ] Swagger fonctionne (http://localhost:5217/swagger)

## ✨ Fonctionnalités implémentées

### ✅ Health Checks (Basique + Personnalisé)
- **`/health`** : Endpoint simple pour Kubernetes, Docker, etc.
- **`/api/health`** : Rapport détaillé avec durée et statut de chaque check
- **`/api/health/ping`** : Liveness probe (vérifie que l'API répond)
- **PlaceRepositoryHealthCheck** : Vérifie que le repository fonctionne
  - ✅ **Healthy** : Places disponibles
  - ⚠️ **Degraded** : Repository vide
  - ❌ **Unhealthy** : Erreur d'accès au repository

### ✅ Middleware de gestion d'erreurs global
- Capture toutes les exceptions non gérées
- Retourne des réponses JSON structurées
- Adapte le code HTTP selon le type d'exception
- Affiche les détails uniquement en développement

### ✅ Exceptions personnalisées
- `PlaceNotFoundException` → HTTP 404
- `PlaceAlreadyInStateException` → HTTP 400
- `ArgumentException` → HTTP 400
- Autres → HTTP 500

## 🔍 Comprendre les statuts du Health Check

| Statut | Signification | HTTP Code |
|--------|---------------|-----------|
| **Healthy** | Tout fonctionne correctement | 200 OK |
| **Degraded** | Fonctionne mais avec des problèmes (ex: repo vide) | 200 OK |
| **Unhealthy** | Ne fonctionne pas | 503 Service Unavailable |

## 📝 Exemples de tests PowerShell

```powershell
# Health check simple
Invoke-RestMethod -Uri "http://localhost:5217/health"

# Health check détaillé avec formatage JSON
Invoke-RestMethod -Uri "http://localhost:5217/api/health" | ConvertTo-Json -Depth 10

# Ping
Invoke-RestMethod -Uri "http://localhost:5217/api/health/ping"

# Tester l'exception
try {
    Invoke-RestMethod -Uri "http://localhost:5217/api/place/test-error"
} catch {
    $_.ErrorDetails.Message | ConvertFrom-Json | ConvertTo-Json -Depth 10
}
```

Bon test ! 🎉

