namespace ParkingApi.Models;

/// <summary>
/// Réponse contenant les statistiques complètes du parking
/// </summary>
public class StatistiquesParkingResponse
{
    /// <summary>
    /// Nombre total de places dans le parking
    /// </summary>
    public int NombreTotalPlaces { get; set; }

    /// <summary>
    /// Nombre total de places occupées
    /// </summary>
    public int NombrePlacesOccupees { get; set; }

    /// <summary>
    /// Nombre total de places libres
    /// </summary>
    public int NombrePlacesLibres { get; set; }

    /// <summary>
    /// Taux d'occupation global du parking (en pourcentage)
    /// </summary>
    public double TauxOccupationGlobal { get; set; }

    /// <summary>
    /// Temps moyen d'occupation global simulé (en minutes)
    /// </summary>
    public int TempsMoyenOccupationGlobal { get; set; }

    /// <summary>
    /// Nombre d'étages dans le parking
    /// </summary>
    public int NombreEtages { get; set; }

    /// <summary>
    /// Statistiques détaillées par étage
    /// </summary>
    public List<StatistiquesParEtage> StatistiquesParEtage { get; set; } = new();

    /// <summary>
    /// Date et heure de génération des statistiques
    /// </summary>
    public DateTime DateGeneration { get; set; }
}
