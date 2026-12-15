# Plateforme Viewer – Visualisation 3D de salles dans Unity

Maquette 3D interactive des **Docks des Suds** (hangar + salle des sucres) qui affiche en temps réel les données des salles issues d'un fichier JSON : couleur par salle, informations au survol ou au clic, rafraîchissement automatique ou manuel.

Le projet est conçu pour être **modulaire** : changer de bâtiment, de jeu de données, de couleurs ou de source (fichier, puis API) se fait dans des assets de configuration, **sans modifier le code**.

---

## Fonctionnalités

- Modèle 3D navigable librement (caméra libre).
- Chaque salle est colorée selon ses données (type, catégorie, ou couleur imposée par le JSON).
- Survol ou clic sur une salle : panneau d'informations (nom, type, capacité, bâtiment).
- Mise à jour pendant l'exécution : rafraîchissement automatique (intervalle réglable) et bouton « Rafraîchir ».
- Gestion d'erreurs : JSON invalide, salle sans id, salle de la scène absente des données, fichier introuvable. L'affichage précédent est conservé et les salles sans données passent en gris.
- Appel API préparé en code commenté, avec repli sur le JSON local.

## Prérequis

- Unity 6 ou supérieur.
- TextMeshPro (importer les « TMP Essentials » au premier ajout d'un texte TMP).
- *Edit > Project Settings > Player > Other Settings > Active Input Handling* = **Both** (les scripts utilisent la classe `Input` classique).

---

## Architecture

```
rooms.json ──► WebRequestJSON ──► DataParser ──► BuildingController ──► RoomView (couleur)
 (fichier ou     récupère le       transforme      relie les données      │
  URL)           texte brut        en objets       aux salles 3D          ▼
                                   + valide                          RoomSelector ──► RoomInfoPanel
                                                                     (survol / clic)    (panneau UI)
```

Chaque maillon ne connaît que le suivant, via des événements C#. Remplacer l'un d'eux n'impacte pas les autres.

### Les ScriptableObjects (la configuration)

| Asset | Rôle |
|---|---|
| **`BuildingConfigSO`** | Un asset par bâtiment / jeu de données : nom, source des données, filtre de bâtiment, intervalle de rafraîchissement, style de couleurs. |
| **`RoomStyleSO`** | Table de couleurs (clé = type ou catégorie de salle) et couleur « inconnu ». |

Création : clic droit dans le Project, *Create > Viewer > Building Config* ou *Room Style*.

### Les scripts

| Script | Rôle |
|---|---|
| `WebRequestJSON` | Récupère le JSON brut (fichier de `StreamingAssets` ou URL http). Gère le rafraîchissement automatique et le bouton. |
| `DataParser` | Parse le JSON, valide les données, filtre par bâtiment, déclenche `OnRoomsParsed`. Contient les classes de données (`RoomsData`, `JSONData`, et celles de l'API). |
| `BuildingController` | Associe chaque `RoomView` de la scène à ses données (par `roomId`) et applique les couleurs. |
| `RoomView` | À poser sur chaque salle 3D. Porte l'identifiant de la salle et change la couleur du mesh. |
| `RoomSelector` | Détecte la salle sous la souris (survol et clic gauche) par raycast. |
| `RoomInfoPanel` | Affiche les informations de la salle sélectionnée dans l'interface. |
| `FreeCameraController` | Caméra libre (voir « Contrôles »). |


## Réutiliser le projet : ce qu'on change selon le besoin

### Autre bâtiment
1. Dupliquer l'asset `Building Config` et modifier `Building Name` et `Building Filter` (valeur du champ `building` dans le JSON ; vide = toutes les salles).
2. Placer le nouveau modèle 3D dans la scène.
3. Sur chaque salle du nouveau modèle, ajouter `RoomView` avec le bon `Room Id`.
4. Dans `BuildingController` et `DataParser`, assigner la nouvelle config.

Aucun script à modifier : seuls les assets, le modèle et les `Room Id` changent.

### Autre fichier de données
Modifier `Data Source` dans la config (nom de fichier relatif à `StreamingAssets`). Le fichier peut être modifié pendant l'exécution : il sera relu au prochain rafraîchissement.

### Autre format de données (autre API ou autre structure JSON)
Le reste du projet ne manipule que `RoomsData`. Il suffit donc d'écrire **une seule méthode de conversion** dans `DataParser`, qui transforme le nouveau format en `RoomsData` puis appelle `OnRoomsParsed`. Un exemple est fourni en commentaire (`ParseApi`, pour le format de l'API RoomStatusCampus).

### Autres couleurs
- **Par type ou catégorie** : modifier les entrées de `Room Style` (la clé doit correspondre exactement à la valeur du JSON ; la casse est ignorée). Les changements sont pris en compte au prochain rafraîchissement, même en Play Mode.
- **Par salle** : ajouter `"color": "#FF8800"` sur la salle dans le JSON (le `#` est obligatoire).

Ordre de priorité : couleur du JSON → type → catégorie → couleur « inconnu » (gris).

---

## Format du JSON attendu

```json
{
  "exportDate": "2026-01-30T08:44:51.383Z",
  "totalRooms": 39,
  "rooms": [
    {
      "id": "33485699362",
      "name": "Vert-01",
      "type": "Salle de travail",
      "capacity": 24,
      "building": "La-Plateforme-Hangar",
      "floor": "RDC",
      "category": "CONFERENCE_ROOM",
      "features": [],
      "generatedResourceName": "La-Plateforme-Hangar-RDC-Vert-01 (24)",
      "color": "#FF8800"
    }
  ]
}
```

- `id` est du **texte** (les identifiants dépassent la taille d'un entier).
- `type` et `color` sont facultatifs.
- Deux salles peuvent avoir le même nom (ex. « PLAZA » au RDC et à l'étage 1) : c'est pourquoi la clé de liaison est l'`id`.

---

## API (préparée, désactivée)

Le système d'appel API est écrit en commentaire :

- `WebRequestJSON` : `GetFromApi()` (GET sur la route des salles, repli automatique sur le JSON local si l'API ne répond pas) et l'emplacement du détail d'une salle.
- `DataParser` : `ParseApi()` convertit la réponse de l'API en `RoomsData`.

Pour l'activer : décommenter ces blocs et la ligne `StartCoroutine(GetFromApi());` dans `Refresh()`, adapter l'URL, puis commenter la ligne `StartCoroutine(GetFromJson());`. L'URL peut aussi être placée directement dans `Data Source` de la config si l'API renvoie le même format que le JSON.

---

## Contrôles

| Action | Contrôle |
|---|---|
| Déplacement | Axes Horizontal / Vertical (flèches, ZQSD ou WASD selon la configuration) |
| Monter / descendre | Espace / Ctrl |
| Accélérer | Maj gauche |
| Tourner la caméra | Clic droit maintenu + souris |
| Voir les infos d'une salle | Survol, ou clic gauche pour fixer le panneau |
