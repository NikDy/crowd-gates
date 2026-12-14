# Crowd Gates — 3D Crowd Runner Playable Ad

**[Play in browser](https://nikdy.github.io/crowd-gates/)** · **[Gameplay video](docs/gameplay.mp4)**

A playable ad prototype in the crowd-runner genre: steer a crowd of stickmen through arithmetic gates (`+10`, `×2`, `-5`), grow the crowd, dodge obstacles and reach the finish with the biggest crowd possible. Ships as a single self-contained HTML5 file, ready for ad networks.

## Gameplay

- Auto-run; drag with mouse or touch to steer.
- Gates add, subtract or multiply the crowd; the counter above the crowd shows its current size.
- Obstacles cost you the crowd — survive to the finish line.
- Ad loop: `INSTALL` CTA during play, `SO CLOSE! / PLAY NOW` end card.

## Tech

- **Unity 6** (6000.3), C# — crowd simulation, gate logic, runner flow, UI.
- Exported with **Luna Playworks** to a single-file HTML5 playable (Unity Ads / MRAID target).
- Edit-mode tests (NUnit): gate arithmetic and labels, crowd formation — `Assets/Tests`.
- Art: [Kenney.nl](https://kenney.nl) asset packs (CC0).

## Run locally

The playable is fully self-contained — serve `docs/` with any static server:

```
cd docs
python -m http.server 8080
```

Open http://localhost:8080. To modify the game, open the project in Unity 6000.3 (Luna Playworks plugin required for re-export).

## Repository layout

- `Assets/`, `Packages/`, `ProjectSettings/` — Unity project source
- `docs/` — published playable (`index.html`) and gameplay video, served via GitHub Pages

Part of a playable-ads portfolio. Sister project: **Pin Rescue** — a 2D physics puzzle playable.