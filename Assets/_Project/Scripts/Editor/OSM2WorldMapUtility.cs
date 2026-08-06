using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    public sealed class OSMModelAnalysis
    {
        public string AssetPath;
        public bool ObjExists;
        public bool MtlExists;
        public string MtlPath;
        public int RendererCount;
        public int MeshFilterCount;
        public int SubMeshCount;
        public int VertexCount;
        public int TriangleCount;
        public int MaterialCount;
        public Bounds Bounds;
        public string LargestRendererName;
        public Vector3 LargestRendererSize;
        public bool IsSingleGiantMesh;
        public readonly List<string> MissingMaterials = new List<string>();
        public readonly List<string> MissingTextures = new List<string>();
        public readonly List<string> Warnings = new List<string>();
    }

    public static class OSM2WorldMapUtility
    {
        static readonly string[] GroundNameTokens =
        {
            "road", "ground", "terrain", "water", "grass", "path", "rail", "lane"
        };

        public static string FindDefaultObjPath()
        {
            if (File.Exists(ToAbsolute(OSM2WorldConstants.DefaultObjAssetPath)))
                return OSM2WorldConstants.DefaultObjAssetPath;

            string[] guids = AssetDatabase.FindAssets("t:Model", new[]
            {
                "Assets/_Project/Art/Environment/OSM2World/Source"
            });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".obj", System.StringComparison.OrdinalIgnoreCase))
                    return path;
            }

            return OSM2WorldConstants.DefaultObjAssetPath;
        }

        public static bool TryValidateModelSelection(string assetPath, out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(assetPath))
            {
                error =
                    $"[OSM2World] OBJ 모델이 없습니다.\n예상 경로: {OSM2WorldConstants.DefaultObjAssetPath}\n" +
                    "OSM2World에서 Euljiro_OSM.obj / .mtl / Textures 를 Source 폴더에 넣어주세요.";
                return false;
            }

            if (assetPath.EndsWith(".glb", System.StringComparison.OrdinalIgnoreCase) ||
                assetPath.EndsWith(".gltf", System.StringComparison.OrdinalIgnoreCase))
            {
                error =
                    "이 도구는 외부 패키지가 필요 없는 OBJ 임포트를 기준으로 합니다.\n" +
                    "OSM2World에서 OBJ 형식으로 다시 내보내세요.";
                return false;
            }

            if (!assetPath.EndsWith(".obj", System.StringComparison.OrdinalIgnoreCase))
            {
                error = "[OSM2World] OBJ 파일만 지원합니다.";
                return false;
            }

            if (!File.Exists(ToAbsolute(assetPath)))
            {
                error =
                    $"[OSM2World] OBJ 파일을 찾을 수 없습니다: {assetPath}\n" +
                    "가짜 맵으로 대체하지 않습니다. OSM2World에서 OBJ를 내보낸 뒤 Source 폴더에 배치하세요.";
                return false;
            }

            return true;
        }

        public static string GuessMtlPath(string objAssetPath)
        {
            string absObj = ToAbsolute(objAssetPath);
            string mtl = Path.ChangeExtension(absObj, ".mtl");
            return File.Exists(mtl) ? ToAssetPath(mtl) : null;
        }

        public static Bounds CalculateRendererBounds(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return new Bounds(root.transform.position, Vector3.zero);

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);
            return b;
        }

        public static void GatherMeshStats(
            GameObject root,
            out int rendererCount,
            out int meshFilterCount,
            out int subMeshCount,
            out int vertexCount,
            out int triangleCount,
            out int materialCount,
            out string largestName,
            out Vector3 largestSize)
        {
            rendererCount = 0;
            meshFilterCount = 0;
            subMeshCount = 0;
            vertexCount = 0;
            triangleCount = 0;
            materialCount = 0;
            largestName = "-";
            largestSize = Vector3.zero;
            float largestVolume = -1f;
            var mats = new HashSet<Material>();

            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                rendererCount++;
                if (r.sharedMaterials != null)
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m != null) mats.Add(m);
                    }
                }

                float vol = r.bounds.size.x * r.bounds.size.y * r.bounds.size.z;
                if (vol > largestVolume)
                {
                    largestVolume = vol;
                    largestName = r.name;
                    largestSize = r.bounds.size;
                }
            }

            materialCount = mats.Count;

            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                meshFilterCount++;
                Mesh mesh = mf.sharedMesh;
                if (mesh == null) continue;
                subMeshCount += mesh.subMeshCount;
                vertexCount += mesh.vertexCount;
                for (int i = 0; i < mesh.subMeshCount; i++)
                    triangleCount += (int)mesh.GetIndexCount(i) / 3;
            }
        }

        public static bool IsLikelyGroundName(string objectName)
        {
            if (string.IsNullOrEmpty(objectName)) return false;
            string lower = objectName.ToLowerInvariant();
            foreach (string token in GroundNameTokens)
            {
                if (lower.Contains(token)) return true;
            }
            return false;
        }

        public static bool LooksLikeBuilding(Renderer renderer, float minHeight, Bounds mapBounds)
        {
            if (renderer == null) return false;
            if (IsLikelyGroundName(renderer.gameObject.name)) return false;

            Bounds b = renderer.bounds;
            if (b.size.y < minHeight) return false;

            float mapX = Mathf.Max(mapBounds.size.x, 0.001f);
            float mapZ = Mathf.Max(mapBounds.size.z, 0.001f);
            if (b.size.x >= mapX * 0.8f || b.size.z >= mapZ * 0.8f)
                return false;

            // 평평한 도로형: 높이가 매우 낮고 XZ가 큼
            if (b.size.y < minHeight && (b.size.x > 20f || b.size.z > 20f))
                return false;

            return true;
        }

        public static string ToAbsolute(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return assetPath;
            if (Path.IsPathRooted(assetPath)) return assetPath;
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            return Path.GetFullPath(Path.Combine(projectRoot, assetPath));
        }

        public static string ToAssetPath(string absolutePath)
        {
            string dataPath = Application.dataPath.Replace('\\', '/');
            string full = absolutePath.Replace('\\', '/');
            if (full.StartsWith(dataPath))
                return "Assets" + full.Substring(dataPath.Length);
            return absolutePath;
        }

        public static void EnsureFolder(string assetFolder)
        {
            if (AssetDatabase.IsValidFolder(assetFolder)) return;
            string[] parts = assetFolder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        public static Material GetOrCreateFallbackMaterial()
        {
            EnsureFolder("Assets/_Project/Art/Environment/OSM2World/Materials");
            var existing = AssetDatabase.LoadAssetAtPath<Material>(OSM2WorldConstants.FallbackMaterialPath);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var mat = new Material(shader) { name = "M_OSM_Fallback", color = new Color(0.55f, 0.55f, 0.6f, 1f) };
            AssetDatabase.CreateAsset(mat, OSM2WorldConstants.FallbackMaterialPath);
            AssetDatabase.SaveAssets();
            return mat;
        }

        public static void AddSceneToBuildSettings(string scenePath)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
            {
                if (s.path == scenePath)
                {
                    if (!s.enabled)
                    {
                        s.enabled = true;
                        EditorBuildSettings.scenes = list.ToArray();
                    }
                    return;
                }
            }

            list.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        public static bool SceneInBuildSettings(string scenePath)
        {
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.path == scenePath && s.enabled) return true;
            }
            return false;
        }
    }
}
