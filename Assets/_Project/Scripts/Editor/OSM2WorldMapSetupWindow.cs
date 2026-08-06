using System.IO;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    public sealed class OSM2WorldMapSetupWindow : EditorWindow
    {
        GameObject _objModel;
        float _importScale = 1f;
        Vector3 _importRotation = Vector3.zero;
        float _groundOffset;
        bool _centerMapAtOrigin = true;
        bool _placeBottomAtYZero = true;

        bool _createTestGround = true;
        bool _createBoundaryWalls = true;
        bool _createBuildingCollisionProxies = true;
        float _buildingMinimumHeight = OSM2WorldConstants.DefaultBuildingMinHeight;
        bool _createPlayer = true;
        bool _createTestPois = true;
        bool _addSceneToBuildSettings = true;
        bool _applyFallbackMaterials;

        Vector2 _scroll;
        string _lastAnalysisSummary = "아직 분석하지 않았습니다.";

        [MenuItem("Tools/Euljiro/OSM2World/Map Setup")]
        public static void Open()
        {
            var window = GetWindow<OSM2WorldMapSetupWindow>("OSM2World Map Setup");
            window.minSize = new Vector2(420f, 560f);
            window.DetectDefaultModel();
            window.Show();
        }

        [MenuItem("Tools/Euljiro/OSM2World/Build Test Scene Now")]
        public static void BuildFromMenuOverwrite()
        {
            BuildBatch();
        }

        /// <summary>
        /// BatchMode: Unity.exe -executeMethod Euljiro.MemoryLine.OSM2WorldMapSetupWindow.BuildBatch
        /// </summary>
        public static void BuildBatch()
        {
            string path = OSM2WorldMapUtility.FindDefaultObjPath();
            AssetDatabase.Refresh();
            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(path)))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);

            if (!OSM2WorldMapUtility.TryValidateModelSelection(path, out string error))
            {
                Debug.LogError(error);
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                Debug.LogError("[OSM2World] OBJ 임포트 후에도 Model GameObject를 로드할 수 없습니다: " + path);
                if (Application.isBatchMode)
                    EditorApplication.Exit(2);
                return;
            }

            var settings = new OSM2WorldBuildSettings
            {
                ObjAssetPath = path,
                ImportScale = 1f,
                ImportRotation = Vector3.zero,
                GroundOffset = 0f,
                CenterMapAtOrigin = true,
                PlaceBottomAtYZero = true,
                CreateTestGround = true,
                CreateBoundaryWalls = true,
                CreateBuildingCollisionProxies = true,
                BuildingMinimumHeight = OSM2WorldConstants.DefaultBuildingMinHeight,
                CreatePlayer = true,
                CreateTestPois = true,
                AddSceneToBuildSettings = true,
                ApplyFallbackMaterials = false
            };

            bool ok = OSM2WorldMapSceneBuilder.Build(
                settings,
                OSM2WorldMapSceneBuilder.ExistingSceneAction.Overwrite);

            if (Application.isBatchMode)
                EditorApplication.Exit(ok ? 0 : 1);
        }

        void OnEnable() => DetectDefaultModel();

        void DetectDefaultModel()
        {
            string path = OSM2WorldMapUtility.FindDefaultObjPath();
            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(path)))
                _objModel = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField("입력 모델", EditorStyles.boldLabel);
            _objModel = (GameObject)EditorGUILayout.ObjectField("OBJ 모델", _objModel, typeof(GameObject), false);
            EditorGUILayout.HelpBox(
                "기본 경로: Assets/_Project/Art/Environment/OSM2World/Source/Euljiro_OSM.obj\n" +
                "OBJ가 없으면 씬을 생성하지 않으며, Cube 등으로 대체하지 않습니다.",
                MessageType.Info);

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Transform 설정", EditorStyles.boldLabel);
            _importScale = EditorGUILayout.FloatField("Import Scale", _importScale);
            _importRotation = EditorGUILayout.Vector3Field("Rotation (X/Y/Z)", _importRotation);
            _groundOffset = EditorGUILayout.FloatField("Ground Offset", _groundOffset);
            _centerMapAtOrigin = EditorGUILayout.Toggle("Center Map At Origin", _centerMapAtOrigin);
            _placeBottomAtYZero = EditorGUILayout.Toggle("Place Bottom At Y Zero", _placeBottomAtYZero);

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("테스트 환경 설정", EditorStyles.boldLabel);
            _createTestGround = EditorGUILayout.Toggle("Create Test Ground", _createTestGround);
            _createBoundaryWalls = EditorGUILayout.Toggle("Create Boundary Walls", _createBoundaryWalls);
            _createBuildingCollisionProxies =
                EditorGUILayout.Toggle("Create Building Collision Proxies", _createBuildingCollisionProxies);
            _buildingMinimumHeight = EditorGUILayout.FloatField("Building Minimum Height", _buildingMinimumHeight);
            _createPlayer = EditorGUILayout.Toggle("Create Player", _createPlayer);
            _createTestPois = EditorGUILayout.Toggle("Create Test POIs", _createTestPois);
            _addSceneToBuildSettings = EditorGUILayout.Toggle("Add Scene To Build Settings", _addSceneToBuildSettings);
            _applyFallbackMaterials =
                EditorGUILayout.Toggle("Apply Fallback Materials If Missing", _applyFallbackMaterials);

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("실행", EditorStyles.boldLabel);

            if (GUILayout.Button("Analyze Model", GUILayout.Height(28f)))
                RunAnalyze();

            if (GUILayout.Button("Build OSM Test Scene", GUILayout.Height(28f)))
                RunBuild(false);

            if (GUILayout.Button("Rebuild OSM Test Scene", GUILayout.Height(28f)))
                RunBuild(true);

            if (GUILayout.Button("Validate OSM Test Scene", GUILayout.Height(28f)))
                OSM2WorldMapValidator.ValidateFromMenu();

            if (GUILayout.Button("Apply Fallback Material To Selection/Model", GUILayout.Height(24f)))
                ApplyFallbackNow();

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("최근 분석 요약", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(_lastAnalysisSummary, MessageType.None);

            EditorGUILayout.EndScrollView();
        }

        void RunAnalyze()
        {
            string path = GetSelectedObjPath(out string error);
            if (path == null)
            {
                EditorUtility.DisplayDialog("Analyze Model", error, "OK");
                Debug.LogError(error);
                _lastAnalysisSummary = error;
                return;
            }

            var analysis = OSM2WorldMapAnalyzer.Analyze(path);
            _lastAnalysisSummary =
                $"Model: {Path.GetFileName(path)}\n" +
                $"Bounds: {analysis.Bounds.size}\n" +
                $"Renderers: {analysis.RendererCount}\n" +
                $"Vertices: {analysis.VertexCount}\n" +
                $"Triangles: {analysis.TriangleCount}\n" +
                $"Materials: {analysis.MaterialCount}\n" +
                $"Warnings: {analysis.Warnings.Count}";
        }

        void RunBuild(bool rebuild)
        {
            string path = GetSelectedObjPath(out string error);
            if (path == null)
            {
                EditorUtility.DisplayDialog("Build OSM Test Scene", error, "OK");
                Debug.LogError(error);
                return;
            }

            var settings = CreateSettings(path);
            OSM2WorldMapSceneBuilder.ExistingSceneAction action =
                OSM2WorldMapSceneBuilder.ExistingSceneAction.Overwrite;

            bool exists = File.Exists(OSM2WorldMapUtility.ToAbsolute(OSM2WorldConstants.ScenePath));
            if (exists || rebuild)
            {
                int choice = EditorUtility.DisplayDialogComplex(
                    "OSM Test Scene",
                    "테스트 씬이 이미 있거나 Rebuild입니다. 어떻게 할까요?",
                    "기존 씬 백업 후 재생성",
                    "취소",
                    "현재 씬 덮어쓰기");

                if (choice == 1) return;
                action = choice == 0
                    ? OSM2WorldMapSceneBuilder.ExistingSceneAction.BackupAndRecreate
                    : OSM2WorldMapSceneBuilder.ExistingSceneAction.Overwrite;
            }

            OSM2WorldMapSceneBuilder.Build(settings, action);
        }

        OSM2WorldBuildSettings CreateSettings(string path)
        {
            return new OSM2WorldBuildSettings
            {
                ObjAssetPath = path,
                ImportScale = _importScale,
                ImportRotation = _importRotation,
                GroundOffset = _groundOffset,
                CenterMapAtOrigin = _centerMapAtOrigin,
                PlaceBottomAtYZero = _placeBottomAtYZero,
                CreateTestGround = _createTestGround,
                CreateBoundaryWalls = _createBoundaryWalls,
                CreateBuildingCollisionProxies = _createBuildingCollisionProxies,
                BuildingMinimumHeight = _buildingMinimumHeight,
                CreatePlayer = _createPlayer,
                CreateTestPois = _createTestPois,
                AddSceneToBuildSettings = _addSceneToBuildSettings,
                ApplyFallbackMaterials = _applyFallbackMaterials
            };
        }

        string GetSelectedObjPath(out string error)
        {
            error = null;
            string path = _objModel != null
                ? AssetDatabase.GetAssetPath(_objModel)
                : OSM2WorldMapUtility.FindDefaultObjPath();

            // GLB 직접 선택 감지
            if (!string.IsNullOrEmpty(path) &&
                (path.EndsWith(".glb", System.StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".gltf", System.StringComparison.OrdinalIgnoreCase)))
            {
                error =
                    "이 도구는 외부 패키지가 필요 없는 OBJ 임포트를 기준으로 합니다.\n" +
                    "OSM2World에서 OBJ 형식으로 다시 내보내세요.";
                return null;
            }

            if (!OSM2WorldMapUtility.TryValidateModelSelection(path, out error))
                return null;

            return path;
        }

        void ApplyFallbackNow()
        {
            string path = _objModel != null
                ? AssetDatabase.GetAssetPath(_objModel)
                : OSM2WorldMapUtility.FindDefaultObjPath();

            if (!OSM2WorldMapUtility.TryValidateModelSelection(path, out string error))
            {
                EditorUtility.DisplayDialog("Fallback Material", error, "OK");
                return;
            }

            Material fallback = OSM2WorldMapUtility.GetOrCreateFallbackMaterial();
            // 원본 에셋을 덮어쓰지 않고, 현재 씬의 인스턴스만 대상
            var mapRoot = GameObject.Find("OSMMapRoot");
            if (mapRoot == null)
            {
                EditorUtility.DisplayDialog(
                    "Fallback Material",
                    "씬에 OSMMapRoot가 없습니다. 먼저 Build OSM Test Scene을 실행하세요.\n" +
                    $"Fallback Material 에셋은 생성됨: {AssetDatabase.GetAssetPath(fallback)}",
                    "OK");
                return;
            }

            int fixedCount = 0;
            foreach (var r in mapRoot.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                if (mats == null || mats.Length == 0)
                {
                    r.sharedMaterials = new[] { fallback };
                    fixedCount++;
                    continue;
                }

                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null)
                    {
                        mats[i] = fallback;
                        changed = true;
                    }
                }

                if (changed)
                {
                    r.sharedMaterials = mats;
                    fixedCount++;
                }
            }

            Debug.Log($"[OSM2World] Fallback material applied to {fixedCount} renderers (원본 OBJ/MTL 미수정).");
        }
    }
}
