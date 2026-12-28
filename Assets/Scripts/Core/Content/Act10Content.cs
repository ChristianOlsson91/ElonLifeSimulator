using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 10 xAI. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act10Content
    {
        public const string ActId = "act10_xai";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                10,
                ActId,
                "xAI",
                PrototypeContent.LocationXai,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act10_found", "xAI · 2023", Beat10_found()),
                    new CampaignBeat("act10_grok", "Grok · November 2023", Beat10_grok()),
                    new CampaignBeat("act10_compute", "Compute", Beat10_compute()),
                    new CampaignBeat("act10_product", "Product and research", Beat10_product()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "xai_grok_launch",
                    CompanyContent.Xai,
                    "xAI",
                    PrototypeContent.LocationXai,
                    "xAI",
                    "Ship Grok",
                    "November 2023. Grok has to answer users. Quality, speed, and safety filters all show up on day one.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("ship", "Ship Grok to users.", "The assistant is public.", money: -10, progress: 16, opinion: 6, engineering: 8),
                    PChoice("eval", "Hold for another eval cycle.", "Fewer surprises. A later date.", money: -6, progress: 10, opinion: 8, engineering: 10),
                    PChoice("x_dist", "Distribute Grok through X.", "Reach is immediate. Platform politics come with it.", money: 5, progress: 14, opinion: 2, engineering: 4),
                    }),
                new ProblemDefinition(
                    "xai_cluster",
                    CompanyContent.Xai,
                    "xAI",
                    PrototypeContent.LocationXai,
                    "xAI",
                    "Training cluster",
                    "A frontier model needs a large cluster, power, and cooling. Delay here delays everything else.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("build", "Build the cluster now.", "Training capacity jumps. Cash falls.", money: -40, progress: 18, opinion: 4, engineering: 14),
                    PChoice("rent", "Rent capacity while building.", "Work continues. Unit cost stays high.", money: -20, progress: 12, opinion: 2, engineering: 8),
                    PChoice("small", "Train a smaller model first.", "A usable system arrives sooner.", money: -10, progress: 10, opinion: 4, engineering: 6),
                    }),
                new ProblemDefinition(
                    "xai_research",
                    CompanyContent.Xai,
                    "xAI",
                    PrototypeContent.LocationXai,
                    "xAI",
                    "Research vs product",
                    "xAI can chase papers, products, or both. The company is young. The burn is not.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("product", "Put the team on the assistant.", "Users see progress.", money: 10, progress: 16, opinion: 6, engineering: 4),
                    PChoice("research", "Protect a research group.", "Longer bets stay alive.", money: -10, progress: 10, opinion: 4, engineering: 10),
                    PChoice("both", "Split the week.", "Neither side is idle. Neither is fully fed.", money: -5, progress: 12, opinion: 4, engineering: 6),
                    }),
                },
                companyId: CompanyContent.Xai,
                foundActionLabel: "Found xAI",
                foundStartingMoney: 60,
                unlockLocationOnComplete: PrototypeContent.LocationStarbase,
                handOffTitle: "Mars next",
                handOffBody: "Starship and a multiplanetary future are the last chapter. Travel to Starbase.");
        }

        private static DialogueDefinition Beat10_found()
        {
            var start = Node("act10_found_start",
                Lines(
                    "Narrator",
                    "xAI is founded in 2023. The stated aim is to understand the universe. The first public product is Grok.",
                    "Narrator",
                    "Found xAI from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act10_found_a"),
                    Choice("Ask what the constraint is.", "act10_found_b")
                });
            return Def("act10_found", start,
                Node("act10_found_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act10_found_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat10_grok()
        {
            var start = Node("act10_grok_start",
                Lines(
                    "Narrator",
                    "Grok is announced in November 2023 as xAI's assistant, later offered through X.",
                    "Narrator",
                    "The inbox mission is a working model, not a slogan."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act10_grok_a"),
                    Choice("Ask what the constraint is.", "act10_grok_b")
                });
            return Def("act10_grok", start,
                Node("act10_grok_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act10_grok_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat10_compute()
        {
            var start = Node("act10_compute_start",
                Lines(
                    "Narrator",
                    "Training needs clusters. Colossus in Memphis is a later public landmark of that build-out.",
                    "Narrator",
                    "GPUs, power, and time are the scarce resources."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act10_compute_a"),
                    Choice("Ask what the constraint is.", "act10_compute_b")
                });
            return Def("act10_compute", start,
                Node("act10_compute_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act10_compute_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat10_product()
        {
            var start = Node("act10_product_start",
                Lines(
                    "Narrator",
                    "xAI has to ship a usable assistant and keep a research lab. Both burn cash.",
                    "Narrator",
                    "Pick the balance."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act10_product_a"),
                    Choice("Ask what the constraint is.", "act10_product_b")
                });
            return Def("act10_product", start,
                Node("act10_product_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act10_product_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
