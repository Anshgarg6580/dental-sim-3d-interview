# Phase 3 — selection, camera, and instrument controls

Phase 3 adds functional desktop interaction to `DentalSim_Main`.

## Components added

- `Dental/ToothController.cs`: data and selected/target visual state for one tooth.
- `Dental/DentalModelController.cs`: keeps the current selection and notifies the HUD.
- `Dental/DentalInstrument.cs`: the `None`, `Mirror`, `Probe`, and `Drill` instrument enum.
- `Interaction/MouseRayInteractor.cs`: converts the mouse position into a camera ray, checks physics colliders, and resolves the hit to a parent tooth.
- `Interaction/OrbitCameraController.cs`: right mouse drag or one-finger touch rotates the camera; wheel or two-finger pinch zoom is clamped to a safe distance. Middle click or double tap/click resets the camera.
- `Interaction/InstrumentManager.cs`: stores the current instrument and broadcasts changes.
- `UI/UIManager.cs`: updates selected-tooth and instrument text.
- `UI/InstrumentButtonView.cs`: connects a Canvas button to the instrument manager and displays the active state.
- `Editor/BuildPhase3Interaction.cs`: adds components to the Phase 2 scene and generates a TextMeshPro HUD without replacing the scene.

## Setup and try it

1. Open the Unity project and let package import finish.
2. If prompted, import TextMeshPro Essential Resources from **Window → TextMeshPro → Import TMP Essential Resources**.
3. If Phase 2 has not generated the scene yet, use **DentalSim → Phase 2 → Create Dental Environment Scene** first.
4. Use **DentalSim → Phase 3 → Add Selection, Camera & Instruments**.
5. Press Play. Click a tooth to select it. The training target gets a distinct selection color, and the HUD identifies it.
6. Use the three HUD buttons to select Mirror, Probe, or Drill. The selected button changes to cyan and the purpose label updates.
7. Right-drag in the model area to orbit. Use the wheel to zoom. On touch screens, drag with one finger to orbit and pinch with two fingers to zoom. Middle click or double tap/click resets the view. UI clicks do not select teeth or orbit the camera.

The setup command stops if the existing scene already has a HUD, if TMP's default font is unavailable, or if the expected Phase 2 model/camera is missing. It does not add duplicate HUDs. The scene setup is saved after successful generation.

## Raycast explanation

A camera ray is a line that begins at the camera and passes through the cursor's screen coordinate. `Physics.Raycast` asks Unity's physics system whether that line intersects a collider. If it hits a crown/root collider, `GetComponentInParent<ToothController>()` finds the tooth-level owner. The interaction script then calls `DentalModelController.SelectTooth`; it does not need to know how tooth visuals or HUD text are drawn.

This separation is useful for VR: a controller's forward ray can replace `Camera.ScreenPointToRay`, while the model selection API stays the same.

## Controls and limits

- Left click tooth: select tooth.
- HUD buttons: select instrument.
- Right mouse drag: orbit view.
- Mouse wheel: zoom.
- One-finger touch drag: orbit view.
- Two-finger pinch: zoom.
- Middle click or double tap/click: reset view.

Instrument choice is currently a selection state only. It does not yet advance a lesson or perform cleaning; that belongs to Phase 4. The current hit region is the whole tooth collider, not a clinically meaningful surface segmentation. The tooth geometry is a placeholder and selection feedback is not clinical assessment.

## Verification note

No Unity Editor was available in the environment when this phase was prepared, so the scene generator and C# scripts have not been compiled or run here. The steps above are the Unity-side verification checklist.
