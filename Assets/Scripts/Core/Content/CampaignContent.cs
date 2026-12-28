using System.Collections.Generic;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Playable campaign acts on this branch. Bump <see cref="HighestPlayableAct"/>
    /// when a later act lands.
    /// </summary>
    public static class CampaignContent
    {
        public const int HighestPlayableAct = 11;

        public static IReadOnlyList<CampaignAct> CreatePlayableActs()
        {
            var acts = new List<CampaignAct>();
            if (HighestPlayableAct >= 2)
                acts.Add(Act02Content.CreateAct());
            if (HighestPlayableAct >= 3)
                acts.Add(Act03Content.CreateAct());
            if (HighestPlayableAct >= 4)
                acts.Add(Act04Content.CreateAct());
            if (HighestPlayableAct >= 5)
                acts.Add(Act05Content.CreateAct());
            if (HighestPlayableAct >= 6)
                acts.Add(Act06Content.CreateAct());
            if (HighestPlayableAct >= 7)
                acts.Add(Act07Content.CreateAct());
            if (HighestPlayableAct >= 8)
                acts.Add(Act08Content.CreateAct());
            if (HighestPlayableAct >= 9)
                acts.Add(Act09Content.CreateAct());
            if (HighestPlayableAct >= 10)
                acts.Add(Act10Content.CreateAct());
            if (HighestPlayableAct >= 11)
                acts.Add(Act11Content.CreateAct());
            return acts;
        }

        public static bool TryGetProblem(string problemId, out ProblemDefinition problem)
        {
            foreach (var act in CreatePlayableActs())
            {
                foreach (var p in act.Problems)
                {
                    if (p.Id == problemId)
                    {
                        problem = p;
                        return true;
                    }
                }
            }

            return CompanyProblemsContent.TryGet(problemId, out problem);
        }

        public static IReadOnlyList<ProblemDefinition> CreateAllProblems()
        {
            var list = new List<ProblemDefinition>();
            foreach (var act in CreatePlayableActs())
                list.AddRange(act.Problems);
            list.AddRange(CompanyProblemsContent.CreateAll());
            return list;
        }
    }
}
