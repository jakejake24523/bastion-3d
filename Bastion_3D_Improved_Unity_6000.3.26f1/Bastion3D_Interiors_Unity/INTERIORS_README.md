# Five enterable buildings and NPC events
For the existing Bastion top-down 3D survival game in Unity 6000.3.26f1.

## Update your project
1. Stop Play mode and extract the ZIP.
2. Copy the supplied **Assets/Mossbound** folder into your project's **Assets**, replacing matching files. Keep one copy of the scripts. Preserve your existing .meta files for pre-existing scripts.
3. Wait for Unity to compile. Open your existing **Bastion3D** outdoor scene.
4. Select **Bastion 3D > Install Building Interiors**. It preserves existing scenes and registers the five supplied interior scenes. For a fresh project, **Create Playable Scene** also handles this step.
5. Play, choose a difficulty and Deploy. Walk to a teal marker and press **F**.

The five interior .unity files are included. Their room geometry, camera, player and NPC are created at runtime when entered from the outdoor game. Start from the outdoor scene, not an individual interior. The existing scene generator and pipeline repair tools remain available.

## Buildings and NPC events
| Building | Outdoor entrance | Interior scene | NPC event on approach |
|---|---|---|---|
| Command bunker | Center, (32, 23.5) | Bastion_Command | Commander Vale gives a briefing and 60 coins |
| Workshop | West of bunker, (22, 23.5) | Bastion_Workshop | Engineer Ren raises weapon rank once; 60 coins instead if already rank 5 |
| Infirmary | East of bunker, (42, 23.5) | Bastion_Infirmary | Medic Mira adds up to 15 maximum HP (cap 240) and fully heals |
| Supply depot | North of bunker, (32, 31.5) | Bastion_Depot | Quartermaster Sol gives 80 coins |
| Barracks | Southwest house, (8, 6.5) | Bastion_Barracks | Sergeant Ash raises squad rank up to 4 and heals living soldiers |

The four facilities and southwest house are enterable. The other three abandoned houses remain scenery. Each reward can be claimed **once per run**, so repeatedly entering cannot farm rewards. A fresh run resets the NPC events.

Approach an NPC within 1.65 floor units to automatically trigger their event and dialogue. Press **F**, **Enter**, **Escape**, or the Continue button to close dialogue. F near that NPC repeats dialogue without another reward. Rewards apply to the ongoing survival run and the usual E upgrade console outside reflects them.

## Movement and returning outside
- WASD / arrows: walk around inside, with collision against furniture and the NPC.
- F by the south entrance mat: exit. A Return Outside button also appears there.
- Escape: interior pause menu, with Resume and Return Outside options.
- Combat, prep countdowns, enemies, bullets and defenses pause outside while you visit. Indoor weapons are holstered.
- Exiting restores the **exact outdoor player position and camera pose saved at entry**, not a fixed spawn point. Stage, coins, weapons, turrets, soldiers, damage and progression stay in memory.
- No automatic re-entry: entering always requires a new F key press.
- Scenes load additively and unload on exit, leaving the original game state alive. This is in-memory continuity, not a disk save system.

## Room details
Command has a tactical map and consoles; the workshop has a turret assembly bench and weapon racks; the infirmary has beds and medical supplies; the depot has shelving and a cargo pallet; the barracks has bunks, lockers and a drill mat. All have tiled floors, trim, windows, doorway markings, a walking survivor and an armored NPC. Roofless/cutaway walls keep the room visible from above.

The prior 3D mesh style is retained. No external art packages are required. The classroom image asks for top-down 2D; this update implements its five-building, separate-scene, return-position and NPC requirements in the current top-down 3D project.

## Windows build
Use **Bastion 3D > Build Windows EXE**. The helper includes **all six scenes**, not just the outdoor scene. If building manually, use the shared scene list (no Build Profile override), or explicitly include `Bastion3D` first plus the five `Bastion_*` interior scenes. An older EXE does not acquire these changes; rebuild it. Keep all generated build files together when compressing with WinRAR.

## Validation and Play-mode checklist
Source syntax, original mode progression, scene GUID/ID references, and source-derived collision reachability were checked outside Unity. Every exterior entrance and interior NPC/exit is reachable in those navigation checks. Unity is unavailable here, so Unity compilation, Play mode, rendered appearance and a Windows EXE build remain untested.

In Unity:
1. Run **Bastion 3D > Validate Building Scenes**. Check the Console for errors.
2. Deploy; enter each of the five buildings, walk around furniture, approach its NPC and exit.
3. Verify the player returns to the position where F was pressed, and re-entry requires pressing F again.
4. Revisit each NPC: no duplicate reward. Restart the run: rewards become available again.
5. Enter during preparation and an active wave. Confirm countdowns, enemies and projectiles remain frozen during the visit and resume on exit.
6. Verify coins, health and upgrades survive transitions; confirm medic + armor cannot exceed 240 HP, and weapon/squad ranks respect caps.
7. Build Windows and repeat the five entrances in the EXE. Confirm there are no missing scene errors, duplicate cameras or extra audio listeners after return.
