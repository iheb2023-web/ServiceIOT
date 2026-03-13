namespace ParkingApi.Models;

/// <summary>
/// Statistiques détaillées pour un étage spécifique
/// </summary>
public class StatistiquesParEtage
{
    /// <summary>
    /// Numéro de l'étage
    /// </summary>
    public int Etage { get; set; }

    /// <summary>
    /// Nombre total de places sur cet étage
    /// </summary>
    public int TotalPlaces { get; set; }

    /// <summary>
    /// Nombre de places occupées sur cet étage
    /// </summary>
    public int PlacesOccupees { get; set; }

    /// <summary>
    /// Nombre de places libres sur cet étage
    /// </summary>
    public int PlacesLibres { get; set; }

    /// <summary>
    /// Taux d'occupation de l'étage (en pourcentage)
    /// </summary>
    public double TauxOccupation { get; set; }

    /// <summary>
    /// Temps moyen d'occupation simulé (en minutes)
    /// </summary>
    public int TempsMoyenOccupation { get; set; }
}
