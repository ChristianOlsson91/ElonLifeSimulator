using System;
using System.Collections.Generic;
using ElonLifeSim.Core.Content;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Services
{
    /// <summary>Tracks Acts 2–11. Act 1 stays on <see cref="Act1Progression"/>.</summary>
    public sealed class CampaignProgression
    {
        private readonly List<CampaignAct> _acts;
        private readonly HashSet<int> _completed = new HashSet<int>();

        public int CurrentActNumber { get; private set; }
        public int BeatIndex { get; private set; }
        public IReadOnlyList<CampaignAct> Acts => _acts;

        public CampaignProgression()
            : this(CampaignContent.CreatePlayableActs())
        {
        }

        public CampaignProgression(IReadOnlyList<CampaignAct> acts)
        {
            _acts = new List<CampaignAct>(acts ?? Array.Empty<CampaignAct>());
            Reset();
        }

        public void Reset()
        {
            _completed.Clear();
            CurrentActNumber = 0;
            BeatIndex = 0;
        }

        public bool HasAct(int number)
        {
            return Find(number) != null;
        }

        public CampaignAct Find(int number)
        {
            for (int i = 0; i < _acts.Count; i++)
            {
                if (_acts[i].Number == number)
                    return _acts[i];
            }
            return null;
        }

        public CampaignAct CurrentAct => Find(CurrentActNumber);

        public bool IsActComplete(int number) => _completed.Contains(number);

        public int HighestCompleted
        {
            get
            {
                int max = 0;
                foreach (var n in _completed)
                    if (n > max) max = n;
                return max;
            }
        }

        public void BeginAct(int number)
        {
            if (Find(number) == null)
                return;
            CurrentActNumber = number;
            BeatIndex = 0;
        }

        public CampaignBeat CurrentBeat
        {
            get
            {
                var act = CurrentAct;
                if (act == null || BeatIndex < 0 || BeatIndex >= act.Beats.Count)
                    return null;
                return act.Beats[BeatIndex];
            }
        }

        public bool AdvanceBeat()
        {
            var act = CurrentAct;
            if (act == null)
                return false;
            if (BeatIndex < act.Beats.Count - 1)
            {
                BeatIndex++;
                return true;
            }

            _completed.Add(act.Number);
            BeatIndex = act.Beats.Count;
            return true;
        }

        public bool CurrentActBeatsComplete
        {
            get
            {
                var act = CurrentAct;
                return act != null && _completed.Contains(act.Number);
            }
        }

        public void Restore(int currentAct, int beatIndex, IEnumerable<int> completed)
        {
            _completed.Clear();
            if (completed != null)
            {
                foreach (var n in completed)
                    _completed.Add(n);
            }
            CurrentActNumber = currentAct;
            BeatIndex = beatIndex;
        }

        public IReadOnlyCollection<int> CompletedActs => _completed;
    }
}
