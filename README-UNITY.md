# Voxel Military RPG — Unity migration

This branch is the isolated Unity migration workspace. The original Three.js build remains on `main` and `legacy-threejs-backup`.

## Target architecture

- `Hangar`: 3D character preview and selection.
- `BaseOverview`: isometric 3D base management with free building movement, optional grid snapping, rotation, and local JSON saving.
- `Gameplay`: first-person squad-scale exploration prototype with independent touch movement/look zones, keyboard/mouse fallback, sprint, jump, two squad followers, sequential proximity objectives, and XP.
- `Boot`: startup placeholder.

## Generate starter scenes

Open this folder in Unity 6000.3 LTS. From the Unity menu, choose `Voxel RPG > Generate Starter Scenes`. The command creates `Boot`, `Hangar`, `BaseOverview`, and `Gameplay` under `Assets/Scenes`.

The Gameplay scene is blockout geometry generated at runtime by `GameplayBootstrap`; it is deliberately a systems-first greybox, not final art. Objective progression is currently a non-combat exploration/capture loop while the mobile controls and squad movement are validated.

## Controls

- Desktop: WASD, mouse look, Shift sprint, Space jump.
- Mobile: drag on the left half of the screen to move; drag on the right half to look. Both touch zones are independent so movement and camera look can happen together.

## Validation status

- Unity Personal license is active on the Box machine.
- Unity Editor 6000.3.31f1 is installed.
- The first batch-mode Editor import was terminated by the Box memory limit (exit 137) while importing URP/Input System package assets. No successful Editor compile or Android APK build is claimed yet.
- Android Build Support/SDK/NDK/OpenJDK modules are not installed yet.
- Static source and repository checks must pass before this branch is pushed. A real Editor compile and touch-device test remain required.