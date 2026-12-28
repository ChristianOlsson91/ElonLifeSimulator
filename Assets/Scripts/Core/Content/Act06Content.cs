using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 6 Tesla. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act06Content
    {
        public const string ActId = "act06_tesla";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                6,
                ActId,
                "Tesla",
                PrototypeContent.LocationTeslaHq,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act6_series_a", "Tesla · 2004", Beat6_series_a()),
                    new CampaignBeat("act6_roadster", "Roadster · 2008", Beat6_roadster()),
                    new CampaignBeat("act6_model_s", "Model S · 2012", Beat6_model_s()),
                    new CampaignBeat("act6_solarcity", "SolarCity", Beat6_solarcity()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "tesla_roadster_production",
                    CompanyContent.Tesla,
                    "Tesla",
                    PrototypeContent.LocationTeslaHq,
                    "Tesla",
                    "Roadster production",
                    "The Roadster has to leave the shop as a real car. Suppliers, cost, and quality all slip at once.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("quality", "Hold shipments until quality holds.", "Fewer cars, fewer failures.", money: -15, progress: 12, opinion: 10, engineering: 8),
                    PChoice("ship", "Ship and fix in the field.", "Customers get cars. Service load rises.", money: 10, progress: 14, opinion: -4, engineering: 2),
                    PChoice("cost", "Cut cost before volume.", "The bill of materials shrinks. The calendar slips.", money: 5, progress: 8, opinion: 2, engineering: 6),
                    }),
                new ProblemDefinition(
                    "tesla_2008_cash",
                    CompanyContent.Tesla,
                    "Tesla",
                    PrototypeContent.LocationTeslaHq,
                    "Tesla",
                    "2008 cash crisis",
                    "Tesla nearly runs out of money in 2008. Payroll and the Roadster both need cash.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("close", "Close a financing round.", "The company lives. Dilution is real.", money: 50, progress: 10, opinion: 4, engineering: 0),
                    PChoice("ceo", "Take the CEO seat and cut spend.", "October 2008: you become CEO.", money: 10, progress: 12, opinion: 2, engineering: 4),
                    PChoice("delay_s", "Delay Model S spend.", "The sedan waits. The Roadster keeps the lights on.", money: 8, progress: 6, opinion: -2, engineering: 2),
                    }),
                new ProblemDefinition(
                    "tesla_model_s_solarcity",
                    CompanyContent.Tesla,
                    "Tesla",
                    PrototypeContent.LocationTeslaHq,
                    "Tesla",
                    "Model S and SolarCity",
                    "Model S has to be built at volume. SolarCity sells solar leases. In 2016 Tesla buys SolarCity.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("volume", "Push Model S volume.", "The factory becomes the product.", money: -20, progress: 20, opinion: 6, engineering: 10),
                    PChoice("solar", "Keep SolarCity growing beside Tesla.", "Energy and cars stay paired.", money: -10, progress: 12, opinion: 8, engineering: 4),
                    PChoice("acquire", "Support the 2016 SolarCity acquisition.", "Tesla becomes a car and energy company.", money: -25, progress: 16, opinion: -2, engineering: 4),
                    }),
                },
                companyId: CompanyContent.Tesla,
                foundActionLabel: "Lead Tesla Series A",
                foundStartingMoney: 70,
                unlockLocationOnComplete: PrototypeContent.LocationNeuralink,
                handOffTitle: "Neuralink next",
                handOffBody: "2016. Neuralink is founded. Travel to the Neuralink site.");
        }

        private static DialogueDefinition Beat6_series_a()
        {
            var start = Node("act6_series_a_start",
                Lines(
                    "Narrator",
                    "Tesla Motors is founded in 2003 by Martin Eberhard and Marc Tarpenning. In 2004 you lead the Series A and become chairman. You are not the founder.",
                    "Narrator",
                    "Lead Tesla from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act6_series_a_a"),
                    Choice("Ask what the constraint is.", "act6_series_a_b")
                });
            return Def("act6_series_a", start,
                Node("act6_series_a_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act6_series_a_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat6_roadster()
        {
            var start = Node("act6_roadster_start",
                Lines(
                    "Narrator",
                    "The Roadster is Tesla's first car. 2008 is also a near-bankruptcy year. You become CEO in October 2008.",
                    "Narrator",
                    "The inbox mission is production and survival."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act6_roadster_a"),
                    Choice("Ask what the constraint is.", "act6_roadster_b")
                });
            return Def("act6_roadster", start,
                Node("act6_roadster_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act6_roadster_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat6_model_s()
        {
            var start = Node("act6_model_s_start",
                Lines(
                    "Narrator",
                    "Model S deliveries begin in 2012. The company moves from a niche sports car to a sedan factory problem.",
                    "Narrator",
                    "Production quality is the core mission."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act6_model_s_a"),
                    Choice("Ask what the constraint is.", "act6_model_s_b")
                });
            return Def("act6_model_s", start,
                Node("act6_model_s_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act6_model_s_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat6_solarcity()
        {
            var start = Node("act6_solarcity_start",
                Lines(
                    "Narrator",
                    "SolarCity is founded in 2006 by Lyndon and Peter Rive, with your backing. Tesla acquires SolarCity in 2016. SolarCity lives in this act.",
                    "Narrator",
                    "Energy is part of the Tesla chapter."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act6_solarcity_a"),
                    Choice("Ask what the constraint is.", "act6_solarcity_b")
                });
            return Def("act6_solarcity", start,
                Node("act6_solarcity_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act6_solarcity_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
