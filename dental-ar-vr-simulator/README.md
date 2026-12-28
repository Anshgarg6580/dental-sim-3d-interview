# Dental Lab — AR/VR Simulator prototype

An interview-ready browser prototype inspired by the reference video, which presents a learner wearing a headset and practicing at a dental workstation. This prototype recreates the learning workflow as a lightweight interactive web experience.

## Run it

Open `index.html` in a current browser. It has no build step, backend, or package install. The fonts are loaded from Google Fonts when online; the system falls back to local sans-serif fonts when offline.

## What you can show

- A simulated Class I operative dentistry exercise with a five-stage guided flow.
- An original, scalable SVG tooth cross-section with enamel, dentin, pulp, and lesion layers.
- Clickable tooth regions and matching region controls.
- Mirror, probe, and handpiece selection with sequence-aware feedback.
- Anatomy layer visibility, rotation, and zoom controls.
- A session timer, progress indicator, and simplified safety/precision metrics.
- Responsive layout for desktop and mobile browser widths.

## How the app is organized

This is deliberately a single-file prototype: HTML gives the semantic structure, CSS handles layout and appearance, SVG provides the model illustration, and vanilla JavaScript owns the small session state machine. Keeping it in one file makes the demo easy to run and explain in an interview. A production version should split these concerns into modules and use a real 3D engine.

### 1. The page structure

The header communicates product identity and session status. The main region has a two-column layout: the practice stage on the left and the coach/performance console on the right. Each card has one job, which keeps the learner's view uncluttered while preserving feedback.

Important DOM areas:

- `.viewport`: the visual model area and its labels/target ring.
- `#tooth`: the SVG model, including independent tissue paths.
- `#stepper`, `#taskText`, and `#tip`: guided instruction.
- `.tools`: instrument selection.
- `#precision`, `#timer`, and `#progress`: session feedback.

The controls use real buttons, and the SVG has a text alternative. The toast uses `role="status"` so assistive technology can announce short feedback.

### 2. The tooth model

The drawing is an SVG because SVG is resolution independent, easy to inspect, and needs no 3D dependency for this first milestone. The paths stack from back to front:

1. gum and outer tooth/enamel,
2. dentin,
3. pulp chamber,
4. lesion/cavity,
5. transparent clickable hit regions.

The `data-zone` attribute links each hit region to a named practice area. In a true 3D version, these named areas would map to mesh IDs or raycast hit objects.

### 3. State and rendering

JavaScript stores a small set of state values: `stage`, `zone`, `tool`, `zoom`, and `score`. `steps` is the content model for each stage. `render()` copies the current state into the visible interface. This makes the interface a simple state-driven application without a framework.

The stage is a finite-state machine: each click on the main action advances to the next stage only if the selected instrument matches the expected one. The current stage index is the state; the transition rules are inside the `#advance` click handler. A larger app would move those rules into a dedicated reducer or state-machine module and represent invalid transitions as typed results.

### 4. Input and feedback

Every interaction follows the same pattern: read the current state, apply one small update, and show the result. Region selection updates the anatomy focus and task copy. Tool selection updates the active button. Stage progression updates the stepper, task, tip, and progress metric together.

The current score is intentionally a demo metric, not a clinical measurement. Its purpose is to show where real assessment feedback could appear. A credible training score would need validated criteria, calibration, and clinical educator review.

### 5. Why this is AR/VR inspired rather than real VR

This project is a desktop browser prototype. It does not read a headset, track hand/controller pose, detect a physical tooth, or measure real drilling. Its value is demonstrating the instructional flow, UI hierarchy, and interaction model. The video shows the concept in a headset/workstation context; this version makes the core flow easy to run and discuss without special equipment.

A practical next step for immersive hardware would be WebXR with a 3D scene engine. The SVG can be replaced by tooth meshes; region selection can use raycasting; controller input can map to the same `zone`, `tool`, and stage actions. Keep lesson state independent from rendering so the web demo and headset build can share the same training rules.

## Interview walkthrough

1. Start with the learner problem: students need safe repetition and immediate guidance before working on real patients.
2. Explain the interaction loop: inspect → assess → access → refine → review.
3. Show the separation of concerns: SVG anatomy, CSS presentation, JavaScript state and rules.
4. Demonstrate a correct sequence: mirror, then probe, then handpiece, advancing through the stages.
5. Explain the safety boundary and be clear that the metrics are illustrative.
6. Discuss scaling: real 3D meshes, WebXR, controller tracking, educator-authored lessons, persisted sessions, and validated assessment.

## Honest limitations and responsible scope

This is an educational interface prototype, not a dental treatment tool or validated simulator. It uses an illustrative tooth diagram and simplified scoring. Do not use it to guide patient care or claim clinical training validity.
