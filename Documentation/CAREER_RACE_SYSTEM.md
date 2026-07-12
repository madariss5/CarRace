# Career and Race System

Production-ready career progression and race flow for CarXStreetClone.

## Quick Setup

1. **CarXStreet → Setup → Create Career And Race System**
2. **CarXStreet → Setup → Create Open World System** (wires race session in scene)
3. Open `OpenWorld.unity` and press Play

## Architecture

| Assembly | Responsibility |
|----------|----------------|
| **CarXStreet.Racing** | Rules engine, session flow, rewards, AI opponent spawning |
| **CarXStreet.Career** | Chapters, clubs, missions, boss progression |
| **CarXStreet.AI** | `RacerAIController`, rubber-banding, overtaking |
| **CarXStreet.Gameplay** | `CareerController`, `RaceFlowController` |
| **CarXStreet.UI** | Race HUD, results, career map, mission log |

## Race Types

| Type | Win Condition |
|------|----------------|
| Sprint | Finish all checkpoints (1 lap) |
| Circuit | Complete all laps |
| Time Trial | Finish within time limit |
| Drift | Reach target drift score |
| Drag | Cross finish / checkpoint quickly |
| Elimination | Survive elimination laps, top 3 |
| Checkpoint Race | Sequential checkpoints |
| Highway Race | Maintain average speed target |

## Race Flow

```
RaceGate / CareerController
  → RaceSessionController (grid spawn → countdown → GO)
  → RaceManager (rules, checkpoints, drift)
  → RaceOpponentManager (AI grid)
  → RacePositionTracker (live positions)
  → RaceRewardService + save records
  → RaceResultsUIView
```

### Session Controls

- **Pause** / **Resume** via `RaceFlowController`
- **Restart** respawns grid and opponents
- **Countdown** configurable on `RaceSessionController`

## Career

- **Chapters** — `CareerChapterDefinition` with races, missions, boss races
- **Clubs** — reputation-gated `ClubDefinition`
- **Boss Races** — district/car unlocks via `CareerProgressionService`
- **Progressive difficulty** — `RaceDifficultyProfile` per tier

## Missions

| Type | Source |
|------|--------|
| Daily | Rotating pool (3/day, UTC seed) |
| Weekly | Rotating pool (2/week) |
| Side / Story | Chapter definitions |
| Delivery / Speed Camera / Police Escape / Drift | `MissionType` enum + linked races |

`MissionService` tracks completion in `CareerSaveData`.

## Rewards

`RaceRewardCalculator` computes stars (1–3) from position, time, and drift.

`RaceRewardService` grants:
- Cash → `PlayerSaveData.Currency`
- XP → level progression
- Reputation → career gates
- Car/part unlocks
- Best time / drift records

## Save Data (`CareerSaveData`)

- Player XP, level, reputation
- Completed missions, chapters, bosses
- Unlocked districts, races, parts
- Per-race records (best time, drift, stars, wins)
- Daily/weekly mission seeds
- Championship points

## AI Opponents

`RacerAIController` features:
- Rubber-band speed multiplier
- Aggressive steering blend
- Dynamic overtaking strafe
- Difficulty from `RaceDifficultyProfile`

## UI Screens

| View | Purpose |
|------|---------|
| `RaceHudUIView` | Timer, lap, position, drift, pause/restart |
| `RaceResultsUIView` | Win/loss summary |
| `RaceRewardsUIView` | Cash, XP, rep, bonus flags |
| `CareerMapUIView` | Chapters and reputation |
| `MissionLogUIView` | Daily/weekly missions |
| `RaceSelectionUIView` | Start career races |

## Events

- `RaceStartedEvent` — race GO signal
- `RaceEndedEvent` — `RaceResultsData` payload
- `RacePhaseChangedEvent` — countdown/racing/finished

## Integration

- `RaceGateTrigger` starts `RaceSessionController`
- `RaceCheckpoint` / `RaceFinishLine` drive progression
- `DriftScoreReporter` feeds drift races from skid telemetry
- `OpenWorldModeController` holds `RaceManager` reference

## Adding Content

1. Create `RaceDefinition` under `Assets/ScriptableObjects/Racing/`
2. Add to chapter `CareerChapterDefinition._races`
3. Place `RaceStartPoint`, grid slots, checkpoints, finish line in scene
4. Assign `RaceDifficultyProfile` and `RaceRewardTable`
