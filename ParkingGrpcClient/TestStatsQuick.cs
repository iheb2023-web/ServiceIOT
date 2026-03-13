using Grpc.Net.Client;
using ParkingGrpc.Protos;

// Script de test rapide pour GetStats uniquement

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║   TEST RAPIDE : GetStats (Statistiques du parking)          ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

// Configuration du client
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
using var channel = GrpcChannel.ForAddress("http://localhost:5000");
var client = new PlaceService.PlaceServiceClient(channel);

try
{
    Console.WriteLine("🔄 Connexion au serveur gRPC...\n");

    // Appel de GetStats
    var statsResponse = await client.GetStatsAsync(new Empty());

    // Affichage des statistiques
    Console.WriteLine("📊 STATISTIQUES DU PARKING");
    Console.WriteLine("══════════════════════════════════════════════════════════════");
    Console.WriteLine($"  Total de places         : {statsResponse.TotalPlaces}");
    Console.WriteLine($"  Places libres           : {statsResponse.PlacesLibres}");
    Console.WriteLine($"  Places occupées         : {statsResponse.PlacesOccupees}");
    Console.WriteLine($"  Taux d'occupation       : {statsResponse.TauxOccupation:F2}%");
    Console.WriteLine("══════════════════════════════════════════════════════════════\n");

    // Calcul de la jauge visuelle
    int barLength = 50;
    int filledLength = (int)((statsResponse.TauxOccupation / 100.0) * barLength);
    string bar = new string('█', filledLength) + new string('░', barLength - filledLength);
    
    Console.WriteLine("📈 JAUGE D'OCCUPATION");
    Console.Write("  [");
    
    // Couleur selon le taux
    if (statsResponse.TauxOccupation < 50)
        Console.ForegroundColor = ConsoleColor.Green;
    else if (statsResponse.TauxOccupation < 80)
        Console.ForegroundColor = ConsoleColor.Yellow;
    else
        Console.ForegroundColor = ConsoleColor.Red;
    
    Console.Write(bar);
    Console.ResetColor();
    Console.WriteLine($"] {statsResponse.TauxOccupation:F1}%\n");

    // Recommandations
    Console.WriteLine("💡 ÉTAT DU PARKING");
    if (statsResponse.TauxOccupation < 30)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  ✅ Parking disponible - Beaucoup de places libres");
    }
    else if (statsResponse.TauxOccupation < 70)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ⚠️  Occupation moyenne - Places encore disponibles");
    }
    else if (statsResponse.TauxOccupation < 90)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  🟠 Occupation élevée - Peu de places restantes");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  🔴 Parking presque plein - Très peu de places");
    }
    Console.ResetColor();

    // Détails supplémentaires
    Console.WriteLine($"\n📍 DÉTAILS");
    Console.WriteLine($"  Dernière mise à jour    : {DateTime.Now:HH:mm:ss}");
    Console.WriteLine($"  Capacité restante       : {statsResponse.PlacesLibres} / {statsResponse.TotalPlaces}");
    
    double pourcentageLibre = 100 - statsResponse.TauxOccupation;
    Console.WriteLine($"  Places disponibles      : {pourcentageLibre:F2}%");

    Console.WriteLine("\n✅ Test réussi !");
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n❌ Erreur : {ex.Message}");
    Console.ResetColor();
    Console.WriteLine("\n⚠️  Assurez-vous que le serveur gRPC est lancé :");
    Console.WriteLine("   cd ParkingGrpc");
    Console.WriteLine("   dotnet run");
}
