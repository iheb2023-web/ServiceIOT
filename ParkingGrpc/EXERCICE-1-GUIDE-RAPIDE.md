# 🎯 GUIDE RAPIDE - EXERCICE 1

## ⚡ Démarrage rapide

### Option 1 : Script automatisé
```powershell
cd ParkingGrpc
.\test-exercice-1.ps1
```

### Option 2 : Manuellement

#### Terminal 1 - Serveur gRPC
```powershell
cd ParkingGrpc
dotnet run
```

#### Terminal 2 - Client avec Test 6
```powershell
cd ParkingGrpcClient
dotnet run
```

**Note :** Tapez "n" si vous ne souhaitez pas lancer le benchmark (ou "o" pour comparer REST vs gRPC).

---

## 📝 Ce qui a été implémenté

### 1. Message Protobuf
```protobuf
message EtageRequest {
  int32 etage = 1;
}
```

### 2. Méthode RPC
```protobuf
rpc GetPlacesByEtage (EtageRequest) returns (PlaceList);
```

### 3. Implémentation serveur
```csharp
public override Task<PlaceList> GetPlacesByEtage(EtageRequest request, ServerCallContext context)
{
    var toutesLesPlaces = _placeService.ObtenirToutesLesPlaces();
    var placesEtage = toutesLesPlaces.Where(p => p.Etage == request.Etage).ToList();
    // ...
}
```

### 4. Test client (Test 6)
```csharp
var etageRequest = new EtageRequest { Etage = 1 };
var etageResponse = await client.GetPlacesByEtageAsync(etageRequest);
```

---

## 🧪 Résultat du Test 6

Vous devriez voir :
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

## 🔧 Commandes utiles

### Synchroniser le .proto (si nécessaire)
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

### Vérifier les processus en cours
```powershell
Get-Process | Where-Object { $_.ProcessName -like "*Parking*" }
```

### Arrêter le serveur
Dans le terminal du serveur, appuyez sur `Ctrl+C`

---

## ⚠️ Dépannage

### Erreur "EtageRequest introuvable"
**Solution :** Synchronisez le fichier .proto et recompilez le client
```powershell
Copy-Item ParkingGrpc\Protos\place.proto ParkingGrpcClient\Protos\place.proto -Force
cd ParkingGrpcClient
dotnet build
```

### Erreur "GetPlacesByEtageAsync n'existe pas"
**Cause :** Le code généré n'a pas été mis à jour
**Solution :** Recompilez le projet client après avoir copié le .proto

### Le serveur ne démarre pas (fichier verrouillé)
**Solution :** Arrêtez le processus existant
```powershell
Stop-Process -Name "ParkingGrpc" -Force
```

---

## 📚 Documentation complète

Consultez `EXERCICE-1-RECAPITULATIF.md` pour plus de détails sur l'implémentation.

---

## ✅ Checklist

- [x] Message `EtageRequest` ajouté dans `place.proto`
- [x] Méthode RPC `GetPlacesByEtage` déclarée dans le service
- [x] Implémentation dans `PlaceGrpcService.cs` avec logging
- [x] Test 6 ajouté dans le client `Program.cs`
- [x] Fichier .proto synchronisé avec le client
- [x] Compilation réussie (serveur et client)
- [x] Test fonctionnel avec résultats attendus

**🎉 Exercice 1 terminé !**
