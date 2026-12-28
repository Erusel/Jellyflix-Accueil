using System;
using Jellyflix.Accueil.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyflix.Accueil;

/// <summary>
/// Jellyflix Accueil : Bandeau d'accueil, Top 10 et pages Films / Séries façon Netflix.
/// Ses scripts (dossier Web) sont chargés dans le client web par Jellyflix Core.
/// </summary>
public sealed class Plugin : BasePlugin<PluginConfiguration>
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
    }

    public override string Name => "Jellyflix Accueil";

    public override Guid Id => Guid.Parse("e2b971af-0db8-4ed1-8387-017d8e1ca0af");

    public override string Description => "Bandeau d'accueil avec bandes-annonces, rangée « Top 10 du moment », pages Films / Séries façon Netflix (rangées par genre, vue grille) et accueil Jellyflix en mode Modern. Nécessite Jellyflix Core.";

    /// <summary>Ordre de chargement dans le bundle Jellyflix (Core = 0, Animations = 90).</summary>
    public int JellyflixOrder => 30;
}
