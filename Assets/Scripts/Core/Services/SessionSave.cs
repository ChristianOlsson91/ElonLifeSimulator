using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Services
{
    /// <summary>
    /// Plain-text save snapshot. Core stays free of UnityEngine; the Unity layer
    /// writes the string to disk.
    /// </summary>
    public sealed class SessionSave
    {
        public const string Header = "ELONLIFE1";

        public int Act1Beat;
        public bool Act1Complete;
        public int Focus;
        public int ThickSkin;
        public int ExitPlan;
        public int Act1Money;
        public string Tags = string.Empty;
        public string CurrentLocationId = string.Empty;
        public string UnlockedLocations = string.Empty;
        public string ActiveTicketId = string.Empty;
        public bool Zip2TicketsDelivered;
        public bool XComTicketsDelivered;
        public int HighestCompletedAct;
        public int CurrentCampaignAct;
        public int CampaignBeatIndex;
        public string CompletedCampaignActs = string.Empty;
        public readonly List<string> TicketLines = new List<string>();
        public readonly List<string> CompanyLines = new List<string>();

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Header);
            sb.Append("act1Beat=").Append(Act1Beat).AppendLine();
            sb.Append("act1Complete=").Append(Act1Complete ? "1" : "0").AppendLine();
            sb.Append("focus=").Append(Focus).AppendLine();
            sb.Append("thick=").Append(ThickSkin).AppendLine();
            sb.Append("exit=").Append(ExitPlan).AppendLine();
            sb.Append("act1Money=").Append(Act1Money).AppendLine();
            sb.Append("tags=").Append(Escape(Tags)).AppendLine();
            sb.Append("location=").Append(Escape(CurrentLocationId)).AppendLine();
            sb.Append("unlocked=").Append(Escape(UnlockedLocations)).AppendLine();
            sb.Append("activeTicket=").Append(Escape(ActiveTicketId)).AppendLine();
            sb.Append("zip2Tickets=").Append(Zip2TicketsDelivered ? "1" : "0").AppendLine();
            sb.Append("xcomTickets=").Append(XComTicketsDelivered ? "1" : "0").AppendLine();
            sb.Append("highestAct=").Append(HighestCompletedAct).AppendLine();
            sb.Append("campaignAct=").Append(CurrentCampaignAct).AppendLine();
            sb.Append("campaignBeat=").Append(CampaignBeatIndex).AppendLine();
            sb.Append("completedActs=").Append(Escape(CompletedCampaignActs)).AppendLine();
            foreach (var line in TicketLines)
                sb.Append("ticket=").Append(line).AppendLine();
            foreach (var line in CompanyLines)
                sb.Append("company=").Append(line).AppendLine();
            return sb.ToString();
        }

        public static bool TryParse(string text, out SessionSave save)
        {
            save = null;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            var parsed = new SessionSave();
            var lines = text.Replace("\r\n", "\n").Split('\n');
            if (lines.Length == 0 || lines[0].Trim() != Header)
                return false;

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                int eq = line.IndexOf('=');
                if (eq <= 0)
                    continue;
                string key = line.Substring(0, eq);
                string value = line.Substring(eq + 1);
                switch (key)
                {
                    case "act1Beat": parsed.Act1Beat = ParseInt(value); break;
                    case "act1Complete": parsed.Act1Complete = value == "1"; break;
                    case "focus": parsed.Focus = ParseInt(value); break;
                    case "thick": parsed.ThickSkin = ParseInt(value); break;
                    case "exit": parsed.ExitPlan = ParseInt(value); break;
                    case "act1Money": parsed.Act1Money = ParseInt(value); break;
                    case "tags": parsed.Tags = Unescape(value); break;
                    case "location": parsed.CurrentLocationId = Unescape(value); break;
                    case "unlocked": parsed.UnlockedLocations = Unescape(value); break;
                    case "activeTicket": parsed.ActiveTicketId = Unescape(value); break;
                    case "zip2Tickets": parsed.Zip2TicketsDelivered = value == "1"; break;
                    case "xcomTickets": parsed.XComTicketsDelivered = value == "1"; break;
                    case "highestAct": parsed.HighestCompletedAct = ParseInt(value); break;
                    case "campaignAct": parsed.CurrentCampaignAct = ParseInt(value); break;
                    case "campaignBeat": parsed.CampaignBeatIndex = ParseInt(value); break;
                    case "completedActs": parsed.CompletedCampaignActs = Unescape(value); break;
                    case "ticket": parsed.TicketLines.Add(value); break;
                    case "company": parsed.CompanyLines.Add(value); break;
                }
            }

            save = parsed;
            return true;
        }

        public static string EncodeTicket(InboxTicket t)
        {
            return string.Join("|",
                Escape(t.Id),
                Escape(t.CompanyId),
                Escape(t.CompanyDisplayName),
                Escape(t.LocationId),
                Escape(t.LocationDisplayName),
                Escape(t.Title),
                Escape(t.Description),
                t.Difficulty.ToString(CultureInfo.InvariantCulture),
                Escape(t.RewardDescription),
                ((int)t.Status).ToString(CultureInfo.InvariantCulture));
        }

        public static bool TryDecodeTicket(string line, out InboxTicket ticket)
        {
            ticket = null;
            if (string.IsNullOrEmpty(line))
                return false;
            var parts = line.Split('|');
            if (parts.Length < 10)
                return false;
            int difficulty = ParseInt(parts[7]);
            if (difficulty < 1) difficulty = 1;
            if (difficulty > 5) difficulty = 5;
            var status = (TicketStatus)ParseInt(parts[9]);
            ticket = new InboxTicket(
                Unescape(parts[0]),
                Unescape(parts[1]),
                Unescape(parts[2]),
                Unescape(parts[3]),
                Unescape(parts[4]),
                Unescape(parts[5]),
                Unescape(parts[6]),
                difficulty,
                Unescape(parts[8]),
                status);
            return true;
        }

        public static string EncodeCompany(CompanyState c)
        {
            return string.Join("|",
                Escape(c.Id),
                Escape(c.DisplayName),
                Escape(c.Summary),
                c.Money.ToString(CultureInfo.InvariantCulture),
                c.Progress.ToString(CultureInfo.InvariantCulture),
                c.PublicOpinion.ToString(CultureInfo.InvariantCulture),
                c.EngineeringLevel.ToString(CultureInfo.InvariantCulture),
                ((int)c.Status).ToString(CultureInfo.InvariantCulture));
        }

        public static bool TryDecodeCompany(string line, out CompanyState company)
        {
            company = null;
            if (string.IsNullOrEmpty(line))
                return false;
            var parts = line.Split('|');
            if (parts.Length < 8)
                return false;
            company = new CompanyState(
                Unescape(parts[0]),
                Unescape(parts[1]),
                Unescape(parts[2]),
                ParseInt(parts[3]),
                ParseInt(parts[4]),
                ParseInt(parts[5]),
                ParseInt(parts[6]),
                (CompanyStatus)ParseInt(parts[7]));
            return true;
        }

        public static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            return value.Replace("%", "%25").Replace("|", "%7C").Replace("\n", "%0A").Replace("=", "%3D");
        }

        public static string Unescape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            return value.Replace("%3D", "=").Replace("%0A", "\n").Replace("%7C", "|").Replace("%25", "%");
        }

        private static int ParseInt(string value)
        {
            int n;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : 0;
        }
    }
}
