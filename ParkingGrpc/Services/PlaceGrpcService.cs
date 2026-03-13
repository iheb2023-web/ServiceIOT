using Grpc.Core;
using ParkingGrpc.Protos;
using ParkingConsole.Models;
using PlaceServiceProto = ParkingGrpc.Protos.PlaceService;
using IPlaceServiceBusiness = ParkingConsole.Services.IPlaceService;

namespace ParkingGrpc.Services;

/// <summary>
/// Implémentation du service gRPC pour les places
/// </summary>
public class PlaceGrpcService : PlaceServiceProto.PlaceServiceBase
{
    private readonly IPlaceServiceBusiness _placeService;
    private readonly ILogger<PlaceGrpcService> _logger;

    public PlaceGrpcService(IPlaceServiceBusiness placeService, ILogger<PlaceGrpcService> logger)
    {
        _placeService = placeService;
        _logger = logger;
    }

    /// <summary>
    /// Récupère toutes les places
    /// </summary>
    public override Task<PlaceList> GetAllPlaces(Empty request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC GetAllPlaces - Début");

        var places = _placeService.ObtenirToutesLesPlaces();
        var response = new PlaceList();

        foreach (var place in places)
        {
            response.Places.Add(MapToProto(place));
        }

        _logger.LogInformation("gRPC GetAllPlaces - {Count} places récupérées", places.Count);

        return Task.FromResult(response);
    }

    /// <summary>
    /// Récupère une place par ID
    /// </summary>
    public override Task<PlaceResponse> GetPlace(PlaceRequest request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC GetPlace - ID: {Id}", request.Id);

        var place = _placeService.ObtenirPlace(request.Id);

        if (place == null)
        {
            _logger.LogWarning("gRPC GetPlace - Place ID {Id} non trouvée", request.Id);
            
            return Task.FromResult(new PlaceResponse
            {
                Success = false,
                Message = $"La place avec l'ID {request.Id} n'existe pas."
            });
        }

        _logger.LogInformation("gRPC GetPlace - Place n°{Numero} trouvée", place.Numero);

        return Task.FromResult(new PlaceResponse
        {
            Place = MapToProto(place),
            Success = true,
            Message = "Place récupérée avec succès"
        });
    }

    /// <summary>
    /// Met à jour une place
    /// </summary>
    public override Task<UpdatePlaceResponse> UpdatePlace(UpdatePlaceRequest request, ServerCallContext context)
    {
        _logger.LogInformation(
            "gRPC UpdatePlace - ID: {Id}, EstOccupee: {EstOccupee}",
            request.Id,
            request.EstOccupee
        );

        // Vérifier que la place existe
        var place = _placeService.ObtenirPlace(request.Id);
        if (place == null)
        {
            _logger.LogWarning("gRPC UpdatePlace - Place ID {Id} non trouvée", request.Id);

            return Task.FromResult(new UpdatePlaceResponse
            {
                Success = false,
                Message = $"La place avec l'ID {request.Id} n'existe pas."
            });
        }

        // Mettre à jour via le service métier
        bool success;
        if (request.EstOccupee)
        {
            success = _placeService.OccuperPlace(request.Id);
        }
        else
        {
            success = _placeService.LibererPlace(request.Id);
        }

        if (!success)
        {
            _logger.LogError("gRPC UpdatePlace - Échec de la mise à jour");

            return Task.FromResult(new UpdatePlaceResponse
            {
                Success = false,
                Message = "Impossible de mettre à jour la place."
            });
        }

        // Récupérer la place mise à jour
        place = _placeService.ObtenirPlace(request.Id);

        _logger.LogInformation("gRPC UpdatePlace - Place mise à jour avec succès");

        return Task.FromResult(new UpdatePlaceResponse
        {
            Place = MapToProto(place!),
            Success = true,
            Message = "Place mise à jour avec succès"
        });
    }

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

    /// <summary>
    /// Convertit une Place (C#) en PlaceMessage (Protobuf)
    /// </summary>
    private PlaceMessage MapToProto(Place place)
    {
        return new PlaceMessage
        {
            Id = place.Id,
            Numero = place.Numero,
            Etage = place.Etage,
            EstOccupee = place.EstOccupee,
            DateDerniereMiseAJour = place.DateDerniereMiseAJour.ToString("yyyy-MM-ddTHH:mm:ss"),
            Description = place.Description
        };
    }
}
