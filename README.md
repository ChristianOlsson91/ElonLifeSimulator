# Elon: The Life Simulator

**Working title** · 2D pixel-art narrative adventure / life simulator following Elon Musk’s life with a respectful, inspiring, lightly humorous tone.

Unity 6 (6000.1.x) project with modular **Act 1 (South Africa)**, **company stats**, and **Zip2 / X.com** inbox problems.

## Git act branches

Stacked playable chapters (each builds on the previous). Older remote branches (`act1-foundation`, `act2-canada`, …) are kept and were not deleted.

- Act 1 Pretoria / childhood
- Act 2 Canada (Queen’s, then Penn)
- Act 3 Zip2
- Act 4 X.com / PayPal
- Act 5 SpaceX (Starlink lives here)
- Act 6 Tesla (SolarCity lives here)
- Act 7 Neuralink
- Act 8 The Boring Company
- Act 9 X / the platform
- Act 10 xAI
- Act 11 Starship / multiplanetary

See `docs/STATUS.md` for the branch audit.

Neuralink launched July 2016, The Boring Company December 2016, X in 2022, and xAI in 2023.

---

## Open the project

1. Install **Unity Hub** + Editor **6000.1.3f1** (or compatible 6000.1.x).
2. Open folder `ElonLifeSimulator`.
3. Confirm **Build Settings** scenes:
   - `MainMenu`
   - `SouthAfrica_Pretoria`
   - `Canada_Toronto`
   - `SiliconValley_PaloAlto`
4. Press **Play** on **MainMenu**.

### Play path (Act 1)

1. Open **MainMenu** and press Play. **New Game**.
2. Pretoria loads. Act 1 story starts. Walk with WASD / arrows.
3. **Esc** opens the centered menu. From there: Inbox, Map, Companies, Story. Esc again closes the menu. Esc on a panel returns to the menu.
4. Finish the nine Pretoria beats: home after the split, encyclopedia, VIC-20, Blastar, Bryanston stairs, Pretoria Boys High, garden rocket, 1988 press and call-up, 1989 exit.
5. Canada unlocks. Inbox gets *North to Canada*. Travel from Map.
6. After Act 1, Zip2 can still be founded from Companies (full Zip2 chapter is Act 3). Save / Load are on the Esc menu.

Fan-made. Not affiliated with Elon Musk or his companies.

---

## Architecture

```
Assets/Scripts/
  Core/                      # PURE C# (no UnityEngine) — unit-testable
    Models/                  # Ticket, Location, Company, Problem, Dialogue
    Services/                # Inbox, Travel, Dialogue, CompanyManager, Act1, GameSession
    Content/                 # Act1Content, CompanyContent, CompanyProblemsContent, PrototypeContent
  Data/                      # ScriptableObject wrappers (Company, Problem, Ticket, Location)
  Unity/                     # UI, bootstrap, scene flow, player
Core.Tests/                  # Compiles shipped Core/** and runs session-level tests
```

| System | Class | Role |
|--------|--------|------|
| **Act 1** | `Act1Progression` + `Act1Content` | Ordered narrative beats; unlocks Canada + Zip2 founding |
| **Companies** | `CompanyManager` + `CompanyState` | Money, Progress, Engineering, Public Opinion, Status |
| **Problems** | `ProblemDefinition` + `CompanyProblemsContent` | Inbox tickets with 2–3 choices → stat deltas |
| **Inbox** | `InboxService` | Receive / list / accept / complete tickets |
| **Travel** | `TravelService` | Locations + **unlock** gates + scene names |
| **Session** | `GameSession` | Wires progression: Act1 → Canada → Found Zip2 → tickets → resolve |

Unity UI only **displays and calls** session APIs — no parallel game rules.

---

## Act 1 flow (South Africa)

Beats (dialogue; rooms labeled in text — not full multi-room tilemaps):

1. `act1_home_choice` — Pretoria after the 1979 split  
2. `act1_encyclopedia` — Britannica reading  
3. `act1_vic20_night` — VIC-20 and BASIC  
4. `act1_blastar` — Blastar sold to a magazine  
5. `act1_bryanston_stairs` — Bryanston High incident (respectful framing)  
6. `act1_boys_high` — Pretoria Boys High  
7. `act1_garden_rocket` — small garden rocket  
8. `act1_world_outside` — censored press and call-up, 1988  
9. `act1_exit_plan` — Canadian papers and the flight, 1989 → **Complete**

On complete: `Travel.Unlock(toronto)`, guidance ticket `act1_travel_canada`, `Zip2FoundingUnlocked = true`.

---

## Company system

Each company tracks:

| Field | Meaning |
|--------|---------|
| `DisplayName` | e.g. Zip2, X.com |
| `Money` | Resources / cash |
| `Progress` | Product / business progress |
| `EngineeringLevel` | Technical strength |
| `PublicOpinion` | Reputation (0–100) |
| `Status` | `NotFounded` / `Active` / `Sold` / `Merged` / `Inactive` |

**Starting roster:** Zip2 + X.com (`NotFounded`).

```csharp
session.FoundZip2();   // after Act 1 → Active + seed money + Zip2 tickets
session.FoundXCom();   // after Zip2 Sold → Active + X.com tickets
session.ResolveProblem(ticketId, choiceIndex); // applies ProblemChoice deltas
```

### Status changes via problems

- Zip2 **sale** choice can set `Sold` and enable **Found X.com**.
- X.com **merger** choices can set `Merged`.

---

## Zip2 / X.com inbox problems (6)

| Id | Company | Theme |
|----|---------|--------|
| `zip2_first_big_customer` | Zip2 | Yellow pages / first big customer |
| `zip2_maps_directories_tech` | Zip2 | Maps & directories engineering |
| `zip2_sale_to_compaq` | Zip2 | Acquisition decision |
| `xcom_fraud_banking_pressure` | X.com | Fraud / banking controls |
| `xcom_confinity_merger` | X.com | Merger with Confinity (PayPal) |
| `xcom_internal_leadership` | X.com | Leadership / product direction |

Each has a real-event-inspired description, target location (`palo_alto`), and **2–3 choices** with distinct money/progress/opinion/engineering (and optional status) deltas.

Tickets are delivered by `GameSession.DeliverZip2Tickets()` / `DeliverXComTickets()` when the company is founded — not hard-coded only in a scene button.

---

## How to expand

### Add a company

1. Add id + `CompanyState` in `CompanyContent.CreateStartingCompanies()` (or SO `Company Definition` + loader).
2. Register is automatic via `StartNewGame`.
3. Add `FoundX()` on `GameSession` if founding is gated.
4. Author problems in `CompanyProblemsContent` (or `Problem Definition` SO).

### Add an inbox problem

1. New `ProblemDefinition` in `CompanyProblemsContent` with **2–3** `ProblemChoice`s and deltas.
2. Include it in `CreateZip2Problems` / `CreateXComProblems` filters (by `companyId`) or a new pack.
3. Ensure founding path calls `Inbox.ReceiveTicket(problem.ToTicket())`.
4. Keep tone respectful / non-mocking.

### Add an Act 1 (or later) beat

1. New beat enum value in `Act1Progression` (or a new act class).
2. Dialogue in `Act1Content`.
3. Wire `Advance()` chain and unlocks in `GameSession`.

### Add a location

1. Scene under `Assets/Scenes/` + Build Settings.  
2. `GameLocation` in `PrototypeContent.CreateLocations()`.  
3. Unlock when progression allows (`Travel.Unlock`).

---

## Tests

```bash
dotnet run --project Core.Tests -c Release
```

Exercises **shipped** Core: Act1 unlock gate, company found/stats, distinct choice deltas, Zip2/X.com ticket delivery, full session path. Run twice for consistency.

---

## Placeholder art

- World/HUD placeholders: `Assets/Art/Placeholders/`, runtime names like `HUD_Canvas_PLACEHOLDER`.
- Playable Elon is `Player_Elon` from `Assets/Art/Characters/Elon/` (school look in Pretoria). See that folder's README.

---

## Roadmap (later)

- Timed inbox spawns, minigames, save/load  
- Full tilemap school/home/library and production pixel art  

---

## Contribution

Prefer new **content** (problems, companies, dialogues, scenes) over editing core services. Keep historical portrayal careful and non-mocking.
