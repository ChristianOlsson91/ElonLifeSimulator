using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 8 The Boring Company. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act08Content
    {
        public const string ActId = "act08_boring";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                8,
                ActId,
                "The Boring Company",
                PrototypeContent.LocationBoring,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act8_found", "Boring · December 2016", Beat8_found()),
                    new CampaignBeat("act8_hawthorne", "Hawthorne test tunnel", Beat8_hawthorne()),
                    new CampaignBeat("act8_vegas", "Las Vegas Convention Center Loop", Beat8_vegas()),
                    new CampaignBeat("act8_cost", "Cost per mile", Beat8_cost()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "boring_test_tunnel",
                    CompanyContent.Boring,
                    "The Boring Company",
                    PrototypeContent.LocationBoring,
                    "The Boring Company",
                    "Hawthorne test tunnel",
                    "The first tunnel has to be dug, lined, and driven. A demo that cannot carry a car is not a tunnel.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("finish", "Finish the test tunnel.", "Hawthorne has a working bore.", money: -12, progress: 14, opinion: 6, engineering: 8),
                    PChoice("machine", "Spend on the tunneling machine first.", "The next bore should be faster.", money: -18, progress: 10, opinion: 2, engineering: 12),
                    PChoice("permit", "Slow down for permits and neighbors.", "The schedule slips. The site stays legitimate.", money: -6, progress: 8, opinion: 10, engineering: 2),
                    }),
                new ProblemDefinition(
                    "boring_lvcc",
                    CompanyContent.Boring,
                    "The Boring Company",
                    PrototypeContent.LocationBoring,
                    "The Boring Company",
                    "Las Vegas Loop",
                    "The Convention Center wants a people-mover under the campus. Stations, cars, and fire rules all apply.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("open", "Open the LVCC Loop.", "Passengers ride in 2021.", money: -10, progress: 18, opinion: 10, engineering: 6),
                    PChoice("phase", "Open one station pair first.", "A smaller loop still counts.", money: -6, progress: 12, opinion: 6, engineering: 4),
                    PChoice("expand", "Promise a larger Vegas network.", "Ambition rises. Delivery risk rises.", money: 5, progress: 10, opinion: 4, engineering: 2),
                    }),
                new ProblemDefinition(
                    "boring_cost",
                    CompanyContent.Boring,
                    "The Boring Company",
                    PrototypeContent.LocationBoring,
                    "The Boring Company",
                    "Cost per mile",
                    "If a mile of tunnel still costs what it always cost, the company has not solved its own problem.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("cut", "Attack cost per mile.", "The machine and crew plan change.", money: -8, progress: 14, opinion: 4, engineering: 10),
                    PChoice("safety", "Hold safety spend. Cut elsewhere.", "The tunnel stays expensive and defensible.", money: -10, progress: 8, opinion: 12, engineering: 6),
                    PChoice("bid", "Bid municipal work at a thin margin.", "Work arrives. Profit does not.", money: 15, progress: 10, opinion: 2, engineering: 2),
                    }),
                },
                companyId: CompanyContent.Boring,
                foundActionLabel: "Found The Boring Company",
                foundStartingMoney: 30,
                unlockLocationOnComplete: PrototypeContent.LocationSanFrancisco,
                handOffTitle: "X next",
                handOffBody: "2022. You acquire Twitter and later rename it X. Travel to San Francisco.");
        }

        private static DialogueDefinition Beat8_found()
        {
            var start = Node("act8_found_start",
                Lines(
                    "Narrator",
                    "The Boring Company is founded in December 2016. The stated problem is traffic: tunnels that can be dug faster and cheaper.",
                    "Narrator",
                    "Found The Boring Company from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act8_found_a"),
                    Choice("Ask what the constraint is.", "act8_found_b")
                });
            return Def("act8_found", start,
                Node("act8_found_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act8_found_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat8_hawthorne()
        {
            var start = Node("act8_hawthorne_start",
                Lines(
                    "Narrator",
                    "A test tunnel is built in Hawthorne. The work is dirt, lining, and a vehicle path, not a keynote.",
                    "Narrator",
                    "The inbox mission is a working tunnel."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act8_hawthorne_a"),
                    Choice("Ask what the constraint is.", "act8_hawthorne_b")
                });
            return Def("act8_hawthorne", start,
                Node("act8_hawthorne_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act8_hawthorne_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat8_vegas()
        {
            var start = Node("act8_vegas_start",
                Lines(
                    "Narrator",
                    "The Las Vegas Convention Center Loop opens in 2021. It is a short underground people-mover, not a city-wide subway.",
                    "Narrator",
                    "A real passenger loop is the core mission."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act8_vegas_a"),
                    Choice("Ask what the constraint is.", "act8_vegas_b")
                });
            return Def("act8_vegas", start,
                Node("act8_vegas_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act8_vegas_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat8_cost()
        {
            var start = Node("act8_cost_start",
                Lines(
                    "Narrator",
                    "The company's claim is lower tunneling cost. Machines, crew, and regulation decide whether that claim holds.",
                    "Narrator",
                    "Cost and safety stay paired."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act8_cost_a"),
                    Choice("Ask what the constraint is.", "act8_cost_b")
                });
            return Def("act8_cost", start,
                Node("act8_cost_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act8_cost_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
