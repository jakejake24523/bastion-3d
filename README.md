# Bastion 3D

A top-down 3D survival game made in **Unity 6 (C#)**. Defend your outpost's bunker against waves of monsters that get
tougher every stage. Earn coins, upgrade your weapons, and build turrets and a squad to help you hold the line.

![Bastion 3D: choose your challenge](docs/screenshot.png)

## Download and play (Windows)

Get the latest `.zip` from **[Releases](https://github.com/jakejake24523/bastion-3d/releases)**, unzip it and run
`BastionGame.exe`.

## Features

- **Five modes:** Easy (stages 1–5), Normal (1–10), Hard (1–15), Extreme (1–20) and Endless. Each mode saves its own best stage.
- **Monsters scale every stage:** health grows with the stage and the difficulty, and a Titan boss appears every fifth stage.
- **Seven enemy types:** Ironhide, Skitterer, Spitter, Wraith, Bomber, and the Titan.
- **Upgrades:** rifle, scattergun and explosive cannon; armor; four turret pads; four allied soldiers; bunker, workshop,
  infirmary and depot upgrades.
- **Overdrive, dash and kill-chain coin bonuses**, plus medkit drops.
- **Five buildings you can enter**, each with an NPC event, plus a waypoint tracker and a minimap.
- All units and buildings are 3D mesh models built in code, with Built-In and URP render pipeline support.

## Controls

| Key / input | Action |
|---|---|
| WASD / arrow keys | Move |
| Mouse | Aim |
| Hold left mouse | Fire |
| Space | Dash |
| Q | Overdrive |
| E | Upgrade console (outside) |
| F | Enter / exit a building, close dialogue |
| Tab | Cycle building waypoint |
| Enter | Start the next stage |
| 1 / 2 / 3 | Rifle / scattergun / cannon |
| Escape | Pause |

## Open the source in Unity

The project targets **Unity 6000.3.26f1**. The code lives in
[`Bastion_3D_Improved_Unity_6000.3.26f1/Bastion3D_Interiors_Unity`](Bastion_3D_Improved_Unity_6000.3.26f1/Bastion3D_Interiors_Unity).
Copy its `Assets/Mossbound` folder into a Unity 6 project, then choose **Bastion 3D → Create Playable Scene**.
See [`README_START_HERE.md`](Bastion_3D_Improved_Unity_6000.3.26f1/Bastion3D_Interiors_Unity/README_START_HERE.md)
for full setup notes.
