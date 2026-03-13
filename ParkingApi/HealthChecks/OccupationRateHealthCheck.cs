using Microsoft.Extensions.Diagnostics.HealthChecks;
using ParkingConsole.Services;

namespace ParkingApi.HealthChecks;

/// <summary>
/// Health check personnalisé pour surveiller le taux d'occupation du parking
/// </summary>
public class OccupationRateHealthCheck : IHealthCheck
{
    private readonly IPlaceService _placeService;
    private readonly ILogger<OccupationRateHealthCheck> _logger;

    // Seuils de surveillance
    private const double SEUIL_HEALTHY = 80.0;      // < 80% = Healthy
    private const double SEUIL_DEGRADED = 95.0;     // 80-95% = Degraded, >= 95% = Unhealthy

    public OccupationRateHealthCheck(
        IPlaceService placeService,
        ILogger<OccupationRateHealthCheck> logger)
    {
        _placeService = placeService;
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Récupérer le taux d'occupation actuel
            double tauxOccupation = _placeService.ObtenirTauxOccupation();
            int placesOccupees = _placeService.ObtenirNombrePlacesOccupees();
            int placesTotal = _placeService.ObtenirNombreTotalPlaces();

            // Données supplémentaires à retourner
            var data = new Dictionary<string, object>
            {
                { "taux_occupation", tauxOccupation },
                { "places_occupees", placesOccupees },
                { "places_total", placesTotal },
                { "places_libres", placesTotal - placesOccupees },
                { "seuil_healthy", SEUIL_HEALTHY },
                { "seuil_degraded", SEUIL_DEGRADED }
            };

            // Déterminer le statut en fonction du taux d'occupation
            if (tauxOccupation < SEUIL_HEALTHY)
            {
                _logger.LogInformation(
                    "Health check occupation : Healthy - Taux à {Taux}% ({Occupees}/{Total})",
                    tauxOccupation,
                    placesOccupees,
                    placesTotal
                );

                return Task.FromResult(
                    HealthCheckResult.Healthy(
                        $"Taux d'occupation optimal : {tauxOccupation:F1}% ({placesOccupees}/{placesTotal})",
                        data
                    )
                );
            }
            else if (tauxOccupation < SEUIL_DEGRADED)
            {
                _logger.LogWarning(
                    "Health check occupation : Degraded - Taux à {Taux}% ({Occupees}/{Total})",
                    tauxOccupation,
                    placesOccupees,
                    placesTotal
                );

                return Task.FromResult(
                    HealthCheckResult.Degraded(
                        $"⚠️ Taux d'occupation élevé : {tauxOccupation:F1}% ({placesOccupees}/{placesTotal}) - Seuil critique approché",
                        data: data
                    )
                );
            }
            else
            {
                _logger.LogError(
                    "Health check occupation : Unhealthy - Taux à {Taux}% ({Occupees}/{Total})",
                    tauxOccupation,
                    placesOccupees,
                    placesTotal
                );

                return Task.FromResult(
                    HealthCheckResult.Unhealthy(
                        $"🚨 ALERTE : Parking saturé ! Taux d'occupation critique : {tauxOccupation:F1}% ({placesOccupees}/{placesTotal})",
                        data: data
                    )
                );
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check occupation : Erreur lors du calcul du taux d'occupation");
            
            return Task.FromResult(
                HealthCheckResult.Unhealthy(
                    "Impossible de calculer le taux d'occupation",
                    ex
                )
            );
        }
    }
}
