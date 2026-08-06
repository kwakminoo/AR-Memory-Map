using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    public sealed class OSM2WorldBuildSettings
    {
        public string ObjAssetPath = OSM2WorldConstants.DefaultObjAssetPath;
        public float ImportScale = 1f;
        public Vector3 ImportRotation = Vector3.zero;
        public float GroundOffset;
        public bool CenterMapAtOrigin = true;
        public bool PlaceBottomAtYZero = true;
        public bool CreateTestGround = true;
        public bool CreateBoundaryWalls = true;
        public bool CreateBuildingCollisionProxies = true;
        public float BuildingMinimumHeight = OSM2WorldConstants.DefaultBuildingMinHeight;
        public bool CreatePlayer = true;
        public bool CreateTestPois = true;
        public bool AddSceneToBuildSettings = true;
        public bool ApplyFallbackMaterials;
    }

    public static class OSM2WorldMapSceneBuilder
    {
        public enum ExistingSceneAction
        {
            Cancel,
            BackupAndRecreate,
            Overwrite
        }

        public static bool Build(OSM2WorldBuildSettings settings, ExistingSceneAction existingAction)
        {
            if (!OSM2WorldMapUtility.TryValidateModelSelection(settings.ObjAssetPath, out string error))
            {
                EditorUtility.DisplayDialog("OSM2World Map Setup", error, "OK");
                Debug.LogError(error);
                return false;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return false;

            string scenePath = OSM2WorldConstants.ScenePath;
            OSM2WorldMapUtility.EnsureFolder("Assets/_Project/Scenes");

            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                if (existingAction == ExistingSceneAction.Cancel)
                    return false;

                if (existingAction == ExistingSceneAction.BackupAndRecreate)
                {
                    string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string backup = $"Assets/_Project/Scenes/11_EuljiroOSMTest_Backup_{stamp}.unity";
                    AssetDatabase.CopyAsset(scenePath, backup);
                    AssetDatabase.DeleteAsset(scenePath);
                }
                else
                {
                    AssetDatabase.DeleteAsset(scenePath);
                }
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildHierarchy(settings);

            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.Refresh();

            if (settings.AddSceneToBuildSettings)
                OSM2WorldMapUtility.AddSceneToBuildSettings(scenePath);

            OSM2WorldMapValidator.ValidateActiveScene(logToConsole: true);
            Debug.Log($"[OSM2World] 테스트 씬 생성 완료: {scenePath}");
            return true;
        }

        static void BuildHierarchy(OSM2WorldBuildSettings settings)
        {
            var osmEnvironment = new GameObject("OSMEnvironment");
            var mapRoot = new GameObject("OSMMapRoot");
            mapRoot.transform.SetParent(osmEnvironment.transform, false);

            var collisionProxies = new GameObject("CollisionProxies");
            collisionProxies.transform.SetParent(osmEnvironment.transform, false);

            GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(settings.ObjAssetPath);
            GameObject modelInstance = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
            if (modelInstance == null)
                modelInstance = UnityEngine.Object.Instantiate(modelPrefab);

            modelInstance.name = Path.GetFileNameWithoutExtension(settings.ObjAssetPath);
            modelInstance.transform.SetParent(mapRoot.transform, false);
            modelInstance.transform.localScale = Vector3.one * settings.ImportScale;
            modelInstance.transform.localRotation = Quaternion.Euler(settings.ImportRotation);

            if (settings.ApplyFallbackMaterials)
                ApplyFallbackIfMissing(modelInstance);

            Bounds bounds = OSM2WorldMapUtility.CalculateRendererBounds(modelInstance);

            if (settings.CenterMapAtOrigin)
            {
                Vector3 shift = new Vector3(-bounds.center.x, 0f, -bounds.center.z);
                modelInstance.transform.position += shift;
                bounds = OSM2WorldMapUtility.CalculateRendererBounds(modelInstance);
            }

            if (settings.PlaceBottomAtYZero)
            {
                float dy = -bounds.min.y;
                modelInstance.transform.position += new Vector3(0f, dy, 0f);
                bounds = OSM2WorldMapUtility.CalculateRendererBounds(modelInstance);
            }

            if (Mathf.Abs(settings.GroundOffset) > 0.0001f)
            {
                modelInstance.transform.position += new Vector3(0f, settings.GroundOffset, 0f);
                bounds = OSM2WorldMapUtility.CalculateRendererBounds(modelInstance);
            }

            OSM2WorldMapUtility.GatherMeshStats(
                modelInstance,
                out int rendererCount,
                out _,
                out _,
                out int vertexCount,
                out int triangleCount,
                out _,
                out _,
                out _);

            var metadata = mapRoot.AddComponent<OSMMapMetadata>();
            metadata.Apply(
                modelInstance.name,
                settings.ObjAssetPath,
                rendererCount,
                vertexCount,
                triangleCount,
                bounds,
                settings.ImportScale,
                settings.ImportRotation,
                OSM2WorldConstants.Attribution,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            if (settings.CreateTestGround)
                CreateTestGround(osmEnvironment.transform, bounds);

            if (settings.CreateBoundaryWalls)
                CreateBoundaryWalls(osmEnvironment.transform, bounds);

            if (settings.CreateBuildingCollisionProxies)
                CreateCollisionProxies(collisionProxies.transform, modelInstance, bounds, settings.BuildingMinimumHeight);

            var testLocations = new GameObject("TestLocations");
            Transform spawn = CreateSpawnPoint(testLocations.transform, bounds);

            if (settings.CreateTestPois)
                CreateTestPois(testLocations.transform, bounds);

            VirtualPlayerController player = null;
            if (settings.CreatePlayer)
                player = CreatePlayer(spawn);

            CreateLighting();
            CreateHud(player, metadata);

            var managers = new GameObject("Managers");
            managers.transform.position = Vector3.zero;
        }

        static void ApplyFallbackIfMissing(GameObject root)
        {
            Material fallback = OSM2WorldMapUtility.GetOrCreateFallbackMaterial();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null)
                    {
                        mats[i] = fallback;
                        changed = true;
                    }
                }

                if (mats.Length == 0)
                {
                    r.sharedMaterials = new[] { fallback };
                }
                else if (changed)
                {
                    r.sharedMaterials = mats;
                }
            }
        }

        /// <summary>
        /// Phase 1 검증용 테스트 바닥. 최종 공간 충돌로 사용하지 않는다.
        /// OSM 도로 MeshCollider는 자동 생성하지 않는다.
        /// </summary>
        static void CreateTestGround(Transform parent, Bounds mapBounds)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "TestGround";
            ground.transform.SetParent(parent, false);

            float width = mapBounds.size.x + OSM2WorldConstants.GroundPadding * 2f;
            float depth = mapBounds.size.z + OSM2WorldConstants.GroundPadding * 2f;
            ground.transform.localScale = new Vector3(Mathf.Max(width, 20f), 0.2f, Mathf.Max(depth, 20f));
            ground.transform.position = new Vector3(mapBounds.center.x, -0.1f, mapBounds.center.z);

            var renderer = ground.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                Material mat = OSM2WorldMapUtility.GetOrCreateFallbackMaterial();
                // 개발용: 반투명에 가깝게 보이도록 색만 조정, 렌더러는 유지하되 약하게
                renderer.sharedMaterial = mat;
                var c = renderer.sharedMaterial.color;
                c.a = 0.35f;
                // URP Lit opaque일 수 있어 비활성화로 시각 노이즈 최소화
                renderer.enabled = false;
            }
        }

        static void CreateBoundaryWalls(Transform parent, Bounds mapBounds)
        {
            var root = new GameObject("BoundaryWalls");
            root.transform.SetParent(parent, false);

            float pad = OSM2WorldConstants.BoundaryPadding;
            float h = OSM2WorldConstants.BoundaryHeight;
            float y = mapBounds.min.y + h * 0.5f;
            float minX = mapBounds.min.x - pad;
            float maxX = mapBounds.max.x + pad;
            float minZ = mapBounds.min.z - pad;
            float maxZ = mapBounds.max.z + pad;
            float sizeX = maxX - minX;
            float sizeZ = maxZ - minZ;
            const float thickness = 1f;

            CreateWall(root.transform, "Boundary_North", new Vector3(mapBounds.center.x, y, maxZ), new Vector3(sizeX, h, thickness));
            CreateWall(root.transform, "Boundary_South", new Vector3(mapBounds.center.x, y, minZ), new Vector3(sizeX, h, thickness));
            CreateWall(root.transform, "Boundary_East", new Vector3(maxX, y, mapBounds.center.z), new Vector3(thickness, h, sizeZ));
            CreateWall(root.transform, "Boundary_West", new Vector3(minX, y, mapBounds.center.z), new Vector3(thickness, h, sizeZ));
        }

        static void CreateWall(Transform parent, string name, Vector3 position, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.size = size;
        }

        static void CreateCollisionProxies(
            Transform parent,
            GameObject modelInstance,
            Bounds mapBounds,
            float minHeight)
        {
            var renderers = modelInstance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length <= 1 && mapBounds.size.x > 50f && mapBounds.size.z > 50f)
            {
                Debug.LogWarning(
                    "모델이 하나의 큰 Mesh로 결합되어 건물별 Collider를 자동 생성할 수 없습니다.\n" +
                    "테스트 바닥만 사용하거나 Blender에서 오브젝트를 분리하세요.");
                return;
            }

            int index = 1;
            foreach (var r in renderers)
            {
                if (!OSM2WorldMapUtility.LooksLikeBuilding(r, minHeight, mapBounds))
                    continue;

                var go = new GameObject($"COL_Building_{index:000}");
                go.transform.SetParent(parent, false);
                go.transform.position = r.bounds.center;
                var box = go.AddComponent<BoxCollider>();
                box.size = r.bounds.size;
                index++;
            }

            Debug.Log($"[OSM2World] Collision proxies created: {index - 1}");
        }

        static Transform CreateSpawnPoint(Transform parent, Bounds mapBounds)
        {
            var spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.SetParent(parent, false);

            Vector3 candidate = new Vector3(mapBounds.center.x + 2f, mapBounds.max.y + 50f, mapBounds.center.z + 2f);
            Vector3 spawnPos = new Vector3(0f, 0.1f, 0f);

            // Physics는 Edit 모드에서 즉시 반영되지 않을 수 있어 Collider 기반 근사 + Raycast 시도
            Physics.SyncTransforms();
            if (Physics.Raycast(candidate, Vector3.down, out RaycastHit hit, 500f))
                spawnPos = hit.point + Vector3.up * 0.1f;
            else
                spawnPos = new Vector3(mapBounds.center.x + 2f, Mathf.Max(0.1f, mapBounds.min.y + 0.1f), mapBounds.center.z + 2f);

            spawnGo.transform.position = spawnPos;

            // Proxy 내부 여부 간단 검사
            var cols = Physics.OverlapSphere(spawnPos, 0.4f);
            foreach (var c in cols)
            {
                if (c != null && c.gameObject.name.StartsWith("COL_Building_", StringComparison.Ordinal))
                {
                    Debug.LogWarning("[OSM2World] SpawnPoint가 건물 Collision Proxy 내부에 있을 수 있습니다. Scene View에서 위치를 조정하세요.");
                    break;
                }
            }

            return spawnGo.transform;
        }

        static void CreateTestPois(Transform parent, Bounds mapBounds)
        {
            (string id, string name, Vector2 offset)[] pois =
            {
                ("station", "POI_Station", new Vector2(-0.25f, -0.2f)),
                ("printing", "POI_Printing", new Vector2(0.2f, -0.25f)),
                ("tool", "POI_Tool", new Vector2(0.3f, 0.15f)),
                ("neon", "POI_Neon", new Vector2(-0.3f, 0.25f)),
                ("final_shop", "POI_FinalShop", new Vector2(0.05f, 0.35f)),
            };

            float y = Mathf.Max(0.5f, mapBounds.min.y + 0.5f);
            foreach (var poi in pois)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                marker.name = poi.name;
                marker.transform.SetParent(parent, false);
                marker.transform.localScale = Vector3.one * 1.5f;
                marker.transform.position = new Vector3(
                    mapBounds.center.x + mapBounds.size.x * 0.5f * poi.offset.x,
                    y,
                    mapBounds.center.z + mapBounds.size.z * 0.5f * poi.offset.y);

                var col = marker.GetComponent<SphereCollider>();
                if (col != null)
                {
                    col.isTrigger = true;
                    col.radius = 1.2f;
                }

                var comp = marker.AddComponent<TestPOIMarker>();
                comp.Configure(poi.id, poi.name);
            }
        }

        static VirtualPlayerController CreatePlayer(Transform spawn)
        {
            // 기존 메인 카메라 제거(빈 씬에는 없을 수 있음)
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
            camGo.AddComponent<Camera>();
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
        }

        static void CreateHud(VirtualPlayerController player, OSMMapMetadata metadata)
        {
            var ui = new GameObject("UI");
            var hudGo = new GameObject("OSMTestHUD");
            hudGo.transform.SetParent(ui.transform, false);
            var hud = hudGo.AddComponent<OSMTestHUD>();
            hud.Bind(player, metadata);
        }
    }
}
