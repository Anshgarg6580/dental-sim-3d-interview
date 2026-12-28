# Interview roadmap — Oxygen To Innovation / Software Developer

## What the screenshots say

- Role: Software Developer, fresher, Oxygen To Innovation, Noida. Listing shows ₹2.4–3.6 lakh/year, no experience required, immediate start.
- Interview message: face-to-face interview on 27 December 2026 at 9:00 AM at B-129, Sector 6, Noida 201301. It explicitly warns that maps may show C-54; the message says **not C-54**. It names Sector 15 Noida as the closest metro station.
- Case study: create a sample Dental Simulator module using ChatGPT, Codex, or DeepSeek, built in Unity. Reference link and the YouTube demo show the dental simulator concept.
- Work expectations in the message: Monday–Saturday, 9 AM–6 PM, office-based with no work from home; it says hours may extend for project needs and describes very limited holidays. Ask the interviewer to clarify the written employment policy, weekly off, overtime/compensation, probation, and exact salary/in-hand amount before accepting.

The messages are employer-provided information. Treat them as the interview brief; verify the date/address and work terms directly with the employer if anything is unclear. Do not claim that the browser prototype is the Unity deliverable.

## Tonight: prepare a narrow, explainable demo

### 1. Choose your truthful demo scope

Use the Unity starter in this folder if Unity is installed and you can run it. It is a small vertical slice: a generated placeholder tooth, five instructional states, correct-tool checks, feedback, and mouse rotation. If Unity is not installed or the project does not run, do not call the browser demo a Unity application. Present the browser prototype as the interaction mockup and explain that you have a Unity C# implementation plan; ask whether you can walk them through the code. Do not pretend to have headset tracking or a real dental model.

### 2. Practice a 90-second opening

> “I understood the brief as a Unity sample module for dental skills training. I focused on a small vertical slice rather than a broad unfinished simulator: the learner inspects the molar, assesses a region, selects an instrument, receives sequence feedback, and reviews progress. I kept lesson state separate from scene construction so the model can later be replaced with authored tooth meshes and XR input. The current model and metrics are illustrative, not clinically validated.”

### 3. Rehearse a 3-minute demo

1. **Orient (20 sec):** point out the model, lesson stage, objective, and instrument controls.
2. **Show feedback (30 sec):** pick the wrong instrument and apply. Explain why the stage does not advance.
3. **Run the sequence (60 sec):** Mirror → Probe → Handpiece → Mirror → Mirror; narrate each stage. Rotate the study model with a mouse drag.
4. **Explain code (45 sec):** `Start` creates the scene; `CreatePart` is a reusable builder; `stage` and `requiredTools` implement the lesson rules; `ApplyAction` validates transitions; `Update` handles rotation.
5. **State next steps (25 sec):** replace primitive shapes with educator-reviewed meshes, use a proper Canvas, then add target-headset XR input and validated assessment.

### 4. Know the likely technical questions

- **Why Unity?** It is the explicit case-study requirement and supports interactive 3D and XR workflows.
- **Why primitives?** They keep the vertical slice self-contained and let the interviewer focus on lesson flow. They are placeholders, not anatomical geometry.
- **How would you add VR?** Confirm headset and Unity version; use the appropriate XR plugin/Interaction Toolkit; map a controller ray or hand pointer to selectable tooth regions; keep lesson rules independent from device input.
- **How would you score performance?** Define measurable criteria with dental educators (sequence, target region, depth/force, time); instrument the simulation; validate thresholds. Do not treat this prototype's count as clinical accuracy.
- **How would you structure production code?** Separate lesson data/state, input, tooth view, feedback, and session recording; use ScriptableObjects for lesson content; add save/resume and tests after requirements settle.
- **How did AI help?** Say exactly what you used, what you changed, and how you verified behavior. Be ready to explain the code line-by-line. Never claim AI-generated work you cannot explain.

## Interview day checklist

- Confirm attendance with the recruiter if you have not already. The message asks for confirmation, but no reply has been sent as part of this prep.
- Reconfirm the appointment time, **B-129, Sector 6**, and commute. Do not route to C-54 based on Maps; use the address and Sec 15 metro detail from the message. Leave a commute buffer.
- Take a charged laptop, charger, mouse, and a copy of the project source. Bring a short printed or offline copy of the README. If relying on Unity, open the project and enter Play mode before leaving; do not depend on internet, Unity package downloads, or a headset.
- Prepare a 30-second self-introduction: name, education/current status, one relevant project, what you personally implemented, and why this role interests you. Keep personal claims accurate.
- Demo on your laptop, not by signing into an interviewer’s machine or installing unknown software. If the screen resolution differs, use the simple layout and explain controls.
- If a part fails: calmly show the source, state the blocker, describe expected behavior, and propose the next debugging step. Do not hide it or invent a successful run.

## Questions to ask them

1. “Which headset and Unity version are used, and is the target standalone VR, PC VR, or AR?”
2. “Will the role focus on Unity/C#, 3D/XR interaction, backend/LMS work, or a mix?”
3. “Who supplies and reviews the dental models and clinical lesson content?”
4. “What are the probation period, exact monthly gross/in-hand salary, and salary review terms?”
5. “The message says six days onsite and possible extended hours. What is the weekly off and how are extra hours handled?”
6. “Can you share the written leave/holiday policy and any employment agreement before I make a decision?”

## After the interview

Send a brief thank-you if you have a contact channel, and note what they asked. Before accepting, compare the written offer against the schedule, leave, pay, probation, notice period, and role responsibilities you discussed. Ask for unclear terms in writing.
