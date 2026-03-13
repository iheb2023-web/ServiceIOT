# 🧪 GUIDE DE TEST - SCÉNARIOS D'ERREUR

Ce guide explique tous les scénarios de test disponibles dans le fichier `tests-scenarios.http`.

## 📋 Table des matières
1. [Scénarios de succès](#scénarios-de-succès)
2. [Scénarios d'erreur - Validation](#scénarios-derreur---validation)
3. [Scénarios d'erreur - Not Found](#scénarios-derreur---not-found)
4. [Scénarios d'erreur - Logique métier](#scénarios-derreur---logique-métier)
5. [Health Checks](#health-checks)
6. [Scénario complet](#scénario-complet)

---

## ✅ Scénarios de succès

### Test 1 : GET toutes les places
```http
GET /api/place
```
**Résultat attendu :** HTTP 200 + Liste paginée des places

### Test 2 : GET une place existante
```http
GET /api/place/1
```
**Résultat attendu :** HTTP 200 + Détails de la place

### Test 3 : PUT mettre à jour une place
```http
PUT /api/place/1
{ "estOccupee": true }
```
**Résultat attendu :** HTTP 200 + Place mise à jour

---

## ❌ Scénarios d'erreur - Validation

### Test 4 : POST place avec numéro manquant
```http
POST /api/place
{
  "etage": 1,
  "description": "Test sans numéro"
}
```
**Résultat attendu :** HTTP 400 Bad Request
```json
{
  "success": false,
  "message": "Erreur de validation",
  "errors": ["The Numero field is required."]
}
```

### Test 5 : POST place avec numéro hors limites
```http
POST /api/place
{
  "numero": 1000,
  "etage": 1,
  "description": "Numéro trop grand"
}
```
**Résultat attendu :** HTTP 400 Bad Request
- Vérifier les validations dans `CreatePlaceRequest.cs`
- Si `[Range(1, 999)]` est défini, retourne une erreur de validation

### Test 6 : POST place avec étage négatif
```http
POST /api/place
{
  "numero": 105,
  "etage": -1,
  "description": "Étage invalide"
}
```
**Résultat attendu :** HTTP 400 Bad Request
- Vérifie la validation `[Range]` sur l'étage

### Test 7 : POST place avec description trop longue
```http
POST /api/place
{
  "numero": 105,
  "etage": 1,
  "description": "Lorem ipsum... (300+ caractères)"
}
```
**Résultat attendu :** HTTP 400 Bad Request
- Si `[MaxLength]` est défini sur la description

---

## 🔍 Scénarios d'erreur - Not Found

### Test 8 : GET place inexistante
```http
GET /api/place/999
```
**Résultat attendu :** HTTP 404 Not Found
```json
{
  "message": "La place avec l'ID 999 n'existe pas."
}
```

### Test 9 : PUT place inexistante
```http
PUT /api/place/999
{ "estOccupee": true }
```
**Résultat attendu :** HTTP 404 Not Found

### Test 10 : DELETE place inexistante
```http
DELETE /api/place/999
```
**Résultat attendu :** HTTP 404 Not Found

---

## 🔒 Scénarios d'erreur - Logique métier

### Test 11-12 : PUT place déjà dans l'état demandé

**Test 11 - Occuper la place :**
```http
PUT /api/place/1
{ "estOccupee": true }
```
**Résultat attendu :** HTTP 200 OK (si elle était libre)

**Test 12 - Essayer de l'occuper à nouveau :**
```http
PUT /api/place/1
{ "estOccupee": true }
```
**Résultat attendu :** HTTP 400 Bad Request
```json
{
  "message": "La place est déjà occupée."
}
```

### Test 13 : POST place avec numéro déjà existant
```http
POST /api/place
{
  "numero": 101,
  "etage": 1,
  "description": "Numéro déjà pris"
}
```
**Résultat attendu :** HTTP 400 Bad Request
```json
{
  "success": false,
  "message": "Une place n°101 existe déjà à l'étage 1",
  "errors": ["Numéro de place en doublon"]
}
```

---

## 💚 Health Checks

### Test 14 : Health check basique
```http
GET /health
```
**Résultat attendu :** HTTP 200 + Texte "Healthy"

### Test 15 : Health check détaillé
```http
GET /api/health
```
**Résultat attendu :** HTTP 200 + JSON détaillé
```json
{
  "success": true,
  "message": "API en bonne santé",
  "data": {
    "status": "Healthy",
    "duration": 5.2,
    "checks": [
      {
        "name": "place_repository",
        "status": "Healthy",
        "description": "12 places disponibles"
      }
    ]
  }
}
```

### Test 16 : Ping (liveness)
```http
GET /api/health/ping
```
**Résultat attendu :** HTTP 200 + "pong"

---

## 📊 Statistiques et Résumés

### Test 17 : Configuration
```http
GET /api/place/config
```
**Résultat attendu :** HTTP 200 + Configuration du parking

### Test 18 : Résumé du parking
```http
GET /api/place/resume
```
**Résultat attendu :** HTTP 200 + Statistiques (total, libres, occupées, taux)

### Test 19 : Places libres seulement
```http
GET /api/place/libres
```
**Résultat attendu :** HTTP 200 + Liste des places disponibles

### Test 20 : Places d'un étage
```http
GET /api/place/etage/1
```
**Résultat attendu :** HTTP 200 + Places de l'étage 1

### Test 21-22 : Pagination
```http
GET /api/place?page=1&pageSize=5
```
**Résultat attendu :** HTTP 200 + 5 places max

```http
GET /api/place?page=-1&pageSize=0
```
**Résultat attendu :** HTTP 200 + Correction automatique (page=1, pageSize=10)

---

## 🔥 Test d'exception

### Test 23 : Exception volontaire
```http
GET /api/place/test-error
```
**Résultat attendu :** HTTP 500 Internal Server Error
```json
{
  "success": false,
  "message": "Ceci est une exception de test !",
  "errors": ["InvalidOperationException"],
  "timestamp": "2026-03-04T23:30:00.000Z",
  "details": "Ceci est une exception de test !",
  "stackTrace": "..."
}
```

---

## 🎯 Scénario complet : Cycle de vie d'une place

Ce scénario teste le cycle complet CRUD (Create, Read, Update, Delete) :

### Étape 1 : Créer une place
```http
POST /api/place
{
  "numero": 999,
  "etage": 9,
  "description": "Place de test"
}
```
**Résultat :** HTTP 201 Created + ID de la place créée

### Étape 2 : Vérifier qu'elle existe
```http
GET /api/place/{id}
```
**Résultat :** HTTP 200 + Détails de la place

### Étape 3 : Occuper la place
```http
PUT /api/place/{id}
{ "estOccupee": true }
```
**Résultat :** HTTP 200 + Place occupée

### Étape 4 : Libérer la place
```http
PUT /api/place/{id}
{ "estOccupee": false }
```
**Résultat :** HTTP 200 + Place libérée

### Étape 5 : Supprimer la place
```http
DELETE /api/place/{id}
```
**Résultat :** HTTP 204 No Content

### Étape 6 : Vérifier qu'elle n'existe plus
```http
GET /api/place/{id}
```
**Résultat :** HTTP 404 Not Found

---

## 🎓 Comment utiliser ce guide

### Dans Visual Studio avec .http files :
1. Ouvrez `ParkingApi/tests-scenarios.http`
2. Cliquez sur **"Send Request"** au-dessus de chaque test
3. Vérifiez le résultat dans le panneau de réponse

### Dans PowerShell :
Utilisez les commandes du fichier `tests-curl.txt`

### Dans Swagger :
1. Allez sur `http://localhost:5217/swagger`
2. Testez chaque endpoint directement dans l'interface

---

## 📝 Tableau récapitulatif des codes HTTP

| Code | Signification | Cas d'usage |
|------|---------------|-------------|
| **200** OK | Succès | GET, PUT réussis |
| **201** Created | Ressource créée | POST réussi |
| **204** No Content | Succès sans contenu | DELETE réussi |
| **400** Bad Request | Erreur de validation ou logique | Données invalides |
| **404** Not Found | Ressource introuvable | ID inexistant |
| **500** Internal Server Error | Erreur serveur | Exception non gérée |
| **503** Service Unavailable | Service indisponible | Health check Unhealthy |

---

## ✅ Checklist de validation complète

### Validation (HTTP 400)
- [ ] Numéro manquant
- [ ] Numéro hors limites
- [ ] Étage négatif
- [ ] Description trop longue
- [ ] Place déjà dans l'état demandé
- [ ] Numéro en doublon

### Not Found (HTTP 404)
- [ ] GET place inexistante
- [ ] PUT place inexistante
- [ ] DELETE place inexistante

### Succès (HTTP 200/201/204)
- [ ] GET toutes les places
- [ ] GET une place
- [ ] POST créer une place
- [ ] PUT modifier une place
- [ ] DELETE supprimer une place

### Health Checks (HTTP 200)
- [ ] `/health` retourne "Healthy"
- [ ] `/api/health` retourne rapport détaillé
- [ ] `/api/health/ping` retourne "pong"

### Middleware d'erreurs (HTTP 500)
- [ ] `/api/place/test-error` retourne exception structurée

---

## 🚀 Prochaines étapes possibles

1. **Tests unitaires automatisés** avec xUnit
2. **Tests d'intégration** avec WebApplicationFactory
3. **Tests de charge** avec Apache JMeter ou k6
4. **Monitoring en production** avec Application Insights
5. **Documentation OpenAPI** enrichie avec Swashbuckle

Bon test ! 🎉
