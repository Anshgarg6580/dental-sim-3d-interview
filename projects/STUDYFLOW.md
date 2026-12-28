# StudyFlow

A responsive study task planner built as a dependency-free HTML, CSS, and JavaScript demo.

## Features

- Add tasks with a course, due date, and priority.
- Mark work complete, remove tasks, and filter the list.
- See open, completed, and overall progress counts update immediately.
- Keep data in browser `localStorage` on the current device.

## Run

Open [`../docs/studyflow/index.html`](../docs/studyflow/index.html) in a modern browser. No install step or server is required.

## Implementation notes

The app keeps task records in one array and redraws the visible list after each change. Event delegation handles checkbox and delete actions. The UI escapes task text before rendering it as HTML. Browser storage is local to the current browser and is not an account or cloud-sync feature.
