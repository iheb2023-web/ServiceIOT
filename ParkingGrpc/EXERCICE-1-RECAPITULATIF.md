# EXERCICE 1 — Ajouter un endpoint GetPlacesByEtage

## 📋 Objectif
Ajouter une méthode gRPC permettant de récupérer toutes les places d'un étage spécifique.

## ✅ Modifications effectuées

### 1️⃣ Ajout du message dans `place.proto`

**Fichier modifié:** `ParkingGrpc/Protos/place.proto`

```protobuf
// Requête pour récupérer les places d'un étage
message EtageRequest {
  int32 etage = 1;
}
```

### 2️⃣ Ajout de la méthode RPC dans le service

**Fichier modifié:** `ParkingGrpc/Protos/place.proto`

```protobuf
service PlaceService {
  // ... méthodes existantes
  
  // Récupérer les places d'un étage spécifique
  rpc GetPlacesByEtage (EtageRequest) returns (PlaceList);
}
```

### 3️⃣ Implémentation dans le serveur

**Fichier modifié:** `ParkingGrpc/Services/PlaceGrpcService.cs`

```csharp
/// <summary>
/// Récupère les places d'un étage spécifique
/// </summary>
public override Task<PlaceList> GetPlacesByEtage(EtageRequest request, ServerCallContext context)
{
    _logger.LogInformation("gRPC GetPlacesByEtage - Étage: {Etage}", request.Etage);

    var toutesLesPlaces = _placeService.ObtenirToutesLesPlaces();
    var placesEtage = toutesLesPlaces.Where(p => p.Etage == request.Etage).ToList();

    var response = new PlaceList();
    foreach (var place in placesEtage)
    {
        response.Places.Add(MapToProto(place));
    }

    _logger.LogInformation(
        "gRPC GetPlacesByEtage - {Count} places trouvées à l'étage {Etage}",
        placesEtage.Count,
        request.Etage
    );

    return Task.FromResult(response);
}
```

### 4️⃣ Test dans le client

**Fichier modifié:** `ParkingGrpcClient/Program.cs`

```csharp
// =============================================
// TEST 6 : GetPlacesByEtage (EXERCICE 1)
// =============================================

Console.WriteLine("\n━━━ Test 6 : GetPlacesByEtage (Étage 1) ━━━\n");

var etageRequest = new EtageRequest { Etage = 1 };
var etageResponse = await client.GetPlacesByEtageAsync(etageRequest);

Console.WriteLine($"Nombre de places à l'étage 1 : {etageResponse.Places.Count}\n");

foreach (var place in etageResponse.Places)
{
    string etat = place.EstOccupee ? "OCCUPÉE" : "LIBRE";
    Console.WriteLine($"  Place n°{place.Numero} | Étage {place.Etage} | {etat}");
}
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
━━━ Test 6 : GetPlacesByEtage (Étage 1) ━━━

Nombre de places à l'étage 1 : 6

  Place n°101 | Étage 1 | OCCUPÉE
  Place n°102 | Étage 1 | LIBRE
  Place n°103 | Étage 1 | OCCUPÉE
  Place n°104 | Étage 1 | LIBRE
  Place n°105 | Étage 1 | OCCUPÉE
  Place n°106 | Étage 1 | LIBRE
```

## 🔍 Points clés

1. **Message Protocol Buffers** : `EtageRequest` contient un seul champ `int32 etage`
2. **Type de retour** : `PlaceList` (réutilise le message existant)
3. **Filtrage** : Utilisation de LINQ `.Where(p => p.Etage == request.Etage)`
4. **Logging** : Journalisation de l'étage demandé et du nombre de résultats
5. **Synchronisation** : Le fichier `.proto` doit être copié du serveur vers le client pour la génération du code

## 🎯 Avantages de gRPC

- **Typage fort** : `EtageRequest.Etage` est fortement typé (`int32`)
- **Génération automatique** : Le code client est généré automatiquement
- **Performance** : Sérialisation binaire avec Protocol Buffers
- **Contrat clair** : Le fichier `.proto` documente l'API

## ✅ Exercice terminé !

Vous avez ajouté avec succès un nouvel endpoint gRPC qui permet de filtrer les places par étage. Cette méthode peut être facilement testée et utilisée par n'importe quel client gRPC compatible.
