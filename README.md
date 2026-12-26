# LaserRocketFix (community 0.35 update)

A small BepInEx 5 mod for **Nuclear Option** that stops laser-guided rocket salvos from firing at targets that are not being lased. If you select more targets than you can lase, the aircraft now only launches rockets at the targets that actually have a lase on them.

- Original mod, idea and implementation: **[downloadpizza/LaserRocketFix](https://github.com/downloadpizza/LaserRocketFix)**
- Upstream update PR for game 0.35: [downloadpizza/LaserRocketFix#1](https://github.com/downloadpizza/LaserRocketFix/pull/1)

## Disclaimer

This is an **unofficial compatibility fork**. I (melamercantile) did not create the mod and claim no authorship over it — I only updated it to work on Nuclear Option 0.35, with the help of an AI agent (Hermes Agent, Nous Research). All credit for the concept and the original code goes to downloadpizza.

AI-assistance disclosure (NOMNOM policy §1.2): the 0.35 update was produced with agentic AI assistance (decompilation comparison, code changes, build and verification). The mod's manifest for NOMNOM therefore declares `"isAiAssisted": "True"`.

## Changes in this fork

- Replaced the copied `SalvoFire` logic with the 0.35 body (cancellation check after the await, `aircraft.disabled` break, per-target delay) and re-added the laser guard around `LaunchMount`.
- Added a prefix on `WeaponManager.Fire` for the single-target path: in 0.35 a lone unlased target is launched directly via `LaunchMount` without going through `SalvoFire`, so it bypassed the guard.
- Added diagnostic logging of salvo/single-target decisions to the BepInEx log.
- Bumped the plugin/assembly version to `0.0.3`.

Game 0.35 renamed `NetworkHQ` to `FactionHQ`; `Unit.NetworkHQ.IsTargetLased(Unit)` still exists, so no API change was needed for that.

## Requirements

- Nuclear Option 0.35 (tested with build `f2f393471c62`, Unity 6000.3.28)
- BepInEx 5 (tested with 5.4.23.5)

## Install

Copy `LaserRocketFix.dll` into `BepInEx/plugins/` (or install via a NOMNOM-based mod manager).

## Build

```bash
dotnet build -c Release -p:GameDir="/path/to/Nuclear Option"
```

The output DLL lands in `bin/Release/net472/` and is copied to `BepInEx/plugins/`.
