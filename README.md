# DentalSim 3D — interview prototype

This repository contains a local training dashboard prototype and a Unity source project for demonstrating a guided dental study workflow.

## Run the browser demo

Open [`dental-ar-vr-simulator/dashboard.html`](dental-ar-vr-simulator/dashboard.html) in a current desktop browser. It runs locally and does not need a server or CDN.

Demo login:

- Email: `student@dentalsim.demo`
- Password: `Smile2026!`

Use Mirror to inspect, Probe to assess the marked area, and Drill to complete simulated cleaning. Drag the tooth to orbit, use the wheel or plus/minus buttons to zoom, and use the cutaway control to view the study layers. The login is a client-side demo check, not production authentication.

## Unity project

Open [`DentalSim3D_Unity`](DentalSim3D_Unity) with Unity 2022.3 LTS. Use **DentalSim → Phase 2 → Create Dental Environment Scene**, then **DentalSim → Phase 3 → Add Selection, Camera & Instruments**. The sculpted training target is generated from mesh rings; the project does not need an imported tooth asset. See the [Unity setup notes](DentalSim3D_Unity/README.md) and [Phase 3 interaction notes](DentalSim3D_Unity/PHASE-3.md).

## Project map

- `dental-ar-vr-simulator/` — browser dashboard, training flow, and demo notes.
- `DentalSim3D_Unity/` — Unity project source, editor scene generators, and C# interaction code.
- `INTERVIEW-3D-EXPLANATION.md` — model, gesture, architecture, and interview walkthrough.

## Scope

This is an educational interview prototype. The browser “immersive” mode is a fullscreen layout, not headset VR. The Unity project has 3D geometry and desktop/touch camera gestures, but it does not yet include OpenXR, headset controller input, hand tracking, or AR camera passthrough. The anatomy and cleaning steps are illustrative and are not clinical guidance.
