using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 11 Mars. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act11Content
    {
        public const string ActId = "act11_mars";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                11,
                ActId,
                "Mars",
                PrototypeContent.LocationStarbase,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act11_starbase", "Starbase", Beat11_starbase()),
                    new CampaignBeat("act11_tests", "Flight tests", Beat11_tests()),
                    new CampaignBeat("act11_moon", "Artemis and the Moon", Beat11_moon()),
                    new CampaignBeat("act11_mars", "Mars as the aim", Beat11_mars()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "mars_starship_test",
                    CompanyContent.SpaceX,
                    "Mars",
                    PrototypeContent.LocationStarbase,
                    "Mars",
                    "Next Starship test",
                    "A Starship test can fail in public. The data still matters. Do not treat a test as a Mars landing.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("fly", "Fly the next test.", "Data comes back, whatever the pad looks like after.", money: -20, progress: 16, opinion: 4, engineering: 10),
                    PChoice("stand", "Hold for a stand fix.", "The next flight waits. The vehicle gets safer.", money: -10, progress: 10, opinion: 6, engineering: 12),
                    PChoice("cadence", "Keep a test cadence.", "More flights, more scars, more learning.", money: -25, progress: 18, opinion: 2, engineering: 8),
                    }),
                new ProblemDefinition(
                    "mars_artemis",
                    CompanyContent.SpaceX,
                    "Mars",
                    PrototypeContent.LocationStarbase,
                    "Mars",
                    "Artemis lander",
                    "NASA's Artemis program selects Starship HLS for a lunar landing. The Moon is a contract and a rehearsal.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("hls", "Staff the HLS lander.", "The NASA milestone gets a team.", money: -15, progress: 14, opinion: 10, engineering: 8),
                    PChoice("mars_keep", "Keep Mars architecture in the same vehicle family.", "One stack, two destinations.", money: -10, progress: 12, opinion: 4, engineering: 10),
                    PChoice("schedule", "Protect the NASA date.", "The contract clock wins this month.", money: -8, progress: 12, opinion: 8, engineering: 4),
                    }),
                new ProblemDefinition(
                    "mars_city_aim",
                    CompanyContent.SpaceX,
                    "Mars",
                    PrototypeContent.LocationStarbase,
                    "Mars",
                    "The Mars aim",
                    "A self-sustaining city on Mars is an aspiration. It is not a completed fact. The last choice is how to speak about that honestly.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("honest", "Say the city is not built yet.", "The aim stays. The claim stays true.", money: 0, progress: 10, opinion: 12, engineering: 4),
                    PChoice("window", "Keep pointing at the next transfer window.", "The calendar stays public. Physics still rules.", money: 0, progress: 12, opinion: 6, engineering: 6),
                    PChoice("earth", "Fund Mars work from Earth revenue.", "Starlink and launch pay for the long shot.", money: 15, progress: 10, opinion: 4, engineering: 4),
                    }),
                },
                companyId: CompanyContent.SpaceX,
                unlockLocationOnComplete: PrototypeContent.LocationMars,
                handOffTitle: "A multiplanetary future",
                handOffBody: "This is the aspirational finale. Starship is the vehicle SpaceX is building. A city on Mars has not happened. The chapter ends looking outward.");
        }

        private static DialogueDefinition Beat11_starbase()
        {
            var start = Node("act11_starbase_start",
                Lines(
                    "Narrator",
                    "Starship is developed at Starbase in South Texas. It is meant to be fully reusable and, eventually, to carry people beyond Earth orbit.",
                    "Narrator",
                    "The work is test flights, not a landing that has already happened."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act11_starbase_a"),
                    Choice("Ask what the constraint is.", "act11_starbase_b")
                });
            return Def("act11_starbase", start,
                Node("act11_starbase_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act11_starbase_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat11_tests()
        {
            var start = Node("act11_tests_start",
                Lines(
                    "Narrator",
                    "Starship flight tests include failures and partial successes. That is how the vehicle is being developed.",
                    "Narrator",
                    "The inbox mission is the next test, honestly framed."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act11_tests_a"),
                    Choice("Ask what the constraint is.", "act11_tests_b")
                });
            return Def("act11_tests", start,
                Node("act11_tests_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act11_tests_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat11_moon()
        {
            var start = Node("act11_moon_start",
                Lines(
                    "Narrator",
                    "NASA selects a Starship variant for Artemis lunar landings. The Moon is a nearer destination than Mars.",
                    "Narrator",
                    "Public contracts sit beside the Mars aim."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act11_moon_a"),
                    Choice("Ask what the constraint is.", "act11_moon_b")
                });
            return Def("act11_moon", start,
                Node("act11_moon_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act11_moon_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat11_mars()
        {
            var start = Node("act11_mars_start",
                Lines(
                    "Narrator",
                    "The long aim, stated for years, is a self-sustaining city on Mars. That city does not exist yet. The chapter ends on the aim, not a false arrival.",
                    "Narrator",
                    "Travel to the Mars placeholder only as a vision scene."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act11_mars_a"),
                    Choice("Ask what the constraint is.", "act11_mars_b")
                });
            return Def("act11_mars", start,
                Node("act11_mars_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act11_mars_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
