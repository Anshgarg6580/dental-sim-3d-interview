# DentalSim 3D — Unity MVP (Phase 2)

This is a new, self-contained Unity project folder for the interview prototype. It targets Unity **2022.3.76f1 LTS** because Phase 1 found no installed Unity Editor or existing project. Unity's official 2022.3 release page lists 2022.3.76f1 as a 3-year LTS release: https://unity.com/releases/editor/whats-new/2022.3

## Phase 2 status

The project structure and procedural dental environment generator are in place. The generated scene contains a lower-jaw placeholder, 14 individual teeth with colliders, a sculpted procedural mesh for the training molar with two tapered roots, a cyan target ring and study lesion marker, a dark lab platform/backdrop, camera and lighting. Non-target teeth use lightweight Unity primitives. The scene needs no imported dental model.

This phase creates the 3D environment only. Tooth selection, orbit/zoom, tools, lesson flow, scoring, and Canvas/TMP UI are later phases.

## Create the scene in Unity

1. Install/open Unity Hub and install Unity **2022.3.76f1** (or a compatible 2022.3 LTS patch).
2. In Unity Hub choose **Add → Add project from disk** and select this `DentalSim3D_Unity` folder.
3. Let Unity resolve the TextMeshPro and UGUI packages listed in `Packages/manifest.json`.
4. After the project finishes importing, open **DentalSim/Phase 2/Create Dental Environment Scene** from the top menu.
5. The generator creates `Assets/Scenes/DentalSim_Main.unity` and sets it as the enabled build scene. Press Play to inspect the environment.

The generator refuses to overwrite an existing `DentalSim_Main.unity` scene. Generated material assets are reused if present. No project or source files outside this new folder are touched.

## Architecture so far

- `Assets/Editor/BuildDentalEnvironment.cs`: one editor-only scene authoring tool. The editor script creates named GameObjects and materials, then saves a real Unity scene.
- `Assets/Materials`: created materials for enamel, gingiva, jaw placeholder, lab surface, training highlight, and lesion marker.
- `Assets/Scenes`: destination for the generated Unity scene.
- `Assets/Scripts/{Core,Dental,Interaction,Assessment,UI}`: reserved module folders for upcoming phases.
- `Packages/manifest.json`: Unity UI and TextMeshPro dependencies; no XR package is added yet.

The generator is kept under `Assets/Editor`, so Unity does not include `UnityEditor` calls in the eventual player build. The scene itself is authored from built-in primitives so it can be inspected and edited in the Hierarchy.

## Phase 2 test instructions

In Unity, use the menu above, then verify:

- Hierarchy has `Dental Training Camera`, `Key Light - Softbox`, `Fill Light`, `Dental Model Plinth`, and `Lower Jaw - Training Model`.
- The lower jaw contains 14 `Tooth - NN` or `Training Target - NN` parents. Each tooth has primitive colliders on its crown/roots.
- The training molar has a rounded four-cusp crown, two tapered roots, a cyan visual ring and a dark study lesion marker.
- The camera sees the whole jaw against the lab background.

I could not run Unity or verify compilation here because Phase 1 did not find Unity installed. If Unity reports a compiler/import issue, capture the Console error and resolve it before continuing.

## Scope note

The jaw, surrounding teeth and sculpted target molar are educational prototype geometry, not validated anatomy. The lesion and colors must not guide patient care.

## Phase 3

Mouse ray selection, orbit/zoom, selected instrument state, and a TextMeshPro HUD are added by the separate setup command described in [PHASE-3.md](PHASE-3.md). Open the Phase 2 scene, import TMP Essential Resources if Unity asks, then choose **DentalSim → Phase 3 → Add Selection, Camera & Instruments**.
