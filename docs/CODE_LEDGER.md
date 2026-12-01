# Code ledger: Mods.GTFO.EZ.AbsurdMoves

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`powershell -File MindAttic.Agency/shared/buildup/code-ledger.ps1 -Repo Mods.GTFO.EZ.AbsurdMoves`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 16 of 16 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `build.ps1` | GAM-T95 | assigned | developer build and Thunderstore package |
| `src/GTFO.EZ.AbsurdMoves/AirMoves.cs` | GAM-T81 | assigned | double jump |
| `src/GTFO.EZ.AbsurdMoves/BulletTime.cs` | GAM-T87 | assigned | bullet time, its team messages and the failed-broadcast case (S1.2.1, S1.2.3, S1.2.4) |
| `src/GTFO.EZ.AbsurdMoves/ConfigMigrations.cs` | GAM-T96 | assigned | this mod's changed-defaults table (S1.3.2); the scheme is Shared's ConfigDefaults since GAM-T96 |
| `src/GTFO.EZ.AbsurdMoves/Dodge.cs` | GAM-T85 | assigned | dodge |
| `src/GTFO.EZ.AbsurdMoves/FireMidAir.cs` | GAM-T86 | assigned | fire mid-air, and FireGate both fire patches use |
| `src/GTFO.EZ.AbsurdMoves/FireWhileRunning.cs` | GAM-T86 | assigned | fire while running |
| `src/GTFO.EZ.AbsurdMoves/GroundPound.cs` | GAM-T82 | assigned | ground pound |
| `src/GTFO.EZ.AbsurdMoves/HostLevelSettings.cs` | GAM-T96 | assigned | public hook for the host's move settings (S1.3.3); the swap is Shared's HostValues since GAM-T96 |
| `src/GTFO.EZ.AbsurdMoves/Mantle.cs` | GAM-T83 | assigned | mantling |
| `src/GTFO.EZ.AbsurdMoves/MoveKit.cs` | GAM-T99 | assigned | the helpers every move uses (F1.1), split from the driver |
| `src/GTFO.EZ.AbsurdMoves/Moves.cs` | GAM-T98 | assigned | E1's membrane: the per-frame driver of the toggle and every move |
| `src/GTFO.EZ.AbsurdMoves/MovesToggle.cs` | GAM-T87 | assigned | the toggle and its team message (S1.2.2, S1.2.3) |
| `src/GTFO.EZ.AbsurdMoves/Plugin.cs` | GAM-T98 | assigned | E1's membrane: master switch (S1.3.1), binds and starts every feature |
| `src/GTFO.EZ.AbsurdMoves/Slide.cs` | GAM-T84 | assigned | slide |
| `src/GTFO.EZ.AbsurdMoves/Sounds.cs` | GAM-T97 | assigned | LoopSounds driver for Shared's LoopSoundSet since GAM-T97 |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `build.ps1` | accounted | GAM-T95 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/AirMoves.cs` | accounted | GAM-T81 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/BulletTime.cs` | accounted | GAM-T87 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/ConfigMigrations.cs` | accounted | GAM-T96 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Dodge.cs` | accounted | GAM-T85 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/FireMidAir.cs` | accounted | GAM-T86 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/FireWhileRunning.cs` | accounted | GAM-T86 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/GroundPound.cs` | accounted | GAM-T82 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/HostLevelSettings.cs` | accounted | GAM-T96 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Mantle.cs` | accounted | GAM-T83 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/MoveKit.cs` | accounted | GAM-T99 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Moves.cs` | accounted | GAM-T98 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/MovesToggle.cs` | accounted | GAM-T87 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Plugin.cs` | accounted | GAM-T98 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Slide.cs` | accounted | GAM-T84 | assigned |  |
| `src/GTFO.EZ.AbsurdMoves/Sounds.cs` | accounted | GAM-T97 | assigned |  |
