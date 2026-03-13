# ✅ PARTIE 4 — Serveur gRPC implémenté avec succès !

## 📋 Récapitulatif

### 1️⃣ Service PlaceGrpcService créé

**Fichier** : `ParkingGrpc/Services/PlaceGrpcService.cs`

#### ✅ Héritage
```csharp
public class PlaceGrpcService : PlaceService.PlaceServiceBase
```

**Note importante** : Conflit de noms résolu avec des alias :
```csharp
using PlaceServiceProto = ParkingGrpc.Protos.PlaceService;
using IPlaceServiceBusiness = ParkingConsole.Services.IPlaceService;
```

#### ✅ Injection de dépendances
- `IPlaceService _placeService` → Service métier pour accéder aux données
- `ILogger<PlaceGrpcService> _logger` → Logging structuré

#### ✅ 3 méthodes RPC implémentées

| Méthode | Signature | Description |
|---------|-----------|-------------|
| `GetAllPlaces` | `Empty → PlaceList` | Récupère toutes les places du parking |
| `GetPlace` | `PlaceRequest → PlaceResponse` | Récupère une place par son ID |
| `UpdatePlace` | `UpdatePlaceRequest → UpdatePlaceResponse` | Occupe ou libère une place |

#### ✅ Méthode de mapping
```csharp
private PlaceMessage MapToProto(Place place)
```
Convertit un objet `Place` (C#) en `PlaceMessage` (Protocol Buffers).

---

### 2️⃣ Program.cs configuré

**Fichier** : `ParkingGrpc/Program.cs`

#### ✅ Services enregistrés
```csharp
builder.Services.AddGrpc();  // Service gRPC
builder.Services.AddSingleton<IPlaceRepository, PlaceRepository>();
builder.Services.AddSingleton<ICapteurRepository, CapteurRepository>();
builder.Services.AddSingleton<IEvenementRepository, EvenementRepository>();
builder.Services.AddScoped<IPlaceServiceBusiness, PlaceServiceBusiness>();
```

#### ✅ Service gRPC mappé
```csharp
app.MapGrpcService<PlaceGrpcService>();
```

#### ✅ Messages de démarrage
```
🚀 Serveur gRPC démarré !
📡 Écoute sur : http://localhost:5000 et https://localhost:5001
```

---

### 3️⃣ Ports configurés

**Fichier** : `ParkingGrpc/Properties/launchSettings.json`

| Profil | URLs |
|--------|------|
| **http** | http://localhost:5000 |
| **https** | https://localhost:5001 et http://localhost:5000 |

**Changement** : Ports standardisés de 5274/7217 vers **5000/5001**.

---

## 🎯 Différences clés avec REST API

| Aspect | REST API (ParkingApi) | gRPC (ParkingGrpc) |
|--------|------------------------|---------------------|
| **Port** | 5217 | 5000/5001 |
| **Protocole** | HTTP/1.1 | HTTP/2 |
| **Format** | JSON | Protocol Buffers (binaire) |
| **Contrôleur** | `PlaceController` | `PlaceGrpcService` |
| **Méthodes** | `ActionResult<T>` | `Task<T>` |
| **Injection** | `[FromBody]` | Paramètres directs |
| **Routes** | `/api/place`, `/api/place/1` | Service gRPC unifié |
| **Documentation** | Swagger UI | Pas de UI par défaut |

---

## 🚀 Lancer le serveur

### Commande
```powershell
cd ParkingGrpc
dotnet run
```

### Sortie attendue
```
🚀 Serveur gRPC démarré !
📡 Écoute sur : http://localhost:5000 et https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

---

## 🧪 Tester le serveur

### ❌ Impossible de tester via navigateur
Les endpoints gRPC **ne fonctionnent PAS** dans un navigateur web classique.

### ✅ Options de test

#### 1️⃣ Client .NET (PARTIE 5 du TP)
Créer une application console C# cliente :
```csharp
var channel = GrpcChannel.ForAddress("https://localhost:5001");
var client = new PlaceService.PlaceServiceClient(channel);

var response = await client.GetAllPlacesAsync(new Empty());
foreach (var place in response.Places)
{
    Console.WriteLine($"Place {place.Numero} - Étage {place.Etage}");
}
```

#### 2️⃣ grpcurl (ligne de commande)
```powershell
# Lister les services
grpcurl -plaintext localhost:5000 list

# Appeler GetAllPlaces
grpcurl -plaintext localhost:5000 place.PlaceService/GetAllPlaces

# Appeler GetPlace avec ID=1
grpcurl -plaintext -d '{"id": 1}' localhost:5000 place.PlaceService/GetPlace
```

#### 3️⃣ Postman (version récente avec support gRPC)
1. Créer une nouvelle requête **gRPC**
2. URL : `localhost:5000`
3. Importer le fichier `.proto`
4. Sélectionner la méthode (GetAllPlaces, GetPlace, UpdatePlace)
5. Envoyer

#### 4️⃣ BloomRPC (client GUI dédié gRPC)
1. Télécharger : https://github.com/bloomrpc/bloomrpc
2. Importer `place.proto`
3. Configurer l'URL : `localhost:5000`
4. Tester les méthodes

---

## 🔍 Logs du serveur

### Exemple de logs lors des appels

#### GetAllPlaces
```
[2026-03-04 10:15:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetAllPlaces - Début
[2026-03-04 10:15:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetAllPlaces - 12 places récupérées
```

#### GetPlace (succès)
```
[2026-03-04 10:16:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - ID: 1
[2026-03-04 10:16:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - Place n°101 trouvée
```

#### GetPlace (404)
```
[2026-03-04 10:17:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - ID: 999
[2026-03-04 10:17:00] warn: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - Place ID 999 non trouvée
```

#### UpdatePlace
```
[2026-03-04 10:18:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC UpdatePlace - ID: 1, EstOccupee: True
[2026-03-04 10:18:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC UpdatePlace - Place mise à jour avec succès
```

---

## ✅ Validation

### Build réussie
```
✅ ParkingConsole compilé (0,2s)
✅ ParkingGrpc compilé (4,4s)
✅ Aucune erreur
✅ Aucun avertissement (sauf aperçu .NET 10)
```

### Fichiers créés
- ✅ `Services/PlaceGrpcService.cs` (155 lignes)
- ✅ `Program.cs` modifié (38 lignes)
- ✅ `Properties/launchSettings.json` modifié (ports 5000/5001)

---

## 🎓 Concepts clés gRPC

| Concept | Explication |
|---------|-------------|
| **ServerCallContext** | Contexte de l'appel (metadata, cancellation, peer info) |
| **Task.FromResult** | Méthode synchrone retournant un Task |
| **MapToProto** | Mapper les objets C# → Protocol Buffers |
| **PlaceServiceBase** | Classe abstraite générée, à hériter |
| **MapGrpcService** | Enregistre le service dans le pipeline ASP.NET Core |

---

## 🔑 Résolution du conflit de noms

### ❌ Problème
```csharp
// Ambiguïté entre :
ParkingGrpc.Protos.PlaceService  // Service gRPC généré
ParkingConsole.Services.PlaceService  // Service métier
```

### ✅ Solution : Alias de namespace
```csharp
using PlaceServiceProto = ParkingGrpc.Protos.PlaceService;
using IPlaceServiceBusiness = ParkingConsole.Services.IPlaceService;

public class PlaceGrpcService : PlaceServiceProto.PlaceServiceBase
{
    private readonly IPlaceServiceBusiness _placeService;
    // ...
}
```

---

## ⏭️ Prochaine étape : PARTIE 5

**Client gRPC en C#** : Créer une application console pour appeler le serveur gRPC.

**Objectifs** :
- [ ] Créer un nouveau projet console
- [ ] Ajouter le package `Grpc.Net.Client`
- [ ] Copier le fichier `.proto` avec `GrpcServices="Client"`
- [ ] Implémenter un client testant les 3 méthodes RPC
- [ ] Afficher les résultats

---

**Date de génération** : 2026-03-04  
**Version .NET** : .NET 10  
**Version gRPC** : 2.64.0  
**Status** : ✅ Serveur opérationnel
