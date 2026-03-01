using ParkingConsole.Models;


namespace ParkingConsole.Services
{

    // Interface du service métier pour les places
    // Elle définit les opérations MÉTIER disponibles
    public interface IPlaceService
    {
        // Récupérer toutes les places
        List<Place> Obtenir();
        List<Place> ObtenirToutesLesPlaces();

        // Récupérer une place par ID
        Place? Obtenir(int id);
        Place? ObtenirPlace(int id);

        // Ajouter une place
        void AjouterPlace(Place place);

        // Supprimer une place
        bool SupprimerPlace(int id);

        // Occuper une place (logique métier : vérifie que la place existe et est libre)
        bool OccuperPlace(int placeId);

        // Libérer une place (logique métier : vérifie que la place existe et est occupée)
        bool LibererPlace(int placeId);

        // Obtenir un résumé du parking
        ResumeParkingDto ObteniRresume();

        // Obtenir les places libres
        List<Place> ObteniePlacesLibres();
        List<Place> ChercherPlacesLibres(int? etage = null);

        // Obtenir les places par étage
        List<Place> ObtenirParEtage(int etage);

        // Statistiques
        int ObtenirNombreTotalPlaces();
        int ObtenirNombrePlacesLibres();
        int ObtenirNombrePlacesOccupees();
        double ObtenirTauxOccupation();
    }

}
