# Crowd Gates — 3D Crowd Runner Playable Ad

**[Play in browser](https://nikdy.github.io/crowd-gates/)** · **[Gameplay video](docs/gameplay.mp4)**

A playable ad prototype in the crowd-runner genre: steer a crowd of stickmen through arithmetic gates (`+10`, `×2`, `-5`), grow the crowd, dodge the sweeping saw and win the finish-line battle. Ships as a single self-contained HTML5 file (`docs/index.html`), ready for ad networks and static hosting.

## Gameplay

- Auto-run; drag with mouse or touch to steer.
- Gates add, subtract or multiply the crowd; the counter above the crowd shows its current size.
- A sweeping saw kills units in reach; the finish line pits your crowd against an enemy crowd — bigger crowd wins.
- Ad loop: `INSTALL` CTA during play, `SO CLOSE! / PLAY NOW` end card; any tap on the end card installs.

## Feel & feedback

- Gate pass: pooled shard burst + expanding ground ring tinted by gate kind, counter punch with green/red flash, camera FOV kick.
- Steering: camera roll follows lateral velocity; casualties trigger a short camera shake.
- Crowd units: overshoot scale-in on spawn, procedural run bob with forward lean, pop-out on death.
- End card: fade + overshoot scale-in; install button pulses.
- Look: cohesive pastel palette (mint grass, indigo rails, azure/coral gates, gold finish) and soft flat ambient light.

## Tech

- **Unity 6** (6000.3), C# — pooled crowd simulation, pure gate/battle math, event-driven feedback, state-machine playable flow.
- Exported with **Unity Playworks (Luna) 7.2** to a single-file HTML5 playable (Unity Ads / MRAID target).
- **19 EditMode tests** (NUnit): gate arithmetic and labels, golden-angle formation, battle casualty math — `Assets/Tests`.
- Scene wiring and look development are reproducible via `Assets/Editor/PortfolioSetup.cs` (menu *CrowdGates → Apply Portfolio Setup*).
- Art: [Kenney.nl](https://kenney.nl) asset packs (CC0).

## Run locally

The playable is fully self-contained — serve `docs/` with any static server:

```
cd docs
python -m http.server 8080
```

Open http://localhost:8080. To modify the game, open the project in Unity 6000.3 (Playworks plugin required for re-export).

Rebuild the playable headlessly with the bundled Playworks CLI (requires a Unity editor with the project open — the export runs through its Luna web server):

```
cd <playworks package>
set PROJECT_PATH=<path to this project>
tools\node\win64\node.exe --max-old-space-size=8192 pipeline\jake.js -f pipeline\Jakefile.js project:build TARGET_PLATFORM=playground
```

Then extract `LunaTemp/stage4/create-hub/Demo_build.zip` into `docs/` and make it start standalone:

```
python tools/make_standalone.py
```

## Repository layout

- `Assets/`, `Packages/`, `ProjectSettings/` — Unity project source
- `docs/` — published playable (`index.html`) and gameplay video, served via GitHub Pages
- `tools/make_standalone.py` — patches an exported Playworks playground package to start without the Playworks hub

## Published build status

`docs/` holds the last **verified** playable build (inline single-file package) and a gameplay video recorded from it. The source tree additionally contains the pooled-crowd refactor, event-driven feedback (gate bursts, counter pops, camera feel) and the reproducible scene setup; rebuilding it with Playworks 7.2 produces an external-resource package that rendered incorrectly in this development environment (bisected: not scene state, camera, feedback components, fog or build optimizations — the previous inline package renders clean on the same machine). Until a rebuilt package is verified on target hardware, `docs/` intentionally keeps the verified build so the public link and video stay correct.

Part of a playable-ads portfolio. Sister project: **Pin Rescue** — a 2D physics puzzle playable.