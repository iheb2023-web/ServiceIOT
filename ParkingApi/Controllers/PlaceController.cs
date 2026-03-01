using Microsoft.AspNetCore.Mvc;
using ParkingConsole.Models;
using ParkingConsole.Services;
using ParkingApi.Models;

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

    public PlaceController(IPlaceService placeService, ILogger<PlaceController> logger)
    {
        _placeService = placeService;
        _logger = logger;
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
        _logger.LogInformation($"GET /api/place - Récupération des places (page {page}, taille {pageSize})");

        List<Place> allPlaces = _placeService.ObtenirToutesLesPlaces();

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
        _logger.LogInformation("GET /api/place/libres - Récupération des places libres");

        List<Place> placesLibres = _placeService.ChercherPlacesLibres();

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
        _logger.LogInformation("GET /api/place/resume - Récupération du résumé");

        var resume = new
        {
            Total = _placeService.ObtenirNombreTotalPlaces(),
            Libres = _placeService.ObtenirNombrePlacesLibres(),
            Occupees = _placeService.ObtenirNombrePlacesOccupees(),
            TauxOccupation = _placeService.ObtenirTauxOccupation()
        };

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
        _logger.LogInformation($"GET /api/place/{id} - Récupération de la place ID {id}");

        Place? place = _placeService.ObtenirPlace(id);

        if (place == null)
        {
            _logger.LogWarning($"Place ID {id} non trouvée");
            return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
        }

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
        _logger.LogInformation($"GET /api/place/etage/{etage} - Récupération des places de l'étage {etage}");

        List<Place> places = _placeService.ObtenirParEtage(etage);

        return Ok(places);
    }

    /// <summary>
    /// Crée une nouvelle place dans le parking
    /// </summary>
    /// <param name="request">Données de la nouvelle place</param>
    /// <returns>La place créée</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Place> CreatePlace([FromBody] CreatePlaceRequest request)
    {
        _logger.LogInformation($"POST /api/place - Création d'une nouvelle place n°{request.Numero}");

        // Générer un nouvel ID (simple pour cette démo)
        var allPlaces = _placeService.ObtenirToutesLesPlaces();
        int newId = allPlaces.Any() ? allPlaces.Max(p => p.Id) + 1 : 1;

        var newPlace = new Place(newId, request.Numero, request.Etage, request.Description);

        _placeService.AjouterPlace(newPlace);

        return CreatedAtAction(
            nameof(GetPlaceById), 
            new { id = newPlace.Id }, 
            newPlace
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
        _logger.LogInformation($"PUT /api/place/{id} - Mise à jour état : {request.EstOccupee}");

        // Vérifier que la place existe
        Place? place = _placeService.ObtenirPlace(id);
        if (place == null)
        {
            _logger.LogWarning($"Place ID {id} non trouvée");
            return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
        }

        // Mettre à jour l'état via le service métier
        bool success;
        if (request.EstOccupee)
        {
            success = _placeService.OccuperPlace(id);
        }
        else
        {
            success = _placeService.LibererPlace(id);
        }

        if (!success)
        {
            _logger.LogError($"Échec de la mise à jour de la place ID {id}");
            return BadRequest(new { message = "Impossible de mettre à jour la place." });
        }

        // Récupérer la place mise à jour
        place = _placeService.ObtenirPlace(id);

        return Ok(place);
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
        _logger.LogInformation($"DELETE /api/place/{id} - Suppression de la place ID {id}");

        // Vérifier que la place existe
        Place? place = _placeService.ObtenirPlace(id);
        if (place == null)
        {
            _logger.LogWarning($"Place ID {id} non trouvée");
            return NotFound(new { message = $"La place avec l'ID {id} n'existe pas." });
        }

        bool success = _placeService.SupprimerPlace(id);

        if (!success)
        {
            _logger.LogError($"Échec de la suppression de la place ID {id}");
            return NotFound(new { message = "Impossible de supprimer cette place." });
        }

        return NoContent();
    }
}
