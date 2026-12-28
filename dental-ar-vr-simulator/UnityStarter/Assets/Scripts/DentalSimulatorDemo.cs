using UnityEngine;

/// <summary>
/// Self-contained Unity vertical slice for a guided dental training lesson.
/// Attach this component to an empty GameObject in a new 3D scene and press Play.
/// All models are primitive placeholders; this is a UI/interaction prototype,
/// not a clinical model or validated simulator.
/// </summary>
public class DentalSimulatorDemo : MonoBehaviour
{
    private readonly string[] stageNames =
    {
        "01  Orientation & inspection",
        "02  Surface assessment",
        "03  Conservative access",
        "04  Cavity refinement",
        "05  Review & reflect"
    };

    private readonly string[] objectives =
    {
        "Inspect the molar anatomy. Select the mirror first.",
        "Map the lesion boundary. Select the probe.",
        "Simulate conservative access. Select the handpiece.",
        "Review the preparation and keep the pulpal area protected.",
        "Review the simulated session and reflect on the sequence."
    };

    private readonly string[] requiredTools = { "Mirror", "Probe", "Handpiece", "Mirror", "Mirror" };
    private readonly string[] toolNames = { "Mirror", "Probe", "Handpiece" };
    private readonly Color enamelColor = new Color(0.94f, 0.91f, 0.78f);
    private readonly Color dentinColor = new Color(0.82f, 0.63f, 0.39f);
    private readonly Color gumColor = new Color(0.68f, 0.30f, 0.32f);

    private int stage;
    private int correctActions;
    private string selectedTool = "Mirror";
    private string selectedRegion = "Occlusal";
    private string feedback = "Choose a region, then select the mirror to begin.";
    private Transform modelRoot;
    private Vector2 dragOrigin;
    private bool dragging;
    private float yaw = -18f;
    private float pitch = 8f;

    private void Start()
    {
        BuildDemoScene();
    }

    private void Update()
    {
        // Mouse drag rotates the model root. The same interaction can later be
        // replaced by a VR controller pose without changing lesson progression.
        if (Input.GetMouseButtonDown(0) && Input.mousePosition.x > Screen.width * 0.34f)
        {
            dragOrigin = Input.mousePosition;
            dragging = true;
        }
        if (Input.GetMouseButtonUp(0)) dragging = false;
        if (dragging && modelRoot != null)
        {
            Vector2 now = Input.mousePosition;
            Vector2 delta = now - dragOrigin;
            yaw += delta.x * 0.35f;
            pitch = Mathf.Clamp(pitch - delta.y * 0.2f, -25f, 25f);
            modelRoot.rotation = Quaternion.Euler(pitch, yaw, 0f);
            dragOrigin = now;
        }
    }

    private void BuildDemoScene()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
        }
        cam.transform.position = new Vector3(0f, 1.5f, -5.8f);
        cam.transform.LookAt(new Vector3(0f, 0.55f, 0f));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.88f, 0.93f, 0.90f);
        cam.fieldOfView = 42f;

        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Soft key light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
        }

        modelRoot = new GameObject("Training tooth model").transform;
        modelRoot.position = new Vector3(0.75f, 0.55f, 0f);
        CreatePart(PrimitiveType.Cylinder, "Gum base", new Vector3(0f, -0.54f, 0f), new Vector3(1.12f, 0.12f, 0.82f), gumColor);
        CreatePart(PrimitiveType.Sphere, "Enamel crown", new Vector3(0f, 0.18f, 0f), new Vector3(1.26f, 0.86f, 1.03f), enamelColor);
        CreatePart(PrimitiveType.Capsule, "Root A", new Vector3(-0.29f, -0.55f, 0f), new Vector3(0.38f, 0.82f, 0.42f), enamelColor);
        CreatePart(PrimitiveType.Capsule, "Root B", new Vector3(0.29f, -0.55f, 0f), new Vector3(0.38f, 0.82f, 0.42f), enamelColor);
        CreatePart(PrimitiveType.Sphere, "Dentin study layer", new Vector3(0f, 0.2f, -0.08f), new Vector3(0.91f, 0.60f, 0.76f), dentinColor);
        CreatePart(PrimitiveType.Sphere, "Pulp chamber", new Vector3(0f, 0.05f, -0.20f), new Vector3(0.40f, 0.28f, 0.32f), new Color(0.86f, 0.35f, 0.26f));
        CreatePart(PrimitiveType.Sphere, "Lesion marker", new Vector3(0.02f, 0.58f, -0.46f), new Vector3(0.30f, 0.10f, 0.22f), new Color(0.42f, 0.19f, 0.13f));
        CreatePart(PrimitiveType.Cube, "Study platform", new Vector3(0f, -1.14f, 0f), new Vector3(2.65f, 0.12f, 1.8f), new Color(0.25f, 0.42f, 0.39f));
    }

    private void CreatePart(PrimitiveType type, string objectName, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = objectName;
        part.transform.SetParent(modelRoot, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.material.color = color;
        renderer.material.SetFloat("_Glossiness", 0.28f);
    }

    private void OnGUI()
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.08f, 0.25f, 0.24f) } };
        GUIStyle bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, normal = { textColor = new Color(0.15f, 0.25f, 0.25f) } };
        GUIStyle smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true, normal = { textColor = new Color(0.28f, 0.39f, 0.38f) } };
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, fixedHeight = 32 };

        float panelWidth = Mathf.Clamp(Screen.width * 0.31f, 300f, 390f);
        GUILayout.BeginArea(new Rect(18, 18, panelWidth, Screen.height - 36), GUI.skin.box);
        GUILayout.Space(8);
        GUILayout.Label("DENTAL LAB  /  UNITY DEMO", smallStyle);
        GUILayout.Label("Operative dentistry", titleStyle);
        GUILayout.Label("Guided practice · Module 01", smallStyle);
        GUILayout.Space(14);
        GUILayout.Label(stageNames[stage], titleStyle);
        GUILayout.Label(objectives[stage], bodyStyle);
        GUILayout.Space(8);
        GUILayout.Label("TOOTH REGION", smallStyle);
        GUILayout.BeginHorizontal();
        DrawRegionButton("Occlusal", buttonStyle);
        DrawRegionButton("Buccal", buttonStyle);
        DrawRegionButton("Pulpal", buttonStyle);
        GUILayout.EndHorizontal();
        GUILayout.Space(8);
        GUILayout.Label("INSTRUMENT", smallStyle);
        GUILayout.BeginHorizontal();
        foreach (string tool in toolNames)
        {
            GUI.enabled = true;
            if (GUILayout.Button((selectedTool == tool ? "● " : "○ ") + tool, buttonStyle)) selectedTool = tool;
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        GUILayout.Label("COACH", smallStyle);
        GUILayout.Label("Keep the pulpal area protected. This sample models lesson flow; it does not model real drilling or clinical accuracy.", bodyStyle);
        GUILayout.Space(9);
        GUI.backgroundColor = new Color(0.10f, 0.49f, 0.43f);
        if (GUILayout.Button(stage == 4 ? "Complete & reset lesson" : "Apply selected action  →", buttonStyle)) ApplyAction();
        GUI.backgroundColor = Color.white;
        GUILayout.Space(5);
        GUILayout.Label(feedback, smallStyle);
        GUILayout.Space(8);
        GUILayout.Label("Progress: " + stage + " / 5     Correct choices: " + correctActions, smallStyle);
        GUILayout.Label("Drag in the model area to rotate the study view.", smallStyle);
        GUILayout.EndArea();
    }

    private void DrawRegionButton(string region, GUIStyle style)
    {
        GUI.backgroundColor = selectedRegion == region ? new Color(0.77f, 0.91f, 0.83f) : Color.white;
        if (GUILayout.Button(region, style)) selectedRegion = region;
        GUI.backgroundColor = Color.white;
    }

    private void ApplyAction()
    {
        if (selectedTool != requiredTools[stage])
        {
            feedback = "Try " + requiredTools[stage] + " for this step. The lesson is checking instrument sequence.";
            return;
        }

        correctActions++;
        feedback = "Correct choice. " + selectedTool + " selected for " + selectedRegion.ToLower() + " region.";
        if (stage < stageNames.Length - 1)
        {
            stage++;
            if (stage == 1) selectedTool = "Probe";
            if (stage == 2) selectedTool = "Handpiece";
        }
        else
        {
            stage = 0;
            correctActions = 0;
            selectedTool = "Mirror";
            selectedRegion = "Occlusal";
            feedback = "Lesson reset. Ready for another guided practice run.";
        }
    }
}
