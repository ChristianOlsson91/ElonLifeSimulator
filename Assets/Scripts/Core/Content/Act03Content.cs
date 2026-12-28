using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Act 3 Zip2, 1995–1999. Public facts: founded with Kimbal Musk and Greg Kouri;
    /// sold online city guides, maps, and directories to newspapers; Compaq acquired Zip2 in 1999.
    /// </summary>
    public static class Act03Content
    {
        public const string ActId = "act03_zip2";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                3,
                ActId,
                "Zip2",
                PrototypeContent.LocationPaloAlto,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act3_found", "Palo Alto · 1995", Found()),
                    new CampaignBeat("act3_newspapers", "Newspapers · city guides", Newspapers()),
                    new CampaignBeat("act3_maps", "Maps and directories", Maps()),
                    new CampaignBeat("act3_sale", "Compaq · 1999", Sale())
                },
                new List<ProblemDefinition>(CompanyProblemsContent.CreateZip2Problems()),
                companyId: CompanyContent.Zip2,
                foundActionLabel: "Found Zip2",
                foundStartingMoney: 25,
                unlockLocationOnComplete: PrototypeContent.LocationPaloAlto,
                handOffTitle: "After Zip2",
                handOffBody:
                    "1999. Compaq buys Zip2. The next company is X.com: online banking and payments. " +
                    "Sell Zip2 from the inbox if you have not already, then Found X.com from Companies.");
        }

        private static DialogueDefinition Found()
        {
            var start = Node("z_start",
                Lines(
                    "Narrator",
                    "1995. Zip2 begins in Palo Alto with Kimbal Musk and Greg Kouri. The product is a digital city guide: maps, directions, and business listings for newspapers putting themselves online.",
                    "Narrator",
                    "Found Zip2 from Companies if it is not already active. The inbox then carries the real work."),
                new List<DialogueChoice>
                {
                    Choice("Open the office and write the first listings.", "z_office"),
                    Choice("Call a newspaper editor first.", "z_editor")
                });
            return Def("act3_found", start,
                Node("z_office", Lines("Narrator", "The first customers are publishers, not consumers.")),
                Node("z_editor", Lines("Narrator", "Editors want something their print readers can use on a screen.")));
        }

        private static DialogueDefinition Newspapers()
        {
            var start = Node("n_start",
                Lines(
                    "Narrator",
                    "Zip2 sells software and data to newspapers: yellow-pages style directories and local guides. The sales cycle is slow. The product has to survive a newsroom deadline."),
                new List<DialogueChoice>
                {
                    Choice("Stay with publisher deals.", "n_deals"),
                    Choice("Harden the directory data.", "n_data")
                });
            return Def("act3_newspapers", start,
                Node("n_deals", Lines("Narrator", "A signed paper is distribution. The listing still has to be right.")),
                Node("n_data", Lines("Narrator", "Bad addresses break trust faster than a missed demo.")));
        }

        private static DialogueDefinition Maps()
        {
            var start = Node("m_start",
                Lines(
                    "Narrator",
                    "Maps and turn-by-turn directions are the hard part. Every city is a new dataset. Engineering hours are the scarce resource."),
                new List<DialogueChoice>
                {
                    Choice("Invest in the map stack.", "m_stack"),
                    Choice("Ship what sales already promised.", "m_sales")
                });
            return Def("act3_maps", start,
                Node("m_stack", Lines("Narrator", "A cleaner map is slower to sell and easier to keep.")),
                Node("m_sales", Lines("Narrator", "Custom work wins a meeting and taxes the core.")));
        }

        private static DialogueDefinition Sale()
        {
            var start = Node("s_start",
                Lines(
                    "Narrator",
                    "1999. Compaq acquires Zip2 for about 307 million dollars. Your share is the capital for the next company.",
                    "Narrator",
                    "Resolve The Acquisition Offer in the inbox. Selling unlocks X.com."),
                new List<DialogueChoice>
                {
                    Choice("Take the sale seriously.", "s_take"),
                    Choice("Read the terms twice.", "s_terms")
                });
            return Def("act3_sale", start,
                Node("s_take", Lines("Narrator", "A sale is an ending and a bank account.")),
                Node("s_terms", Lines("Narrator", "The number is public. The next use of the money is yours.")));
        }
    }
}
