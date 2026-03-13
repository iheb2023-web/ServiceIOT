# 🎯 GUIDE RAPIDE - EXERCICE 2

## ⚡ Démarrage rapide

### Option 1 : Script automatisé
```powershell
cd ParkingGrpc
.\test-exercice-2.ps1
```

### Option 2 : Manuellement

#### Terminal 1 - Serveur gRPC
```powershell
cd ParkingGrpc
dotnet run
```

#### Terminal 2 - Client avec Test 7
```powershell
cd ParkingGrpcClient
dotnet run
```

---

## 📝 Ce qui a été implémenté

### 1. Message Protobuf
```protobuf
message PlaceStats {
  int32 total_places = 1;
  int32 places_libres = 2;
  int32 places_occupees = 3;
  double taux_occupation = 4;
}
```

### 2. Méthode RPC
```protobuf
rpc GetStats (Empty) returns (PlaceStats);
```

### 3. Implémentation serveur
```csharp
public override Task<PlaceStats> GetStats(Empty request, ServerCallContext context)
{
    var toutesLesPlaces = _placeService.ObtenirToutesLesPlaces();
    var totalPlaces = toutesLesPlaces.Count;
    var placesOccupees = toutesLesPlaces.Count(p => p.EstOccupee);
    var placesLibres = totalPlaces - placesOccupees;
    var tauxOccupation = totalPlaces > 0 ? (double)placesOccupees / totalPlaces * 100 : 0;
    
    return Task.FromResult(new PlaceStats
    {
        TotalPlaces = totalPlaces,
        PlacesLibres = placesLibres,
        PlacesOccupees = placesOccupees,
        TauxOccupation = tauxOccupation
    });
}
```

### 4. Test client (Test 7)
```csharp
var statsResponse = await client.GetStatsAsync(new Empty());

Console.WriteLine($"📊 STATISTIQUES DU PARKING");
Console.WriteLine($"  Total de places         : {statsResponse.TotalPlaces}");
Console.WriteLine($"  Places libres           : {statsResponse.PlacesLibres}");
Console.WriteLine($"  Places occupées         : {statsResponse.PlacesOccupees}");
Console.WriteLine($"  Taux d'occupation       : {statsResponse.TauxOccupation:F2}%");
```

---

## 🧪 Résultat du Test 7

Vous devriez voir :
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

## 🔑 Points clés

### ✅ Avantages
- Une seule requête pour toutes les statistiques
- Calcul côté serveur (performance)
- Typage fort (pas d'erreur de type)
- Format binaire compact

### 📊 Calculs
- **Total** : `.Count()`
- **Occupées** : `.Count(p => p.EstOccupee)`
- **Libres** : `Total - Occupées`
- **Taux** : `(Occupées / Total) × 100`

### 🛡️ Protection
```csharp
// Évite la division par zéro
var taux = totalPlaces > 0 ? (double)occupees / total * 100 : 0;
```

---

## 🔧 Commandes utiles

### Synchroniser le .proto
```powershell
Copy-Item ParkingGrpc\Protos\place.proto ParkingGrpcClient\Protos\place.proto -Force
```

### Compiler serveur et client
```powershell
# Serveur
cd ParkingGrpc
dotnet build

# Client
cd ParkingGrpcClient
dotnet build
```

### Tester uniquement GetStats
```csharp
// Modifier Program.cs pour exécuter seulement le Test 7
var statsResponse = await client.GetStatsAsync(new Empty());
Console.WriteLine($"Total: {statsResponse.TotalPlaces}");
```

---

## 📊 Cas d'usage

### Tableau de bord
```csharp
// Afficher les stats toutes les 5 secondes
while (true)
{
    var stats = await client.GetStatsAsync(new Empty());
    Console.Clear();
    Console.WriteLine($"Taux d'occupation: {stats.TauxOccupation:F2}%");
    await Task.Delay(5000);
}
```

### Alertes
```csharp
var stats = await client.GetStatsAsync(new Empty());
if (stats.TauxOccupation > 90)
{
    Console.WriteLine("⚠️ ALERTE: Parking presque plein!");
}
```

### Monitoring
```csharp
// Logger les stats périodiquement
_logger.LogInformation(
    "Stats - Total: {Total}, Libres: {Libres}, Taux: {Taux}%",
    stats.TotalPlaces,
    stats.PlacesLibres,
    stats.TauxOccupation
);
```

---

## ⚠️ Dépannage

### Erreur "PlaceStats introuvable"
**Solution :**
```powershell
Copy-Item ParkingGrpc\Protos\place.proto ParkingGrpcClient\Protos\place.proto -Force
cd ParkingGrpcClient
dotnet build
```

### Erreur "GetStatsAsync n'existe pas"
**Cause :** Code généré non mis à jour
**Solution :** Recompiler le client après sync du .proto

### Taux d'occupation incorrect
**Vérification :**
```csharp
// Debugger les valeurs
Console.WriteLine($"Total: {total}, Occupées: {occupees}");
Console.WriteLine($"Calcul: {occupees}/{total} * 100 = {taux}");
```

---

## 💡 Améliorations possibles

### Statistiques détaillées par étage
```protobuf
message StatsByEtage {
  int32 etage = 1;
  int32 total = 2;
  int32 libres = 3;
  int32 occupees = 4;
}

message DetailedStats {
  PlaceStats global = 1;
  repeated StatsByEtage par_etage = 2;
}
```

### Cache pour les performances
```csharp
// Éviter de recalculer à chaque requête
private static PlaceStats? _cachedStats;
private static DateTime _cacheTime;

if ((DateTime.Now - _cacheTime).TotalSeconds < 10)
{
    return Task.FromResult(_cachedStats);
}
```

### Streaming temps réel
```protobuf
// Envoyer les stats en continu
rpc StreamStats (Empty) returns (stream PlaceStats);
```

---

## ✅ Checklist

- [x] Message `PlaceStats` ajouté dans `place.proto`
- [x] Méthode RPC `GetStats` déclarée dans le service
- [x] Implémentation dans `PlaceGrpcService.cs` avec logging
- [x] Test 7 ajouté dans le client `Program.cs`
- [x] Fichier .proto synchronisé avec le client
- [x] Compilation réussie (serveur et client)
- [x] Test fonctionnel avec statistiques correctes

**🎉 Exercice 2 terminé !**

---

## 📚 Documentation complète

Consultez `EXERCICE-2-RECAPITULATIF.md` pour plus de détails.
