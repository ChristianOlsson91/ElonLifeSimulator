using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 9 X. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act09Content
    {
        public const string ActId = "act09_x";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                9,
                ActId,
                "X",
                PrototypeContent.LocationSanFrancisco,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act9_offer", "Twitter · 2022", Beat9_offer()),
                    new CampaignBeat("act9_ops", "The platform after close", Beat9_ops()),
                    new CampaignBeat("act9_rename", "X · July 2023", Beat9_rename()),
                    new CampaignBeat("act9_speech", "Speech and rules", Beat9_speech()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "x_close_deal",
                    CompanyContent.XPlatform,
                    "X",
                    PrototypeContent.LocationSanFrancisco,
                    "X",
                    "Close the acquisition",
                    "The Twitter deal has financing, regulators, and a closing date. 27 October 2022 is the public close.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("close", "Close the deal.", "Twitter is private. The work starts.", money: -40, progress: 16, opinion: 4, engineering: 2),
                    PChoice("terms", "Fight for the original terms.", "The close still happens. The fight is public.", money: -35, progress: 12, opinion: -4, engineering: 0),
                    PChoice("ops_first", "Close and freeze new projects for a week.", "The service stays up while ownership changes.", money: -40, progress: 14, opinion: 6, engineering: 4),
                    }),
                new ProblemDefinition(
                    "x_infra_ads",
                    CompanyContent.XPlatform,
                    "X",
                    PrototypeContent.LocationSanFrancisco,
                    "X",
                    "Infrastructure and advertisers",
                    "The platform has to stay online. Advertisers watch brand safety and reach.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("uptime", "Put engineers on uptime.", "The service holds. Features wait.", money: -10, progress: 10, opinion: 6, engineering: 12),
                    PChoice("ads", "Repair advertiser trust.", "Spend returns slowly.", money: 20, progress: 8, opinion: 8, engineering: 2),
                    PChoice("cut", "Cut cost hard.", "The payroll shrinks. Institutional memory shrinks too.", money: 25, progress: 6, opinion: -6, engineering: -2),
                    }),
                new ProblemDefinition(
                    "x_rename_rules",
                    CompanyContent.XPlatform,
                    "X",
                    PrototypeContent.LocationSanFrancisco,
                    "X",
                    "Rename and rules",
                    "July 2023: Twitter becomes X. Speech rules and spam enforcement stay the operating problem.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("rename", "Rename to X and keep the service running.", "The mark changes. The timeline remains.", money: 0, progress: 12, opinion: 2, engineering: 2),
                    PChoice("spam", "Prioritize spam and scam enforcement.", "The feed gets cleaner. Moderation cost rises.", money: -8, progress: 10, opinion: 10, engineering: 6),
                    PChoice("open", "Loosen some speech limits.", "More speech stays up. Some advertisers leave.", money: 5, progress: 8, opinion: -4, engineering: 0),
                    }),
                },
                companyId: CompanyContent.XPlatform,
                foundActionLabel: "Close the X acquisition",
                foundStartingMoney: 50,
                unlockLocationOnComplete: PrototypeContent.LocationXai,
                handOffTitle: "xAI next",
                handOffBody: "2023. xAI is founded. Travel to the xAI site.");
        }

        private static DialogueDefinition Beat9_offer()
        {
            var start = Node("act9_offer_start",
                Lines(
                    "Narrator",
                    "In 2022 you agree to buy Twitter. The deal closes on 27 October 2022.",
                    "Narrator",
                    "Close the acquisition from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act9_offer_a"),
                    Choice("Ask what the constraint is.", "act9_offer_b")
                });
            return Def("act9_offer", start,
                Node("act9_offer_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act9_offer_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat9_ops()
        {
            var start = Node("act9_ops_start",
                Lines(
                    "Narrator",
                    "After close the work is operations: staff, infrastructure, advertisers, and product changes.",
                    "Narrator",
                    "The inbox mission is running the service."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act9_ops_a"),
                    Choice("Ask what the constraint is.", "act9_ops_b")
                });
            return Def("act9_ops", start,
                Node("act9_ops_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act9_ops_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat9_rename()
        {
            var start = Node("act9_rename_start",
                Lines(
                    "Narrator",
                    "In July 2023 Twitter is renamed X. The bird mark leaves. The product is still a public square and a business.",
                    "Narrator",
                    "The rename is a public fact."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act9_rename_a"),
                    Choice("Ask what the constraint is.", "act9_rename_b")
                });
            return Def("act9_rename", start,
                Node("act9_rename_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act9_rename_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat9_speech()
        {
            var start = Node("act9_speech_start",
                Lines(
                    "Narrator",
                    "The platform's rules on speech, spam, and advertisers become the daily argument. The game records the trade-off without inventing quotations.",
                    "Narrator",
                    "Pick a rule set and live with the stats."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act9_speech_a"),
                    Choice("Ask what the constraint is.", "act9_speech_b")
                });
            return Def("act9_speech", start,
                Node("act9_speech_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act9_speech_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
