#!/usr/bin/env python3
"""Write remaining act content files. Usage: gen_act_content.py 5"""
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CONTENT = ROOT / "Assets/Scripts/Core/Content"

ACTS = {
    5: dict(
        file="Act05Content.cs", cls="Act05Content", act_id="act05_spacex",
        title="SpaceX", loc="PrototypeContent.LocationHawthorne",
        company="CompanyContent.SpaceX", found="Found SpaceX", money=100,
        unlock="PrototypeContent.LocationTeslaHq",
        hand_title="Tesla next",
        hand_body="2004. You lead Tesla's Series A and become chairman. Travel to the Tesla site.",
        beats=[
            ("act5_found", "Hawthorne · 2002",
             "14 March 2002. Space Exploration Technologies is founded. The first vehicle is Falcon 1, built to reach orbit at a lower cost than existing launchers.",
             "Found SpaceX from Companies."),
            ("act5_falcon1_fail", "Falcon 1 failures",
             "Falcon 1 fails in 2006, 2007, and August 2008. Each flight is a public test. The company is close to the edge.",
             "The inbox mission is to keep the fourth flight alive."),
            ("act5_falcon1_ok", "Falcon 1 orbit · 28 Sep 2008",
             "On 28 September 2008 Falcon 1 reaches orbit on its fourth flight. It is the first privately developed liquid-fuel rocket to do so.",
             "Orbit is the core mission of this chapter."),
            ("act5_nasa_starlink", "NASA, Dragon, Starlink",
             "NASA COTS and CRS contracts follow. Dragon reaches the ISS in 2012. Starlink, the satellite internet constellation, is developed inside SpaceX.",
             "Starlink lives in this act, not a separate company chapter."),
        ],
        problems=[
            ("spacex_falcon1_fourth", "The fourth Falcon 1",
             "Three Falcon 1 flights have failed. A fourth attempt has to reach orbit or the company may not fly again.",
             [("fly", "Fly the fourth vehicle.", "Falcon 1 reaches orbit.",  -20, 25, 15, 8),
              ("delay", "Delay and retest the upper stage.", "The flight slips. Engineering confidence rises.", -10, 10, 2, 12),
              ("cut", "Cut other work and put every hour on Falcon 1.", "The factory narrows to one rocket.", -5, 18, 4, 6)]),
            ("spacex_nasa_cots", "NASA COTS / CRS",
             "NASA wants commercial cargo to the ISS. The contract is revenue and a public standard.",
             [("bid", "Bid hard for COTS.", "NASA selects SpaceX. Cash and scrutiny both rise.", 40, 16, 10, 6),
              ("crew_later", "Win cargo first. Crew later.", "Cargo is the documented first step.", 25, 14, 6, 8),
              ("private", "Keep some flights fully private.", "Independence stays. The NASA check is smaller.", 10, 8, 0, 10)]),
            ("spacex_starlink", "Starlink constellation",
             "SpaceX builds Starlink to sell satellite internet. It is a SpaceX program, with its own launch cadence and factory load.",
             [("build", "Build the constellation.", "Starlink becomes a SpaceX product line.", -30, 20, 8, 10),
              ("slow", "Launch Starlink only when Falcon cadence allows.", "Fewer satellites, less factory strain.", -10, 10, 2, 6),
              ("fund", "Use Starlink revenue plans to fund Starship later.", "The constellation is also a balance sheet.", -15, 14, 4, 8)]),
        ],
    ),
    6: dict(
        file="Act06Content.cs", cls="Act06Content", act_id="act06_tesla",
        title="Tesla", loc="PrototypeContent.LocationTeslaHq",
        company="CompanyContent.Tesla", found="Lead Tesla Series A", money=70,
        unlock="PrototypeContent.LocationNeuralink",
        hand_title="Neuralink next",
        hand_body="2016. Neuralink is founded. Travel to the Neuralink site.",
        beats=[
            ("act6_series_a", "Tesla · 2004",
             "Tesla Motors is founded in 2003 by Martin Eberhard and Marc Tarpenning. In 2004 you lead the Series A and become chairman. You are not the founder.",
             "Lead Tesla from Companies."),
            ("act6_roadster", "Roadster · 2008",
             "The Roadster is Tesla's first car. 2008 is also a near-bankruptcy year. You become CEO in October 2008.",
             "The inbox mission is production and survival."),
            ("act6_model_s", "Model S · 2012",
             "Model S deliveries begin in 2012. The company moves from a niche sports car to a sedan factory problem.",
             "Production quality is the core mission."),
            ("act6_solarcity", "SolarCity",
             "SolarCity is founded in 2006 by Lyndon and Peter Rive, with your backing. Tesla acquires SolarCity in 2016. SolarCity lives in this act.",
             "Energy is part of the Tesla chapter."),
        ],
        problems=[
            ("tesla_roadster_production", "Roadster production",
             "The Roadster has to leave the shop as a real car. Suppliers, cost, and quality all slip at once.",
             [("quality", "Hold shipments until quality holds.", "Fewer cars, fewer failures.", -15, 12, 10, 8),
              ("ship", "Ship and fix in the field.", "Customers get cars. Service load rises.", 10, 14, -4, 2),
              ("cost", "Cut cost before volume.", "The bill of materials shrinks. The calendar slips.", 5, 8, 2, 6)]),
            ("tesla_2008_cash", "2008 cash crisis",
             "Tesla nearly runs out of money in 2008. Payroll and the Roadster both need cash.",
             [("close", "Close a financing round.", "The company lives. Dilution is real.", 50, 10, 4, 0),
              ("ceo", "Take the CEO seat and cut spend.", "October 2008: you become CEO.", 10, 12, 2, 4),
              ("delay_s", "Delay Model S spend.", "The sedan waits. The Roadster keeps the lights on.", 8, 6, -2, 2)]),
            ("tesla_model_s_solarcity", "Model S and SolarCity",
             "Model S has to be built at volume. SolarCity sells solar leases. In 2016 Tesla buys SolarCity.",
             [("volume", "Push Model S volume.", "The factory becomes the product.", -20, 20, 6, 10),
              ("solar", "Keep SolarCity growing beside Tesla.", "Energy and cars stay paired.", -10, 12, 8, 4),
              ("acquire", "Support the 2016 SolarCity acquisition.", "Tesla becomes a car and energy company.", -25, 16, -2, 4)]),
        ],
    ),
    7: dict(
        file="Act07Content.cs", cls="Act07Content", act_id="act07_neuralink",
        title="Neuralink", loc="PrototypeContent.LocationNeuralink",
        company="CompanyContent.Neuralink", found="Found Neuralink", money=40,
        unlock="PrototypeContent.LocationBoring",
        hand_title="Boring Company next",
        hand_body="December 2016. The Boring Company is founded. Travel to the tunnel site.",
        beats=[
            ("act7_found", "Neuralink · 2016",
             "Neuralink is founded in 2016 to build brain-computer interfaces. The first public goal is a high-bandwidth link, starting with medical use.",
             "Found Neuralink from Companies."),
            ("act7_device", "The implant",
             "The device is a small implant with threads and a surgical robot. Safety and signal quality are the engineering problem.",
             "The inbox mission is the device, not a slogan."),
            ("act7_animal", "Preclinical work",
             "Before human trials the work is preclinical: animal studies, regulators, and a surgical method.",
             "Regulators set the clock."),
            ("act7_human", "First human implant · 2024",
             "In January 2024 Neuralink implants a device in a human patient, Noland Arbaugh, under the PRIME study.",
             "The first human case is a medical milestone, handled with care."),
        ],
        problems=[
            ("neuralink_threads", "Threads and robot",
             "The implant needs flexible threads and a robot that can place them. Yield is the factory problem.",
             [("robot", "Invest in the surgical robot.", "Placement gets more repeatable.", -15, 12, 4, 12),
              ("threads", "Focus on thread durability.", "The implant lasts longer in tissue.", -10, 10, 6, 10),
              ("scope", "Narrow the first indication.", "A smaller medical claim is easier to defend.", 0, 8, 8, 4)]),
            ("neuralink_fda", "Regulatory path",
             "A brain implant needs FDA authorization for human trials. The filing is the gate.",
             [("file", "File and wait for the agency.", "The process is slow and legitimate.", -8, 10, 10, 4),
              ("data", "Spend another cycle on safety data.", "The packet is thicker. The date moves.", -12, 8, 12, 8),
              ("partner", "Work with clinical sites early.", "Hospitals shape the protocol.", -6, 12, 6, 4)]),
            ("neuralink_prime", "PRIME study",
             "The first human implant is a study, not a product launch. The patient and the data come first.",
             [("care", "Keep the first case clinical and quiet.", "The study proceeds without a circus.", 0, 14, 12, 6),
              ("demo", "Show a public device demo after the implant.", "Attention rises. Scrutiny rises with it.", 5, 12, 4, 4),
              ("next", "Prepare the second patient protocol.", "The study is a series, not a single event.", -8, 16, 6, 8)]),
        ],
    ),
    8: dict(
        file="Act08Content.cs", cls="Act08Content", act_id="act08_boring",
        title="The Boring Company", loc="PrototypeContent.LocationBoring",
        company="CompanyContent.Boring", found="Found The Boring Company", money=30,
        unlock="PrototypeContent.LocationSanFrancisco",
        hand_title="X next",
        hand_body="2022. You acquire Twitter and later rename it X. Travel to San Francisco.",
        beats=[
            ("act8_found", "Boring · December 2016",
             "The Boring Company is founded in December 2016. The stated problem is traffic: tunnels that can be dug faster and cheaper.",
             "Found The Boring Company from Companies."),
            ("act8_hawthorne", "Hawthorne test tunnel",
             "A test tunnel is built in Hawthorne. The work is dirt, lining, and a vehicle path, not a keynote.",
             "The inbox mission is a working tunnel."),
            ("act8_vegas", "Las Vegas Convention Center Loop",
             "The Las Vegas Convention Center Loop opens in 2021. It is a short underground people-mover, not a city-wide subway.",
             "A real passenger loop is the core mission."),
            ("act8_cost", "Cost per mile",
             "The company's claim is lower tunneling cost. Machines, crew, and regulation decide whether that claim holds.",
             "Cost and safety stay paired."),
        ],
        problems=[
            ("boring_test_tunnel", "Hawthorne test tunnel",
             "The first tunnel has to be dug, lined, and driven. A demo that cannot carry a car is not a tunnel.",
             [("finish", "Finish the test tunnel.", "Hawthorne has a working bore.", -12, 14, 6, 8),
              ("machine", "Spend on the tunneling machine first.", "The next bore should be faster.", -18, 10, 2, 12),
              ("permit", "Slow down for permits and neighbors.", "The schedule slips. The site stays legitimate.", -6, 8, 10, 2)]),
            ("boring_lvcc", "Las Vegas Loop",
             "The Convention Center wants a people-mover under the campus. Stations, cars, and fire rules all apply.",
             [("open", "Open the LVCC Loop.", "Passengers ride in 2021.", -10, 18, 10, 6),
              ("phase", "Open one station pair first.", "A smaller loop still counts.", -6, 12, 6, 4),
              ("expand", "Promise a larger Vegas network.", "Ambition rises. Delivery risk rises.", 5, 10, 4, 2)]),
            ("boring_cost", "Cost per mile",
             "If a mile of tunnel still costs what it always cost, the company has not solved its own problem.",
             [("cut", "Attack cost per mile.", "The machine and crew plan change.", -8, 14, 4, 10),
              ("safety", "Hold safety spend. Cut elsewhere.", "The tunnel stays expensive and defensible.", -10, 8, 12, 6),
              ("bid", "Bid municipal work at a thin margin.", "Work arrives. Profit does not.", 15, 10, 2, 2)]),
        ],
    ),
    9: dict(
        file="Act09Content.cs", cls="Act09Content", act_id="act09_x",
        title="X", loc="PrototypeContent.LocationSanFrancisco",
        company="CompanyContent.XPlatform", found="Close the X acquisition", money=50,
        unlock="PrototypeContent.LocationXai",
        hand_title="xAI next",
        hand_body="2023. xAI is founded. Travel to the xAI site.",
        beats=[
            ("act9_offer", "Twitter · 2022",
             "In 2022 you agree to buy Twitter. The deal closes on 27 October 2022.",
             "Close the acquisition from Companies."),
            ("act9_ops", "The platform after close",
             "After close the work is operations: staff, infrastructure, advertisers, and product changes.",
             "The inbox mission is running the service."),
            ("act9_rename", "X · July 2023",
             "In July 2023 Twitter is renamed X. The bird mark leaves. The product is still a public square and a business.",
             "The rename is a public fact."),
            ("act9_speech", "Speech and rules",
             "The platform's rules on speech, spam, and advertisers become the daily argument. The game records the trade-off without inventing quotations.",
             "Pick a rule set and live with the stats."),
        ],
        problems=[
            ("x_close_deal", "Close the acquisition",
             "The Twitter deal has financing, regulators, and a closing date. 27 October 2022 is the public close.",
             [("close", "Close the deal.", "Twitter is private. The work starts.", -40, 16, 4, 2),
              ("terms", "Fight for the original terms.", "The close still happens. The fight is public.", -35, 12, -4, 0),
              ("ops_first", "Close and freeze new projects for a week.", "The service stays up while ownership changes.", -40, 14, 6, 4)]),
            ("x_infra_ads", "Infrastructure and advertisers",
             "The platform has to stay online. Advertisers watch brand safety and reach.",
             [("uptime", "Put engineers on uptime.", "The service holds. Features wait.", -10, 10, 6, 12),
              ("ads", "Repair advertiser trust.", "Spend returns slowly.", 20, 8, 8, 2),
              ("cut", "Cut cost hard.", "The payroll shrinks. Institutional memory shrinks too.", 25, 6, -6, -2)]),
            ("x_rename_rules", "Rename and rules",
             "July 2023: Twitter becomes X. Speech rules and spam enforcement stay the operating problem.",
             [("rename", "Rename to X and keep the service running.", "The mark changes. The timeline remains.", 0, 12, 2, 2),
              ("spam", "Prioritize spam and scam enforcement.", "The feed gets cleaner. Moderation cost rises.", -8, 10, 10, 6),
              ("open", "Loosen some speech limits.", "More speech stays up. Some advertisers leave.", 5, 8, -4, 0)]),
        ],
    ),
    10: dict(
        file="Act10Content.cs", cls="Act10Content", act_id="act10_xai",
        title="xAI", loc="PrototypeContent.LocationXai",
        company="CompanyContent.Xai", found="Found xAI", money=60,
        unlock="PrototypeContent.LocationStarbase",
        hand_title="Mars next",
        hand_body="Starship and a multiplanetary future are the last chapter. Travel to Starbase.",
        beats=[
            ("act10_found", "xAI · 2023",
             "xAI is founded in 2023. The stated aim is to understand the universe. The first public product is Grok.",
             "Found xAI from Companies."),
            ("act10_grok", "Grok · November 2023",
             "Grok is announced in November 2023 as xAI's assistant, later offered through X.",
             "The inbox mission is a working model, not a slogan."),
            ("act10_compute", "Compute",
             "Training needs clusters. Colossus in Memphis is a later public landmark of that build-out.",
             "GPUs, power, and time are the scarce resources."),
            ("act10_product", "Product and research",
             "xAI has to ship a usable assistant and keep a research lab. Both burn cash.",
             "Pick the balance."),
        ],
        problems=[
            ("xai_grok_launch", "Ship Grok",
             "November 2023. Grok has to answer users. Quality, speed, and safety filters all show up on day one.",
             [("ship", "Ship Grok to users.", "The assistant is public.", -10, 16, 6, 8),
              ("eval", "Hold for another eval cycle.", "Fewer surprises. A later date.", -6, 10, 8, 10),
              ("x_dist", "Distribute Grok through X.", "Reach is immediate. Platform politics come with it.", 5, 14, 2, 4)]),
            ("xai_cluster", "Training cluster",
             "A frontier model needs a large cluster, power, and cooling. Delay here delays everything else.",
             [("build", "Build the cluster now.", "Training capacity jumps. Cash falls.", -40, 18, 4, 14),
              ("rent", "Rent capacity while building.", "Work continues. Unit cost stays high.", -20, 12, 2, 8),
              ("small", "Train a smaller model first.", "A usable system arrives sooner.", -10, 10, 4, 6)]),
            ("xai_research", "Research vs product",
             "xAI can chase papers, products, or both. The company is young. The burn is not.",
             [("product", "Put the team on the assistant.", "Users see progress.", 10, 16, 6, 4),
              ("research", "Protect a research group.", "Longer bets stay alive.", -10, 10, 4, 10),
              ("both", "Split the week.", "Neither side is idle. Neither is fully fed.", -5, 12, 4, 6)]),
        ],
    ),
    11: dict(
        file="Act11Content.cs", cls="Act11Content", act_id="act11_mars",
        title="Mars", loc="PrototypeContent.LocationStarbase",
        company="CompanyContent.SpaceX", found="", money=0,
        unlock="PrototypeContent.LocationMars",
        hand_title="A multiplanetary future",
        hand_body="This is the aspirational finale. Starship is the vehicle SpaceX is building. A city on Mars has not happened. The chapter ends looking outward.",
        beats=[
            ("act11_starbase", "Starbase",
             "Starship is developed at Starbase in South Texas. It is meant to be fully reusable and, eventually, to carry people beyond Earth orbit.",
             "The work is test flights, not a landing that has already happened."),
            ("act11_tests", "Flight tests",
             "Starship flight tests include failures and partial successes. That is how the vehicle is being developed.",
             "The inbox mission is the next test, honestly framed."),
            ("act11_moon", "Artemis and the Moon",
             "NASA selects a Starship variant for Artemis lunar landings. The Moon is a nearer destination than Mars.",
             "Public contracts sit beside the Mars aim."),
            ("act11_mars", "Mars as the aim",
             "The long aim, stated for years, is a self-sustaining city on Mars. That city does not exist yet. The chapter ends on the aim, not a false arrival.",
             "Travel to the Mars placeholder only as a vision scene."),
        ],
        problems=[
            ("mars_starship_test", "Next Starship test",
             "A Starship test can fail in public. The data still matters. Do not treat a test as a Mars landing.",
             [("fly", "Fly the next test.", "Data comes back, whatever the pad looks like after.", -20, 16, 4, 10),
              ("stand", "Hold for a stand fix.", "The next flight waits. The vehicle gets safer.", -10, 10, 6, 12),
              ("cadence", "Keep a test cadence.", "More flights, more scars, more learning.", -25, 18, 2, 8)]),
            ("mars_artemis", "Artemis lander",
             "NASA's Artemis program selects Starship HLS for a lunar landing. The Moon is a contract and a rehearsal.",
             [("hls", "Staff the HLS lander.", "The NASA milestone gets a team.", -15, 14, 10, 8),
              ("mars_keep", "Keep Mars architecture in the same vehicle family.", "One stack, two destinations.", -10, 12, 4, 10),
              ("schedule", "Protect the NASA date.", "The contract clock wins this month.", -8, 12, 8, 4)]),
            ("mars_city_aim", "The Mars aim",
             "A self-sustaining city on Mars is an aspiration. It is not a completed fact. The last choice is how to speak about that honestly.",
             [("honest", "Say the city is not built yet.", "The aim stays. The claim stays true.", 0, 10, 12, 4),
              ("window", "Keep pointing at the next transfer window.", "The calendar stays public. Physics still rules.", 0, 12, 6, 6),
              ("earth", "Fund Mars work from Earth revenue.", "Starlink and launch pay for the long shot.", 15, 10, 4, 4)]),
        ],
    ),
}


def write_act(n):
    a = ACTS[n]
    beats = []
    methods = []
    for bid, label, fact, hint in a["beats"]:
        meth = bid.replace("act", "Beat")
        beats.append(f'                    new CampaignBeat("{bid}", "{label}", {meth}()),')
        methods.append(f'''
        private static DialogueDefinition {meth}()
        {{
            var start = Node("{bid}_start",
                Lines(
                    "Narrator",
                    "{fact}",
                    "Narrator",
                    "{hint}"),
                new List<DialogueChoice>
                {{
                    Choice("Stay with the documented path.", "{bid}_a"),
                    Choice("Ask what the constraint is.", "{bid}_b")
                }});
            return Def("{bid}", start,
                Node("{bid}_a", Lines("Narrator", "The chapter continues on the public record.")),
                Node("{bid}_b", Lines("Narrator", "The constraint is money, hardware, or a regulator. Usually all three.")));
        }}
''')
    problems = []
    for pid, title, desc, choices in a["problems"]:
        ch = []
        for cid, text, outcome, money, progress, opinion, eng in choices:
            ch.append(
                f'                    PChoice("{cid}", "{text}", "{outcome}", money: {money}, progress: {progress}, opinion: {opinion}, engineering: {eng}),'
            )
        problems.append(f'''
                new ProblemDefinition(
                    "{pid}",
                    {a["company"]},
                    "{a["title"]}",
                    {a["loc"]},
                    "{a["title"]}",
                    "{title}",
                    "{desc}",
                    3,
                    "Stats move with the choice",
                    new List<ProblemChoice>
                    {{
{chr(10).join(ch)}
                    }}),''')
    found_args = ""
    if a["found"]:
        found_args = f'''
                companyId: {a["company"]},
                foundActionLabel: "{a["found"]}",
                foundStartingMoney: {a["money"]},'''
    else:
        found_args = f'''
                companyId: {a["company"]},'''
    src = f'''using System.Collections.Generic;
using ElonLifeSim.Core.Models;
using static ElonLifeSim.Core.Content.DialogueBuild;

namespace ElonLifeSim.Core.Content
{{
    /// <summary>Act {n} {a["title"]}. Public facts only; narrator voice; no invented quotations.</summary>
    public static class {a["cls"]}
    {{
        public const string ActId = "{a["act_id"]}";

        public static CampaignAct CreateAct()
        {{
            return new CampaignAct(
                {n},
                ActId,
                "{a["title"]}",
                {a["loc"]},
                new List<CampaignBeat>
                {{
{chr(10).join(beats)}
                }},
                new List<ProblemDefinition>
                {{
{"".join(problems)}
                }},{found_args}
                unlockLocationOnComplete: {a["unlock"]},
                handOffTitle: "{a["hand_title"]}",
                handOffBody: "{a["hand_body"]}");
        }}
{"".join(methods)}
    }}
}}
'''
    path = CONTENT / a["file"]
    path.write_text(src)
    meta = CONTENT / (a["file"] + ".meta")
    guid = f"c0a1e0{n:02d}000000000000000000000001"
    meta.write_text(f"""fileFormatVersion: 2
guid: {guid}
MonoImporter:
  externalObjects: {{}}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {{instanceID: 0}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""")
    print("wrote", path)


if __name__ == "__main__":
    write_act(int(sys.argv[1]))
