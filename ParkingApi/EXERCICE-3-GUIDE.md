# 📊 EXERCICE 3 - Endpoint de Statistiques

## 🎯 Objectif

Créer un endpoint **GET /api/place/stats** qui retourne des statistiques détaillées du parking :
- ✅ Nombre total de places
- ✅ Nombre de places par étage
- ✅ Taux d'occupation par étage
- ✅ Temps moyen d'occupation (simulé)

---

## 📐 Architecture

### Modèles créés

#### **StatistiquesParEtage.cs**
```csharp
public class StatistiquesParEtage
{
    public int Etage { get; set; }
    public int TotalPlaces { get; set; }
    public int PlacesOccupees { get; set; }
    public int PlacesLibres { get; set; }
    public double TauxOccupation { get; set; }
    public int TempsMoyenOccupation { get; set; }
}
```

#### **StatistiquesParkingResponse.cs**
```csharp
public class StatistiquesParkingResponse
{
    public int NombreTotalPlaces { get; set; }
    public int NombrePlacesOccupees { get; set; }
    public int NombrePlacesLibres { get; set; }
    public double TauxOccupationGlobal { get; set; }
    public int TempsMoyenOccupationGlobal { get; set; }
    public int NombreEtages { get; set; }
    public List<StatistiquesParEtage> StatistiquesParEtage { get; set; }
    public DateTime DateGeneration { get; set; }
}
```

---

## 🔧 Implémentation

### Endpoint dans PlaceController

```csharp
[HttpGet("stats")]
[ProducesResponseType(typeof(ApiResponse<StatistiquesParkingResponse>), StatusCodes.Status200OK)]
public ActionResult<ApiResponse<StatistiquesParkingResponse>> GetStats()
{
    // 1. Récupérer toutes les places
    List<Place> allPlaces = _placeService.ObtenirToutesLesPlaces();

    // 2. Calculer les statistiques globales
    int totalPlaces = allPlaces.Count;
    int placesOccupees = allPlaces.Count(p => p.EstOccupee);
    int placesLibres = totalPlaces - placesOccupees;
    double tauxOccupationGlobal = totalPlaces > 0 ? (placesOccupees * 100.0 / totalPlaces) : 0;

    // 3. Générer temps moyen simulé
    var random = new Random();
    int tempsMoyenGlobal = placesOccupees > 0 ? random.Next(30, 180) : 0;

    // 4. Statistiques par étage avec LINQ
    var statsParEtage = allPlaces
        .GroupBy(p => p.Etage)
        .OrderBy(g => g.Key)
        .Select(group => {
            int totalEtage = group.Count();
            int occupeesEtage = group.Count(p => p.EstOccupee);
            int libresEtage = totalEtage - occupeesEtage;
            double tauxEtage = totalEtage > 0 ? (occupeesEtage * 100.0 / totalEtage) : 0;
            int tempsMoyenEtage = occupeesEtage > 0 ? random.Next(20, 200) : 0;

            return new StatistiquesParEtage
            {
                Etage = group.Key,
                TotalPlaces = totalEtage,
                PlacesOccupees = occupeesEtage,
                PlacesLibres = libresEtage,
                TauxOccupation = Math.Round(tauxEtage, 2),
                TempsMoyenOccupation = tempsMoyenEtage
            };
        })
        .ToList();

    // 5. Construire la réponse
    var response = new StatistiquesParkingResponse
    {
        NombreTotalPlaces = totalPlaces,
        NombrePlacesOccupees = placesOccupees,
        NombrePlacesLibres = placesLibres,
        TauxOccupationGlobal = Math.Round(tauxOccupationGlobal, 2),
        TempsMoyenOccupationGlobal = tempsMoyenGlobal,
        NombreEtages = statsParEtage.Count,
        StatistiquesParEtage = statsParEtage,
        DateGeneration = DateTime.Now
    };

    // 6. Log structuré + retour
    _logger.LogInformation(
        "Statistiques calculées - TotalPlaces: {TotalPlaces}, Occupees: {Occupees}, TauxOccupation: {TauxOccupation}%, NombreEtages: {NombreEtages}",
        totalPlaces, placesOccupees, tauxOccupationGlobal, statsParEtage.Count
    );

    return Ok(ApiResponse<StatistiquesParkingResponse>.SuccessResponse(
        response,
        "Statistiques récupérées avec succès"
    ));
}
```

---

## 🧪 Tests

### Test manuel dans tests-scenarios.http

```http
### 19. Statistiques détaillées du parking (EXERCICE 3)
GET {{baseUrl}}/api/place/stats
```

### Exemple de réponse attendue

```json
{
  "success": true,
  "message": "Statistiques récupérées avec succès",
  "data": {
    "nombreTotalPlaces": 12,
    "nombrePlacesOccupees": 10,
    "nombrePlacesLibres": 2,
    "tauxOccupationGlobal": 83.33,
    "tempsMoyenOccupationGlobal": 95,
    "nombreEtages": 3,
    "statistiquesParEtage": [
      {
        "etage": 1,
        "totalPlaces": 4,
        "placesOccupees": 3,
        "placesLibres": 1,
        "tauxOccupation": 75.0,
        "tempsMoyenOccupation": 45
      },
      {
        "etage": 2,
        "totalPlaces": 4,
        "placesOccupees": 4,
        "placesLibres": 0,
        "tauxOccupation": 100.0,
        "tempsMoyenOccupation": 120
      },
      {
        "etage": 3,
        "totalPlaces": 4,
        "placesOccupees": 3,
        "placesLibres": 1,
        "tauxOccupation": 75.0,
        "tempsMoyenOccupation": 68
      }
    ],
    "dateGeneration": "2025-01-15T14:30:25.123"
  },
  "errors": []
}
```

---

## 🔍 Points clés

### 1. **LINQ pour le groupement**
```csharp
var statsParEtage = allPlaces
    .GroupBy(p => p.Etage)        // Grouper par étage
    .OrderBy(g => g.Key)          // Trier par numéro d'étage
    .Select(group => { ... })     // Calculer stats pour chaque groupe
    .ToList();
```

### 2. **Simulation réaliste**
- Temps moyen d'occupation entre **20 et 200 minutes**
- Valeur différente pour chaque étage
- Retourne **0** si aucune place occupée

### 3. **Calculs précis**
```csharp
double tauxOccupation = totalPlaces > 0 ? (placesOccupees * 100.0 / totalPlaces) : 0;
double arrondi = Math.Round(tauxOccupation, 2);
```

### 4. **Structured Logging**
```csharp
_logger.LogInformation(
    "Statistiques calculées - TotalPlaces: {TotalPlaces}, Occupees: {Occupees}, TauxOccupation: {TauxOccupation}%, NombreEtages: {NombreEtages}, DurationMs: {DurationMs}",
    totalPlaces, placesOccupees, tauxOccupationGlobal, statsParEtage.Count, stopwatch.ElapsedMilliseconds
);
```

---

## 🚀 Comment tester

### Méthode 1 : .http file
1. Ouvrir `tests-scenarios.http`
2. Aller au test **#19**
3. Cliquer sur **Send Request**
4. Vérifier la réponse JSON

### Méthode 2 : Swagger UI
1. Naviguer vers `http://localhost:5217/swagger`
2. Chercher **GET /api/place/stats**
3. Cliquer sur **Try it out** → **Execute**

### Méthode 3 : Navigateur
1. Aller à `http://localhost:5217/api/place/stats`
2. Voir le JSON directement

### Méthode 4 : PowerShell
```powershell
Invoke-RestMethod -Uri "http://localhost:5217/api/place/stats" -Method Get | ConvertTo-Json -Depth 5
```

---

## 📊 Cas d'usage

### Dashboard de monitoring
- Afficher le taux d'occupation en temps réel
- Identifier les étages les plus utilisés
- Prévoir les besoins de maintenance

### Optimisation du parking
- Équilibrer la charge entre étages
- Identifier les zones sous-utilisées
- Ajuster les tarifs par étage

### Reporting
- Générer des rapports quotidiens
- Analyser les tendances d'occupation
- Optimiser la gestion des places

---

## 🎓 Concepts appris

### LINQ avancé
- **GroupBy()** : Regrouper par critère
- **Select()** : Transformation de données
- **Count()** avec prédicat : Filtrage et comptage
- **OrderBy()** : Tri des résultats

### Agrégation de données
- Calculs par groupe (étage)
- Statistiques globales vs locales
- Taux en pourcentage

### DTOs complexes
- Modèle imbriqué (Response → Liste d'objets)
- Métadonnées (DateGeneration)
- Documentation XML complète

---

## ✅ Vérification

### Checklist
- [x] Modèles `StatistiquesParEtage` et `StatistiquesParkingResponse` créés
- [x] Endpoint `[HttpGet("stats")]` implémenté
- [x] Groupement par étage avec LINQ
- [x] Calcul du taux d'occupation (global + par étage)
- [x] Simulation du temps moyen d'occupation
- [x] Structured logging ajouté
- [x] Test ajouté dans `tests-scenarios.http`
- [x] Documentation complète

### Résultats attendus
- ✅ Compilation sans erreurs
- ✅ Endpoint accessible à `/api/place/stats`
- ✅ Réponse JSON structurée
- ✅ Statistiques correctes pour chaque étage
- ✅ Temps simulés cohérents (20-200 minutes)

---

## 🔗 Endpoints liés

| Endpoint | Description |
|----------|-------------|
| `GET /api/place/stats` | **Statistiques détaillées** (EXERCICE 3) |
| `GET /api/place/resume` | Résumé simple (total, occupées, libres) |
| `GET /api/health` | Health check avec taux d'occupation (EXERCICE 1) |
| `GET /api/place/etage/{etage}` | Places d'un étage spécifique |

---

## 💡 Améliorations possibles

### Court terme
- ✨ Ajouter un cache pour éviter de recalculer à chaque requête
- ✨ Paramètre `?date=yyyy-MM-dd` pour historique

### Moyen terme
- 🚀 Persister les temps d'occupation réels dans une base de données
- 🚀 Calculer les tendances (heure de pointe, jour de la semaine)

### Long terme
- 🎯 Machine Learning pour prédire l'occupation future
- 🎯 Alertes automatiques si taux > seuil configurable
- 🎯 Export vers BI/reporting (PowerBI, Grafana)

---

## 📖 Ressources

- [LINQ GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)
- [Math.Round](https://learn.microsoft.com/dotnet/api/system.math.round)
- [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

---

**✨ Exercice 3 terminé ! Vous avez maintenant un endpoint de statistiques complet avec des métriques par étage. 🎉**
