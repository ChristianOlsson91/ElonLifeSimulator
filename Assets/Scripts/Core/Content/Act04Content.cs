using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Act 4 X.com / PayPal, 1999–2002.
    /// Public facts: X.com founded March 1999; merged with Confinity March 2000;
    /// PayPal name; eBay acquisition October 2002.
    /// Placeholder art: finished Act 4 sprites are still to be dropped in.
    /// </summary>
    public static class Act04Content
    {
        public const string ActId = "act04_xcom_paypal";
        public const string EbaySale = "xcom_ebay_sale";

        public static CampaignAct CreateAct()
        {
            var problems = new List<ProblemDefinition>(CompanyProblemsContent.CreateXComProblems());
            problems.Add(EbaySaleProblem());
            return new CampaignAct(
                4,
                ActId,
                "X.com / PayPal",
                PrototypeContent.LocationPaloAlto,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act4_found", "X.com · 1999", Found()),
                    new CampaignBeat("act4_fraud", "Fraud and banking", Fraud()),
                    new CampaignBeat("act4_merger", "Confinity · 2000", Merger()),
                    new CampaignBeat("act4_ebay", "eBay · 2002", Ebay())
                },
                problems,
                companyId: CompanyContent.XCom,
                foundActionLabel: "Found X.com",
                foundStartingMoney: 80,
                unlockLocationOnComplete: PrototypeContent.LocationHawthorne,
                handOffTitle: "Rockets next",
                handOffBody:
                    "2002. PayPal is sold to eBay. SpaceX is founded the same year in Hawthorne. " +
                    "Travel there and found SpaceX. PLACEHOLDER_ART: Act 4 finished sprites can replace the current Elon era set.");
        }

        private static ProblemDefinition EbaySaleProblem()
        {
            return new ProblemDefinition(
                EbaySale,
                CompanyContent.XCom,
                "X.com",
                PrototypeContent.LocationPaloAlto,
                "Palo Alto / Silicon Valley",
                "The eBay offer",
                "2002. eBay offers to buy PayPal. The payments network already sits next to eBay auctions. The core mission of this chapter ends with that sale.",
                4,
                "Capital for SpaceX",
                new List<ProblemChoice>
                {
                    PChoice("sell", "Sell PayPal to eBay.",
                        "The sale closes. PayPal leaves the private company. Capital is free for the next firm.",
                        money: 120, progress: 20, opinion: 8, engineering: 2,
                        status: CompanyStatus.Sold),
                    PChoice("hold", "Hold longer and keep compounding payments volume.",
                        "You wait. Volume grows. The strategic buyer is still the likely end.",
                        money: 40, progress: 12, opinion: 2, engineering: 4),
                    PChoice("bank", "Push PayPal to become a fuller online bank first.",
                        "The original X.com vision stays loud. The auction partner still wants a payments company.",
                        money: 20, progress: 10, opinion: -2, engineering: 6)
                });
        }

        private static DialogueDefinition Found()
        {
            var start = Node("x_start",
                Lines(
                    "Narrator",
                    "March 1999. X.com is founded to put banking and payments on the internet. Palo Alto is still the room. PLACEHOLDER_ART until Act 4 sprites arrive.",
                    "Narrator",
                    "Sell Zip2 first if you have not. Then Found X.com from Companies."),
                new List<DialogueChoice>
                {
                    Choice("Open accounts and move money.", "x_accounts"),
                    Choice("Hire for fraud and support first.", "x_fraud")
                });
            return Def("act4_found", start,
                Node("x_accounts", Lines("Narrator", "A payment is a promise that the ledger is right.")),
                Node("x_fraud", Lines("Narrator", "Growth without controls becomes a bank's problem overnight.")));
        }

        private static DialogueDefinition Fraud()
        {
            var start = Node("f_start",
                Lines(
                    "Narrator",
                    "Online payments attract stolen cards and fake accounts. Banking partners watch the loss rate. The inbox carries that pressure."),
                new List<DialogueChoice>
                {
                    Choice("Tighten verification.", "f_tight"),
                    Choice("Keep signup friction low.", "f_growth")
                });
            return Def("act4_fraud", start,
                Node("f_tight", Lines("Narrator", "Fewer bad accounts. Slower growth. A bank can live with that.")),
                Node("f_growth", Lines("Narrator", "Easy signup fills the graph and invites abuse.")));
        }

        private static DialogueDefinition Merger()
        {
            var start = Node("m_start",
                Lines(
                    "Narrator",
                    "March 2000. X.com merges with Confinity. Confinity's product is PayPal. Peter Thiel, Max Levchin, and Luke Nosek are among the Confinity founders.",
                    "Narrator",
                    "Later in 2000 the board replaces you as CEO while you are traveling. The company takes the PayPal name. Those are public facts, not a speech."),
                new List<DialogueChoice>
                {
                    Choice("Treat the merger as survival.", "m_survive"),
                    Choice("Keep the X.com bank vision in the combined firm.", "m_bank")
                });
            return Def("act4_merger", start,
                Node("m_survive", Lines("Narrator", "Two payment startups in one market is a race both can lose.")),
                Node("m_bank", Lines("Narrator", "The combined company keeps PayPal as the name people already type.")));
        }

        private static DialogueDefinition Ebay()
        {
            var start = Node("e_start",
                Lines(
                    "Narrator",
                    "October 2002. eBay acquires PayPal. The auction site and the payments button already depend on each other.",
                    "Narrator",
                    "Resolve The eBay offer. SpaceX is founded in 2002."),
                new List<DialogueChoice>
                {
                    Choice("Close the chapter cleanly.", "e_close"),
                    Choice("Look at launch costs before the ink dries.", "e_rockets")
                });
            return Def("act4_ebay", start,
                Node("e_close", Lines("Narrator", "The payments company has a public owner. Your next company does not.")),
                Node("e_rockets", Lines("Narrator", "A rocket company will spend this capital faster than a website ever did.")));
        }
    }
}
