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
  Acceptance (each): Given Absurd Moves on and the move's section enabled, when I perform its input, then the move happens with the configured values.

#### F1.2 Bullet time and the toggle — GAM-T87 — built
- **S1.2.1 Bullet time** — GAM-T88 — built
  Acceptance: Given bullet time triggered, when it runs, then every machine uses the triggerer's duration and scale and logs "triggered by X".
- **S1.2.2 Absurd Moves toggle** — GAM-T89 — built
- **S1.2.3 Team-visible messages** — GAM-T66 — built. Evidence: 9b7ea6b.
- **S1.2.4 A failed broadcast keeps your own bullet time** — GAM-T72 — built. Evidence: 8c3a217.
- **S1.2.5 GtfoEZAbsurdMoves on Thunderstore** — GAM-T90 — built. Evidence: v21.0.0 (b833e6a).

### E2. AbsurdMoves v22 release — GAM-T73 — MS-60
#### F2.1 Docs describe v22 and link the listing — GAM-T74 — MS-60
- **S2.1.1 Docs match v22** — GAM-T75 — MS-60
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
| 2026-11-30 | MAT-T462 source-to-sea pass: 1 renamed (GAM-T74), 0 buckets dissolved, 0 requires added here (G.EZ-T143 now requires GAM-T75), 0 platform re-points | MAT-T474 |
