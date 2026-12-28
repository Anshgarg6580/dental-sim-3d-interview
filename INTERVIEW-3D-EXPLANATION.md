# DentalSim 3D: interview walkthrough

## What changed

The browser training screen now draws a rotatable molar from procedural 3D meshes instead of a flat SVG. The crown is built from stacked elliptical rings with four cusp variations. Two tapered loft meshes form the roots. A small gingiva ring, lesion marker and cyan guide ring complete the study view. The viewer uses local Canvas drawing, so it works from the project's `file://` page without an external model download or CDN.

The Unity scene generator also creates a sculpted crown and two tapered root meshes for the training target. It gives those meshes `MeshFilter`, `MeshRenderer` and `MeshCollider` components. The rest of the jaw remains lightweight placeholder geometry so the scene stays fast and easy to inspect.

## Gestures to demonstrate

In the browser training module:

- Drag on the tooth to orbit it.
- Scroll or use the plus/minus buttons to zoom.
- Pinch with two touch pointers to zoom on a touch screen.
- Double click or press `0` to reset the view. Arrow keys rotate; `+` and `-` zoom.
- Click the cyan marked area during the probe and drill steps.
- Press the cutaway button to reveal the dentin and pulp study layers.

In the Unity scene, the camera script supports right mouse drag, wheel zoom, one-finger touch orbit, two-finger pinch zoom, and middle click or double tap to reset. Tooth selection remains a left-click raycast so rotating the camera does not steal the selection gesture.

## How the browser model works

1. **Build geometry:** each ring stores a height, two radii, and optional four-cusp shaping. The code places vertices around the ring and joins adjacent rings into triangles.
2. **Apply view rotation:** each vertex is rotated around the model's horizontal and vertical axes based on the orbit controls.
3. **Project into the screen:** a perspective scale turns each rotated 3D point into a Canvas coordinate.
4. **Shade and draw:** triangle normals estimate how much light reaches each face. Triangles are depth sorted so nearer faces draw over farther ones.
5. **Read gestures:** Pointer Events handle mouse and touch. One pointer changes orbit angles; two pointers compare their distance to change zoom. Zoom and pitch stay inside limits.
6. **Keep lesson state separate:** the existing four-step training flow still owns instrument choice, lesion assessment, cleaning progress and the session score. The model sends clicks into that state machine.

## Interview answer you can use

> “I made the tooth geometry procedural so the demo does not depend on a downloaded model. I generate a crown and two roots from ring profiles, then rotate and perspective-project the mesh for the browser preview. Pointer Events let the same viewer support mouse orbit and touch gestures. The lesson logic stays separate from rendering, so a click on the marked area updates the training state without coupling the model to the dashboard. In Unity, the same target is authored as mesh objects with colliders, and the camera controller handles orbit and pinch input.”

## Be precise about the scope

This is an interview prototype, not a validated dental simulator. The browser renderer is a local Canvas 3D projection, not a WebGL renderer. The browser's “immersive” button changes the layout and requests fullscreen; it does not connect to a VR headset. The Unity project has 3D meshes and desktop/touch camera gestures, but it does not yet include OpenXR, headset controller input, hand tracking or AR camera passthrough.

If asked what you would build next, say you would add Unity OpenXR and XR Interaction Toolkit for controller rays and headset tracking, or AR Foundation for plane detection and placing the model in a camera view. Then I would replace the prototype geometry with a reviewed dental asset and validate the lesson with a dental professional before presenting it as training guidance.

## Demo order

1. Sign in with the local demo credentials shown on the login screen.
2. Start **Conservative cavity cleaning**.
3. Orbit and zoom the tooth; toggle the cutaway to identify the study layers.
4. Select Mirror and inspect the tooth, then confirm.
5. Select Probe and click the highlighted area, then confirm.
6. Select Drill and click the lesion until progress reaches 100%; confirm and show the score screen.
7. Explain the browser/Unity distinction and the XR work still needed.
