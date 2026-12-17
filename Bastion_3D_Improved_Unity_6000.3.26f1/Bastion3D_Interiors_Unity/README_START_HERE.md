# BASTION 3D — Enterable Buildings & NPC Events
Target: Unity **6000.3.26f1**. Automatic Built-In / URP material selection; HDRP unlit compatibility fallback.

This version converts the previous flat sprites into stylized 3D mesh models, keeps the top-down survival gameplay, and adds difficulty selection, additional monsters and new mechanics.

This update adds **five separate enterable interior scenes**, furniture collision, exact outdoor return positions and **five NPC proximity events**. Read `INTERIORS_README.md` for the new features and Play-mode checklist. It preserves the existing top-down **3D** art and survival modes; the supplied classroom image describes 2D, so this remains a 3D implementation of its entering/exiting/NPC requirements.

Press **Tab** outside to cycle a building waypoint. The tracker shows its direction, distance and NPC reward status. A gold dot marks the target on the minimap. Critical health and bunker alerts appear during play. Bombers flash for 0.9 seconds before exploding, giving you time to dash or shoot. Interior cameras adapt to narrow windows.

## Install / update

1. Stop Unity Play mode. Back up your old `Assets/Mossbound` folder if you want to keep the previous version or your changes.
2. Extract this ZIP. Copy `Assets/Mossbound` over the existing folder and replace matching files. Keep your generated scenes, models and materials. Do not place a second copy elsewhere inside Assets: class names are shared.
3. Wait for scripts to compile.
4. Open your existing `Bastion3D` scene and choose **Bastion 3D → Install Building Interiors**. If this is a new project, choose **Bastion 3D → Create Playable Scene** instead; it registers the interiors too.
5. Press **Play**, choose **Easy / Normal / Hard / Extreme / Endless**, then click **Deploy**.

You can keep your existing project. The old **Built-In pipeline required** restriction has been removed.

- **Built-In:** uses the Standard shader.
- **URP:** uses Universal Render Pipeline/Lit. Setup creates a dedicated Universal Renderer asset for the Bastion camera. This also handles projects whose default renderer is a 2D renderer.
- **HDRP:** uses HDRP/Unlit as a visibility/color fallback. This fallback does not provide the same dynamic material lighting/shadows as Built-In or URP.
- Unknown custom pipelines report a clear message instead of selecting a mismatched shader.

If a playable scene already exists, open it and choose **Bastion 3D → Repair Materials & Camera**, then save the scene. If the original setup was blocked, choose **Bastion 3D → Create Playable Scene** instead.

The URP setup appends the dedicated renderer to the default and quality-level URP assets and selects it only on the Bastion camera. It does not replace your pipeline asset, change the default renderer, or migrate unrelated materials. If the project uses version control, include the generated renderer/material assets and updated URP renderer-list references.

This is an importable asset pack, not a Unity Hub project. The setup generates `Assets/Mossbound/Scenes/Bastion3D.unity` and a persistent pipeline-compatible material. The battlefield and units are constructed when Play starts. Use a 16:9 Game view at 1280×720 or larger.

## Choose your mode

| Mode | Stages | End condition |
|---|---|---|
| Easy | 1–5 | Win after stage 5; lose if player or bunker is destroyed |
| Normal | 1–10 | Win after stage 10; lose if player or bunker is destroyed |
| Hard | 1–15 | Win after stage 15; lose if player or bunker is destroyed |
| Extreme | 1–20 | Win after stage 20; lose if player or bunker is destroyed |
| Endless | 1 onward, no configured final stage | Continue until the player dies |

In **Endless**, destroying the bunker does **not** end the run. Workshop damage bonuses, infirmary healing and depot income stop while it is down. Monsters pursue the player or nearby defenses instead. Emergency repair can restore the bunker and reactivate its facilities. Existing weapons, turrets and soldiers remain usable.

Each mode has a separate locally saved best cleared stage. Runs restart fresh; there is no mid-run save/continue.

## Monsters get tougher every stage

All monster types use the same growing health multiplier:

`HP = base HP × mode multiplier × [1 + 0.18 × (stage−1) + 0.006 × (stage−1)²]`

Mode multipliers: Easy **0.82**, Normal **1.00**, Hard **1.18**, Extreme **1.40**, Endless **1.05**. Enemy attack damage also increases with stage and difficulty. See `Design/Health_Progression.md` for calculated examples.

Spawn counts increase before settling at a bounded per-wave budget. A maximum of 28 enemies are alive simultaneously; pending spawns wait. This limits scene load while HP and damage keep increasing. A Titan appears every fifth stage, including stages beyond 20 in Endless.

## Redesigned 3D units

These are **actual mesh models**, assembled from editable Unity mesh parts and use pipeline-compatible materials. They are not pictures made to look 3D.

- **Survivor:** armored torso, helmet/visor, respirator, backpack, belt pouches, knee plates and boots. Walking animates the limbs.
- **Allied soldier:** blue armor accents and visor, separate rifle model, directional aiming. Soldiers retain their fixed defensive posts.
- **Ironhide:** armored melee mutant with shoulder spikes and claws.
- **Skitterer:** fast six-legged crawler.
- **Spitter:** ranged creature with a visible acid bladder.
- **Titan:** large armored boss with a reactor core and spread attacks.
- **Wraith — new:** purple phase fins and a periodic fast movement burst. Starts appearing at stage 4.
- **Bomber — new:** orange volatile tank and warning plates; detonates near a target. Starts appearing at stage 6. Killing it before detonation pays coins; a self-detonation does not.

Buildings, turret assemblies, weapons, cars, trees, crates, sandbags, projectiles, coins and medkits are also mesh objects. The ground retains a tiled texture. The art direction is stylized, assembled geometry; this pack does not contain sculpted realistic characters, FBX files, skinned rigs or Animator controllers.

### Generate editable model prefabs

Choose **Bastion 3D → Generate Editable Model Prefabs**. It creates 19 reusable prefabs in `Assets/Mossbound/Models`, including the survivor, soldier, six monsters, four facilities and equipment. Existing prefabs are preserved.

The models use **XY as the ground plane and negative Z as height**, matching the gameplay coordinates retained from the previous version. They use child transforms for animation. Primitive physics colliders are removed because the game uses its own movement and combat collision checks. Changing a decorative prefab does not automatically change the procedural gameplay model; edit `MBVisual.cs` to change the runtime design.

## New mechanics

- **Overdrive — Q:** 7 seconds of +40% weapon damage and faster fire; 28 seconds between activations. Applies to the player's weapons.
- **Kill-chain coins:** kill again within 3.5 seconds to increase the next reward, up to **+5 bonus coins per kill**. Friendly turret/soldier kills count toward the same chain.
- **Health pickups:** a 16% chance on a monster kill to drop a medkit. Walk over it while injured to recover up to 30 HP. It expires after 25 seconds. At most 10 medkits exist at once.
- **Endless bunker fallback:** keep fighting after bunker destruction and repair it when you can afford to.
- **Per-mode records:** best cleared stage saved separately for each difficulty.

The previous systems remain: coin rewards, rifle/scattergun/explosive cannon, weapon upgrades, armor, four turret pads, four allied soldiers, squad training, bunker/workshop/infirmary/depot upgrades, emergency repairs, dash, stage preparation and pause menu.

## Controls

| Key / input | Action |
|---|---|
| WASD / arrow keys | Move |
| Mouse | Aim |
| Hold left mouse | Fire |
| Space | Dash |
| Q | Overdrive |
| E | Open / close upgrade console (outside) |
| F | Enter a nearby building / exit at the south door / close dialogue |
| Enter | Start the next stage during preparation |
| 1 / 2 / 3 | Equip rifle / unlocked scattergun / unlocked cannon |
| Escape | Close console / pause / resume |

Opening the upgrade console pauses simulation. Weapons have unlimited ammunition. Starting coins: Easy 180, Normal 140, Hard 130, Extreme 110, Endless 140.

## Validation — read before building

Checks completed outside Unity:

- C# syntax and Vector3 constructor argument checks.
- Actual mode-rule expressions parsed and evaluated for exact stage limits.
- Increasing HP checked through stage 2,001 in all modes.
- Endless completion checked at stage 1,000,000: false.
- Spawn budget, six monster definitions, aim-plane projection and asset checks.
- ZIP integrity.

**Unity is not installed in the creation environment.** Compilation against Unity assemblies, the rendered 3D appearance, animation, input, combat, performance and standalone builds have **not** been verified. This is an implementation ready for testing in your Unity editor, not a runtime-tested release.

A Unity-side rule check is included: **Bastion 3D → Run Mode Rule Checks**. This checks mode limits, HP growth and completion rules in C#; it does not substitute for gameplay testing.

### Play mode acceptance checks

1. Select each mode and verify the displayed stage cap and starting coins.
2. Confirm real 3D models are visible and correctly colored; check walking, aiming and shooting.
3. Verify kills award coins once, chain rewards increase, and medkits heal only when injured.
4. Press Q and confirm the buff expires and cannot immediately reactivate.
5. Check Wraith bursts from stage 4 and Bomber detonations from stage 6.
6. Verify Easy ends after 5, Normal after 10, Hard after 15 and Extreme after 20.
7. In Endless, verify stage 20 continues to 21, and destroying the bunker does not end the run.
8. Verify bunker repair restores facility effects in Endless, and player death still ends the run.
9. Confirm base upgrades, turrets, soldiers, rebuilding and all three weapons still work.
10. Check Console errors and profile performance before making a build.

## Desktop build

Create the playable scene first. In **File → Build Profiles**, make `Assets/Mossbound/Scenes/Bastion3D.unity` the first enabled scene. Disable the older game scenes for this build. The setup adds the new scene without deleting existing build entries.

The setup creates a referenced pipeline-compatible material and any required URP renderer data under Resources so they are included in builds. Rerun Repair Materials & Camera after changing render pipelines. The generated models are made at runtime; no Blender or other modeling software is required.

## Source files

- `MBGame.cs`: simulation, wave spawning, combat, coins, upgrades, UI and new abilities.
- `MBRules.cs`: authoritative difficulty limits, health/damage scaling and stage budget.
- `MBVisual.cs`: mesh model construction, part colors, procedural limb animation and model definitions.
- `MBInput.cs`: legacy/new Unity keyboard and mouse input bridge.
- `Editor/MBSetup.cs`: playable scene, prefab generation and Unity-side rule checks.
- `MBRendering.cs`: shader selection, color and texture properties for each pipeline.
- `MBPipelineCamera.cs`: selects the dedicated URP renderer when quality settings change.
- `Editor/MBPipelineSetup.cs`: material repair, camera setup and renderer registration.

There is no multiplayer, controller/mobile support, freeform base construction, or mid-run saving. The source and original model designs are editable and may be used in your own game.


## Compatibility-fix validation

C# syntax, existing mode-rule checks and static material/camera integration checks pass. **Unity is unavailable here**, so shader compilation, renderer initialization and the visual result in your project still require Play mode verification. This is a source-level fix, not a claim of a tested Unity runtime.
