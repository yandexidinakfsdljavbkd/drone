using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SimulationCourse.Editor
{
    public static class DroneGatesSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/DroneGates.unity";
        private const string DroneModelPath = "Assets/Realistic Drone/drone/3dModel/droneModel.fbx";
        private const float DroneWidth = 0.8f;
        private const float FirstGateZ = 10f;
        private const float GateStep = 15f;
        private static readonly float[] GateHeights = { 2.5f, 4f, 3f, 5f, 3.5f, 4.5f };

        [MenuItem("Tools/Build Drone Gates Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(200f, 1f, 200f);

            Rigidbody drone = CreateDrone();

            Gate[] gates = new Gate[GateHeights.Length];
            for (int i = 0; i < gates.Length; i++)
            {
                gates[i] = CreateGate($"Frame{i + 1}", new Vector3(0f, GateHeights[i], FirstGateZ + i * GateStep));
            }

            GateCourse course = new GameObject("GateCourse").AddComponent<GateCourse>();
            SerializedObject courseData = new SerializedObject(course);
            courseData.FindProperty("_vehicle").objectReferenceValue = drone;
            SetArray(courseData.FindProperty("_gates"), gates);
            courseData.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject hudData = new SerializedObject(drone.gameObject.AddComponent<DroneHud>());
            hudData.FindProperty("course").objectReferenceValue = course;
            hudData.ApplyModifiedPropertiesWithoutUndo();

            Camera camera = Object.FindAnyObjectByType<Camera>();
            SerializedObject cameraData = new SerializedObject(camera.gameObject.AddComponent<FollowCamera>());
            cameraData.FindProperty("target").objectReferenceValue = drone.transform;
            cameraData.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static Rigidbody CreateDrone()
        {
            GameObject drone = new GameObject("Drone");
            drone.transform.position = new Vector3(0f, 2f, 0f);

            Rigidbody body = drone.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.linearDamping = 1f;
            body.angularDamping = 1f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;

            drone.AddComponent<DroneLift>();
            drone.AddComponent<DroneManualAttitude>();
            drone.AddComponent<DroneAutoLevel>();

            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(DroneModelPath);
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(asset, drone.transform);
            Bounds bounds = GetBounds(model);
            model.transform.localScale *= DroneWidth / Mathf.Max(bounds.size.x, bounds.size.z);
            bounds = GetBounds(model);

            BoxCollider collider = drone.AddComponent<BoxCollider>();
            collider.center = bounds.center - drone.transform.position;
            collider.size = bounds.size;

            return body;
        }

        private static Bounds GetBounds(GameObject model)
        {
            Renderer[] parts = model.GetComponentsInChildren<Renderer>();
            Bounds bounds = parts[0].bounds;
            foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
            return bounds;
        }

        private static Gate CreateGate(string name, Vector3 position)
        {
            GameObject root = new GameObject(name);
            root.transform.position = position;

            Renderer[] bars =
            {
                CreateBar("Top", root.transform, new Vector3(0f, 2.125f, 0f), new Vector3(5.5f, 0.25f, 0.25f)),
                CreateBar("Bottom", root.transform, new Vector3(0f, -2.125f, 0f), new Vector3(5.5f, 0.25f, 0.25f)),
                CreateBar("Left", root.transform, new Vector3(-2.625f, 0f, 0f), new Vector3(0.25f, 4f, 0.25f)),
                CreateBar("Right", root.transform, new Vector3(2.625f, 0f, 0f), new Vector3(0.25f, 4f, 0.25f)),
            };

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(5f, 4f, 0.5f);

            Gate gate = root.AddComponent<Gate>();
            SerializedObject gateData = new SerializedObject(gate);
            SetArray(gateData.FindProperty("_frame"), bars);
            gateData.ApplyModifiedPropertiesWithoutUndo();
            return gate;
        }

        private static Renderer CreateBar(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = name;
            bar.transform.SetParent(parent, false);
            bar.transform.localPosition = position;
            bar.transform.localScale = scale;
            return bar.GetComponent<Renderer>();
        }

        private static void SetArray(SerializedProperty property, Object[] values)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }
    }
}
