using UnityEngine;

// Un asset par bâtiment  jeu de données : on change l'asset, pas le code.
[CreateAssetMenu(menuName = "Viewer/Building Config", fileName = "BuildingConfig")]
public class BuildingConfigSO : ScriptableObject
{
    public string buildingName = "Docks des Suds";

    [Tooltip("Nom de fichier json/data OU URL http(s) pour l'API")]
    public string dataSource = "rooms.json";

    [Tooltip("Ne garde que les salles dont 'building' vaut cette valeur. Vide = toutes.")]
    public string buildingFilter = "La-Plateforme-Hangar";

    [Tooltip("0 = pas de rafraîchissement automatique (bouton seulement)")]
    public float refreshInterval = 10f;

    public RoomStyleSO style;
}
