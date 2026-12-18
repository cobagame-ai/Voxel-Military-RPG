# Voxel Military RPG — Unity migration scaffold

This branch is the isolated Unity migration workspace. The original Three.js build remains on `main` and `legacy-threejs-backup`.

## Target architecture

- `Hangar`: character preview and selection.
- `BaseOverview`: isometric camera and freely movable building transforms. Grid snapping is optional and disabled by default.
- `Gameplay`: reserved for the later playable exploration/objective slice.
- `Boot`: startup scene placeholder.

## Current implementation

- Base building transform selection, drag placement, optional grid snapping, 90-degree rotation, and JSON save.
- Isometric base camera with desktop pan/zoom.
- Hangar character preview selection.
- Editor menu `Voxel RPG > Generate Starter Scenes` creates the four starter scenes.

## Setup

Open this folder with Unity **6000.3 LTS** and allow Package Manager to resolve `Packages/manifest.json`. Then run `Voxel RPG > Generate Starter Scenes` from the Unity menu. Add scene references to Build Profiles after the scenes have been generated.

## Validation status

This cloud Box currently has Unity Hub but not the Unity Editor. It exposes a virtual display and no `/dev/dri` GPU device, and has 7.7 GB RAM. Automated source/manifest checks can run here, but an Editor compile, Android build, and visual touch-device test must be run on a machine with the Unity Editor and Android Build Support. Do not treat this scaffold as a verified APK.
