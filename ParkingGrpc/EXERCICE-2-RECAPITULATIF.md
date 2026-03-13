# EXERCICE 2 — Ajouter un endpoint de statistiques

## 📋 Objectif
Ajouter une méthode gRPC permettant de récupérer les statistiques globales du parking (nombre total de places, places libres, places occupées, taux d'occupation).

## ✅ Modifications effectuées

### 1️⃣ Ajout du message dans `place.proto`

**Fichier modifié:** `ParkingGrpc/Protos/place.proto`

```protobuf
// Statistiques du parking
message PlaceStats {
  int32 total_places = 1;
  int32 places_libres = 2;
  int32 places_occupees = 3;
  double taux_occupation = 4;
}
```

### 2️⃣ Ajout de la méthode RPC dans le service

**Fichier modifié:** `ParkingGrpc/Protos/place.proto`

```protobuf
service PlaceService {
  // ... méthodes existantes
  
  // Récupérer les statistiques du parking
  rpc GetStats (Empty) returns (PlaceStats);
}
```

### 3️⃣ Implémentation dans le serveur

**Fichier modifié:** `ParkingGrpc/Services/PlaceGrpcService.cs`

```csharp
/// <summary>
/// Récupère les statistiques du parking
/// </summary>
public override Task<PlaceStats> GetStats(Empty request, ServerCallContext context)
{
    _logger.LogInformation("gRPC GetStats - Début");

    var toutesLesPlaces = _placeService.ObtenirToutesLesPlaces();
    
    var totalPlaces = toutesLesPlaces.Count;
    var placesOccupees = toutesLesPlaces.Count(p => p.EstOccupee);
    var placesLibres = totalPlaces - placesOccupees;
    var tauxOccupation = totalPlaces > 0 ? (double)placesOccupees / totalPlaces * 100 : 0;

    var stats = new PlaceStats
    {
        TotalPlaces = totalPlaces,
        PlacesLibres = placesLibres,
        PlacesOccupees = placesOccupees,
        TauxOccupation = tauxOccupation
    };

    _logger.LogInformation(
        "gRPC GetStats - Total: {Total}, Libres: {Libres}, Occupées: {Occupees}, Taux: {Taux:F2}%",
        totalPlaces,
        placesLibres,
        placesOccupees,
        tauxOccupation
    );

    return Task.FromResult(stats);
}
```

### 4️⃣ Test dans le client

**Fichier modifié:** `ParkingGrpcClient/Program.cs`

```csharp
// =============================================
// TEST 7 : GetStats (EXERCICE 2)
// =============================================

Console.WriteLine("\n━━━ Test 7 : GetStats (Statistiques du parking) ━━━\n");

var statsResponse = await client.GetStatsAsync(new Empty());

Console.WriteLine($"📊 STATISTIQUES DU PARKING");
Console.WriteLine($"{"═",-50}");
Console.WriteLine($"  Total de places         : {statsResponse.TotalPlaces}");
Console.WriteLine($"  Places libres           : {statsResponse.PlacesLibres}");
Console.WriteLine($"  Places occupées         : {statsResponse.PlacesOccupees}");
Console.WriteLine($"  Taux d'occupation       : {statsResponse.TauxOccupation:F2}%");
Console.WriteLine($"{"═",-50}\n");
```

## 🚀 Comment tester

### 1. Synchroniser le fichier `.proto` avec le client

```powershell
Copy-Item -Path "ParkingGrpc\Protos\place.proto" -Destination "ParkingGrpcClient\Protos\place.proto" -Force
```

### 2. Compiler le serveur

```powershell
cd ParkingGrpc
dotnet build
```

### 3. Compiler le client

```powershell
cd ParkingGrpcClient
dotnet build
```

### 4. Lancer le serveur

```powershell
cd ParkingGrpc
dotnet run
```

### 5. Lancer le client (dans un autre terminal)

```powershell
cd ParkingGrpcClient
dotnet run
```

## 📊 Résultat attendu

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

## 🔍 Points clés

1. **Message Protocol Buffers** : `PlaceStats` contient 4 champs :
   - `total_places` (int32)
   - `places_libres` (int32)
   - `places_occupees` (int32)
   - `taux_occupation` (double)

2. **Calcul du taux d'occupation** : 
   ```csharp
   tauxOccupation = (double)placesOccupees / totalPlaces * 100
   ```

3. **Protection contre la division par zéro** :
   ```csharp
   var tauxOccupation = totalPlaces > 0 ? ... : 0;
   ```

4. **Utilisation de LINQ** : 
   - `.Count()` pour le total
   - `.Count(p => p.EstOccupee)` pour compter les places occupées

5. **Type de requête** : Utilise `Empty` car aucun paramètre n'est nécessaire

## 📈 Comparaison avec l'API REST

### gRPC (Exercice 2)
```protobuf
message PlaceStats {
  int32 total_places = 1;
  int32 places_libres = 2;
  int32 places_occupees = 3;
  double taux_occupation = 4;
}
```

### REST (si implémenté)
```json
{
  "totalPlaces": 12,
  "placesLibres": 6,
  "placesOccupees": 6,
  "tauxOccupation": 50.0
}
```

**Avantages gRPC :**
- Sérialisation binaire plus compacte
- Typage fort (pas de confusion entre int et double)
- Génération automatique du code client
- Performance supérieure

## 🎯 Cas d'usage

Cet endpoint est particulièrement utile pour :
- 📊 **Tableaux de bord** : Afficher l'état global du parking
- 🚗 **Applications mobiles** : Informer les conducteurs de la disponibilité
- 📈 **Monitoring** : Surveiller le taux d'occupation en temps réel
- 🔔 **Alertes** : Déclencher des notifications si le parking est presque plein
- 📉 **Analyses** : Collecter des données pour l'analyse de tendances

## 💡 Améliorations possibles

### 1. Statistiques par étage
```protobuf
message PlaceStatsByEtage {
  int32 etage = 1;
  PlaceStats stats = 2;
}

message AllStats {
  PlaceStats global = 1;
  repeated PlaceStatsByEtage par_etage = 2;
}
```

### 2. Historique des statistiques
```protobuf
message HistoriqueStats {
  string timestamp = 1;
  PlaceStats stats = 2;
}

rpc GetStatsHistory (TimeRangeRequest) returns (stream HistoriqueStats);
```

### 3. Cache des statistiques
```csharp
// Mettre en cache pour éviter de recalculer à chaque requête
private readonly MemoryCache _statsCache;
```

## ✅ Exercice terminé !

Vous avez ajouté avec succès un endpoint de statistiques qui permet d'obtenir une vue d'ensemble du parking en une seule requête gRPC. Cette méthode est optimisée pour les performances et fournit des informations essentielles pour la gestion du parking.

## 📚 Documentation associée

- Guide rapide : `EXERCICE-2-GUIDE-RAPIDE.md`
- Script de test : `test-exercice-2.ps1`
- Documentation Protocol Buffers : [Protocol Buffers Language Guide](https://protobuf.dev/programming-guides/proto3/)
