using System.Collections.Generic;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Starting company definitions (Zip2, X.com first). Status begins NotFounded.
    /// EXTENSION: add Tesla/SpaceX later the same way.
    /// </summary>
    public static class CompanyContent
    {
        public const string Personal = "personal";
        public const string Zip2 = "zip2";
        public const string XCom = "xcom";
        public const string SpaceX = "spacex";
        public const string Tesla = "tesla";
        public const string Neuralink = "neuralink";
        public const string Boring = "boring";
        public const string XPlatform = "xplatform";
        public const string Xai = "xai";

        public static IReadOnlyList<CompanyState> CreateStartingCompanies()
        {
            return new List<CompanyState>
            {
                new CompanyState(
                    Personal,
                    "Personal Journey",
                    summary: "Work, study, and the years before a company exists.",
                    money: 8,
                    progress: 0,
                    publicOpinion: 50,
                    engineeringLevel: 0,
                    status: CompanyStatus.Active),
                new CompanyState(
                    Zip2,
                    "Zip2",
                    summary: "Online city guide / maps & directory software for newspapers (mid–late 1990s).",
                    money: 0,
                    progress: 0,
                    publicOpinion: 40,
                    engineeringLevel: 0,
                    status: CompanyStatus.NotFounded),
                new CompanyState(
                    XCom,
                    "X.com",
                    summary: "Online banking / payments that will collide with Confinity and become PayPal.",
                    money: 0,
                    progress: 0,
                    publicOpinion: 40,
                    engineeringLevel: 0,
                    status: CompanyStatus.NotFounded),
                Later(SpaceX, "SpaceX", "Launch vehicles, Dragon, and Starlink."),
                Later(Tesla, "Tesla", "Electric cars and, after 2016, SolarCity energy."),
                Later(Neuralink, "Neuralink", "Brain-computer interfaces, first human implant 2024."),
                Later(Boring, "The Boring Company", "Tunnels and the Las Vegas Loop."),
                Later(XPlatform, "X", "The platform formerly named Twitter."),
                Later(Xai, "xAI", "Grok and frontier model training.")
            };
        }

        private static CompanyState Later(string id, string name, string summary)
        {
            return new CompanyState(id, name, summary, 0, 0, 40, 0, CompanyStatus.NotFounded);
        }
    }
}
