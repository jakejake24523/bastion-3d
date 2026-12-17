# Interior scenes in Windows builds

This updated Windows builder includes the outdoor scene plus all five interior scenes. Use **Bastion 3D → Build Windows EXE** after importing this update. If building manually, disable the Build Profile scene-list override or add all six scenes from `Assets/Mossbound/Scenes`, with `Bastion3D` first.

# Build Bastion into a Windows EXE

**This ZIP contains the Unity source and a Windows build command. It does not contain a compiled EXE.** Unity and its Windows player build module are required on your computer.

1. In Unity Hub, open **Installs → your Unity 6000.3.26f1 installation → Add modules**. Install the available **Windows Build Support** module if it is missing. Restart the Editor after installation.
2. Copy this ZIP's `Assets/Mossbound` over your existing project's folder and replace matching files. Do not add a second copy of the same scripts in another folder.
3. Wait for compilation to finish. Stop Play mode.
4. Choose **Bastion 3D → Build Windows EXE**.
5. Select an output location. The command creates a new dated subfolder, switches to Windows x64, configures the scene/materials and builds `Bastion3D.exe`.
6. Wait for Unity's success or error message. Successful builds are revealed in Finder/Explorer.

The command uses **Mono** for the Windows build and restores your previous scripting-backend setting afterward. Windows remains the active build target. The workflow can resume after Unity's target-switch or scripting domain reload. It includes only the current Bastion3D scene, leaving your project's other scene entries intact. Existing output folders are not overwritten.

To cancel before a build starts, use **Bastion 3D → Cancel Queued Windows Build**. If Unity is already building, cancel from its build-progress dialog.

## Running and sharing

Run `Bastion3D.exe` on a **64-bit Windows computer**. A Windows executable does not run directly on macOS.

Keep the executable, `Bastion3D_Data`, Unity runtime DLLs and every other generated file together. To submit or share the game, compress the **entire build folder**, not just the EXE.

## If the build fails

Open Unity's Console and address the first red error. Missing Windows build support must be installed through Unity Hub. If a custom Build Profile overrides the scripting backend, use the Windows platform profile with Mono, then retry.

The build helper has passed source syntax checks only. No Windows build or game runtime could be tested in the creation environment because Unity is unavailable there.
