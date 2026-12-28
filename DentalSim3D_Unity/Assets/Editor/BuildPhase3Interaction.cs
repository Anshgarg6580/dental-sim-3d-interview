using DentalSim.Dental;
using DentalSim.Interaction;
using DentalSim.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DentalSim.EditorTools
{
    /// <summary>Attaches mouse/camera/instrument interactions and builds the first HUD.</summary>
    public static class BuildPhase3Interaction
    {
        private const string ScenePath = "Assets/Scenes/DentalSim_Main.unity";
        private static readonly Color Navy = new Color(0.025f, 0.075f, 0.12f, 0.94f);
        private static readonly Color White = new Color(0.93f, 0.97f, 0.98f, 1f);
        private static readonly Color Cyan = new Color(0.21f, 0.91f, 0.98f, 1f);

        [MenuItem("DentalSim/Phase 3/Add Selection, Camera & Instruments")]
        public static void Build()
        {
            if (TMP_Settings.defaultFontAsset == null)
            {
                EditorUtility.DisplayDialog("TextMeshPro resources needed",
                    "In Unity, choose Window → TextMeshPro → Import TMP Essential Resources. Then run this menu again.", "OK");
                return;
            }

            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            GameObject modelObject = GameObject.Find("Lower Jaw - Training Model");
            Camera camera = Camera.main;
            if (modelObject == null || camera == null)
            {
                EditorUtility.DisplayDialog("Phase 2 scene not found",
                    "Create/open DentalSim_Main with the Phase 2 menu first. The setup needs the lower-jaw model and tagged main camera.", "OK");
                return;
            }
            if (GameObject.Find("DentalSim HUD") != null)
            {
                EditorUtility.DisplayDialog("Phase 3 already added", "The HUD exists, so no duplicate UI was created.", "OK");
                return;
            }

            Transform modelRoot = modelObject.transform;
            GameObject systems = GameObject.Find("Dental Systems") ?? new GameObject("Dental Systems");
            DentalModelController modelController = systems.GetComponent<DentalModelController>() ?? systems.AddComponent<DentalModelController>();
            InstrumentManager instrumentManager = systems.GetComponent<InstrumentManager>() ?? systems.AddComponent<InstrumentManager>();

            int toothCount = 0;
            foreach (Transform child in modelRoot)
            {
                bool target = child.name.StartsWith("Training Target - ");
                if (!target && !child.name.StartsWith("Tooth - ")) continue;
                ToothController tooth = child.GetComponent<ToothController>() ?? child.gameObject.AddComponent<ToothController>();
                Transform crown = child.Find("Crown");
                if (crown == null) continue;
                tooth.Configure(child.name, target, crown.GetComponent<Renderer>());
                toothCount++;
            }
            if (toothCount == 0)
            {
                EditorUtility.DisplayDialog("No teeth found", "The lower-jaw model has no expected Tooth - NN children. Recreate the Phase 2 scene first.", "OK");
                return;
            }

            GameObject hud = CreateHud();
            UIManager ui = hud.AddComponent<UIManager>();
            TMP_Text selectedLabel = CreateText(hud.transform, "Selected Tooth Label", "No tooth selected", 18, White,
                new Vector2(28, 63), new Vector2(450, 34));
            TMP_Text instrumentLabel = CreateText(hud.transform, "Selected Instrument Label", "Mirror · visual inspection", 14, Cyan,
                new Vector2(28, 100), new Vector2(450, 28));
            TMP_Text feedbackLabel = CreateText(hud.transform, "Interaction Feedback", "Click a tooth to inspect and select it.", 12,
                new Color(0.69f, 0.80f, 0.84f), new Vector2(28, 134), new Vector2(450, 40));
            ui.Configure(selectedLabel, instrumentLabel, feedbackLabel, instrumentManager);
            modelController.SetUIManager(ui);

            TMP_Text instrumentHeading = CreateText(hud.transform, "Instrument Heading", "SELECT INSTRUMENT", 10,
                new Color(0.58f, 0.72f, 0.77f), new Vector2(28, 188), new Vector2(250, 20));
            instrumentHeading.fontStyle = FontStyles.Bold;
            CreateInstrumentButton(hud.transform, instrumentManager, DentalInstrument.Mirror, "Mirror", new Vector2(28, 215));
            CreateInstrumentButton(hud.transform, instrumentManager, DentalInstrument.Probe, "Probe", new Vector2(175, 215));
            CreateInstrumentButton(hud.transform, instrumentManager, DentalInstrument.Drill, "Drill", new Vector2(322, 215));

            OrbitCameraController orbit = camera.GetComponent<OrbitCameraController>() ?? camera.gameObject.AddComponent<OrbitCameraController>();
            orbit.SetTarget(modelRoot);
            MouseRayInteractor rayInteractor = camera.GetComponent<MouseRayInteractor>() ?? camera.gameObject.AddComponent<MouseRayInteractor>();
            rayInteractor.Configure(camera, modelController);

            if (EventSystem.current == null)
            {
                GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorUtility.DisplayDialog("Phase 3 controls added",
                "Added click-to-select raycasts, mouse/touch orbit, wheel/pinch zoom, view reset gestures, instrument buttons, selected-state feedback, and a TextMeshPro HUD.", "OK");
        }

        private static GameObject CreateHud()
        {
            GameObject canvasObject = new GameObject("DentalSim HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.anchorMin = Vector2.zero;
            canvasRect.anchorMax = Vector2.one;
            canvasRect.offsetMin = Vector2.zero;
            canvasRect.offsetMax = Vector2.zero;

            GameObject panel = new GameObject("Training Console Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            SetTopLeftRect(rect, new Vector2(24f, 24f), new Vector2(510f, 285f), Vector2.zero, Vector2.zero);
            panel.GetComponent<Image>().color = Navy;
            return canvasObject;
        }

        private static TMP_Text CreateText(Transform canvas, string name, string value, float size, Color color,
            Vector2 topLeft, Vector2 dimensions)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvas, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            SetTopLeftRect(rect, topLeft, dimensions, Vector2.zero, Vector2.zero);
            TMP_Text text = go.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAlignmentOptions.Left;
            text.enableWordWrapping = true;
            return text;
        }

        private static void CreateInstrumentButton(Transform canvas, InstrumentManager manager, DentalInstrument instrument,
            string label, Vector2 topLeft)
        {
            GameObject go = new GameObject(label + " Instrument Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(canvas, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            SetTopLeftRect(rect, topLeft, new Vector2(137f, 43f), Vector2.zero, Vector2.zero);
            Image image = go.GetComponent<Image>();
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.10f, 0.36f, 0.44f);
            colors.pressedColor = new Color(0.04f, 0.43f, 0.52f);
            button.colors = colors;

            TMP_Text buttonText = CreateText(go.transform, label + " Button Text", label.ToUpperInvariant(), 12,
                Color.white, Vector2.zero, new Vector2(137f, 43f));
            buttonText.alignment = TextAlignmentOptions.Center;
            InstrumentButtonView view = go.AddComponent<InstrumentButtonView>();
            view.Configure(button, image, manager, instrument);
        }

        private static void SetTopLeftRect(RectTransform rect, Vector2 topLeft, Vector2 size, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
            rect.sizeDelta = size;
        }
    }
}






