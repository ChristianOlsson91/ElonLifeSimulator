# Elon: The Life Simulator — status audit

Audit date: 28 Dec 2026. Base: `main` at `9817476`. This file records what each remote branch actually held before consolidation, and the plan used to build the stacked act branches.

## Branch map (before this work)

| Branch | Tip vs `main` | What it actually contains |
|--------|----------------|---------------------------|
| `main` | — | Core C# (inbox, travel, dialogue, companies, Act 1), placeholder HUD with top-bar buttons, four scenes, no character art. README describes a Zip2/X.com play path. |
| `act1-foundation` | 3 commits ahead of old `main` (`e9f55d3`) | Rewritten Act 1 Pretoria beats (home split, encyclopedia, VIC-20, Blastar, Bryanston stairs, Boys High, garden rocket, 1988–89 exit). Elon sprites. **Best Act 1 narrative.** |
| `act2-canada` … `act11-mars` | 0 unique commits | All point at `e9f55d3`. Empty placeholders. No Canada/SpaceX/Tesla/etc. gameplay. |
| `art-worlds` | 0 unique commits | Same empty base as the later act branches. |
| `systems-core` | 0 unique commits | Same empty base. Systems already live on `main`. |
| `ui` | 20 commits ahead of old `main` | Esc menu, 720×480 centered sheets, UiTheme, Pretoria backdrop, Elon sprites in Resources, professional dialogue strip. **Best working presentation + UI lock.** Still had top-bar Inbox/Map/Companies/Story buttons and F1–F5 debug jumps. |
| `elon-character-creation` | 12 commits | Sprite import + walk-cycle file-order fix (`walk_00`…`walk_03`). |
| `debug-era-jump` | 12 commits | On-screen era jump buttons. **Must never ship.** Left untouched. |

No pull requests were open.

## What worked on `main`

- Scenes: `MainMenu`, `SouthAfrica_Pretoria`, `Canada_Toronto`, `SiliconValley_PaloAlto`.
- Pure Core: `GameSession`, `InboxService`, `TravelService`, `DialogueRunner`, `CompanyManager`, `Act1Progression`.
- Company stats: Money, Progress, Engineering, Public Opinion, Status.
- Six authored problems: 3 Zip2, 3 X.com.
- `Core.Tests` console harness (`dotnet run --project Core.Tests`).
- Runtime bootstraps so Play on a thin scene still builds camera + HUD.

## Gaps and conflicts

- Locked UI: Esc opens a menu; Inbox / Map / Companies / Story are centered 720×480 panels, not HUD buttons. `main` still used a top bar of toggles. `ui` added Esc + centered sheets **and** kept top-bar nav.
- Act 1 on `main`/`ui` was the older five-beat sketch. `act1-foundation` had the documented nine-beat chain.
- Acts 2–11 branches held no content. Zip2/X.com play lived on `main`/`ui`, not on `act3-zip2` / `act4-xcom-paypal`.
- No save/load.
- Debug jumps existed on `ui` (F1–F5) and `debug-era-jump` (on-screen buttons).
- Dead / leftover: ScriptableObject wrappers and JSON under `Assets/Data` are unused by the runtime session (content is authored in Core). Placeholder art markers on `main`.
- Unity Editor 6000.1.3f1 is the project version. This cloud environment has no Unity install, so Editor compile is unverified here.

## Consolidation plan (executed)

1. Start from `main`, merge `ui` (presentation, Esc, sprites, Pretoria pass).
2. Take Act 1 narrative, choice effects, and inbox notes from `act1-foundation`.
3. Take the walk-cycle file-order fix from `elon-character-creation`.
4. Enforce the UI lock: Esc menu only; remove top-bar nav buttons.
5. Remove shipping debug jumps. Leave `debug-era-jump` and all old act branches in place; do not delete them.
6. Add save/load.
7. Stack new act branches in story order. Each later act adds its chapter on top of the previous.

## New stacked branches

Cloud branch names (required prefix/suffix):

| Order | New branch | Old branch kept as-is |
|-------|------------|------------------------|
| 1 | `cursor/act01-pretoria-7aa2` | `act1-foundation` |
| 2 | `cursor/act02-canada-7aa2` | `act2-canada` |
| 3 | `cursor/act03-zip2-7aa2` | `act3-zip2` |
| 4 | `cursor/act04-xcom-paypal-7aa2` | `act4-xcom-paypal` |
| 5 | `cursor/act05-spacex-7aa2` | `act5-spacex` |
| 6 | `cursor/act06-tesla-7aa2` | `act6-tesla` |
| 7 | `cursor/act07-neuralink-7aa2` | `act7-neuralink` |
| 8 | `cursor/act08-boring-7aa2` | `act8-boring` |
| 9 | `cursor/act09-x-7aa2` | `act9-x-platform` |
| 10 | `cursor/act10-xai-7aa2` | `act10-xai` |
| 11 | `cursor/act11-mars-7aa2` | `act11-mars` |

Old branches were not deleted and were not rewritten.

## UI lock (shipping)

- Esc in gameplay opens the centered Menu.
- Esc on Menu closes it.
- Esc on Inbox / Map / Companies / Story / Resolve returns to Menu.
- Panels are 720×480, centered.
- Era-jump remains only on `debug-era-jump`.

## Delivered on the stacked branches

Act 11 (`cursor/act11-mars-7aa2`) contains the full campaign: Acts 1–11, save/load, Esc menu, and placeholder scenes for Hawthorne, Tesla, Neuralink, Boring, X, xAI, Starbase, and Mars.

Core tests: `dotnet run --project Core.Tests -c Release` — 45 passed on Act 11.

Unity Editor 6000.1.3f1 compile and Play Mode were **not** run in this environment (no Unity install). Christian should open each act branch in the Editor and Play from `MainMenu`.
