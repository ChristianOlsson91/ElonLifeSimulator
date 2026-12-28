using System.Collections.Generic;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Content
{
    /// <summary>Small helpers for authored dialogue graphs. Narrator carries facts; no invented quotations.</summary>
    public static class DialogueBuild
    {
        public static DialogueChoice Choice(string text, string next = null)
        {
            return new DialogueChoice(text, next);
        }

        public static DialogueNode Node(string id, List<DialogueLine> lines, List<DialogueChoice> choices = null)
        {
            return new DialogueNode(id, lines, choices);
        }

        public static List<DialogueLine> Lines(params string[] speakerThenText)
        {
            var list = new List<DialogueLine>();
            for (int i = 0; i + 1 < speakerThenText.Length; i += 2)
                list.Add(new DialogueLine(speakerThenText[i], speakerThenText[i + 1]));
            return list;
        }

        public static DialogueDefinition Def(string id, DialogueNode start, params DialogueNode[] extra)
        {
            var nodes = new List<DialogueNode> { start };
            if (extra != null)
                nodes.AddRange(extra);
            return new DialogueDefinition(id, start.Id, nodes);
        }

        public static ProblemChoice PChoice(
            string id, string text, string outcome,
            int money = 0, int progress = 0, int opinion = 0, int engineering = 0,
            CompanyStatus? status = null)
        {
            return new ProblemChoice(id, text, outcome, money, progress, opinion, engineering, status);
        }
    }
}
