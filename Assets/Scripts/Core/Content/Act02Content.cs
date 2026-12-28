using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{
    /// <summary>
    /// Act 2 Canada, 1989–1995. Public facts: Montreal arrival, odd jobs, Queen's University,
    /// transfer to the University of Pennsylvania, then the 1995 move toward California.
    /// </summary>
    public static class Act02Content
    {
        public const string ActId = "act02_canada";

        public static CampaignAct CreateAct()
        {
            return new CampaignAct(
                2,
                ActId,
                "Canada",
                PrototypeContent.LocationToronto,
                new List<CampaignBeat>
                {
                    new CampaignBeat("act2_montreal", "Montreal · 1989", Montreal()),
                    new CampaignBeat("act2_odd_jobs", "Odd jobs · Canada", OddJobs()),
                    new CampaignBeat("act2_queens", "Queen's · Kingston", Queens()),
                    new CampaignBeat("act2_penn", "Penn · Philadelphia", Penn()),
                    new CampaignBeat("act2_stanford_two_days", "Stanford · 1995", StanfordTwoDays())
                },
                CreateProblems(),
                companyId: CompanyContent.Personal,
                unlockLocationOnComplete: PrototypeContent.LocationPaloAlto,
                handOffTitle: "West to Palo Alto",
                handOffBody:
                    "1995. Stanford is a door you opened and then left. Zip2 is the next desk: " +
                    "maps and directories for newspapers. Travel to Palo Alto and found Zip2 from Companies.");
        }

        public static List<ProblemDefinition> CreateProblems()
        {
            return new List<ProblemDefinition>
            {
                new ProblemDefinition(
                    "canada_odd_job_wages",
                    CompanyContent.Personal,
                    "Personal Journey",
                    PrototypeContent.LocationToronto,
                    "Canada",
                    "Wages and a bed",
                    "1989. You arrived with little money. Farm work, a lumber mill, and a boiler room are the jobs that actually pay. The core mission of this chapter is simple: stay solvent long enough to study.",
                    2,
                    "Money and grit",
                    new List<ProblemChoice>
                    {
                        PChoice("mill", "Take the lumber-mill shift. Cash first.",
                            "The mill pays. Sleep is short. You stay in Canada.",
                            money: 18, progress: 4, opinion: 0, engineering: 0),
                        PChoice("boiler", "Clean boilers. Harder, better pay.",
                            "The boiler room is filthy and honest. The envelope is thicker.",
                            money: 24, progress: 3, opinion: -2, engineering: 1),
                        PChoice("farm", "Start on the relative's farm, then move on.",
                            "The farm is a landing, not a career. You leave with a little money and a plan.",
                            money: 12, progress: 6, opinion: 2, engineering: 0)
                    }),
                new ProblemDefinition(
                    "canada_queens_then_penn",
                    CompanyContent.Personal,
                    "Personal Journey",
                    PrototypeContent.LocationToronto,
                    "Kingston / Philadelphia",
                    "Queen's, then Penn",
                    "1990: Queen's University in Kingston. 1992: transfer to the University of Pennsylvania for economics at Wharton and a physics degree. The mission is the transfer, not a campus tour.",
                    3,
                    "Progress toward a U.S. degree",
                    new List<ProblemChoice>
                    {
                        PChoice("transfer", "Finish the Queen's years, then transfer to Penn.",
                            "You take the documented path: Kingston, then Philadelphia.",
                            money: -8, progress: 14, opinion: 4, engineering: 2),
                        PChoice("physics", "Weight the Penn years toward physics.",
                            "Physics stays central. The economics credential still lands.",
                            money: -6, progress: 12, opinion: 2, engineering: 4),
                        PChoice("work_study", "Keep a job beside the coursework.",
                            "Tuition pressure eases. The calendar is brutal and it holds.",
                            money: 10, progress: 10, opinion: 1, engineering: 1)
                    }),
                new ProblemDefinition(
                    "canada_leave_stanford",
                    CompanyContent.Personal,
                    "Personal Journey",
                    PrototypeContent.LocationPaloAlto,
                    "Stanford / Palo Alto",
                    "Two days at Stanford",
                    "1995. You are admitted to a Stanford graduate program in energy physics / materials. You leave almost immediately to work on internet software with Kimbal. The mission is the decision, recorded as a fact.",
                    3,
                    "Open the Zip2 chapter",
                    new List<ProblemChoice>
                    {
                        PChoice("leave", "Leave Stanford and start the company.",
                            "The graduate program ends after two days. Zip2 is next.",
                            money: -4, progress: 16, opinion: 2, engineering: 3),
                        PChoice("kimbal", "Call Kimbal first, then leave.",
                            "The brothers align. Palo Alto becomes the workshop.",
                            money: -2, progress: 14, opinion: 4, engineering: 2),
                        PChoice("defer_no", "Do not defer. The internet window is open now.",
                            "You treat 1995 as the year that will not wait.",
                            money: 0, progress: 15, opinion: 0, engineering: 3)
                    })
            };
        }

        private static DialogueDefinition Montreal()
        {
            var start = Node("m_start",
                Lines(
                    "Narrator",
                    "June 1989. You land in Montreal with a Canadian passport through your mother, Maye, who was born in Saskatchewan.",
                    "Narrator",
                    "The plan is North America: study, work, and a path that South Africa did not offer."),
                new List<DialogueChoice>
                {
                    Choice("Find relatives and a first job.", "m_job"),
                    Choice("Look at university calendars first.", "m_school"),
                    Choice("Buy a bus ticket west.", "m_west")
                });
            return Def("act2_montreal", start,
                Node("m_job", Lines("Narrator", "Work comes before comfort. Canada is a workplace first.")),
                Node("m_school", Lines("Narrator", "Queen's University in Kingston is the first campus that will matter.")),
                Node("m_west", Lines("Narrator", "The country is large. Saskatchewan relatives are a real stop on the map.")));
        }

        private static DialogueDefinition OddJobs()
        {
            var start = Node("j_start",
                Lines(
                    "Narrator",
                    "The first Canadian year is odd jobs: a relative's farm, a lumber mill, a boiler room. None of it is glamorous. All of it pays.",
                    "Narrator",
                    "Inbox: wages and a bed. Solve it from the personal file."),
                new List<DialogueChoice>
                {
                    Choice("Treat every shift as tuition.", "j_tuition"),
                    Choice("Keep a notebook of what the machines do.", "j_notes")
                });
            return Def("act2_odd_jobs", start,
                Node("j_tuition", Lines("Narrator", "Cash becomes the right to sit in a lecture hall.")),
                Node("j_notes", Lines("Narrator", "Mills and boilers are still systems. You watch how they fail.")));
        }

        private static DialogueDefinition Queens()
        {
            var start = Node("q_start",
                Lines(
                    "Narrator",
                    "1990. Queen's University, Kingston, Ontario. You study. You also keep looking south, toward the United States.",
                    "Narrator",
                    "Kimbal will later join the same North American path. For now the work is yours."),
                new List<DialogueChoice>
                {
                    Choice("Stay the course at Queen's.", "q_stay"),
                    Choice("Prepare the Penn transfer.", "q_penn")
                });
            return Def("act2_queens", start,
                Node("q_stay", Lines("Narrator", "Kingston is a real university, not a waiting room.")),
                Node("q_penn", Lines("Narrator", "The transfer packet is the next document that matters.")));
        }

        private static DialogueDefinition Penn()
        {
            var start = Node("p_start",
                Lines(
                    "Narrator",
                    "1992. University of Pennsylvania. Economics at Wharton, and physics. Two degrees, finished in 1997 on the public record — the campus years sit here, before the company.",
                    "Narrator",
                    "Philadelphia is not Silicon Valley. It is the credential."),
                new List<DialogueChoice>
                {
                    Choice("Hold both degrees as tools.", "p_both"),
                    Choice("Spend nights on code, not only problem sets.", "p_code")
                });
            return Def("act2_penn", start,
                Node("p_both", Lines("Narrator", "Economics and physics are different languages for the same habit: measure, then decide.")),
                Node("p_code", Lines("Narrator", "The internet is becoming a place a small team can publish to the world.")));
        }

        private static DialogueDefinition StanfordTwoDays()
        {
            var start = Node("s_start",
                Lines(
                    "Narrator",
                    "1995. Stanford admits you to graduate study. You leave after two days. The public reason is the internet: a short window, and a company that cannot wait for a doctorate.",
                    "Narrator",
                    "Act 2 ends on that decision. Palo Alto unlocks. Zip2 is Act 3."),
                new List<DialogueChoice>
                {
                    Choice("Leave and start building.", "s_leave"),
                    Choice("Tell the department you are going.", "s_tell")
                });
            return Def("act2_stanford_two_days", start,
                Node("s_leave", Lines("Narrator", "The campus recedes. The next room is a rented office and a city directory.")),
                Node("s_tell", Lines("Narrator", "The paperwork can follow. The work starts now.")));
        }
    }
}
