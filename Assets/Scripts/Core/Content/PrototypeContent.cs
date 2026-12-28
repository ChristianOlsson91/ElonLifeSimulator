using System.Collections.Generic;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Shared location ids, scene names, and registry helpers.
    /// Company/Act1/problem content lives in sibling content classes for modularity.
    ///
    /// Tone: respectful, inspiring, slightly humorous — never mocking.
    /// </summary>
    public static class PrototypeContent
    {
        public const string LocationPretoria = "pretoria";
        public const string LocationToronto = "toronto";
        public const string LocationPaloAlto = "palo_alto";
        public const string LocationHawthorne = "hawthorne";
        public const string LocationTeslaHq = "tesla_hq";
        public const string LocationNeuralink = "neuralink";
        public const string LocationBoring = "boring";
        public const string LocationSanFrancisco = "san_francisco";
        public const string LocationXai = "xai";
        public const string LocationStarbase = "starbase";
        public const string LocationMars = "mars";

        public const string SceneMainMenu = "MainMenu";
        public const string SceneSouthAfrica = "SouthAfrica_Pretoria";
        public const string SceneCanada = "Canada_Toronto";
        public const string SceneSiliconValley = "SiliconValley_PaloAlto";
        public const string SceneHawthorne = "SpaceX_Hawthorne";
        public const string SceneTesla = "Tesla_Fremont";
        public const string SceneNeuralink = "Neuralink_SouthSF";
        public const string SceneBoring = "Boring_Hawthorne";
        public const string SceneX = "X_SanFrancisco";
        public const string SceneXai = "xAI_BayArea";
        public const string SceneStarbase = "Starbase_Texas";
        public const string SceneMars = "Mars_Surface";

        public static IReadOnlyList<GameLocation> CreateLocations()
        {
            return new List<GameLocation>
            {
                new GameLocation(
                    LocationPretoria,
                    "Pretoria, South Africa",
                    SceneSouthAfrica,
                    eraHint: "Act 1 – Childhood",
                    description: "Home, school, library. Books, hard days, and the first spark of ambition."),
                new GameLocation(
                    LocationToronto,
                    "Toronto, Canada",
                    SceneCanada,
                    eraHint: "Act 2 – Canada",
                    description: "A new continent. Study, work, and the road toward Silicon Valley."),
                new GameLocation(
                    LocationPaloAlto,
                    "Palo Alto / Silicon Valley",
                    SceneSiliconValley,
                    eraHint: "Act 2–3 – Companies",
                    description: "Zip2, X.com, and the early internet gold rush. PLACEHOLDER hub."),
                new GameLocation(
                    LocationHawthorne,
                    "Hawthorne, California",
                    SceneHawthorne,
                    eraHint: "Act 5 – SpaceX",
                    description: "SpaceX factory floor. Falcon 1 is built here. PLACEHOLDER_ART."),
                new GameLocation(LocationTeslaHq, "Tesla · Fremont / Bay Area", SceneTesla, "Act 6 – Tesla", "Roadster, Model S, SolarCity. PLACEHOLDER_ART."),
                new GameLocation(LocationNeuralink, "Neuralink · South San Francisco", SceneNeuralink, "Act 7 – Neuralink", "Implant lab. PLACEHOLDER_ART."),
                new GameLocation(LocationBoring, "The Boring Company · Hawthorne", SceneBoring, "Act 8 – Boring", "Test tunnel and Loop work. PLACEHOLDER_ART."),
                new GameLocation(LocationSanFrancisco, "X · San Francisco", SceneX, "Act 9 – X", "Twitter close and the X rename. PLACEHOLDER_ART."),
                new GameLocation(LocationXai, "xAI · Bay Area", SceneXai, "Act 10 – xAI", "Grok and training clusters. PLACEHOLDER_ART."),
                new GameLocation(LocationStarbase, "Starbase, Texas", SceneStarbase, "Act 11 – Starship", "Starship tests. PLACEHOLDER_ART."),
                new GameLocation(LocationMars, "Mars · vision", SceneMars, "Act 11 – Mars", "Aspirational finale. The city is not built. PLACEHOLDER_ART.")
            };
        }

        /// <summary>Maps location id → Unity scene name (also on GameLocation.SceneName).</summary>
        public static string GetSceneForLocation(string locationId)
        {
            foreach (var loc in CreateLocations())
            {
                if (loc.Id == locationId)
                    return loc.SceneName;
            }
            return null;
        }
    }
}
