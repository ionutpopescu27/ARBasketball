using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using TMPro;
using Unity.XR.CoreUtils;

namespace WallShot.Editor
{
    static class BasketballSetup
    {
        const string ScenePath = "Assets/Basketball/Scenes/BasketballAR.unity";
        const string PrefabPath = "Assets/Basketball/Prefabs/WallHoop.prefab";
        const string WhitePath = "Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/DemoAssets/Materials/Lit White.mat";

        [MenuItem("Tools/AR Basketball/Setup Prototype")]
        static void Setup()
        {
            var scene = SceneManager.GetActiveScene();
            if (Application.isPlaying || scene.path != ScenePath)
            {
                Debug.LogError("Exit Play mode and open " + ScenePath + " before setup.");
                return;
            }
            var roots = scene.GetRootGameObjects();
            int eventSystems = roots.SelectMany(r => r.GetComponentsInChildren<EventSystem>(false)).Count();
            if (eventSystems != 1 || !TMP_Settings.defaultFontAsset)
            {
                Debug.LogError("Setup requires exactly one active EventSystem and an installed TMP default font.");
                return;
            }
            var planeManagers = roots.SelectMany(r => r.GetComponentsInChildren<ARPlaneManager>(true)).ToArray();
            int sessions = roots.SelectMany(r => r.GetComponentsInChildren<ARSession>(true)).Count();
            int origins = roots.SelectMany(r => r.GetComponentsInChildren<XROrigin>(true)).Count();
            if (planeManagers.Length != 1 || sessions != 1 || origins != 1 ||
                roots.Count(r => r.name == "Basketball UI") > 1)
            {
                Debug.LogError("Expected one AR Session, XR Origin and plane manager, and at most one Basketball UI root.");
                return;
            }
            var planes = planeManagers[0];
            var camera = planes ? planes.GetComponentInChildren<Camera>() : null;
            if (!planes || !camera || !planes.planePrefab || !planes.GetComponent<ARRaycastManager>() ||
                !roots.Any(r => r.GetComponentInChildren<ARSession>(true)))
            {
                Debug.LogError("Expected the template AR Session, rig camera, plane prefab and raycast manager.");
                return;
            }
            var prefab = GetHoop();
            ConfigureScoringPrefab();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Set up AR basketball");
            if (!planes.GetComponent<ARAnchorManager>()) Undo.AddComponent<ARAnchorManager>(planes.gameObject);
            if (!planes.TryGetComponent<HoopPlacement>(out var placement))
                placement = Undo.AddComponent<HoopPlacement>(planes.gameObject);
            var fields = new SerializedObject(placement);
            fields.FindProperty("hoopPrefab").objectReferenceValue = prefab;
            fields.FindProperty("arCamera").objectReferenceValue = camera;
            fields.ApplyModifiedProperties();
            if (!planes.TryGetComponent<BallController>(out var controller))
                controller = Undo.AddComponent<BallController>(planes.gameObject);
            var ballFields = new SerializedObject(controller);
            ballFields.FindProperty("placement").objectReferenceValue = placement;
            ballFields.FindProperty("arCamera").objectReferenceValue = camera;
            ballFields.FindProperty("ballPrefab").objectReferenceValue = GetBall();
            ballFields.ApplyModifiedProperties();
            fields.Update();
            fields.FindProperty("ballController").objectReferenceValue = controller;
            fields.ApplyModifiedProperties();
            if (!planes.TryGetComponent<GameManager>(out var manager))
                manager = Undo.AddComponent<GameManager>(planes.gameObject);
            var managerFields = new SerializedObject(manager);
            managerFields.FindProperty("placement").objectReferenceValue = placement;
            managerFields.FindProperty("ballController").objectReferenceValue = controller;
            managerFields.ApplyModifiedProperties();
            ballFields.Update();
            ballFields.FindProperty("gameManager").objectReferenceValue = manager;
            ballFields.ApplyModifiedProperties();
            BasketballUISetup.Configure(scene, manager, placement);
            Undo.RecordObject(planes, "Request vertical planes");
            planes.requestedDetectionMode = PlaneDetectionMode.Vertical;
            PrefabUtility.RecordPrefabInstancePropertyModifications(planes);
            foreach (var t in roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)))
            {
                if ((t.name == "UI" && t.parent == null) || t.name == "Object Spawner" ||
                    t.name == "Screen Space Ray Interactor")
                {
                    Undo.RecordObject(t.gameObject, "Disable template interaction");
                    t.gameObject.SetActive(false);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);
                }
            }
            Undo.CollapseUndoOperations(group);
            // Put gameplay first while retaining the template scene for reference.
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }
                .Concat(EditorBuildSettings.scenes.Where(s => s.path != ScenePath)
                    .Select(s => new EditorBuildSettingsScene(s.path,
                        s.path != "Assets/Scenes/SampleScene.unity" && s.enabled))).ToArray();
            EditorSceneManager.MarkSceneDirty(scene);
            if (EditorSceneManager.SaveScene(scene)) Debug.Log("BasketballAR saved. Press Play to scan a wall.");
        }

        static Basketball GetBall()
        {
            const string path = "Assets/Basketball/Prefabs/Basketball.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing)
            {
                if (!existing.GetComponent<Basketball>())
                    throw new InvalidOperationException("Existing Basketball prefab needs a Basketball component.");
                return existing.GetComponent<Basketball>();
            }
            const string materialPath = "Assets/Basketball/Materials/BallBounce.physicMaterial";
            var bounce = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(materialPath);
            if (!bounce)
            {
                bounce = new PhysicsMaterial("BallBounce") { bounciness = .55f,
                    dynamicFriction = .5f, staticFriction = .5f,
                    bounceCombine = PhysicsMaterialCombine.Average };
                AssetDatabase.CreateAsset(bounce, materialPath);
            }
            var root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            try
            {
                root.name = "Basketball";
                root.transform.localScale = Vector3.one * .24f;
                root.GetComponent<Renderer>().sharedMaterial =
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/Basketball/Materials/RimOrange.mat");
                root.GetComponent<SphereCollider>().sharedMaterial = bounce;
                var body = root.AddComponent<Rigidbody>();
                body.mass = .62f;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                body.isKinematic = true;
                body.useGravity = false;
                body.detectCollisions = false;
                root.AddComponent<Basketball>();
                return PrefabUtility.SaveAsPrefabAsset(root, path).GetComponent<Basketball>();
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        static void ConfigureScoringPrefab()
        {
            // Upgrade the existing generated prefab through Unity APIs, preserving its parts.
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                if (!root.GetComponent<ScoreDetector>())
                {
                    root.AddComponent<ScoreDetector>();
                    PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static GameObject GetHoop()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existing) return existing;
            var white = AssetDatabase.LoadAssetAtPath<Material>(WhitePath);
            if (!white) throw new InvalidOperationException("Missing template material at " + WhitePath);
            const string rimPath = "Assets/Basketball/Materials/RimOrange.mat";
            var orange = AssetDatabase.LoadAssetAtPath<Material>(rimPath);
            if (!orange)
            {
                orange = new Material(white);
                orange.SetColor("_BaseColor", new Color(1f, .22f, .02f));
                AssetDatabase.CreateAsset(orange, rimPath);
            }
            var root = new GameObject("WallHoop");
            try
            {
                // Origin is on the wall. Local +Z points into the room and +Y is up.
                Part(root, "Backboard", new Vector3(0, 0, .027f), new Vector3(1, .65f, .05f), white);
                Part(root, "Bracket", new Vector3(0, -.18f, .105f), new Vector3(.075f, .035f, .11f), orange);
                const int segments = 32;
                const float radius = .237f;
                Vector3 Point(int i)
                {
                    float a = i * Mathf.PI * 2 / segments;
                    return new Vector3(radius * Mathf.Sin(a), -.18f, .39f + radius * Mathf.Cos(a));
                }
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = Point(i), b = Point(i + 1);
                    var part = Part(root, "Rim " + i, (a + b) / 2,
                        new Vector3(.022f, .022f, Vector3.Distance(a, b) + .002f), orange);
                    part.transform.localRotation = Quaternion.LookRotation(b - a);
                }
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                if (!prefab) throw new InvalidOperationException("Could not save " + PrefabPath);
                return prefab;
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        static GameObject Part(GameObject root, string name, Vector3 position, Vector3 size, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            part.GetComponent<Renderer>().sharedMaterial = material;
            return part;
        }
    }
}
