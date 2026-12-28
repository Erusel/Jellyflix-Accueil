/* Options de Jellyflix Accueil dans le panneau ⚙ (Jellyflix Core) */
(function () {
  var s = window.Jellyflix.settings;
  s.toggle({ key: "nf_hero", label: "Bandeau d'accueil", order: 10 });
  s.toggle({ key: "nf_top10", label: "Rangée Top 10", order: 20 });
  s.toggle({ key: "nf_trailers", label: "Bandes-annonces automatiques", order: 70, reload: false });
  s.toggle({ key: "nf_lib", label: "Pages Films / Séries façon Netflix (Legacy)", order: 80 });
  s.toggle({ key: "nf_mhome", label: "Accueil Jellyflix (mode Modern)", order: 90 });
})();
