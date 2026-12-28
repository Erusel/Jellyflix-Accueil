# Jellyflix Accueil

Bandeau d'accueil, Top 10 et pages Films / Séries façon Netflix. Module de **Jellyflix** pour Jellyfin, chargé par [Jellyflix Core](https://github.com/Erusel/Jellyflix-Core).

- Bandeau d'accueil façon Netflix avec bandes-annonces (YouTube sans interface ou bande-annonce locale)
- Rangée « Top 10 du moment » (par nombre de lectures puis par note)
- Pages Films / Séries façon Netflix : bandeau, rangées (reprendre, ajoutés récemment, mieux notés…), une rangée par genre, vue grille avec tri et filtre
- Accueil Jellyflix en mode Modern (Jellyfin 12)

## Prérequis

- Jellyfin **10.11** ou **12.x**, client web (navigateur, Jellyfin Media Player…)
- [**Jellyflix Core**](https://github.com/Erusel/Jellyflix-Core) : c'est lui qui charge les scripts de ce module
- le [thème CSS Jellyflix](https://github.com/Erusel/Jellyflix) (une ligne dans *Tableau de bord → Général → CSS personnalisé*)

## Installation

1. *Tableau de bord → Extensions → Dépôts* : ajouter le dépôt Jellyflix

   ```
   https://raw.githubusercontent.com/Erusel/Jellyflix-Repository/main/manifest.json
   ```

2. *Catalogue* : installer **Jellyflix Core** et **Jellyflix Accueil**.
3. Redémarrer Jellyfin, puis recharger la page du navigateur (Ctrl + F5).

Installation à la main : prendre le zip de la [dernière release](https://github.com/Erusel/Jellyflix-Accueil/releases/latest) (le fichier en `.11.zip` pour Jellyfin 10.11, en `.12.zip` pour 12.x), le décompresser dans un dossier du répertoire `plugins` du serveur, redémarrer.

## Réglages

Dans le panneau ⚙ (en bas à droite du site), pour chaque utilisateur :

- Bandeau d'accueil
- Rangée Top 10
- Bandes-annonces automatiques
- Pages Films / Séries façon Netflix (Legacy)
- Accueil Jellyflix (mode Modern)

## Fichiers

| Fichier | Rôle |
|---|---|
| `src/Web/00-reglages.js` | options du panneau ⚙ |
| `src/Web/10-hero.js` | le bandeau (`window.nfHero`) |
| `src/Web/20-top10.js` | la rangée Top 10 (mode Legacy) |
| `src/Web/30-library.js` | pages Films / Séries et accueil Modern |

Les scripts de `src/Web/` sont intégrés à la DLL ; Jellyflix Core les assemble avec ceux des autres modules, dans l'ordre alphabétique des fichiers.

## Compiler

```sh
dotnet build src/Jellyflix.Accueil.csproj -p:JellyfinVersion=12.0.0    # Jellyfin 12.x  (net10.0)
dotnet build src/Jellyflix.Accueil.csproj -p:JellyfinVersion=10.11.0   # Jellyfin 10.11 (net9.0)
./scripts/package.sh 1.0.0                                   # les deux zips dans dist/
```

Publier une version : compléter `CHANGELOG.md`, puis `git tag v1.0.1 && git push --tags`. GitHub Actions compile les deux variantes et crée la release ; le catalogue [Jellyflix-Repository](https://github.com/Erusel/Jellyflix-Repository) la reprend automatiquement.

## Licence

MIT
