using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Act 7 Neuralink. Public facts only; narrator voice; no invented quotations.</summary>
    public static class Act07Content
    {
        public const string ActId = "act07_neuralink";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                7,
                ActId,
                "Neuralink",
                PrototypeContent.LocationNeuralink,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act7_found", "Neuralink · 2016", Beat7_found()),
                    new CampaignBeat("act7_device", "The implant", Beat7_device()),
                    new CampaignBeat("act7_animal", "Preclinical work", Beat7_animal()),
                    new CampaignBeat("act7_human", "First human implant · 2024", Beat7_human()),
                },
                new List<ProblemDefinition>
                {

                new ProblemDefinition(
                    "neuralink_threads",
                    CompanyContent.Neuralink,
                    "Neuralink",
                    PrototypeContent.LocationNeuralink,
                    "Neuralink",
                    "Threads and robot",
                    "The implant needs flexible threads and a robot that can place them. Yield is the factory problem.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("robot", "Invest in the surgical robot.", "Placement gets more repeatable.", money: -15, progress: 12, opinion: 4, engineering: 12),
                    PChoice("threads", "Focus on thread durability.", "The implant lasts longer in tissue.", money: -10, progress: 10, opinion: 6, engineering: 10),
                    PChoice("scope", "Narrow the first indication.", "A smaller medical claim is easier to defend.", money: 0, progress: 8, opinion: 8, engineering: 4),
                    }),
                new ProblemDefinition(
                    "neuralink_fda",
                    CompanyContent.Neuralink,
                    "Neuralink",
                    PrototypeContent.LocationNeuralink,
                    "Neuralink",
                    "Regulatory path",
                    "A brain implant needs FDA authorization for human trials. The filing is the gate.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("file", "File and wait for the agency.", "The process is slow and legitimate.", money: -8, progress: 10, opinion: 10, engineering: 4),
                    PChoice("data", "Spend another cycle on safety data.", "The packet is thicker. The date moves.", money: -12, progress: 8, opinion: 12, engineering: 8),
                    PChoice("partner", "Work with clinical sites early.", "Hospitals shape the protocol.", money: -6, progress: 12, opinion: 6, engineering: 4),
                    }),
                new ProblemDefinition(
                    "neuralink_prime",
                    CompanyContent.Neuralink,
                    "Neuralink",
                    PrototypeContent.LocationNeuralink,
                    "Neuralink",
                    "PRIME study",
                    "The first human implant is a study, not a product launch. The patient and the data come first.",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {
                    PChoice("care", "Keep the first case clinical and quiet.", "The study proceeds without a circus.", money: 0, progress: 14, opinion: 12, engineering: 6),
                    PChoice("demo", "Show a public device demo after the implant.", "Attention rises. Scrutiny rises with it.", money: 5, progress: 12, opinion: 4, engineering: 4),
                    PChoice("next", "Prepare the second patient protocol.", "The study is a series, not a single event.", money: -8, progress: 16, opinion: 6, engineering: 8),
                    }),
                },
                companyId: CompanyContent.Neuralink,
                foundActionLabel: "Found Neuralink",
                foundStartingMoney: 40,
                unlockLocationOnComplete: PrototypeContent.LocationBoring,
                handOffTitle: "Boring Company next",
                handOffBody: "December 2016. The Boring Company is founded. Travel to the tunnel site.");
        }

        private static DialogueDefinition Beat7_found()
        {
            var start = Node("act7_found_start",
                Lines(
                    "Narrator",
                    "Neuralink is founded in 2016 to build brain-computer interfaces. The first public goal is a high-bandwidth link, starting with medical use.",
                    "Narrator",
                    "Found Neuralink from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act7_found_a"),
                    Choice("Ask what the constraint is.", "act7_found_b")
                });
            return Def("act7_found", start,
                Node("act7_found_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act7_found_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat7_device()
        {
            var start = Node("act7_device_start",
                Lines(
                    "Narrator",
                    "The device is a small implant with threads and a surgical robot. Safety and signal quality are the engineering problem.",
                    "Narrator",
                    "The inbox mission is the device, not a slogan."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act7_device_a"),
                    Choice("Ask what the constraint is.", "act7_device_b")
                });
            return Def("act7_device", start,
                Node("act7_device_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act7_device_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat7_animal()
        {
            var start = Node("act7_animal_start",
                Lines(
                    "Narrator",
                    "Before human trials the work is preclinical: animal studies, regulators, and a surgical method.",
                    "Narrator",
                    "Regulators set the clock."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act7_animal_a"),
                    Choice("Ask what the constraint is.", "act7_animal_b")
                });
            return Def("act7_animal", start,
                Node("act7_animal_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act7_animal_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

        private static DialogueDefinition Beat7_human()
        {
            var start = Node("act7_human_start",
                Lines(
                    "Narrator",
                    "In January 2024 Neuralink implants a device in a human patient, Noland Arbaugh, under the PRIME study.",
                    "Narrator",
                    "The first human case is a medical milestone, handled with care."),
                new List<DialogueChoice>
                {
                    Choice("Stay with the documented path.", "act7_human_a"),
                    Choice("Ask what the constraint is.", "act7_human_b")
                });
            return Def("act7_human", start,
                Node("act7_human_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("act7_human_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }

    }
}
