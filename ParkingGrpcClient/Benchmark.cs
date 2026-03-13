using System.Diagnostics;
using Grpc.Net.Client;
using ParkingGrpc.Protos;

namespace ParkingGrpcClient;

/// <summary>
/// Classe pour comparer les performances REST vs gRPC
/// </summary>
public class Benchmark
{
    private readonly PlaceService.PlaceServiceClient _grpcClient;
    private readonly HttpClient _restClient;

    public Benchmark()
    {
        // Client gRPC (HTTP pour éviter les problèmes de certificat en dev)
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
        var channel = GrpcChannel.ForAddress("http://localhost:5000");
        _grpcClient = new PlaceService.PlaceServiceClient(channel);

        // Client REST
        _restClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5217") // Port de l'API REST
        };
    }

    public async Task RunBenchmark(int iterations = 1000)
    {
        Console.WriteLine($"\n━━━ BENCHMARK : {iterations} itérations ━━━\n");

        Console.WriteLine("⏳ Warm-up (premières requêtes pour initialiser les connexions)...");
        
        // Warm-up (ignorer les premières requêtes pour éviter les temps de connexion)
        try
        {
            await _grpcClient.GetAllPlacesAsync(new Empty());
            Console.WriteLine("   ✅ gRPC warm-up OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ❌ Erreur gRPC warm-up : {ex.Message}");
            Console.WriteLine("   ⚠️  Assurez-vous que le serveur gRPC est lancé (port 5000)");
            return;
        }

        try
        {
            await _restClient.GetAsync("/api/place");
            Console.WriteLine("   ✅ REST warm-up OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ❌ Erreur REST warm-up : {ex.Message}");
            Console.WriteLine("   ⚠️  Assurez-vous que l'API REST est lancée (port 5217)");
            return;
        }

        Console.WriteLine("\n⏱️  Lancement du benchmark...\n");

        // Benchmark gRPC
        Console.WriteLine("🔄 Test gRPC en cours...");
        var grpcTime = await BenchmarkGrpc(iterations);
        Console.WriteLine($"   ✅ Terminé en {grpcTime:F2} ms");

        // Benchmark REST
        Console.WriteLine("🔄 Test REST en cours...");
        var restTime = await BenchmarkRest(iterations);
        Console.WriteLine($"   ✅ Terminé en {restTime:F2} ms");

        // Afficher les résultats
        Console.WriteLine("\n╔══════════════════════════════════════════════╗");
        Console.WriteLine("║          RÉSULTATS DU BENCHMARK              ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝\n");

        Console.WriteLine($"📊 gRPC : {grpcTime:F2} ms pour {iterations} requêtes");
        Console.WriteLine($"           Moyenne : {grpcTime / iterations:F3} ms/requête");
        Console.WriteLine($"           Débit : {iterations / (grpcTime / 1000):F0} req/s\n");

        Console.WriteLine($"📊 REST : {restTime:F2} ms pour {iterations} requêtes");
        Console.WriteLine($"           Moyenne : {restTime / iterations:F3} ms/requête");
        Console.WriteLine($"           Débit : {iterations / (restTime / 1000):F0} req/s\n");

        double speedup = restTime / grpcTime;
        double percentageFaster = ((restTime - grpcTime) / restTime) * 100;

        Console.WriteLine($"🚀 gRPC est {speedup:F2}× plus rapide que REST");
        Console.WriteLine($"💡 Gain de performance : {percentageFaster:F1}%\n");

        // Analyse détaillée
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("ANALYSE");
        Console.WriteLine("═══════════════════════════════════════════════\n");

        if (speedup >= 5)
        {
            Console.WriteLine("⭐ Excellent ! gRPC montre une supériorité écrasante.");
            Console.WriteLine("   Idéal pour les communications inter-services à haute fréquence.");
        }
        else if (speedup >= 3)
        {
            Console.WriteLine("✅ Très bon ! gRPC offre des gains significatifs.");
            Console.WriteLine("   Recommandé pour les microservices et l'IoT.");
        }
        else if (speedup >= 1.5)
        {
            Console.WriteLine("👍 Bon ! gRPC apporte une amélioration notable.");
            Console.WriteLine("   Utile pour réduire la latence réseau.");
        }
        else
        {
            Console.WriteLine("ℹ️  Les deux technologies se valent dans ce scénario.");
            Console.WriteLine("   Le choix dépendra d'autres facteurs (outillage, équipe, etc.).");
        }

        Console.WriteLine("\n💡 Facteurs de performance gRPC :");
        Console.WriteLine("   • Protocol Buffers (binaire vs JSON texte)");
        Console.WriteLine("   • HTTP/2 (multiplexage vs HTTP/1.1)");
        Console.WriteLine("   • Sérialisation optimisée");
        Console.WriteLine("   • Connexions persistantes\n");
    }

    private async Task<double> BenchmarkGrpc(int iterations)
    {
        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            await _grpcClient.GetAllPlacesAsync(new Empty());
        }

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private async Task<double> BenchmarkRest(int iterations)
    {
        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            var response = await _restClient.GetAsync("/api/place");
            // Lire le contenu pour une comparaison équitable
            await response.Content.ReadAsStringAsync();
        }

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }
}
