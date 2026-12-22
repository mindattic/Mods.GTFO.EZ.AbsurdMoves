---
layer: spec
status: living
---
# Mods.GTFO.EZ.AbsurdMoves — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
In `docs/ECOSYSTEM.md` (the workspace's source), this repo is a product in the Mods family, a GTFO.EZ family member built on Mods.GTFO.EZ.Shared and released with the family by Mods.GTFO.EZ.

GTFO.EZ.AbsurdMoves is the GTFO.EZ family's movement mod: double jump, ground pound, mantling, slide, dodge, fire on
the move and bullet time, behind one Absurd Moves toggle, with team-visible messages. The finished product is the
v22 release: move settings follow the host and the docs match v22. The move set is complete.

## 2. Scope boundary
### 2.1 In the product
- The seven moves and the Absurd Moves toggle.
- Bullet time announced to the team with the triggerer's duration and time scale.
- Host-following move settings in the host's lobby.
### 2.2 Never in the product
- New moves (high jump was removed on purpose in v18).
- Syncing per-player movement numbers; faster sprint and stamina live in GTFO.EZ.
- Open-ended bug hunts or soaks.

## 3. Users and roles
- **Player:** turns Absurd Moves on and moves through the level. **Teammates:** see the toggle and bullet time in their event log.
- **GTFO.EZ:** hands a client the host's move settings through `HostLevelSettings.Set`.

## 4. Requirements

### E1. Absurd moves — GAM-T79 — built
#### F1.1 The moves — GAM-T80 — built
- **S1.1.1 Double jump** — GAM-T81 — built
- **S1.1.2 Ground pound** — GAM-T82 — built
- **S1.1.3 Mantling** — GAM-T83 — built
- **S1.1.4 Slide** — GAM-T84 — built
- **S1.1.5 Dodge** — GAM-T85 — built
- **S1.1.6 Fire on the move** — GAM-T86 — built
- **S1.1.8 Move helpers apart from the driver (debt)** — GAM-T99 — built
  Acceptance: Then the helpers every move uses live in `MoveKit`, `Moves.cs` only drives, and the dead `JumpSway` is gone.
- **S1.1.7 Move sounds from Shared (debt)** — GAM-T97 — built
  Acceptance: Given ground pound and bullet time, then their sounds and loops play through Mods.GTFO.EZ.Shared's
  `GameSounds` and `LoopSoundSet` (GES-T32); the mod keeps only the MonoBehaviour that ticks the set.
  Acceptance (each): Given Absurd Moves on and the move's section enabled, when I perform its input, then the move happens with the configured values.

#### F1.2 Bullet time and the toggle — GAM-T87 — built
- **S1.2.1 Bullet time** — GAM-T88 — built
  Acceptance: Given bullet time triggered, when it runs, then every machine uses the triggerer's duration and scale and logs "triggered by X".
- **S1.2.2 Absurd Moves toggle** — GAM-T89 — built
- **S1.2.3 Team-visible messages** — GAM-T66 — built. Evidence: 9b7ea6b.
- **S1.2.4 A failed broadcast keeps your own bullet time** — GAM-T72 — built. Evidence: 8c3a217.
- **S1.2.5 GtfoEZAbsurdMoves on Thunderstore** — GAM-T90 — built. Evidence: v21.0.0 (b833e6a).
- **S1.2.6 Developer build and package** — GAM-T95 — built. Evidence: 779e69d (`build.ps1`).

#### E1 membrane
- **Membrane: Absurd moves works as one** — GAM-T98 — built. Evidence: 2bc02fc (`Plugin.cs`, `Moves.cs`).
  Plugin binds and starts every feature behind the master switch; the per-frame driver runs the toggle and every move
  for the local player only and drops every move in progress on death, level end or a new life.

#### F1.3 Configured from its .cfg — GAM-T91 — built
- **S1.3.1 Master switch** — GAM-T92 — built. Evidence: 2bc02fc.
  Acceptance: Given `[0. Mod] Enabled = false`, when the game starts, then the mod loads nothing.
- **S1.3.2 Changed defaults reach old configs** — GAM-T93 — built. Evidence: 7e3f499.
  Acceptance: Given a setting still on its old default, when the mod loads, then it moves to the new default once; a value the player set is never touched.
- **S1.3.3 Move settings follow the host** — GAM-T94 — built. Evidence: f1f5f6f (G.EZ-T145).
  Acceptance: Given someone else's lobby, when GTFO.EZ hands over the host's values, then they are used in memory, never saved, and leaving puts my own back.
- **S1.3.4 Config plumbing from Shared (debt)** — GAM-T96 — built
  Acceptance: Given S1.3.2 and S1.3.3, then they run on Mods.GTFO.EZ.Shared's `ConfigDefaults` and `HostValues`
  (GES-T30, GES-T31); the mod keeps only its migration table and the public `HostLevelSettings` facade.
- **S1.3.5 Player names from Shared (debt)** — GAM-T101 — built
  Acceptance: Given the toggle's or bullet time's announcement, then the name comes from Mods.GTFO.EZ.Shared's
  `PlayerNames` (GES-T43), with this mod's own fallback, "a teammate".

### E2. AbsurdMoves v22 release — GAM-T73 — built
#### F2.1 Docs describe v22 and link the listing — GAM-T74 — built
- **S2.1.1 Docs match v22** — GAM-T75 — built. Evidence: 2b0c21a.
  Acceptance: Given `docs/overview.md` and `package/README.md`, when read, then they cover host-following move settings (G.EZ-T145), the bullet-time fix and current versions, and link the listing.
The v22 package itself ships with the family release (G.EZ-T143 in Mods.GTFO.EZ).

## 5. Non-functional requirements
- BepInExPack_GTFO and GTFO-API on the current GTFO build. `[0. Mod] Enabled = false` leaves the game untouched.

## 6. Interfaces and dependencies
- **Platform (per `docs/ECOSYSTEM.md`):** common code: Mods.GTFO.EZ.Shared; shipping: the family release in Mods.GTFO.EZ (G.EZ-T143, which requires GAM-T75); the plan: MindAttic.Tickets.
- **Compiles in:** Mods.GTFO.EZ.Shared. **Receives settings from:** GTFO.EZ. **Released by:** the family `/publish`.

## 7. Release sequence
1. **MS-60 — AbsurdMoves v22 release** (active): E2. This is the finished product.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from overview, BIBLE, RELEASE, code and ticket history | MAT-T399 |
| 2026-11-30 | MAT-T462 single-source pass: 1 renamed (GAM-T74), 0 buckets dissolved, 0 requires added here (G.EZ-T143 now requires GAM-T75), 0 platform re-points | MAT-T474 |
| 2026-11-30 | Build-up comb (MAT-T484): built F1.3 "Configured from its .cfg" (GAM-T91 to T94) and S1.2.6 (GAM-T95), which no story covered; debt S1.1.7 (GAM-T97) and S1.3.4 (GAM-T96) move copied family plumbing onto Mods.GTFO.EZ.Shared | GAM-T96 |
| 2026-11-30 | Build-up refinement R7 re-check (MAT-T484): E1 membrane GAM-T98 filed as built (Plugin.cs, Moves.cs); debt GAM-T99 splits the moves' helpers from the driver | GAM-T99 |
