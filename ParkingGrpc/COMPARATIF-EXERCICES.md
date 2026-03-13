# 📊 COMPARATIF DES EXERCICES gRPC

## Vue d'ensemble

| Exercice | Endpoint | Paramètre | Retour | Utilité |
|----------|----------|-----------|---------|---------|
| **Exercice 1** | `GetPlacesByEtage` | `EtageRequest` | `PlaceList` | Filtrer par étage |
| **Exercice 2** | `GetStats` | `Empty` | `PlaceStats` | Statistiques globales |

---

## 📝 Exercice 1 : GetPlacesByEtage

### Message
```protobuf
message EtageRequest {
  int32 etage = 1;
}
```

### Méthode RPC
```protobuf
rpc GetPlacesByEtage (EtageRequest) returns (PlaceList);
```

### Implémentation
```csharp
public override Task<PlaceList> GetPlacesByEtage(EtageRequest request, ServerCallContext context)
{
    var placesEtage = _placeService.ObtenirToutesLesPlaces()
                                   .Where(p => p.Etage == request.Etage);
    // ...
}
```

### Cas d'usage
- 🏢 Afficher les places d'un étage spécifique
- 🚗 Guider un conducteur vers un étage précis
- 📱 Application mobile avec navigation par étage

### Résultat
```
━━━ Test 6 : GetPlacesByEtage (Étage 1) ━━━

Nombre de places à l'étage 1 : 6

  Place n°101 | Étage 1 | OCCUPÉE
  Place n°102 | Étage 1 | LIBRE
  Place n°103 | Étage 1 | OCCUPÉE
  Place n°104 | Étage 1 | LIBRE
  Place n°105 | Étage 1 | OCCUPÉE
  Place n°106 | Étage 1 | LIBRE
```

---

## 📊 Exercice 2 : GetStats

### Message
```protobuf
message PlaceStats {
  int32 total_places = 1;
  int32 places_libres = 2;
  int32 places_occupees = 3;
  double taux_occupation = 4;
}
```

### Méthode RPC
```protobuf
rpc GetStats (Empty) returns (PlaceStats);
```

### Implémentation
```csharp
public override Task<PlaceStats> GetStats(Empty request, ServerCallContext context)
{
    var totalPlaces = toutesLesPlaces.Count;
    var placesOccupees = toutesLesPlaces.Count(p => p.EstOccupee);
    var placesLibres = totalPlaces - placesOccupees;
    var tauxOccupation = (double)placesOccupees / totalPlaces * 100;
    // ...
}
```

### Cas d'usage
- 📊 Tableau de bord administrateur
- 📱 Affichage du taux d'occupation sur app mobile
- 🔔 Système d'alertes (parking plein)
- 📈 Collecte de données pour analytics

### Résultat
```
━━━ Test 7 : GetStats (Statistiques du parking) ━━━

📊 STATISTIQUES DU PARKING
══════════════════════════════════════════════════
  Total de places         : 12
  Places libres           : 6
  Places occupées         : 6
  Taux d'occupation       : 50.00%
══════════════════════════════════════════════════
```

---

## 🔄 Comparaison technique

### Complexité

| Aspect | Exercice 1 | Exercice 2 |
|--------|------------|------------|
| **Filtrage** | ✅ Oui (par étage) | ❌ Non (toutes les places) |
| **Calculs** | ❌ Non | ✅ Oui (compteurs, taux) |
| **Paramètres** | 1 (etage) | 0 (Empty) |
| **Données retournées** | Liste de places | Statistiques agrégées |
| **Performance** | O(n) - parcours + filtre | O(n) - parcours + compte |

### Type de données

**Exercice 1 :** Données détaillées
- Retourne des objets `PlaceMessage` complets
- Contient toutes les informations de chaque place
- Plus de données transférées

**Exercice 2 :** Données agrégées
- Retourne uniquement des statistiques
- Format compact (4 champs numériques)
- Moins de données transférées

### Utilisation réseau

```
Exercice 1 (6 places) :
  Requête  : ~20 bytes
  Réponse  : ~350 bytes (6 × PlaceMessage)
  
Exercice 2 :
  Requête  : ~10 bytes
  Réponse  : ~30 bytes (PlaceStats)
```

---

## 🎯 Combinaisons possibles

### Scénario 1 : Dashboard complet
```csharp
// 1. Récupérer les stats globales
var stats = await client.GetStatsAsync(new Empty());
Console.WriteLine($"Occupation: {stats.TauxOccupation:F2}%");

// 2. Afficher les places de chaque étage
for (int etage = 0; etage <= 2; etage++)
{
    var places = await client.GetPlacesByEtageAsync(new EtageRequest { Etage = etage });
    Console.WriteLine($"Étage {etage}: {places.Places.Count} places");
}
```

### Scénario 2 : Recherche de place optimale
```csharp
// 1. Vérifier s'il y a de la disponibilité
var stats = await client.GetStatsAsync(new Empty());
if (stats.PlacesLibres == 0)
{
    Console.WriteLine("❌ Parking complet");
    return;
}

// 2. Trouver l'étage avec le plus de places libres
int meilleureEtage = -1;
int maxLibres = 0;

for (int etage = 0; etage <= 2; etage++)
{
    var places = await client.GetPlacesByEtageAsync(new EtageRequest { Etage = etage });
    int libres = places.Places.Count(p => !p.EstOccupee);
    
    if (libres > maxLibres)
    {
        maxLibres = libres;
        meilleureEtage = etage;
    }
}

Console.WriteLine($"✅ Meilleur étage: {meilleureEtage} ({maxLibres} places libres)");
```

### Scénario 3 : Monitoring temps réel
```csharp
while (true)
{
    var stats = await client.GetStatsAsync(new Empty());
    
    Console.Clear();
    Console.WriteLine($"Parking - {DateTime.Now:HH:mm:ss}");
    Console.WriteLine($"Occupation: {stats.TauxOccupation:F2}%");
    Console.WriteLine($"Libres: {stats.PlacesLibres}/{stats.TotalPlaces}");
    
    if (stats.TauxOccupation > 90)
    {
        Console.WriteLine("🔴 ALERTE: Parking presque plein!");
    }
    
    await Task.Delay(5000);
}
```

---

## 📈 Évolutions possibles

### Exercice 3 (proposition) : Combiner les deux
```protobuf
message StatsParEtage {
  int32 etage = 1;
  int32 total = 2;
  int32 libres = 3;
  int32 occupees = 4;
  double taux = 5;
}

message StatsDetaillees {
  PlaceStats global = 1;
  repeated StatsParEtage par_etage = 2;
}

rpc GetStatsDetaillees (Empty) returns (StatsDetaillees);
```

### Exercice 4 (proposition) : Streaming en temps réel
```protobuf
rpc StreamStats (Empty) returns (stream PlaceStats);
rpc StreamPlacesByEtage (EtageRequest) returns (stream PlaceList);
```

### Exercice 5 (proposition) : Bidirectionnel
```protobuf
message MonitoringRequest {
  repeated int32 etages = 1;
  int32 interval_seconds = 2;
}

rpc MonitorEtages (stream MonitoringRequest) returns (stream PlaceList);
```

---

## ✅ Points à retenir

### Exercice 1 - GetPlacesByEtage
- ✅ Filtre les données côté serveur
- ✅ Retourne des informations détaillées
- ✅ Utile pour l'affichage par étage
- ⚠️  Volume de données variable selon l'étage

### Exercice 2 - GetStats
- ✅ Agrège les données côté serveur
- ✅ Retourne un format compact
- ✅ Idéal pour les dashboards
- ✅ Performance optimale (faible bande passante)

### Complémentarité
Les deux endpoints se complètent :
- **GetStats** → Vue d'ensemble rapide
- **GetPlacesByEtage** → Détails par section

---

## 🎓 Concepts gRPC illustrés

| Concept | Exercice 1 | Exercice 2 |
|---------|------------|------------|
| **Message avec paramètre** | ✅ EtageRequest | ✅ Empty |
| **Réutilisation de messages** | ✅ PlaceList | ❌ PlaceStats (nouveau) |
| **Filtrage LINQ** | ✅ Where | ✅ Count |
| **Typage fort** | ✅ int32 etage | ✅ double taux |
| **Logging** | ✅ Oui | ✅ Oui |
| **Protection erreurs** | ❌ Non nécessaire | ✅ Division par zéro |

---

## 🚀 Testez les deux !

```powershell
# Option 1 : Tests séparés
.\test-exercice-1.ps1
.\test-exercice-2.ps1

# Option 2 : Client complet (Tests 6 et 7)
cd ParkingGrpcClient
dotnet run
```

**🎉 Les deux exercices sont maintenant terminés !**
