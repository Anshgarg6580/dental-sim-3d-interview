# DentalSim 3D — Login, dashboard, and tooth practice

## Demo sign-in

- Email: `student@dentalsim.demo`
- Password: `Smile2026!`

The fields are prefilled. These credentials are only for this local prototype. The check is in the page's JavaScript, so it is **not secure real-world authentication**. Nothing is sent to a server, and you must not reuse this password anywhere else.

## Open the demo

Open `dashboard.html` in a modern browser. It needs no build step, external package, server, or internet connection.

## Demo flow

1. Sign in and show the learner dashboard.
2. Select **Start training**.
3. Keep Mirror selected and click the tooth; confirm inspection.
4. The app switches to Probe. Click the highlighted lesion; confirm assessment.
5. The app switches to Drill. Click the lesion until simulated cleaning reaches 100%; confirm to review.
6. Show the score and completion time, then return to the dashboard. Session progress is stored locally in the browser.

Drag the tooth to rotate it. Use `+` / `−` for zoom and **Immersive view** for a fullscreen desktop layout. It uses mouse input and an illustrative SVG tooth; it does not connect to AR/VR hardware, a camera, controllers, or hand tracking. Cleaning and scoring are simulated and are not clinical guidance.
