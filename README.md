# Ansh Garg · Software Developer Portfolio

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2022.3-black?logo=unity" alt="Unity 2022.3" />
  <img src="https://img.shields.io/badge/C%23-Interactive%20simulations-512BD4?logo=csharp" alt="C sharp" />
  <img src="https://img.shields.io/badge/JavaScript-Vanilla-F7DF1E?logo=javascript&logoColor=111" alt="Vanilla JavaScript" />
  <img src="https://img.shields.io/badge/Status-Learning%20projects-159D8A" alt="Learning projects" />
</p>

Hi, I’m Ansh, a fresher building interactive software prototypes with Unity, C#, JavaScript, HTML, and CSS. This repository collects small projects that demonstrate practical UI, state, interaction, and 3D modeling work.

## Projects

| Project | What it demonstrates | Try it |
|---|---|---|
| **DentalSim 3D** | Guided dental study flow, interactive procedural molar, instrument steps, cutaway view, and local demo progress | [Live demo](https://anshgarg6580.github.io/dental-sim-3d-interview/) · [Source](dental-ar-vr-simulator/) |
| **StudyFlow** | Task CRUD, filters, progress summary, and browser storage | [Live demo](https://anshgarg6580.github.io/dental-sim-3d-interview/studyflow/) · [Project notes](projects/STUDYFLOW.md) |
| **Budget Board** | Expense entry, category totals, date filters, and CSV export | [Live demo](https://anshgarg6580.github.io/dental-sim-3d-interview/budget-board/) · [Project notes](projects/BUDGET-BOARD.md) |

## DentalSim 3D demo access

- Email: `student@dentalsim.demo`
- Password: `Smile2026!`

This is a client-side demonstration login. It is not real user authentication and must not be used to protect private data. The model and training interactions are illustrative and are not clinical guidance. “Immersive view” is a fullscreen desktop layout; headset VR and AR passthrough are not implemented.

## Run locally

Open `dental-ar-vr-simulator/dashboard.html` in a current desktop browser. It is self-contained and works from a local file. The StudyFlow and Budget Board pages are also standalone HTML files in `docs/` and need no package install.

For the Unity source, open `DentalSim3D_Unity/` with Unity 2022.3 LTS and follow its [setup notes](DentalSim3D_Unity/README.md). The procedural training model is generated in C#; it does not require an imported tooth asset.

## Repository map

```text
DentalSim3D_Unity/             Unity scene generators and interaction scripts
dental-ar-vr-simulator/        DentalSim browser prototype and interview notes
docs/                          GitHub Pages entry point and browser demos
projects/                      Feature notes for the portfolio demos
INTERVIEW-3D-EXPLANATION.md    Architecture and interview walkthrough
```

## Learning focus

- Build UI flows and keep state changes understandable.
- Separate interaction input, model state, and visual feedback.
- Make small browser prototypes usable with mouse, touch, and keyboard.
- Document what a prototype can and cannot demonstrate.

Feedback and beginner-friendly suggestions are welcome.
