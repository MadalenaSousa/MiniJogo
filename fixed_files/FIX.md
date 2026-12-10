# NavMesh Water / Terrain Bug Fix

## Problem

The NavMesh in `Assets/Level 1.unity` was baking on top of the water instead of the earth (`Floor`) and rocks (`Rock.*`, `CrossoverRock.*`). Inspecting the baked `Assets/Level 1/NavMesh-NavMesh Surface 1.asset` confirmed that **90.7% of the walkable NavMesh area sat on the `Water` surface (`Y = 4.50`)**, with only tiny scattered patches on `Floor` and nothing on the rocks.

---

## Root Causes

Four interacting issues caused the NavMesh to treat water as walkable while ignoring the earth and rocks:

1. **Max Slope was set to `2.5°` instead of `45°`** (`ProjectSettings/NavMeshAreas.asset`)
   - The `Humanoid` agent settings (`agentTypeID: 0`) had `agentSlope: 2.5` (changed from `45` in commit `b70d55d`, when the level still used a completely flat `0°` cube as the floor).
   - On the sculpted `Assets/Meshes/diorama.fbx` mesh, ~94% of the dry earth (`Floor` above water) has natural slopes between `2.5°` and `25°` (even directly under `Player`, the slope is `2.6°`), and the walkable tops of the rocks (`Rock.*`, `CrossoverRock.*`) have slopes of `5°–35°`.
   - Meanwhile `Water` (`Plane.007`) is a completely flat `0.0°` horizontal surface, so almost only `Water` passed the `<= 2.5°` slope test.

2. **`diorama/Water` was treated as `Walkable`** (`Assets/Level 1.unity`)
   - The disabled legacy `River` object had Layer `Water` (`4`) and a `NavMeshModifier` overriding its area to `Not Walkable` (`1`).
   - `diorama/Water` had a `MeshCollider` added to it, no `NavMeshModifier`, and stayed on Layer `0` (`Default`), while `NavMesh Surface` bakes `m_LayerMask: Everything` with `m_DefaultArea: Walkable (0)`.
   - Simply ignoring `Water` from the NavMesh build would still be wrong because `Floor` dips beneath the water (`Y = -0.05..4.49`) to form the riverbed—so both the water surface and the submerged riverbed volume must be marked `Not Walkable`.

3. **Rocks had no colliders while `NavMesh Surface` uses `Physics Colliders`** (`Assets/Level 1.unity`, `Assets/Meshes/diorama.fbx.meta`)
   - `NavMesh Surface` is configured with `m_UseGeometry: 1` (`Physics Colliders`), and `Assets/Meshes/diorama.fbx.meta` has `addColliders: 0`.
   - Only two `MeshCollider` components were manually added to `diorama` in `Assets/Level 1.unity` (`Floor` and `Water`). None of `Rock.001`–`Rock.007`, `CrossoverRock.001`–`CrossoverRock.005`, or `Outer` had colliders, so both the NavMesh builder and click-to-move raycasts (`Physics.Raycast` in `Assets/Scripts/PlayerControler.cs`) completely ignored them.

4. **Stale pre-baked `NavMeshData` asset** (`Assets/Level 1.unity`)
   - `NavMesh Surface` still referenced the broken baked `Assets/Level 1/NavMesh-NavMesh Surface 1.asset`.

---

## Changes Made

1. **`ProjectSettings/NavMeshAreas.asset`**
   - Restored `Humanoid` `agentSlope` from `2.5` to `45` so rolling earth (`Floor`) and rock tops (`Rock.*`, `CrossoverRock.*`) are walkable while steep cliff sides and vertical riverbanks (`> 45°`) remain blocked.

2. **`Assets/Scripts/DioramaNavMeshSetup.cs`** (+ `Assets/Scripts/DioramaNavMeshSetup.cs.meta`)
   - Added an `[ExecuteAlways]` component attached to `NavMesh Surface` that idempotently configures `diorama` in both Edit Mode and Play Mode:
     - Ensures `MeshCollider` components exist on `Floor`, `Water`, `Rock.*`, `CrossoverRock.*`, and `Outer` (leaving decorative trees, floating diorama flowers, and the portal plane without mesh colliders so they don't intercept clicks or create unwanted NavMesh patches).
     - Moves `diorama/Water` to the `Water` layer (`4`) and configures a `NavMeshModifier` set to `Not Walkable` (`overrideArea = true`, `ignoreFromBuild = false`).
     - Marks `Outer` (the stone portal archway) as `Not Walkable` so its pillars act as solid obstacles without baking walkable NavMesh on top of the arch roof.
     - Configures a `NavMeshModifierVolume` (`Not Walkable`) on `NavMesh Surface` covering `Water` and the submerged riverbed below it (`Y <= water top + 0.05m`) so neither the water surface nor the riverbed underneath can bake as walkable.
     - At runtime (`Awake`), calls `Physics.SyncTransforms()`, builds the NavMesh via `navMeshSurface.BuildNavMesh()`, and rebinds any `NavMeshAgent` (such as `Player`) onto the freshly built NavMesh.

3. **`Assets/Level 1.unity`**
   - Attached `DioramaNavMeshSetup` to `NavMesh Surface` (`&682395531`).
   - Cleared the stale `m_NavMeshData` reference to the old broken water-baked asset (`{fileID: 0}`).

---

## Next Steps in Unity Editor

- **Press Play:** Works immediately—the NavMesh is built cleanly at startup on the earth and rocks (excluding water and the riverbed).
- **Optional Editor Bake:** To also save a fresh pre-baked NavMesh asset for the Scene view in Edit Mode, open `Assets/Level 1.unity`, select `NavMesh Surface`, click **Bake**, and save the scene.
