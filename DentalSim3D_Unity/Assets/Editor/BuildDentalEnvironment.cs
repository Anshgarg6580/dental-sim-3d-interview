using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DentalSim.EditorTools
{
    /// <summary>
    /// Generates the Phase 2 dental study scene using built-in primitives.
    /// It refuses to replace an existing scene so learner edits remain safe.
    /// </summary>
    public static class BuildDentalEnvironment
    {
        private const string ScenePath = "Assets/Scenes/DentalSim_Main.unity";
        private const string MaterialFolder = "Assets/Materials";
        private static Transform modelRoot;

        [MenuItem("DentalSim/Phase 2/Create Dental Environment Scene")]
        public static void CreateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorUtility.DisplayDialog("DentalSim scene already exists",
                    "The scene was not replaced. To keep your work safe, create a copy or remove the scene yourself before generating again.", "OK");
                return;
            }

            EnsureFolder("Assets/Materials");
            Material enamel = GetOrCreateMaterial("Enamel.mat", new Color(0.93f, 0.89f, 0.74f), 0.38f);
            Material gum = GetOrCreateMaterial("Gingiva.mat", new Color(0.52f, 0.20f, 0.25f), 0.18f);
            Material jaw = GetOrCreateMaterial("JawBase.mat", new Color(0.82f, 0.70f, 0.50f), 0.12f);
            Material console = GetOrCreateMaterial("LabSurface.mat", new Color(0.06f, 0.13f, 0.20f), 0.22f);
            Material accent = GetOrCreateMaterial("TrainingAccent.mat", new Color(0.06f, 0.72f, 0.88f), 0.42f);
            Material lesion = GetOrCreateMaterial("StudyLesion.mat", new Color(0.28f, 0.10f, 0.08f), 0.05f);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Scene.name is read-only; SaveScene assigns the name from ScenePath.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.51f, 0.59f, 0.66f);
            RenderSettings.fog = false;

            BuildLighting();
            BuildLabStage(console, accent);
            BuildLowerJaw(enamel, gum, jaw, accent, lesion);
            BuildCamera();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("DentalSim environment created",
                "Created DentalSim_Main with a procedural lower jaw, 14 individually collidable teeth, a highlighted training molar, a lab platform, camera, and lights.", "Open scene");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        }

        private static void BuildLighting()
        {
            GameObject key = new GameObject("Key Light - Softbox");
            key.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            Light keyLight = key.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.intensity = 1.15f;
            keyLight.color = new Color(0.83f, 0.91f, 1f);
            keyLight.shadows = LightShadows.Soft;

            GameObject fill = new GameObject("Fill Light");
            fill.transform.position = new Vector3(-3f, 2.8f, -2.5f);
            Light fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.range = 9f;
            fillLight.intensity = 2f;
            fillLight.color = new Color(0.40f, 0.77f, 0.92f);
        }

        private static void BuildLabStage(Material surface, Material accent)
        {
            GameObject floor = CreatePrimitive("Lab Floor", PrimitiveType.Cube,
                new Vector3(0f, -0.20f, 0f), new Vector3(12f, 0.25f, 10f), surface);
            floor.isStatic = true;

            GameObject plinth = CreatePrimitive("Dental Model Plinth", PrimitiveType.Cylinder,
                new Vector3(0f, 0.08f, 0f), new Vector3(3.7f, 0.18f, 2.9f), accent);
            plinth.transform.localScale = new Vector3(3.7f, 0.18f, 2.9f);
            GameObject top = CreatePrimitive("Plinth Top", PrimitiveType.Cylinder,
                new Vector3(0f, 0.20f, 0f), new Vector3(3.55f, 0.08f, 2.75f), surface);
            top.transform.localScale = new Vector3(3.55f, 0.08f, 2.75f);

            GameObject backPanel = CreatePrimitive("Backdrop Panel", PrimitiveType.Cube,
                new Vector3(0f, 2.0f, 3.4f), new Vector3(11f, 4.2f, 0.18f), surface);
            backPanel.isStatic = true;
            CreatePrimitive("Cyan Wall Accent", PrimitiveType.Cube,
                new Vector3(0f, 3.98f, 3.28f), new Vector3(11f, 0.08f, 0.08f), accent);
        }

        private static void BuildLowerJaw(Material enamel, Material gum, Material jaw, Material accent, Material lesion)
        {
            GameObject root = new GameObject("Lower Jaw - Training Model");
            root.transform.position = new Vector3(0f, 0.72f, 0f);
            modelRoot = root.transform;

            // Ellipsoid base gives the model a clear lower-jaw silhouette.
            GameObject jawBase = CreatePrimitive("Mandible Placeholder", PrimitiveType.Sphere,
                new Vector3(0f, -0.20f, 0.13f), new Vector3(3.05f, 0.43f, 2.12f), jaw, root.transform);
            jawBase.name = "Mandible Placeholder - educational geometry";

            // A U-shaped chain of small gum segments follows the same curve as the teeth.
            for (int i = 0; i < 15; i++)
            {
                float angle = Mathf.Lerp(200f, 340f, i / 14f) * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Cos(angle) * 1.42f, 0.10f, Mathf.Sin(angle) * 1.42f);
                GameObject segment = CreatePrimitive("Gingiva Segment " + (i + 1).ToString("00"), PrimitiveType.Sphere,
                    p, new Vector3(0.53f, 0.34f, 0.48f), gum, root.transform);
                segment.GetComponent<Collider>().enabled = false;
            }

            const int toothCount = 14;
            for (int i = 0; i < toothCount; i++)
            {
                float t = i / (float)(toothCount - 1);
                float angle = Mathf.Lerp(200f, 340f, t) * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 1.42f, 0.31f, Mathf.Sin(angle) * 1.42f);
                bool isTarget = i == 3;
                GameObject tooth = new GameObject((isTarget ? "Training Target - " : "Tooth - ") + (i + 1).ToString("00"));
                tooth.transform.SetParent(root.transform, false);
                tooth.transform.localPosition = position;
                tooth.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg + 270f, 0f);

                float scale = (i < 2 || i > toothCount - 3) ? 0.86f : 1f;
                GameObject crown;
                if (isTarget)
                {
                    crown = CreateLoftPart("Crown", tooth.transform, accent, CreateCrownRings());
                    CreateLoftPart("Root A - tapered", tooth.transform, enamel, CreateRootRings(-1f));
                    CreateLoftPart("Root B - tapered", tooth.transform, enamel, CreateRootRings(1f));
                }
                else
                {
                    crown = CreatePrimitive("Crown", PrimitiveType.Sphere,
                        new Vector3(0f, 0.10f, 0f), new Vector3(0.38f * scale, 0.39f * scale, 0.35f * scale), enamel, tooth.transform);
                    CreatePrimitive("Root A", PrimitiveType.Capsule,
                        new Vector3(-0.10f * scale, -0.23f * scale, 0f), new Vector3(0.14f * scale, 0.33f * scale, 0.16f * scale), enamel, tooth.transform);
                    CreatePrimitive("Root B", PrimitiveType.Capsule,
                        new Vector3(0.10f * scale, -0.23f * scale, 0f), new Vector3(0.14f * scale, 0.33f * scale, 0.16f * scale), enamel, tooth.transform);
                }
                Collider crownCollider = crown.GetComponent<Collider>();
                if (crownCollider != null) crownCollider.isTrigger = false;

                if (isTarget)
                {
                    crown.GetComponent<Renderer>().material = accent;
                    crown.GetComponent<Renderer>().material.color = new Color(0.34f, 0.89f, 0.94f);
                    AddTargetRing(tooth.transform, accent);
                    CreatePrimitive("Lesion Study Marker", PrimitiveType.Sphere,
                        new Vector3(0.02f, 0.57f, -0.05f), new Vector3(0.14f, 0.035f, 0.12f), lesion, tooth.transform);
                }
            }
        }

        private struct MeshRing
        {
            public float y;
            public float rx;
            public float rz;
            public float cx;
            public float cz;
            public float wave;
            public float lobes;

            public MeshRing(float y, float rx, float rz, float cx = 0f, float cz = 0f, float wave = 0f, float lobes = 0f)
            {
                this.y = y;
                this.rx = rx;
                this.rz = rz;
                this.cx = cx;
                this.cz = cz;
                this.wave = wave;
                this.lobes = lobes;
            }
        }

        private static MeshRing[] CreateCrownRings()
        {
            return new[]
            {
                new MeshRing(-0.03f, 0.27f, 0.24f),
                new MeshRing(0.05f, 0.34f, 0.30f),
                new MeshRing(0.25f, 0.38f, 0.34f),
                new MeshRing(0.43f, 0.35f, 0.31f, wave: 0.015f, lobes: 0.04f),
                new MeshRing(0.53f, 0.28f, 0.25f, wave: 0.09f, lobes: 0.08f)
            };
        }

        private static MeshRing[] CreateRootRings(float side)
        {
            return new[]
            {
                new MeshRing(-0.57f, 0.018f, 0.018f, side * 0.25f),
                new MeshRing(-0.43f, 0.085f, 0.075f, side * 0.23f),
                new MeshRing(-0.18f, 0.13f, 0.12f, side * 0.17f),
                new MeshRing(0.05f, 0.17f, 0.15f, side * 0.10f),
                new MeshRing(0.15f, 0.17f, 0.15f, side * 0.06f)
            };
        }

        private static GameObject CreateLoftPart(string partName, Transform parent, Material material, MeshRing[] rings)
        {
            const int segments = 48;
            Vector3[] vertices = new Vector3[rings.Length * segments + 2];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[(rings.Length - 1) * segments * 6 + segments * 6];
            for (int r = 0; r < rings.Length; r++)
            {
                MeshRing ring = rings[r];
                for (int i = 0; i < segments; i++)
                {
                    float angle = i / (float)segments * Mathf.PI * 2f;
                    float lobe = 1f + ring.lobes * Mathf.Cos(angle * 4f);
                    int index = r * segments + i;
                    vertices[index] = new Vector3(
                        ring.cx + Mathf.Sin(angle) * ring.rx * lobe,
                        ring.y + ring.wave * Mathf.Cos(angle * 4f),
                        ring.cz + Mathf.Cos(angle) * ring.rz * lobe);
                    uv[index] = new Vector2(i / (float)segments, r / (float)(rings.Length - 1));
                }
            }

            int bottomCenter = rings.Length * segments;
            int topCenter = bottomCenter + 1;
            vertices[bottomCenter] = new Vector3(rings[0].cx, rings[0].y, rings[0].cz);
            MeshRing topRing = rings[rings.Length - 1];
            vertices[topCenter] = new Vector3(topRing.cx, topRing.y, topRing.cz);
            int t = 0;
            for (int r = 0; r < rings.Length - 1; r++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int a = r * segments + i;
                    int b = r * segments + (i + 1) % segments;
                    int c = (r + 1) * segments + (i + 1) % segments;
                    int d = (r + 1) * segments + i;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                    triangles[t++] = a; triangles[t++] = c; triangles[t++] = d;
                }
            }
            int topOffset = (rings.Length - 1) * segments;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                triangles[t++] = bottomCenter; triangles[t++] = next; triangles[t++] = i;
                triangles[t++] = topCenter; triangles[t++] = topOffset + i; triangles[t++] = topOffset + next;
            }

            Mesh mesh = new Mesh { name = partName + " procedural mesh" };
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            GameObject part = new GameObject(partName);
            part.transform.SetParent(parent, false);
            MeshFilter filter = part.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            MeshCollider collider = part.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            return part;
        }

        private static void AddTargetRing(Transform tooth, Material accent)
        {
            GameObject ringObject = new GameObject("Target Ring - visual guide");
            ringObject.transform.SetParent(tooth, false);
            LineRenderer ring = ringObject.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 48;
            ring.startWidth = 0.025f;
            ring.endWidth = 0.025f;
            ring.material = accent;
            ring.startColor = new Color(0.17f, 0.95f, 1f);
            ring.endColor = new Color(0.17f, 0.95f, 1f);
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = (i / (float)ring.positionCount) * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * 0.29f, 0.52f, Mathf.Sin(angle) * 0.27f));
            }
        }

        private static void BuildCamera()
        {
            GameObject cameraObject = new GameObject("Dental Training Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.035f, 0.075f, 0.11f);
            camera.fieldOfView = 43f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            cameraObject.transform.position = new Vector3(0f, 4.6f, -7.4f);
            cameraObject.transform.LookAt(new Vector3(0f, 0.8f, -0.1f));
        }

        private static GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material, Transform parent = null)
        {
            GameObject instance = GameObject.CreatePrimitive(type);
            instance.name = objectName;
            if (parent != null) instance.transform.SetParent(parent, false);
            instance.transform.localPosition = position;
            instance.transform.localScale = scale;
            Renderer renderer = instance.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            return instance;
        }

        private static Material GetOrCreateMaterial(string fileName, Color color, float smoothness)
        {
            string path = MaterialFolder + "/" + fileName;
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Diffuse");
            Material material = new Material(shader) { name = Path.GetFileNameWithoutExtension(fileName) };
            material.color = color;
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (color.maxColorComponent > 0.65f && fileName == "TrainingAccent.mat")
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 0.35f);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", Path.GetFileName(path));
        }
    }
}
