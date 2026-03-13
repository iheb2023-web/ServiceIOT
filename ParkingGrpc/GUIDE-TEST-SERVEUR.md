# 🧪 Guide de test du serveur gRPC

## ✅ Vérifier que le serveur fonctionne

### 1️⃣ Le serveur est lancé
Vous devriez voir dans la console :
```
🚀 Serveur gRPC démarré !
📡 Écoute sur : http://localhost:5000 et https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### 2️⃣ Test navigateur (endpoint racine uniquement)
Ouvrez : http://localhost:5000/

**Résultat attendu** :
```
Communication avec les endpoints gRPC doit être effectuée via un client gRPC.
Pour apprendre à créer un client, visitez : https://go.microsoft.com/fwlink/?linkid=2086909
```

⚠️ **Important** : Les endpoints gRPC (`GetAllPlaces`, etc.) **ne sont PAS accessibles** via navigateur !

---

## 🔧 Tester avec grpcurl (ligne de commande)

### Installation
```powershell
# Windows (avec Chocolatey)
choco install grpcurl

# Ou télécharger depuis
# https://github.com/fullstorydev/grpcurl/releases
```

### Commandes de test

#### Lister les services disponibles
```powershell
grpcurl -plaintext localhost:5000 list
```

**Résultat attendu** :
```
place.PlaceService
grpc.reflection.v1alpha.ServerReflection
```

#### Décrire le service PlaceService
```powershell
grpcurl -plaintext localhost:5000 describe place.PlaceService
```

#### Appeler GetAllPlaces
```powershell
grpcurl -plaintext localhost:5000 place.PlaceService/GetAllPlaces
```

**Résultat attendu** :
```json
{
  "places": [
    {
      "id": 1,
      "numero": 101,
      "etage": 1,
      "estOccupee": false,
      "dateDerniereMiseAJour": "2026-03-04T10:00:00",
      "description": "Côté entrée"
    },
    // ... 11 autres places
  ]
}
```

#### Appeler GetPlace (ID=1)
```powershell
grpcurl -plaintext -d '{\"id\": 1}' localhost:5000 place.PlaceService/GetPlace
```

**Résultat attendu** :
```json
{
  "place": {
    "id": 1,
    "numero": 101,
    "etage": 1,
    "estOccupee": false,
    "dateDerniereMiseAJour": "2026-03-04T10:00:00",
    "description": "Côté entrée"
  },
  "success": true,
  "message": "Place récupérée avec succès"
}
```

#### Appeler GetPlace (ID inexistant)
```powershell
grpcurl -plaintext -d '{\"id\": 999}' localhost:5000 place.PlaceService/GetPlace
```

**Résultat attendu** :
```json
{
  "success": false,
  "message": "La place avec l'ID 999 n'existe pas."
}
```

#### Appeler UpdatePlace (occuper la place 1)
```powershell
grpcurl -plaintext -d '{\"id\": 1, \"estOccupee\": true}' localhost:5000 place.PlaceService/UpdatePlace
```

**Résultat attendu** :
```json
{
  "place": {
    "id": 1,
    "numero": 101,
    "etage": 1,
    "estOccupee": true,
    "dateDerniereMiseAJour": "2026-03-04T10:05:00",
    "description": "Côté entrée"
  },
  "success": true,
  "message": "Place mise à jour avec succès"
}
```

#### Appeler UpdatePlace (libérer la place 1)
```powershell
grpcurl -plaintext -d '{\"id\": 1, \"estOccupee\": false}' localhost:5000 place.PlaceService/UpdatePlace
```

---

## 🧪 Tester avec Postman (version récente)

### Configuration
1. Créer une nouvelle requête de type **gRPC**
2. URL : `localhost:5000`
3. Importer le fichier `.proto` :
   - Cliquer sur "Import .proto file"
   - Sélectionner : `D:\Mes études\...\ParkingGrpc\Protos\place.proto`

### Tests

#### GetAllPlaces
- Service : `place.PlaceService`
- Method : `GetAllPlaces`
- Payload : (vide)
- Cliquer sur **Invoke**

#### GetPlace
- Service : `place.PlaceService`
- Method : `GetPlace`
- Payload :
```json
{
  "id": 1
}
```

#### UpdatePlace
- Service : `place.PlaceService`
- Method : `UpdatePlace`
- Payload :
```json
{
  "id": 1,
  "est_occupee": true
}
```

---

## 📊 Vérifier les logs du serveur

Pendant les tests, observez la console du serveur pour voir les logs :

### Logs attendus
```
[2026-03-04 10:15:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetAllPlaces - Début
[2026-03-04 10:15:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetAllPlaces - 12 places récupérées

[2026-03-04 10:16:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - ID: 1
[2026-03-04 10:16:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC GetPlace - Place n°101 trouvée

[2026-03-04 10:17:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC UpdatePlace - ID: 1, EstOccupee: True
[2026-03-04 10:17:00] info: ParkingGrpc.Services.PlaceGrpcService[0]
      gRPC UpdatePlace - Place mise à jour avec succès
```

---

## ⚠️ Résolution de problèmes

### Erreur : Port déjà utilisé
```
Unable to bind to https://localhost:5001
```

**Solution** : Un autre service utilise le port 5001. Modifiez dans `launchSettings.json` :
```json
"applicationUrl": "https://localhost:5002;http://localhost:5003"
```

### Erreur : gRPC request failed
```
Code: Unimplemented
Message: Service is unimplemented
```

**Solution** : Le service n'est pas mappé. Vérifiez dans `Program.cs` :
```csharp
app.MapGrpcService<PlaceGrpcService>();
```

### Erreur : Failed to connect
```
Error: failed to connect to localhost:5000
```

**Solutions** :
1. Vérifier que le serveur est bien lancé
2. Essayer HTTP au lieu de HTTPS : `localhost:5000` au lieu de `localhost:5001`
3. Utiliser l'option `-plaintext` avec grpcurl pour HTTP

---

## ✅ Checklist de validation

- [ ] Le serveur démarre sans erreur
- [ ] Message "🚀 Serveur gRPC démarré !" affiché
- [ ] Ports 5000 et 5001 en écoute
- [ ] Endpoint racine `/` accessible via navigateur
- [ ] grpcurl liste le service `place.PlaceService`
- [ ] GetAllPlaces retourne 12 places
- [ ] GetPlace(1) retourne la place n°101
- [ ] GetPlace(999) retourne success=false
- [ ] UpdatePlace occupe correctement une place
- [ ] Les logs du serveur s'affichent pour chaque appel

---

## 🎯 Prochaines étapes

Une fois le serveur validé, vous pouvez :
1. **PARTIE 5** : Créer un client gRPC en C# (console)
2. **PARTIE 6** : Ajouter d'autres méthodes RPC (CreatePlace, DeletePlace, GetPlacesByEtage, etc.)
3. **PARTIE 7** : Implémenter le streaming (Server Streaming, Client Streaming, Bidirectional Streaming)

---

**Bon test ! 🚀**
