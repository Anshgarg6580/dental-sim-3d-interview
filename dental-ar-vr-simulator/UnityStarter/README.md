# Unity starter: Dental Simulator vertical slice

This starter turns the original browser concept into a Unity C# demo aligned with the interview case-study request. It builds a primitive tooth study model at runtime and presents a guided five-stage practice UI. It has no external packages or assets.

## Fast setup

1. Install or open Unity Hub and create a **3D Core** project (Built-in Render Pipeline is fine).
2. In the Project window create `Assets/Scripts`.
3. Copy `DentalSimulatorDemo.cs` into that folder.
4. In the Hierarchy create an empty GameObject named `DentalSimulatorDemo`.
5. Drag the script onto that GameObject.
6. Press Play. The script creates a camera/light if the scene does not already have them, then builds a simple tooth and lesson panel.
7. If the view is obscured by an existing scene, create a new empty scene first. Keep a backup of the original scene.

## What it demonstrates

- **Unity/C# fundamentals:** `MonoBehaviour`, lifecycle methods (`Start`, `Update`, `OnGUI`), `GameObject`, `Transform`, `Renderer`, primitive creation, and input handling.
- **Procedural scene setup:** `BuildDemoScene` creates a camera, light, and placeholder tooth parts. `CreatePart` sets each object's parent, position, scale, and material color.
- **Lesson state:** `stage` is the current lesson step; `requiredTools` defines expected instrument choices. `ApplyAction` validates a choice before advancing and gives corrective feedback.
- **User interaction:** `OnGUI` draws an immediate-mode training panel; mouse drag rotates the model root. Region and tool choices update lesson state.
- **Safe scope:** the app describes itself as a study model. It does not claim real drilling physics, anatomical accuracy, headset integration, or clinical validity.

## Code tour

### State / lesson data

`stageNames`, `objectives`, and `requiredTools` hold the content for five steps. `stage` and `selectedTool` hold the learner's current state. Keeping lesson copy in arrays makes it easy to change content without rewriting the UI layout.

### `Start` and `BuildDemoScene`

Unity calls `Start` once before the first frame. `BuildDemoScene` establishes camera and lighting, then creates a parent transform named `Training tooth model`. Parenting all tooth pieces under `modelRoot` lets the rotation behavior move the model as one unit.

### `CreatePart`

This helper avoids repeating setup code. Each call makes a built-in primitive, parents it, assigns local transforms, and sets its material color. A production app would load authored meshes/material assets instead of constructing `PrimitiveType` shapes.

### `Update`

The mouse drag block demonstrates a basic inspect/rotate interaction. The `dragging` flag records whether a drag is active. `yaw` and `pitch` accumulate pointer movement, while `Mathf.Clamp` limits pitch. For headset control, replace this input source with XR controller or hand-tracking input and keep the lesson state API intact.

### `OnGUI`

`OnGUI` uses Unity's built-in immediate-mode GUI to keep setup short. It creates layout controls every GUI event. This is suitable for a quick technical prototype, but a polished product should use a Canvas with TextMeshPro, anchors, responsive layouts, and accessible contrast.

### `ApplyAction`

The current lesson step determines the required instrument. Wrong choices show guidance and do not advance. Correct choices increment the demo count and advance. The final action resets the lesson. This is a small finite-state machine: state is `stage`, allowed transitions are guarded by tool validation, and the UI renders the state.

## How to demonstrate it in the interview

1. Say: “I made a small Unity vertical slice to demonstrate the training loop, not a finished clinical simulator.”
2. Press Play and point out the model, stage title, instrument controls, and coach feedback.
3. Select an incorrect tool and apply it. Show that the lesson explains the expected tool and does not advance.
4. Use the correct sequence: Mirror → Probe → Handpiece → Mirror → Mirror. Show stage updates and rotation.
5. Explain how `stage` and `requiredTools` enforce the workflow, and how `CreatePart` keeps scene setup reusable.
6. Describe the next iteration: authored tooth meshes, a real Canvas UI, XR Interaction Toolkit/WebXR choice based on target headset, raycast/controller selection, validated training criteria, and educator review.
7. Be candid: “The tooth is a primitive placeholder; the displayed actions are simulated. No headset tracking, drilling physics, or clinical scoring is implemented.”

## Relevant architecture evolution

The prototype uses `OnGUI` and built-in shapes to stay runnable with one script. If there is time after the interview, split into `LessonController`, `InstrumentSelector`, `ToothModelView`, and `SessionMetrics`; author a real model; and put thresholds/lesson content in ScriptableObjects. For VR, add XR Interaction Toolkit and map controller rays to region selection. Do not add headset packages until the target device and Unity version are known.

## Boundary

This is a software portfolio prototype for discussing interaction architecture. It is not intended for patient care or clinical skill certification. The model and feedback are illustrative and require dental professional validation before any educational or clinical use.
