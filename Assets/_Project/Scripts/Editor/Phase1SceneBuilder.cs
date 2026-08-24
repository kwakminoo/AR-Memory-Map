using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 기획서 11.2 / 12장 기준으로 10_EuljiroVirtual 씬을 생성한다.
    /// 씬 YAML을 직접 쓰지 않고 UnityEditor API로만 만든다(개발 원칙 10.4).
    /// </summary>
    public static class Phase1SceneBuilder
    {
        public enum ExistingSceneAction
        {
            Cancel,
            BackupAndRecreate,
            Overwrite
        }

        public static bool Build(ExistingSceneAction existingAction, bool addToBuildSettings)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return false;

            string scenePath = Phase1Constants.ScenePath;
            OSM2WorldMapUtility.EnsureFolder("Assets/_Project/Scenes");
            OSM2WorldMapUtility.EnsureFolder(Phase1Constants.MaterialFolder);

            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                if (existingAction == ExistingSceneAction.Cancel)
                    return false;

                if (existingAction == ExistingSceneAction.BackupAndRecreate)
                {
                    string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string backup = $"Assets/_Project/Scenes/{Phase1Constants.SceneName}_Backup_{stamp}.unity";
                    AssetDatabase.CopyAsset(scenePath, backup);
                }

                AssetDatabase.DeleteAsset(scenePath);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildHierarchy();

            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.Refresh();

            if (addToBuildSettings)
                OSM2WorldMapUtility.AddSceneToBuildSettings(scenePath);

            Phase1SceneValidator.ValidateActiveScene(logToConsole: true);
            Debug.Log($"[Phase1] 가상 테스트 씬 생성 완료: {scenePath}");
            return true;
        }

        static void BuildHierarchy()
        {
            Phase1Zone[] zones = Phase1Layout.BuildZones();
            Rect total = Phase1Layout.TotalArea(zones);

            var environment = new GameObject("Environment");
            CreateGround(environment.transform, total);
            foreach (var zone in zones)
                CreateZone(environment.transform, zone);

            var landmarks = new GameObject("Landmarks");
            Transform finalShopPoi = null;
            foreach (var zone in zones)
            {
                Transform poi = CreatePoi(landmarks.transform, zone);
                if (zone.Name == "FinalPrintShop")
                    finalShopPoi = poi;
            }

            var navigation = new GameObject("Navigation");
            var spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(navigation.transform, false);
            spawn.transform.position = Phase1Constants.PlayerSpawn;

            VirtualPlayerController player = CreatePlayer(spawn.transform);

            // Phase 2 이후에 채운다. 지금은 계층만 잡아 둔다(기획서 11.2 / 16장).
            new GameObject("NPCs");
            new GameObject("Interactions");
            new GameObject("Managers");

            CreateLighting();
            CreateHud(player, finalShopPoi);
        }

        static void CreateGround(Transform parent, Rect total)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(parent, false);

            const float thickness = 1f;
            float pad = Phase1Constants.GroundPadding;
            ground.transform.localScale = new Vector3(
                total.width + pad * 2f,
                thickness,
                total.height + pad * 2f);
            ground.transform.position = new Vector3(
                total.center.x,
                -Phase1Constants.GroundDrop - thickness * 0.5f,
                total.center.y);

            ApplyMaterial(ground, "M_Phase1_Ground", Phase1Constants.ColorGround);
        }

        static void CreateZone(Transform parent, Phase1Zone zone)
        {
            var root = new GameObject(zone.Name);
            root.transform.SetParent(parent, false);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = $"{zone.Name}_Floor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localScale = new Vector3(
                zone.Area.width,
                Phase1Constants.FloorThickness,
                zone.Area.height);
            floor.transform.position = new Vector3(
                zone.Center.x,
                -Phase1Constants.FloorThickness * 0.5f,
                zone.Center.y);
            ApplyMaterial(floor, $"M_Phase1_{zone.Name}_Floor", zone.Color);

            var walls = new GameObject("Walls");
            walls.transform.SetParent(root.transform, false);

            Color wallColor = zone.Color * Phase1Constants.WallColorMultiplier;
            wallColor.a = 1f;
            string wallMaterialName = $"M_Phase1_{zone.Name}_Wall";

            foreach (ZoneSide side in (ZoneSide[])Enum.GetValues(typeof(ZoneSide)))
            {
                List<Vector2> segments = Phase1Layout.WallSegments(zone, side);
                for (int i = 0; i < segments.Count; i++)
                {
                    Phase1Layout.WallTransform(zone, side, segments[i], out Vector3 center, out Vector3 size);

                    var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = $"{zone.Name}_Wall_{side}_{i + 1:00}";
                    wall.transform.SetParent(walls.transform, false);
                    wall.transform.position = center;
                    wall.transform.localScale = size;
                    ApplyMaterial(wall, wallMaterialName, wallColor);
                }
            }
        }

        static Transform CreatePoi(Transform parent, Phase1Zone zone)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = zone.PoiName;
            marker.transform.SetParent(parent, false);
            marker.transform.localScale = Vector3.one * 1.5f;
            marker.transform.position = zone.PoiPosition;

            var col = marker.GetComponent<SphereCollider>();
            if (col != null)
            {
                col.isTrigger = true;
                col.radius = 1.2f;
            }

            var comp = marker.AddComponent<TestPOIMarker>();
            comp.Configure(zone.PoiId, zone.DisplayName);

            Color c = zone.Color;
            c.r = Mathf.Clamp01(c.r + 0.2f);
            c.g = Mathf.Clamp01(c.g + 0.2f);
            c.b = Mathf.Clamp01(c.b + 0.2f);
            ApplyMaterial(marker, $"M_Phase1_{zone.Name}_Poi", c);

            return marker.transform;
        }

        static VirtualPlayerController CreatePlayer(Transform spawn)
        {
            foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                UnityEngine.Object.DestroyImmediate(cam.gameObject);

            var player = new GameObject("Player");
            player.transform.position = spawn.position;
            player.tag = "Player";

            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 45f;

            player.AddComponent<VirtualPlayerPoseProvider>();
            var vpc = player.AddComponent<VirtualPlayerController>();

            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 1.6f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(pivot.transform, false);
            camGo.transform.localPosition = Vector3.zero;
            camGo.transform.localRotation = Quaternion.identity;
            var cam2 = camGo.AddComponent<Camera>();
            cam2.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();

            vpc.SetCameraPivot(pivot.transform);
            vpc.SetSpawnPoint(spawn);
            return vpc;
        }

        static void CreateLighting()
        {
            var lighting = new GameObject("Lighting");

            var sun = new GameObject("Directional Light");
            sun.transform.SetParent(lighting.transform, false);
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;

            var fill = new GameObject("Fill Light");
            fill.transform.SetParent(lighting.transform, false);
            fill.transform.rotation = Quaternion.Euler(20f, 140f, 0f);
            var fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.intensity = 0.25f;
            fillLight.shadows = LightShadows.None;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.45f, 0.48f, 0.55f);
            RenderSettings.ambientEquatorColor = new Color(0.32f, 0.32f, 0.35f);
            RenderSettings.ambientGroundColor = new Color(0.15f, 0.15f, 0.17f);
        }

        static void CreateHud(VirtualPlayerController player, Transform goal)
        {
            var ui = new GameObject("UI");
            var hudGo = new GameObject("VirtualSceneHUD");
            hudGo.transform.SetParent(ui.transform, false);
            var hud = hudGo.AddComponent<VirtualSceneHUD>();
            hud.Bind(player, goal);
        }

        static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

        static void ApplyMaterial(GameObject go, string materialName, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;
            renderer.sharedMaterial = GetOrCreateMaterial(materialName, color);
        }

        static Material GetOrCreateMaterial(string materialName, Color color)
        {
            if (MaterialCache.TryGetValue(materialName, out Material cached) && cached != null)
                return cached;

            string path = $"{Phase1Constants.MaterialFolder}/{materialName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                SetColor(existing, color);
                EditorUtility.SetDirty(existing);
                MaterialCache[materialName] = existing;
                return existing;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader) { name = materialName };
            SetColor(mat, color);
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
            MaterialCache[materialName] = mat;
            return mat;
        }

        static void SetColor(Material mat, Color color)
        {
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", 0.1f);
            if (mat.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", 0.1f);
        }
    }
}
