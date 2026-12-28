using System;
using System.Collections.Generic;

namespace ElonLifeSim.Core.Models
{
    public sealed class CampaignBeat
    {
        public string Id { get; }
        public string Label { get; }
        public DialogueDefinition Dialogue { get; }

        public CampaignBeat(string id, string label, DialogueDefinition dialogue)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Beat id is required.", nameof(id));
            Id = id;
            Label = label ?? id;
            Dialogue = dialogue ?? throw new ArgumentNullException(nameof(dialogue));
        }
    }

    public sealed class CampaignAct
    {
        public int Number { get; }
        public string Id { get; }
        public string Title { get; }
        public string LocationId { get; }
        public string CompanyId { get; }
        public string FoundActionLabel { get; }
        public int FoundStartingMoney { get; }
        public string UnlockLocationOnComplete { get; }
        public string HandOffTitle { get; }
        public string HandOffBody { get; }
        public IReadOnlyList<CampaignBeat> Beats { get; }
        public IReadOnlyList<ProblemDefinition> Problems { get; }

        public CampaignAct(
            int number,
            string id,
            string title,
            string locationId,
            IList<CampaignBeat> beats,
            IList<ProblemDefinition> problems,
            string companyId = null,
            string foundActionLabel = null,
            int foundStartingMoney = 0,
            string unlockLocationOnComplete = null,
            string handOffTitle = null,
            string handOffBody = null)
        {
            Number = number;
            Id = id;
            Title = title;
            LocationId = locationId;
            CompanyId = companyId;
            FoundActionLabel = foundActionLabel;
            FoundStartingMoney = foundStartingMoney;
            UnlockLocationOnComplete = unlockLocationOnComplete;
            HandOffTitle = handOffTitle;
            HandOffBody = handOffBody;
            Beats = new List<CampaignBeat>(beats ?? Array.Empty<CampaignBeat>());
            Problems = new List<ProblemDefinition>(problems ?? Array.Empty<ProblemDefinition>());
        }
    }
}
