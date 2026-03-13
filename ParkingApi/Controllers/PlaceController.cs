
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ParkingConsole.Models;
using ParkingConsole.Services;
using ParkingApi.Models;
using ParkingApi.Configuration;

namespace ParkingApi.Controllers;

// [ApiController] active des comportements automatiques (validation, erreurs 400, etc.)
[ApiController]
// [Route] définit le préfixe de toutes les routes de ce contrôleur
[Route("api/[controller]")]
public class PlaceController : ControllerBase
{
    // Injection de dépendances : le service est fourni automatiquement par ASP.NET Core
    private readonly IPlaceService _placeService;
    private readonly ILogger<PlaceController> _logger;
    private readonly ParkingSettings _settings;

    public PlaceController(
        IPlaceService placeService, 
        ILogger<PlaceController> logger,
        IOptions<ParkingSettings> settings)
    {
        _placeService = placeService;
        _logger = logger;
        _settings = settings.Value;
    }

    /// <summary>
    /// Récupère toutes les places du parking avec pagination
    /// </summary>
    /// <param name="page">Numéro de la page (défaut: 1)</param>
    /// <param name="pageSize">Nombre d'éléments par page (défaut: 10)</param>
    /// <returns>Résultat paginé des places</returns>

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<PagedResult<Place>> GetAllPlaces([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation(
            "Récupération de toutes les places - Page: {Page}, PageSize: {PageSize}",
            page,
            pageSize
        );

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        List<Place> allPlaces = _placeService.ObtenirToutesLesPlaces();
        stopwatch.Stop();

        _logger.LogInformation(
            "Places récupérées avec succès - Count: {Count}, Duration: {DurationMs}ms, Page: {Page}, PageSize: {PageSize}",
            allPlaces.Count,
            stopwatch.ElapsedMilliseconds,
            page,
            pageSize
        );

        // Valider les paramètres
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100; // Limiter la taille max pour éviter les abus

        // Calculer la pagination
        int totalItems = allPlaces.Count;
        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        // Extraire les éléments de la page demandée
        var items = allPlaces
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Créer le résultat paginé
        var pagedResult = new PagedResult<Place>
        {
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };

        _logger.LogDebug(
            "Pagination appliquée - Page: {Page}, TotalPages: {TotalPages}, ItemCount: {ItemCount}, TotalItems: {TotalItems}",
            page,
            totalPages,
            items.Count,
            totalItems
        );

        return Ok(pagedResult);
    }


    /// <summary>
    /// Récupère uniquement les places libres
    /// </summary>
    /// <returns>Liste des places disponibles</returns>
    [HttpGet("libres")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Place>> GetPlacesLibres()
    {
        _logger.LogInformation("Récupération des places libres");

        List<Place> placesLibres = _placeService.ChercherPlacesLibres();
        int totalPlaces = _placeService.ObtenirNombreTotalPlaces();

        _logger.LogInformation(
            "Places libres récupérées - PlacesLibres: {PlacesLibres}, TotalPlaces: {TotalPlaces}, TauxLibre: {TauxLibre}%",
            placesLibres.Count,
            totalPlaces,
            totalPlaces > 0 ? Math.Round((double)placesLibres.Count / totalPlaces * 100, 2) : 0
        );

        return Ok(placesLibres);
    }

    /// <summary>
    /// Récupère un résumé de l'état du parking
    /// </summary>
    /// <returns>Statistiques du parking</returns>
    [HttpGet("resume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetResume()
    {
        _logger.LogInformation("Récupération du résumé du parking");

        var resume = new
        {
            Total = _placeService.ObtenirNombreTotalPlaces(),
            Libres = _placeService.ObtenirNombrePlacesLibres(),
            Occupees = _placeService.ObtenirNombrePlacesOccupees(),
            TauxOccupation = _placeService.ObtenirTauxOccupation()
        };

        _logger.LogInformation(
            "Résumé du parking - Total: {Total}, Libres: {Libres}, Occupees: {Occupees}, TauxOccupation: {TauxOccupation}%",
            resume.Total,
            resume.Libres,
            resume.Occupees,
            resume.TauxOccupation
        );

        return Ok(resume);
    }

    /// <summary>
    /// Récupère une place spécifique par son ID
    /// </summary>
    /// <param name="id">L'ID de la place</param>
    /// <returns>La place correspondante</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Place> GetPlaceById(int id)
    {
        _logger.LogDebug("Recherche de la place - PlaceId: {PlaceId}", id);

        Place? place = _placeService.ObtenirPlace(id);

        if (place == null)
        {
            _logger.LogWarning("Place non trouvée - PlaceId: {PlaceId}", id);
            return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
        }

        _logger.LogInformation(
            "Place trouvée - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}, EstOccupee: {EstOccupee}",
            id,
            place.Numero,
            place.Etage,
            place.EstOccupee
        );
        return Ok(place);
    }

    /// <summary>
    /// Récupère toutes les places d'un étage spécifique
    /// </summary>
    /// <param name="etage">Numéro de l'étage</param>
    /// <returns>Liste des places de l'étage</returns>
    [HttpGet("etage/{etage}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Place>> GetPlacesByEtage(int etage)
    {
        _logger.LogInformation("Récupération des places par étage - Etage: {Etage}", etage);

        List<Place> places = _placeService.ObtenirParEtage(etage);
        int placesOccupees = places.Count(p => p.EstOccupee);

        _logger.LogInformation(
            "Places de l'étage récupérées - Etage: {Etage}, Total: {Total}, Occupees: {Occupees}, Libres: {Libres}",
            etage,
            places.Count,
            placesOccupees,
            places.Count - placesOccupees
        );

        return Ok(places);
    }

    /// <summary>
    /// Crée une nouvelle place dans le parking
    /// </summary>
    /// <param name="request">Les données de la nouvelle place</param>
    /// <returns>La place créée</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Place>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<Place>> CreatePlace([FromBody] CreatePlaceRequest request)
    {
        _logger.LogInformation(
            "Création d'une nouvelle place - Numero: {Numero}, Etage: {Etage}, Description: {Description}",
            request.Numero,
            request.Etage,
            request.Description
        );

        // Vérifier que le numéro n'existe pas déjà
        var places = _placeService.ObtenirToutesLesPlaces();
        if (places.Any(p => p.Numero == request.Numero && p.Etage == request.Etage))
        {
            _logger.LogWarning(
                "Place en doublon détectée - Numero: {Numero}, Etage: {Etage}",
                request.Numero,
                request.Etage
            );
            return BadRequest(ApiResponse<Place>.ErrorResponse(
                $"Une place n°{request.Numero} existe déjà à l'étage {request.Etage}",
                new List<string> { "Numéro de place en doublon" }
            ));
        }

        // Créer la nouvelle place
        int newId = places.Any() ? places.Max(p => p.Id) + 1 : 1;
        Place newPlace = new Place(newId, request.Numero, request.Etage, request.Description);

        // Ajouter via le service
        _placeService.AjouterPlace(newPlace);

        _logger.LogInformation(
            "Place créée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}, Description: {Description}",
            newPlace.Id,
            newPlace.Numero,
            newPlace.Etage,
            newPlace.Description
        );

        return CreatedAtAction(
            nameof(GetPlaceById),
            new { id = newPlace.Id },
            ApiResponse<Place>.SuccessResponse(newPlace, "Place créée avec succès")
        );
    }

    /// <summary>
    /// Met à jour l'état d'une place (occupée/libre)
    /// </summary>
    /// <param name="id">L'ID de la place</param>
    /// <param name="request">L'état à appliquer</param>
    /// <returns>La place mise à jour</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Place> UpdatePlace(int id, [FromBody] UpdatePlaceRequest request)
    {
        using (_logger.BeginScope("UpdatePlace - PlaceId: {PlaceId}", id))
        {
            _logger.LogInformation(
                "Tentative de mise à jour de place - PlaceId: {PlaceId}, NouvelEtat: {NouvelEtat}",
                id,
                request.EstOccupee ? "Occupée" : "Libre"
            );

            // Vérifier que la place existe
            Place? place = _placeService.ObtenirPlace(id);
            if (place == null)
            {
                _logger.LogWarning("Place non trouvée lors de la mise à jour - PlaceId: {PlaceId}", id);
                return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
            }

            // Vérifier si l'état a réellement changé
            if (place.EstOccupee == request.EstOccupee)
            {
                _logger.LogWarning(
                    "Aucun changement d'état détecté - PlaceId: {PlaceId}, Numero: {Numero}, EtatActuel: {EtatActuel}",
                    id,
                    place.Numero,
                    request.EstOccupee ? "Occupée" : "Libre"
                );
                return BadRequest(new { message = $"La place est déjà {(request.EstOccupee ? "occupée" : "libre")}." });
            }

            // Mettre à jour l'état via le service métier
            bool success;
            if (request.EstOccupee)
            {
                success = _placeService.OccuperPlace(id);
                _logger.LogInformation(
                    "Place occupée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}",
                    id,
                    place.Numero,
                    place.Etage
                );

                // Vérifier le seuil d'alerte après occupation
                double tauxOccupation = _placeService.ObtenirTauxOccupation();
                if (tauxOccupation >= _settings.SeuilAlerteOccupation)
                {
                    _logger.LogWarning(
                        "⚠️ ALERTE : Taux d'occupation à {Taux}% (seuil: {Seuil}%)",
                        tauxOccupation,
                        _settings.SeuilAlerteOccupation
                    );
                }
            }
            else
            {
                success = _placeService.LibererPlace(id);
                _logger.LogInformation(
                    "Place libérée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}",
                    id,
                    place.Numero,
                    place.Etage
                );
            }

            if (!success)
            {
                _logger.LogError(
                    "Échec de la mise à jour de la place - PlaceId: {PlaceId}, Numero: {Numero}",
                    id,
                    place.Numero
                );
                return BadRequest(new { message = "Impossible de mettre à jour la place." });
            }

            // Récupérer la place mise à jour
            place = _placeService.ObtenirPlace(id);

            _logger.LogInformation(
                "Mise à jour terminée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}, NouvelEtat: {NouvelEtat}",
                place!.Id,
                place.Numero,
                place.Etage,
                place.EstOccupee ? "Occupée" : "Libre"
            );
            return Ok(place);
        }
    }

    /// <summary>
    /// Supprime une place du parking
    /// </summary>
    /// <param name="id">L'ID de la place à supprimer</param>
    /// <returns>Aucun contenu si succès</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeletePlace(int id)
    {
        _logger.LogInformation("Tentative de suppression de place - PlaceId: {PlaceId}", id);

        // Vérifier que la place existe
        Place? place = _placeService.ObtenirPlace(id);
        if (place == null)
        {
            _logger.LogWarning("Place non trouvée lors de la suppression - PlaceId: {PlaceId}", id);
            return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
        }

        _logger.LogInformation(
            "Suppression de place - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}, EtatActuel: {EtatActuel}",
            id,
            place.Numero,
            place.Etage,
            place.EstOccupee ? "Occupée" : "Libre"
        );

        bool success = _placeService.SupprimerPlace(id);

        if (!success)
        {
            _logger.LogError(
                "Échec de la suppression de place - PlaceId: {PlaceId}, Numero: {Numero}",
                id,
                place.Numero
            );
            return NotFound(new { message = "Impossible de supprimer cette place." });
        }

        _logger.LogInformation(
            "Place supprimée avec succès - PlaceId: {PlaceId}, Numero: {Numero}, Etage: {Etage}",
            id,
            place.Numero,
            place.Etage
        );
        return NoContent();
    }

    /// <summary>
    /// Récupère les statistiques détaillées du parking
    /// </summary>
    /// <returns>Statistiques globales et par étage</returns>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<StatistiquesParkingResponse>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<StatistiquesParkingResponse>> GetStats()
    {
        _logger.LogInformation("Récupération des statistiques du parking");

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        List<Place> allPlaces = _placeService.ObtenirToutesLesPlaces();

        // Statistiques globales
        int totalPlaces = allPlaces.Count;
        int placesOccupees = allPlaces.Count(p => p.EstOccupee);
        int placesLibres = totalPlaces - placesOccupees;
        double tauxOccupationGlobal = totalPlaces > 0 ? (placesOccupees * 100.0 / totalPlaces) : 0;

        // Générer un temps moyen d'occupation simulé global (basé sur le nombre de places occupées)
        var random = new Random();
        int tempsMoyenGlobal = placesOccupees > 0 ? random.Next(30, 180) : 0;

        // Statistiques par étage
        var statsParEtage = allPlaces
            .GroupBy(p => p.Etage)
            .OrderBy(g => g.Key)
            .Select(group => {
                int totalEtage = group.Count();
                int occupeesEtage = group.Count(p => p.EstOccupee);
                int libresEtage = totalEtage - occupeesEtage;
                double tauxEtage = totalEtage > 0 ? (occupeesEtage * 100.0 / totalEtage) : 0;

                // Temps moyen simulé pour l'étage (varie par étage)
                int tempsMoyenEtage = occupeesEtage > 0 ? random.Next(20, 200) : 0;

                return new StatistiquesParEtage
                {
                    Etage = group.Key,
                    TotalPlaces = totalEtage,
                    PlacesOccupees = occupeesEtage,
                    PlacesLibres = libresEtage,
                    TauxOccupation = Math.Round(tauxEtage, 2),
                    TempsMoyenOccupation = tempsMoyenEtage
                };
            })
            .ToList();

        stopwatch.Stop();

        var response = new StatistiquesParkingResponse
        {
            NombreTotalPlaces = totalPlaces,
            NombrePlacesOccupees = placesOccupees,
            NombrePlacesLibres = placesLibres,
            TauxOccupationGlobal = Math.Round(tauxOccupationGlobal, 2),
            TempsMoyenOccupationGlobal = tempsMoyenGlobal,
            NombreEtages = statsParEtage.Count,
            StatistiquesParEtage = statsParEtage,
            DateGeneration = DateTime.Now
        };

        _logger.LogInformation(
            "Statistiques calculées - TotalPlaces: {TotalPlaces}, Occupees: {Occupees}, Libres: {Libres}, TauxOccupation: {TauxOccupation}%, NombreEtages: {NombreEtages}, DurationMs: {DurationMs}",
            totalPlaces,
            placesOccupees,
            placesLibres,
            tauxOccupationGlobal,
            statsParEtage.Count,
            stopwatch.ElapsedMilliseconds
        );

        return Ok(ApiResponse<StatistiquesParkingResponse>.SuccessResponse(
            response,
            "Statistiques récupérées avec succès"
        ));
    }

    /// <summary>
    /// Récupère la configuration du parking
    /// </summary>
    /// <returns>Configuration du parking</returns>
    [HttpGet("config")]
    [ProducesResponseType(typeof(ApiResponse<ParkingSettings>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<ParkingSettings>> GetConfiguration()
    {
        _logger.LogInformation(
            "Récupération de la configuration - NomParking: {NomParking}, NombreEtages: {NombreEtages}",
            _settings.NomParking,
            _settings.NombreEtages
        );

        return Ok(ApiResponse<ParkingSettings>.SuccessResponse(
            _settings,
            "Configuration récupérée avec succès"
        ));
    }

    /// <summary>
    /// Endpoint de test pour déclencher une exception (DEV ONLY)
    /// </summary>
    [HttpGet("test-error")]
    [ApiExplorerSettings(IgnoreApi = true)] // Cache cet endpoint de Swagger
    public ActionResult TestError()
    {
        _logger.LogInformation("Déclenchement d'une exception volontaire pour test du middleware");
        throw new InvalidOperationException("Ceci est une exception de test !");
    }
}
