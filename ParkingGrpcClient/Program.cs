using Grpc.Net.Client;
using ParkingGrpc.Protos;

Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║   CLIENT gRPC - Parking Intelligent     ║");
Console.WriteLine("╚══════════════════════════════════════════╝\n");

// =============================================
// CONNEXION AU SERVEUR gRPC
// =============================================

// Créer un canal de communication (HTTP pour éviter les problèmes de certificat SSL en développement)
// Note : HTTP/2 non chiffré nécessite une configuration spéciale
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
using var channel = GrpcChannel.ForAddress("http://localhost:5000");

// Créer le client gRPC
var client = new PlaceService.PlaceServiceClient(channel);

Console.WriteLine("✅ Connexion au serveur gRPC établie\n");

// =============================================
// TEST 1 : GetAllPlaces
// =============================================

Console.WriteLine("━━━ Test 1 : GetAllPlaces ━━━\n");

var allPlacesResponse = await client.GetAllPlacesAsync(new Empty());

Console.WriteLine($"Nombre de places récupérées : {allPlacesResponse.Places.Count}\n");

foreach (var place in allPlacesResponse.Places)
{
    string etat = place.EstOccupee ? "OCCUPÉE" : "LIBRE";
    Console.WriteLine($"  Place n°{place.Numero} | Étage {place.Etage} | {etat}");
}

// =============================================
// TEST 2 : GetPlace (place existante)
// =============================================

Console.WriteLine("\n━━━ Test 2 : GetPlace (ID 1) ━━━\n");

var placeRequest = new PlaceRequest { Id = 1 };
var placeResponse = await client.GetPlaceAsync(placeRequest);

if (placeResponse.Success)
{
    var place = placeResponse.Place;
    Console.WriteLine($"✅ {placeResponse.Message}");
    Console.WriteLine($"  Place n°{place.Numero}");
    Console.WriteLine($"  Étage : {place.Etage}");
    Console.WriteLine($"  État : {(place.EstOccupee ? "Occupée" : "Libre")}");
    Console.WriteLine($"  Description : {place.Description}");
}
else
{
    Console.WriteLine($"❌ {placeResponse.Message}");
}

// =============================================
// TEST 3 : GetPlace (place inexistante)
// =============================================

Console.WriteLine("\n━━━ Test 3 : GetPlace (ID 999 - inexistante) ━━━\n");

var invalidRequest = new PlaceRequest { Id = 999 };
var invalidResponse = await client.GetPlaceAsync(invalidRequest);

if (invalidResponse.Success)
{
    Console.WriteLine($"✅ {invalidResponse.Message}");
}
else
{
    Console.WriteLine($"❌ {invalidResponse.Message}");
}

// =============================================
// TEST 4 : UpdatePlace (occuper une place)
// =============================================

Console.WriteLine("\n━━━ Test 4 : UpdatePlace (Occuper la place 2) ━━━\n");

var updateRequest = new UpdatePlaceRequest 
{ 
    Id = 2, 
    EstOccupee = true 
};
var updateResponse = await client.UpdatePlaceAsync(updateRequest);

if (updateResponse.Success)
{
    Console.WriteLine($"✅ {updateResponse.Message}");
    var place = updateResponse.Place;
    Console.WriteLine($"  Place n°{place.Numero} est maintenant {(place.EstOccupee ? "OCCUPÉE" : "LIBRE")}");
}
else
{
    Console.WriteLine($"❌ {updateResponse.Message}");
}

// =============================================
// TEST 5 : UpdatePlace (libérer une place)
// =============================================

Console.WriteLine("\n━━━ Test 5 : UpdatePlace (Libérer la place 2) ━━━\n");

var releaseRequest = new UpdatePlaceRequest 
{ 
    Id = 2, 
    EstOccupee = false 
};
var releaseResponse = await client.UpdatePlaceAsync(releaseRequest);

if (releaseResponse.Success)
{
    Console.WriteLine($"✅ {releaseResponse.Message}");
    var place = releaseResponse.Place;
    Console.WriteLine($"  Place n°{place.Numero} est maintenant {(place.EstOccupee ? "OCCUPÉE" : "LIBRE")}");
}
else
{
    Console.WriteLine($"❌ {releaseResponse.Message}");
}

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

// =============================================
// FIN DES TESTS
// =============================================

Console.WriteLine("\n╔══════════════════════════════════════════╗");
Console.WriteLine("║   Tests terminés avec succès !           ║");
Console.WriteLine("╚══════════════════════════════════════════╝");

// =============================================
// BENCHMARK REST vs gRPC
// =============================================

Console.WriteLine("\n\n⏱️  Voulez-vous lancer un benchmark REST vs gRPC ? (o/n)");
var response = Console.ReadLine();

if (response?.ToLower() == "o")
{
    Console.WriteLine("\n⚠️  Assurez-vous que l'API REST (ParkingApi) est lancée sur le port 5217");
    Console.WriteLine("Appuyez sur Entrée pour continuer...");
    Console.ReadLine();

    var benchmark = new ParkingGrpcClient.Benchmark();
    await benchmark.RunBenchmark(1000);
}
