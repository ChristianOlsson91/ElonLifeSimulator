using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 5 SpaceX. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act05Content
    {
        public const string ActId = "act05_spacex";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                5,
                ActId,
                "SpaceX",
                PrototypeContent.LocationHawthorne,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act5_found", "Hawthorne · 2002", Beat5_found()),
                    new CampaignBeat("act5_falcon1_fail", "Falcon 1 failures", Beat5_falcon1_fail()),
                    new CampaignBeat("act5_falcon1_ok", "Falcon 1 orbit · 28 Sep 2008", Beat5_falcon1_ok()),
                    new CampaignBeat("act5_nasa_starlink", "NASA, Dragon, Starlink", Beat5_nasa_starlink()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "spacex_falcon1_fourth",
                    CompanyContent.SpaceX,
                    "SpaceX",
                    PrototypeContent.LocationHawthorne,
                    "SpaceX",
                    "The fourth Falcon 1",
                    "Three Falcon 1 flights have failed. A fourth attempt has to reach orbit or the company may not fly again.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("fly", "Fly the fourth vehicle.", "Falcon 1 reaches orbit.", money: -20, progress: 25, opinion: 15, engineering: 8),
                    PChoice("delay", "Delay and retest the upper stage.", "The flight slips. Engineering confidence rises.", money: -10, progress: 10, opinion: 2, engineering: 12),
                    PChoice("cut", "Cut other work and put every hour on Falcon 1.", "The factory narrows to one rocket.", money: -5, progress: 18, opinion: 4, engineering: 6),
                    }),
                new ProblemDefinition(
                    "spacex_nasa_cots",
                    CompanyContent.SpaceX,
                    "SpaceX",
                    PrototypeContent.LocationHawthorne,
                    "SpaceX",
                    "NASA COTS / CRS",
                    "NASA wants commercial cargo to the ISS. The contract is revenue and a public standard.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("bid", "Bid hard for COTS.", "NASA selects SpaceX. Cash and scrutiny both rise.", money: 40, progress: 16, opinion: 10, engineering: 6),
                    PChoice("crew_later", "Win cargo first. Crew later.", "Cargo is the documented first step.", money: 25, progress: 14, opinion: 6, engineering: 8),
                    PChoice("private", "Keep some flights fully private.", "Independence stays. The NASA check is smaller.", money: 10, progress: 8, opinion: 0, engineering: 10),
                    }),
                new ProblemDefinition(
                    "spacex_starlink",
                    CompanyContent.SpaceX,
                    "SpaceX",
                    PrototypeContent.LocationHawthorne,
                    "SpaceX",
                    "Starlink constellation",
                    "SpaceX builds Starlink to sell satellite internet. It is a SpaceX program, with its own launch cadence and factory load.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("build", "Build the constellation.", "Starlink becomes a SpaceX product line.", money: -30, progress: 20, opinion: 8, engineering: 10),
                    PChoice("slow", "Launch Starlink only when Falcon cadence allows.", "Fewer satellites, less factory strain.", money: -10, progress: 10, opinion: 2, engineering: 6),
                    PChoice("fund", "Use Starlink revenue plans to fund Starship later.", "The constellation is also a balance sheet.", money: -15, progress: 14, opinion: 4, engineering: 8),
                    }),
                },
                companyId: CompanyContent.SpaceX,
                foundActionLabel: "Found SpaceX",
                foundStartingMoney: 100,
                unlockLocationOnComplete: PrototypeContent.LocationTeslaHq,
                handOffTitle: "Tesla next",
                handOffBody: "2004. You lead Tesla's Series A and become chairman. Travel to the Tesla site.");
        }

        private static DialogueDefinition Beat5_found()
        {
            var start = Node("act5_found_start",
                Lines(
                    "Narrator",
                    "14 March 2002. Space Exploration Technologies is founded. The first vehicle is Falcon 1, built to reach orbit at a lower cost than existing launchers.",
                    "Narrator",
                    "Found SpaceX from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act5_found_a"),
                    Choice("Ask what the constraint is.", "act5_found_b")
                });
            return Def("act5_found", start,
                Node("act5_found_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act5_found_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat5_falcon1_fail()
        {
            var start = Node("act5_falcon1_fail_start",
                Lines(
                    "Narrator",
                    "Falcon 1 fails in 2006, 2007, and August 2008. Each flight is a public test. The company is close to the edge.",
                    "Narrator",
                    "The inbox mission is to keep the fourth flight alive."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act5_falcon1_fail_a"),
                    Choice("Ask what the constraint is.", "act5_falcon1_fail_b")
                });
            return Def("act5_falcon1_fail", start,
                Node("act5_falcon1_fail_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act5_falcon1_fail_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat5_falcon1_ok()
        {
            var start = Node("act5_falcon1_ok_start",
                Lines(
                    "Narrator",
                    "On 28 September 2008 Falcon 1 reaches orbit on its fourth flight. It is the first privately developed liquid-fuel rocket to do so.",
                    "Narrator",
                    "Orbit is the core mission of this chapter."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act5_falcon1_ok_a"),
                    Choice("Ask what the constraint is.", "act5_falcon1_ok_b")
                });
            return Def("act5_falcon1_ok", start,
                Node("act5_falcon1_ok_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act5_falcon1_ok_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat5_nasa_starlink()
        {
            var start = Node("act5_nasa_starlink_start",
                Lines(
                    "Narrator",
                    "NASA COTS and CRS contracts follow. Dragon reaches the ISS in 2012. Starlink, the satellite internet constellation, is developed inside SpaceX.",
                    "Narrator",
                    "Starlink lives in this act, not a separate company chapter."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act5_nasa_starlink_a"),
                    Choice("Ask what the constraint is.", "act5_nasa_starlink_b")
                });
            return Def("act5_nasa_starlink", start,
                Node("act5_nasa_starlink_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act5_nasa_starlink_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
